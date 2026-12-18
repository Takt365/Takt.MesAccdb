using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// SAP 标准工时。表 PP_SapManhour。只读写既有表，禁止 CodeFirst 建表。
/// </summary>
[SugarTable("PP_SapManhour", "SAP标准工时")]
public class TaktPpSapManhour
{
    [SugarColumn(ColumnName = "GUID", IsPrimaryKey = true, ColumnDataType = "uniqueidentifier", IsNullable = false)]
    public Guid Guid { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z001", ColumnDescription = "工厂", Length = 4, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_ZPBLD_Z001 { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z002", ColumnDescription = "物料", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_ZPBLD_Z002 { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z003", ColumnDescription = "工作中心", Length = 10, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_ZPBLD_Z003 { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z004", ColumnDescription = "中心文本", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPBLD_Z004 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z005", ColumnDescription = "标准值A", ColumnDataType = "decimal(18,2)", IsNullable = false)]
    public decimal D_SAP_ZPBLD_Z005 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z006", ColumnDescription = "单位A", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPBLD_Z006 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z007", ColumnDescription = "标准值B", ColumnDataType = "decimal(18,2)", IsNullable = false)]
    public decimal D_SAP_ZPBLD_Z007 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZPBLD_Z008", ColumnDescription = "单位B", Length = 3, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPBLD_Z008 { get; set; }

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
