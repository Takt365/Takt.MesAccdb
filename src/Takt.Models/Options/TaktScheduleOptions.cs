// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Options
// 文件名称：TaktScheduleOptions.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：界面「定时」按钮启动的 Hangfire 周期。对应节点 Schedule。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Options;

/// <summary>
/// 界面「定时」按钮启动的 Hangfire 周期。对应节点 Schedule。
/// </summary>
public sealed class TaktScheduleOptions
{
    /// <summary>
    /// 配置节名。
    /// </summary>
    public const string SectionName = "Schedule";

    /// <summary>
    /// Hangfire Cron，按本机时区。默认每天 05:00（可在 appsettings.json 修改）。
    /// </summary>
    public string Cron { get; set; } = "0 5 * * *";
}
