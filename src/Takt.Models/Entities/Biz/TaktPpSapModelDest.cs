// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktPpSapModelDest.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 机种仕向实体，对应既有表 PP_SapModelDest（禁止 CodeFirst 建表）。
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
/// SAP 机种仕向。
/// </summary>
/// <remarks>
/// 表名：PP_SapModelDest。只读写既有表，禁止 CodeFirst 建表。
/// 来源文件：model.accdb。第 1 列跳过，其后 3 列对应物料、机种、仕向。空行不写入。
/// </remarks>
[SugarTable("PP_SapModelDest", "SAP机种仕向表")]
public class TaktPpSapModelDest
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    [SugarColumn(ColumnName = "GUID", ColumnDescription = "主键 GUID", ColumnDataType = "uniqueidentifier", IsPrimaryKey = true, IsNullable = false)]
    public Guid Guid { get; set; }

    /// <summary>
    /// 物料。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_DEST_Z001", ColumnDescription = "物料", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_DEST_Z001 { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_DEST_Z002", ColumnDescription = "机种", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_DEST_Z002 { get; set; }

    /// <summary>
    /// 仕向。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_DEST_Z003", ColumnDescription = "仕向", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_DEST_Z003 { get; set; }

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
