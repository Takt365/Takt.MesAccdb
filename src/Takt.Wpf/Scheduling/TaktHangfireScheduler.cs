// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Wpf.Scheduling
// 文件名称：TaktHangfireScheduler.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：进程内 Hangfire。使用内存存储，不在 Sap_Data 建表。由界面「定时」按钮启停。 下载任务按 MesAccdbTask；压缩固定每月 1 日 00:00:00。 WorkerCount=1，下载与压缩串行，不会并行争用 BackFile；若遇忙则延后重试。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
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
    /// <summary>
    /// 处理任务标识。
    /// </summary>
    public const string JobId = "takt-MesAccdb-download-upload";
    /// <summary>
    /// 压缩任务标识。
    /// </summary>
    public const string CompressJobId = "takt-MesAccdb-backup-compress";
    /// <summary>
    /// 压缩任务 Cron。
    /// </summary>
    public const string CompressCron = "0 0 1 * *";
    /// <summary>
    /// 压缩任务显示文本。
    /// </summary>
    public const string CompressDisplayText = "ui.text.stofeverymonth.message";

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

    /// <summary>
    /// 定时任务是否已启动。
    /// </summary>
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
                "ui.text.timerhasbeenstarted.message",
                "ui.text.timinghasbeenstartedsuccessandfailureare466d3d.error");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Hangfire 启动失败 Mode={Mode}", task.Mode);
            _status.Set("ui.text.scheduledstartfailed.error", "ui.text.thescheduledstartfailedandthescheduleddo78ceb4.error");
            Stop();
            throw;
        }
    }

    /// <summary>
    /// 一次任务因正在执行而跳过时，延后再次安排。
    /// </summary>
    public void RescheduleOnce(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        ScheduleOnce(DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 一次任务已延后 Delay={Delay}", delay);
    }

    /// <summary>
    /// 周期下载因忙未执行时延后重试。
    /// </summary>
    public void RescheduleProcess(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        BackgroundJob.Schedule<TaktAccdbDownloadJob>(job => job.Run(), DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 下载任务已延后 Delay={Delay}", delay);
    }

    /// <summary>
    /// 压缩任务因忙未执行时延后重试（避免等到下月）。
    /// </summary>
    public void RescheduleCompress(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        BackgroundJob.Schedule<TaktBackupCompressJob>(job => job.Run(), DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 压缩任务已延后 Delay={Delay}", delay);
    }
    /// <summary>
    /// 停止。
    /// </summary>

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
                if (!TaktStringHelper.IsNullOrWhiteSpace(_onceJobId))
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
        _status.Set("ui.text.timerhasstopped.message", "ui.text.timinghasstoppedmanualexecutionortestftp9167f1.message");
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
        if (!TaktStringHelper.IsNullOrWhiteSpace(_onceJobId))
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
