using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using Serilog;
using Takt.Infrastructure.Config;
using Takt.Models.Options;
using Takt.Services.Interfaces;
using Takt.Wpf.Services;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Scheduling;

/// <summary>
/// Hangfire 定时入口。只在登录成功并启动调度之后执行。
/// </summary>
public sealed class TaktAccdbDownloadJob
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly ITaktMesAccdbDownloadService _downloadService;
    private readonly TaktEcnDownloadViewModel _page;
    private readonly ITaktOperLogService _operLogService;
    private readonly TaktUiDispatch _ui;
    private readonly TaktRuntimeSettings _runtime;
    private readonly TaktHangfireScheduler _scheduler;

    public TaktAccdbDownloadJob(
        ITaktMesAccdbDownloadService downloadService,
        TaktEcnDownloadViewModel page,
        ITaktOperLogService operLogService,
        TaktUiDispatch ui,
        TaktRuntimeSettings runtime,
        TaktHangfireScheduler scheduler)
    {
        _downloadService = downloadService;
        _page = page;
        _operLogService = operLogService;
        _ui = ui;
        _runtime = runtime;
        _scheduler = scheduler;
    }

    private static object TaskLog()
    {
        if (!TaktXmlConfig.TryLoadTask(out var task))
            return new { trigger = "hangfire", task = "MesAccdbTask.xml missing" };

        return new
        {
            trigger = "hangfire",
            mode = task.Mode,
            date = task.Date.ToString("yyyy-MM-dd"),
            time = task.Time.ToString(@"hh\:mm\:ss"),
            weekDays = task.WeekDays,
            monthDay = task.MonthDay,
            cron = task.IsOnce ? string.Empty : task.ToCron()
        };
    }

    public void Run()
    {
        if (!TaktXmlConfig.TryLoadTask(out var task))
        {
            const string missing = "未找到已保存的定时任务 MesAccdbTask.xml，跳过本次定时。";
            Log.Error(missing);
            _ui.Post(() => _page.ShowScheduledSkip(missing));
            return;
        }

        var now = DateTime.Now;
        if (!task.IsOnce && task.IsBeforeStart(now))
        {
            var wait = $"未到开始时间 {task.StartAt:yyyy-MM-dd HH:mm:ss}，跳过本次定时。";
            Log.Information(wait);
            _ui.Post(() => _page.ShowScheduledSkip(wait));
            return;
        }

        if (task.IsWeekly && !task.MatchesWeekDay(now.DayOfWeek))
        {
            var wait = $"今天不是每周任务选定的星期，跳过本次定时。";
            Log.Information(wait);
            _ui.Post(() => _page.ShowScheduledSkip(wait));
            return;
        }

        if (task.IsMonthly && now.Day != task.MonthDay)
        {
            var wait = $"今天不是每月任务选定的 {task.MonthDay} 日，跳过本次定时。";
            Log.Information(wait);
            _ui.Post(() => _page.ShowScheduledSkip(wait));
            return;
        }

        if (_downloadService.IsRunning)
        {
            DeferBusy(task, "已有下载上传或压缩在执行，本次定时延后 "
                + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + " 分钟重试。");
            return;
        }

        var watch = Stopwatch.StartNew();
        using (var begun = new ManualResetEventSlim(false))
        {
            _ui.Post(() =>
            {
                _page.BeginScheduled();
                begun.Set();
            });
            begun.Wait();
        }

        try
        {
            var result = _downloadService.Download(_page.AppendExecutionLog);
            if (result.Skipped)
            {
                DeferBusy(
                    task,
                    result.Message.TrimEnd('。') + "，延后 "
                        + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + " 分钟重试。",
                    (int)watch.ElapsedMilliseconds);
                return;
            }

            var failed = result.Files.Any(x => x.Status == "失败");
            var summaries = result.Files.Select(x => x.Summary).ToArray();
            _operLogService.Write(
                "download",
                nameof(TaktAccdbDownloadJob),
                JsonSerializer.Serialize(TaskLog(), JsonOptions),
                JsonSerializer.Serialize(summaries, JsonOptions),
                failed ? string.Join(Environment.NewLine, summaries.Where((_, i) => result.Files[i].Status == "失败")) : string.Empty,
                !failed,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb);

            result.Message += failed
                ? "（已写 OperLog、FileLog；失败详情见日志与库表）"
                : "（已写 OperLog、FileLog）";
            _ui.Post(() =>
            {
                _page.ShowScheduled(result);
                if (task.IsOnce)
                    _page.CompleteOnceSchedule();
            });
        }
        catch (Exception ex)
        {
            Log.Error(ex, "定时下载上传失败");
            _operLogService.Write(
                "download",
                nameof(TaktAccdbDownloadJob),
                JsonSerializer.Serialize(TaskLog(), JsonOptions),
                string.Empty,
                ex.ToString(),
                false,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb,
                ex);
            _ui.Post(() =>
            {
                _page.ShowScheduledSkip(Takt.Models.Security.TaktSecretSanitizer.Mask(ex.Message) + "（已写 OperLog；完整异常见本地日志）");
                if (task.IsOnce)
                    _page.CompleteOnceSchedule();
            });
        }
    }

    private void DeferBusy(TaktTaskOptions task, string message, int elapsedMs = 0)
    {
        Log.Warning(message);
        if (task.IsOnce)
            _scheduler.RescheduleOnce(TaktHangfireScheduler.BusyRetryDelay);
        else
            _scheduler.RescheduleProcess(TaktHangfireScheduler.BusyRetryDelay);

        _operLogService.Write(
            "download",
            nameof(TaktAccdbDownloadJob),
            JsonSerializer.Serialize(new
            {
                task = TaskLog(),
                outcome = "busy-defer",
                retryMinutes = (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes
            }, JsonOptions),
            string.Empty,
            message,
            false,
            elapsedMs,
            _runtime.ConnectionString,
            _runtime.InitDb);
        _ui.Post(() => _page.ShowScheduledSkip(message + "（已写 OperLog）"));
    }
}
