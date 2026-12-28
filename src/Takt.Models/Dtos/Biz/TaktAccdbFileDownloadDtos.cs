// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktAccdbFileDownloadDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：单个 accdb 的下载、备份、上传结果。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 单个 accdb 的下载、备份、上传结果。
/// </summary>
public sealed class TaktAccdbFileDownloadDto
{
    /// <summary>
    /// 处理文件名。
    /// </summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>
    /// 处理状态。
    /// </summary>
    /// <remarks>
    /// 成功 / 跳过 / 失败。
    /// </remarks>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// 实际同步行数。
    /// </summary>
    /// <remarks>
    /// item 为工厂 C100 同步行数。
    /// </remarks>
    public int RowCount { get; init; } = 0;

    /// <summary>
    /// 新增行数。
    /// </summary>
    /// <remarks>
    /// item 为工厂 C100 新增行数。
    /// </remarks>
    public int Inserted { get; init; } = 0;

    /// <summary>
    /// 更新行数。
    /// </summary>
    /// <remarks>
    /// item 为工厂 C100 更新行数。
    /// </remarks>
    public int Updated { get; init; } = 0;

    /// <summary>
    /// item 工厂 H100 同步行数。
    /// </summary>
    public int H100RowCount { get; init; } = 0;

    /// <summary>
    /// item 工厂 H100 新增行数。
    /// </summary>
    public int H100Inserted { get; init; } = 0;

    /// <summary>
    /// item 工厂 H100 更新行数。
    /// </summary>
    public int H100Updated { get; init; } = 0;

    /// <summary>
    /// 本地备份路径。
    /// </summary>
    public string BackupPath { get; init; } = string.Empty;

    /// <summary>
    /// 结果说明。
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// 界面汇总文案。
    /// </summary>
    public string Summary
        => FileName.Equals("item.accdb", StringComparison.OrdinalIgnoreCase)
            ? TaktUiRuntime.Fill(
                "ui.text.statusfilenamec100rowh100row.message",
                ("Status", TaktUiRuntime.T(Status)),
                ("FileName", FileName),
                ("RowCount", RowCount.ToString()),
                ("Inserted", Inserted.ToString()),
                ("Updated", Updated.ToString()),
                ("H100RowCount", H100RowCount.ToString()),
                ("H100Updated", H100Updated.ToString()),
                ("BackupPath", BackupPath),
                ("Message", TaktUiRuntime.T(Message)))
            : TaktUiRuntime.Fill(
                "ui.text.statusfilenamerowrowcountnewinsertedupdadbe106.message",
                ("Status", TaktUiRuntime.T(Status)),
                ("FileName", FileName),
                ("RowCount", RowCount.ToString()),
                ("Inserted", Inserted.ToString()),
                ("Updated", Updated.ToString()),
                ("BackupPath", BackupPath),
                ("Message", TaktUiRuntime.T(Message)));
}
