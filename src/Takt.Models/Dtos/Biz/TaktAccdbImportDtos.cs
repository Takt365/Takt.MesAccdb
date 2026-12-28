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
    /// 实际同步行数。
    /// </summary>
    /// <remarks>
    /// 等于本次新增与更新之和。空行不计入。
    /// 除 item 外，有工厂列的文件只计 C100。
    /// item 的本字段只计工厂 C100 的全部非空行。
    /// </remarks>
    public int RowCount { get; init; } = 0;

    /// <summary>
    /// 新增行数。
    /// </summary>
    /// <remarks>
    /// 目标库中键不存在、本次插入的源行数。
    /// item 的本字段只计工厂 C100。
    /// </remarks>
    public int Inserted { get; init; } = 0;

    /// <summary>
    /// 更新行数。
    /// </summary>
    /// <remarks>
    /// 目标库中键已存在、本次覆盖的源行数。
    /// item 的本字段只计工厂 C100。
    /// </remarks>
    public int Updated { get; init; } = 0;

    /// <summary>
    /// item 工厂 H100 实际同步行数。
    /// </summary>
    /// <remarks>
    /// 等于 H100 新增与更新之和。H100 不新增，本值等于实际覆盖检查标识的行数。
    /// 非 item 文件为 0。
    /// </remarks>
    public int H100RowCount { get; init; } = 0;

    /// <summary>
    /// item 工厂 H100 新增行数。
    /// </summary>
    /// <remarks>
    /// H100 不新增，固定为 0。
    /// </remarks>
    public int H100Inserted { get; init; } = 0;

    /// <summary>
    /// item 工厂 H100 更新行数。
    /// </summary>
    /// <remarks>
    /// 用 H100 检查标识覆盖已有 C100 物料的行数。
    /// </remarks>
    public int H100Updated { get; init; } = 0;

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
