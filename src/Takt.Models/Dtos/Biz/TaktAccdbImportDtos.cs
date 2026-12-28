// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktAccdbImportDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：单个 accdb 写入设变库的统计。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 单个 accdb 写入设变库的统计。
/// </summary>
public sealed class TaktAccdbImportDto
{
    /// <summary>
    /// 源表行数。
    /// </summary>
    public int RowCount { get; init; } = 0;

    /// <summary>
    /// 新增行数。
    /// </summary>
    public int Inserted { get; init; } = 0;

    /// <summary>
    /// 更新行数。
    /// </summary>
    public int Updated { get; init; } = 0;

    /// <summary>
    /// 目标表说明。
    /// </summary>
    public string Target { get; init; } = string.Empty;

    /// <summary>
    /// 导入已提交后的附加说明。
    /// </summary>
    /// <remarks>
    /// 例如设变通知邮件失败。
    /// </remarks>
    public string Warning { get; init; } = string.Empty;
}
