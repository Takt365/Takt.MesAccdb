// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Wpf.Scheduling
// 文件名称：TaktAccdbDownloadJob.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：Hangfire 定时入口。只在登录成功并启动调度之后执行。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using Newtonsoft.Json;
using Serilog;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.Services;
using Takt.Wpf.ViewModels;

using Takt.Models.Ports;
using Takt.Models.Helpers;
using Takt.Wpf.Localization;

namespace Takt.Wpf.Scheduling;

/// <summary>
/// Hangfire 定时入口。只在登录成功并启动调度之后执行。
/// </summary>
public sealed class TaktAccdbDownloadJob
{
    private static readonly JsonSerializerSettings JsonOptions = new()
    {
        StringEscapeHandling = StringEscapeHandling.Default
    };

    private readonly ITaktMesAccdbDownloadService _downloadService;
    private readonly TaktAccdbDownloadViewModel _page;
    private readonly ITaktAccdbOperLogService _operLogService;
    private readonly TaktUiDispatch _ui;
    private readonly TaktRuntimeSettings _runtime;
    private readonly TaktHangfireScheduler _scheduler;
    private readonly ITaktXmlConfig _config;

    public TaktAccdbDownloadJob(
        ITaktMesAccdbDownloadService downloadService,
        TaktAccdbDownloadViewModel page,
        ITaktAccdbOperLogService operLogService,
        TaktUiDispatch ui,
        TaktRuntimeSettings runtime,
        TaktHangfireScheduler scheduler,
        ITaktXmlConfig config)
    {
        _config = config;
        _downloadService = downloadService;
        _page = page;
        _operLogService = operLogService;
        _ui = ui;
        _runtime = runtime;
        _scheduler = scheduler;
    }

    private object TaskLog()
    {
        if (!_config.TryLoadTask(out var task))
            return new { trigger = "hangfire", task = "MesAccdbTask.xml missing" };

        return new
        {
            trigger = "hangfire",
            mode = task.Mode,
            date = TaktDateHelper.FormatDate(task.Date),
            time = TaktDateHelper.FormatClock(task.Time),
            weekDays = task.WeekDays,
            monthDay = task.MonthDay,
            cron = task.IsOnce ? string.Empty : task.ToCron()
        };
    }
    /// <summary>
    /// 执行处理。
    /// </summary>

    public void Run()
    {
        if (!_config.TryLoadTask(out var task))
        {
            const string missing = "ui.text.thesavedscheduledtaskmesaccdbtaskxmlwasnd7809e.message";
            Log.Error(missing);
            _ui.Post(() => _page.ShowScheduledSkip(missing));
            return;
        }

        var now = DateTime.Now;
        if (!task.IsOnce && task.IsBeforeStart(now))
        {
            var wait = TaktLocalizer.Fill(
                "ui.text.thestarttimetaskstartatyyyymmddhhmmsshas28e4e0.message",
                ("task.StartAt:yyyy-MM-dd HH:mm:ss", TaktDateHelper.FormatDateTime(task.StartAt)));
            Log.Information(wait);
            _ui.Post(() => _page.ShowScheduledSkip(wait));
            return;
        }

        if (task.IsWeekly && !task.MatchesWeekDay(now.DayOfWeek))
        {
            var wait = TaktLocalizer.T("ui.text.todayisnottheweekselectedfortheweeklytasf68516.message");
            Log.Information(wait);
            _ui.Post(() => _page.ShowScheduledSkip(wait));
            return;
        }

        if (task.IsMonthly && now.Day != task.MonthDay)
        {
            var wait = TaktLocalizer.Fill(
                "ui.text.todayisnotthetaskmonthdaydayselectedfort216eff.message",
                ("task.MonthDay", task.MonthDay.ToString()));
            Log.Information(wait);
            _ui.Post(() => _page.ShowScheduledSkip(wait));
            return;
        }

        if (_downloadService.IsRunning)
        {
            DeferBusy(task, "ui.text.thereisalreadyadownloaduploadorcompressi9008aa.message"
                + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + "ui.text.minutestotryagain.fragment");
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
                    result.Message.TrimEnd('。') + "ui.text.postpone.fragment"
                        + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + "ui.text.minutestotryagain.fragment",
                    (int)watch.ElapsedMilliseconds);
                return;
            }

            var failed = result.Files.Any(x => x.Status == "ui.text.failed.error");
            var summaries = result.Files.Select(x => x.Summary).ToArray();
            _operLogService.Write("download", nameof(TaktAccdbDownloadJob), JsonConvert.SerializeObject(TaskLog(), JsonOptions), JsonConvert.SerializeObject(summaries, JsonOptions), failed ? string.Join(Environment.NewLine, summaries.Where((_, i) => result.Files[i].Status == "ui.text.failed.error")) : string.Empty, !failed, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb);

            result.Message += failed
                ? "ui.text.operlogandfileloghavebeenwrittenseetheloe9b07a.error"
                : "ui.text.operlogandfileloghavebeenwritten.message";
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
            _operLogService.Write("download", nameof(TaktAccdbDownloadJob), JsonConvert.SerializeObject(TaskLog(), JsonOptions), string.Empty, ex.ToString(), false, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb, ex);
            _ui.Post(() =>
            {
                _page.ShowScheduledSkip(Takt.Models.Security.TaktSecretSanitizer.Mask(ex.Message) + "ui.text.operloghasbeenwrittencompleteexceptionscbfec7b.message");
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

        _operLogService.Write("download", nameof(TaktAccdbDownloadJob), JsonConvert.SerializeObject(new { task = TaskLog(), outcome = "busy-defer", retryMinutes = (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes }, JsonOptions), string.Empty, message, false, elapsedMs, true, _runtime.InitDb);
        _ui.Post(() => _page.ShowScheduledSkip(message + "ui.text.operloghasbeenwritten.message"));
    }
}
