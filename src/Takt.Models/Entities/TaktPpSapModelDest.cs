using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// SAP 机种仕向。表 PP_SapModelDest。只读写既有表，禁止 CodeFirst 建表。
/// </summary>
[SugarTable("PP_SapModelDest", "SAP机种仕向")]
public class TaktPpSapModelDest
{
    [SugarColumn(ColumnName = "GUID", IsPrimaryKey = true, ColumnDataType = "uniqueidentifier", IsNullable = false)]
    public Guid Guid { get; set; }

    [SugarColumn(ColumnName = "D_SAP_DEST_Z001", ColumnDescription = "物料", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_DEST_Z001 { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "D_SAP_DEST_Z002", ColumnDescription = "机种", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_DEST_Z002 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_DEST_Z003", ColumnDescription = "仕向", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_DEST_Z003 { get; set; }

    [SugarColumn(ColumnName = "Remark", ColumnDescription = "备注说明", Length = 500, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Remark { get; set; }

    [SugarColumn(ColumnName = "isDelete", ColumnDescription = "删除标记", ColumnDataType = "tinyint", IsNullable = false)]
    public byte IsDelete { get; set; }

    [SugarColumn(ColumnName = "Creator", ColumnDescription = "新建", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Creator { get; set; }

    [SugarColumn(ColumnName = "CreateTime", ColumnDescription = "新建日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? CreateTime { get; set; }

    [SugarColumn(ColumnName = "Modifier", ColumnDescription = "修改", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Modifier { get; set; }

    [SugarColumn(ColumnName = "ModifyTime", ColumnDescription = "修改日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? ModifyTime { get; set; }
}
