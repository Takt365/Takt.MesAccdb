// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktPpSapOrders.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 工单实体，对应既有表 PP_SapOrders（禁止 CodeFirst 建表）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Models.Entities.Biz;

/// <summary>
/// SAP 工单。
/// </summary>
/// <remarks>
/// 表名：PP_SapOrders。只读写既有表，禁止 CodeFirst 建表。
/// 来源文件：order.accdb。只处理工厂 C100。空行不写入。
/// </remarks>
[SugarTable("PP_SapOrders", "SAP工单表")]
public class TaktPpSapOrders
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    [SugarColumn(ColumnName = "GUID", ColumnDescription = "主键 GUID", ColumnDataType = "uniqueidentifier", IsPrimaryKey = true, IsNullable = false)]
    public Guid Guid { get; set; }

    /// <summary>
    /// 工厂。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_COOIS_C001", ColumnDescription = "工厂", Length = 4, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_COOIS_C001 { get; set; } = string.Empty;

    /// <summary>
    /// 工单。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_COOIS_C002", ColumnDescription = "工单", Length = 10, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_COOIS_C002 { get; set; } = string.Empty;

    /// <summary>
    /// 物料。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_COOIS_C003", ColumnDescription = "物料", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_COOIS_C003 { get; set; } = string.Empty;

    /// <summary>
    /// 批次。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_COOIS_C004", ColumnDescription = "批次", Length = 100, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_COOIS_C004 { get; set; }

    /// <summary>
    /// 数量。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_COOIS_C005", ColumnDescription = "数量", Length = 18, DecimalDigits = 2, ColumnDataType = "decimal", IsNullable = false)]
    public decimal D_SAP_COOIS_C005 { get; set; } = 0;

    /// <summary>
    /// 生产。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_COOIS_C006", ColumnDescription = "生产", Length = 18, DecimalDigits = 2, ColumnDataType = "decimal", IsNullable = false)]
    public decimal D_SAP_COOIS_C006 { get; set; } = 0;

    /// <summary>
    /// 日期。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_COOIS_C007", ColumnDescription = "日期", Length = 8, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_COOIS_C007 { get; set; }

    /// <summary>
    /// 手顺。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_COOIS_C008", ColumnDescription = "手顺", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_COOIS_C008 { get; set; }

    /// <summary>
    /// 类别。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_COOIS_C009", ColumnDescription = "类别", Length = 5, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_COOIS_C009 { get; set; }

    /// <summary>
    /// 备注说明。
    /// </summary>
    [SugarColumn(ColumnName = "Remark", ColumnDescription = "备注说明", Length = 500, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Remark { get; set; }

    /// <summary>
    /// 删除标记。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    [SugarColumn(ColumnName = "isDelete", ColumnDescription = "删除标记", ColumnDataType = "tinyint", IsNullable = false)]
    public byte IsDelete { get; set; } = 0;

    /// <summary>
    /// 新建人。
    /// </summary>
    [SugarColumn(ColumnName = "Creator", ColumnDescription = "新建", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Creator { get; set; }

    /// <summary>
    /// 新建日期。
    /// </summary>
    [SugarColumn(ColumnName = "CreateTime", ColumnDescription = "新建日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? CreateTime { get; set; }

    /// <summary>
    /// 修改人。
    /// </summary>
    [SugarColumn(ColumnName = "Modifier", ColumnDescription = "修改", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Modifier { get; set; }

    /// <summary>
    /// 修改日期。
    /// </summary>
    [SugarColumn(ColumnName = "ModifyTime", ColumnDescription = "修改日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? ModifyTime { get; set; }
}
