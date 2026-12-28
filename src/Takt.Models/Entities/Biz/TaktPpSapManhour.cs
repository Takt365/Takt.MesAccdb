// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktPpSapManhour.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 标准工时实体，对应既有表 PP_SapManhour（禁止 CodeFirst 建表）。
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
/// SAP 标准工时。
/// </summary>
/// <remarks>
/// 表名：PP_SapManhour。只读写既有表，禁止 CodeFirst 建表。
/// 来源文件：st.accdb。键为物料 + 工作中心。只处理工厂 C100。空行不写入。
/// </remarks>
[SugarTable("PP_SapManhour", "SAP标准工时表")]
public class TaktPpSapManhour
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    [SugarColumn(ColumnName = "GUID", ColumnDescription = "主键 GUID", ColumnDataType = "uniqueidentifier", IsPrimaryKey = true, IsNullable = false)]
    public Guid Guid { get; set; }

    /// <summary>
    /// 工厂。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z001", ColumnDescription = "工厂", Length = 4, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_ZPBLD_Z001 { get; set; } = string.Empty;

    /// <summary>
    /// 物料。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z002", ColumnDescription = "物料", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_ZPBLD_Z002 { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z003", ColumnDescription = "工作中心", Length = 10, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_ZPBLD_Z003 { get; set; } = string.Empty;

    /// <summary>
    /// 中心文本。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z004", ColumnDescription = "中心文本", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPBLD_Z004 { get; set; }

    /// <summary>
    /// 标准值A。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z005", ColumnDescription = "标准值A", Length = 18, DecimalDigits = 2, ColumnDataType = "decimal", IsNullable = false)]
    public decimal D_SAP_ZPBLD_Z005 { get; set; } = 0;

    /// <summary>
    /// 单位A。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z006", ColumnDescription = "单位A", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPBLD_Z006 { get; set; }

    /// <summary>
    /// 标准值B。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z007", ColumnDescription = "标准值B", Length = 18, DecimalDigits = 2, ColumnDataType = "decimal", IsNullable = false)]
    public decimal D_SAP_ZPBLD_Z007 { get; set; } = 0;

    /// <summary>
    /// 单位B。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z008", ColumnDescription = "单位B", Length = 3, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPBLD_Z008 { get; set; }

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
