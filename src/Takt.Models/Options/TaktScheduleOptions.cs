namespace Takt.Models.Options;

/// <summary>
/// 界面「定时」按钮启动的 Hangfire 周期。对应节点 Schedule。
/// </summary>
public sealed class TaktScheduleOptions
{
    public const string SectionName = "Schedule";

    /// <summary>
    /// Hangfire Cron，按本机时区。默认每天 05:00（可在 appsettings.json 修改）。
    /// </summary>
    public string Cron { get; set; } = "0 5 * * *";
}
