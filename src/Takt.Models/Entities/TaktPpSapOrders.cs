using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// SAP 工单。表 PP_SapOrders。只读写既有表，禁止 CodeFirst 建表。
/// </summary>
[SugarTable("PP_SapOrders", "SAP工单")]
public class TaktPpSapOrders
{
    [SugarColumn(ColumnName = "GUID", IsPrimaryKey = true, ColumnDataType = "uniqueidentifier", IsNullable = false)]
    public Guid Guid { get; set; }

    [SugarColumn(ColumnName = "D_SAP_COOIS_C001", ColumnDescription = "工厂", Length = 4, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_COOIS_C001 { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "D_SAP_COOIS_C002", ColumnDescription = "工单", Length = 10, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_COOIS_C002 { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "D_SAP_COOIS_C003", ColumnDescription = "物料", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_COOIS_C003 { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "D_SAP_COOIS_C004", ColumnDescription = "批次", Length = 100, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_COOIS_C004 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_COOIS_C005", ColumnDescription = "数量", ColumnDataType = "decimal(18,2)", IsNullable = false)]
    public decimal D_SAP_COOIS_C005 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_COOIS_C006", ColumnDescription = "生产", ColumnDataType = "decimal(18,2)", IsNullable = false)]
    public decimal D_SAP_COOIS_C006 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_COOIS_C007", ColumnDescription = "日期", Length = 8, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_COOIS_C007 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_COOIS_C008", ColumnDescription = "手顺", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_COOIS_C008 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_COOIS_C009", ColumnDescription = "类别", Length = 5, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_COOIS_C009 { get; set; }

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
