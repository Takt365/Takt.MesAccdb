using Hangfire;
using Hangfire.InMemory;
using Serilog;
using Takt.Models.Options;
using Takt.Wpf.Services;

namespace Takt.Wpf.Scheduling;

/// <summary>
/// 进程内 Hangfire。使用内存存储，不在 Sap_Data 建表。由界面「定时」按钮启停。
/// 下载任务按 MesAccdbTask；压缩固定每月 1 日 00:00:00。
/// WorkerCount=1，下载与压缩串行，不会并行争用 BackFile；若遇忙则延后重试。
/// </summary>
public sealed class TaktHangfireScheduler : IDisposable
{
    public const string JobId = "takt-MesAccdb-download-upload";
    public const string CompressJobId = "takt-MesAccdb-backup-compress";
    public const string CompressCron = "0 0 1 * *";
    public const string CompressDisplayText = "每月 1日 00:00:00";

    public static readonly TimeSpan BusyRetryDelay = TimeSpan.FromMinutes(10);

    private readonly IServiceProvider _services;
    private readonly ITaktAppStatusService _status;
    private BackgroundJobServer? _server;
    private string? _onceJobId;
    private bool _configured;
    private bool _started;

    public TaktHangfireScheduler(IServiceProvider services, ITaktAppStatusService status)
    {
        _services = services;
        _status = status;
    }

    /// <summary>定时任务是否已启动。</summary>
    public bool IsStarted => _started;

    public void Start(TaktTaskOptions task)
    {
        if (_started)
            return;

        try
        {
            EnsureServer();

            if (task.IsOnce)
            {
                ScheduleOnce(ToLocalOffset(task.StartAt));
                Log.Information("Hangfire 一次任务已安排 At={At} 时区={Zone}", task.StartAt, TimeZoneInfo.Local.Id);
            }
            else
            {
                var expression = task.ToCron();
                RecurringJob.AddOrUpdate<TaktAccdbDownloadJob>(
                    JobId,
                    job => job.Run(),
                    expression,
                    new RecurringJobOptions { TimeZone = TimeZoneInfo.Local });
                Log.Information("Hangfire 定时已启动 Mode={Mode} Cron={Cron} 时区={Zone}", task.Mode, expression, TimeZoneInfo.Local.Id);
            }

            RecurringJob.AddOrUpdate<TaktBackupCompressJob>(
                CompressJobId,
                job => job.Run(),
                CompressCron,
                new RecurringJobOptions { TimeZone = TimeZoneInfo.Local });
            Log.Information("Hangfire 压缩定时已启动 CompressCron={CompressCron} 时区={Zone}", CompressCron, TimeZoneInfo.Local.Id);

            _started = true;
            _status.Set(
                "定时已启动",
                "定时已启动；成功与失败均写 OperLog、FileLog、本地日志（失败含完整异常与 FTP 上下文）");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Hangfire 启动失败 Mode={Mode}", task.Mode);
            _status.Set("定时启动失败", "定时启动失败，未启动定时下载上传。");
            Stop();
            throw;
        }
    }

    /// <summary>一次任务因正在执行而跳过时，延后再次安排。</summary>
    public void RescheduleOnce(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        ScheduleOnce(DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 一次任务已延后 Delay={Delay}", delay);
    }

    /// <summary>周期下载因忙未执行时延后重试。</summary>
    public void RescheduleProcess(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        BackgroundJob.Schedule<TaktAccdbDownloadJob>(job => job.Run(), DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 下载任务已延后 Delay={Delay}", delay);
    }

    /// <summary>压缩任务因忙未执行时延后重试（避免等到下月）。</summary>
    public void RescheduleCompress(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        BackgroundJob.Schedule<TaktBackupCompressJob>(job => job.Run(), DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 压缩任务已延后 Delay={Delay}", delay);
    }

    public void Stop()
    {
        if (!_started && _server is null)
            return;

        try
        {
            if (_configured)
            {
                RecurringJob.RemoveIfExists(JobId);
                RecurringJob.RemoveIfExists(CompressJobId);
                if (!string.IsNullOrWhiteSpace(_onceJobId))
                    BackgroundJob.Delete(_onceJobId);
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "移除 Hangfire 任务失败");
        }

        _onceJobId = null;

        if (_server is not null)
        {
            _server.SendStop();
            _server.Dispose();
            _server = null;
        }

        _started = false;
        Log.Information("Hangfire 定时已停止");
        _status.Set("定时已停止", "定时已停止；可使用手工执行或测试 FTP");
    }

    public void Dispose() => Stop();

    private void EnsureServer()
    {
        if (!_configured)
        {
            GlobalConfiguration.Configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseInMemoryStorage()
                .UseActivator(new TaktHangfireJobActivator(_services));
            _configured = true;
        }

        if (_server is not null)
            return;

        // 单 Worker：下载与压缩排队串行，不会并行争用 BackFile。
        _server = new BackgroundJobServer(new BackgroundJobServerOptions
        {
            WorkerCount = 1,
            ServerName = Environment.MachineName + ":Takt.MesAccdb"
        });
    }

    private void ScheduleOnce(DateTimeOffset runAt)
    {
        if (!string.IsNullOrWhiteSpace(_onceJobId))
            BackgroundJob.Delete(_onceJobId);

        _onceJobId = BackgroundJob.Schedule<TaktAccdbDownloadJob>(
            job => job.Run(),
            runAt);
    }

    private static DateTimeOffset ToLocalOffset(DateTime local)
    {
        var unspecified = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        return new DateTimeOffset(unspecified, TimeZoneInfo.Local.GetUtcOffset(unspecified));
    }
}
