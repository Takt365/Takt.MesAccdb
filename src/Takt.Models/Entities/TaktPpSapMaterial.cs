using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// SAP 工厂物料。表 PP_SapMaterial。只读写既有表，禁止 CodeFirst 建表。
/// </summary>
[SugarTable("PP_SapMaterial", "SAP工厂物料")]
public class TaktPpSapMaterial
{
    [SugarColumn(ColumnName = "GUID", IsPrimaryKey = true, ColumnDataType = "uniqueidentifier", IsNullable = false)]
    public Guid Guid { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z001", ColumnDescription = "工厂", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z001 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z002", ColumnDescription = "物料编码", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_ZCA1D_Z002 { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z003", ColumnDescription = "行业领域", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z003 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z004", ColumnDescription = "物料类型", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z004 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z005", ColumnDescription = "物料描述", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z005 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z006", ColumnDescription = "基本单位", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z006 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z007", ColumnDescription = "阶层", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z007 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z008", ColumnDescription = "物料组", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z008 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z009", ColumnDescription = "采购组", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z009 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z010", ColumnDescription = "采购类型", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z010 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z011", ColumnDescription = "特殊采购", Length = 2, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z011 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z012", ColumnDescription = "散装物料", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z012 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z013", ColumnDescription = "最小起订量", ColumnDataType = "int", IsNullable = false)]
    public int D_SAP_ZCA1D_Z013 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z014", ColumnDescription = "基本单位", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z014 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z015", ColumnDescription = "舍入值", ColumnDataType = "int", IsNullable = false)]
    public int D_SAP_ZCA1D_Z015 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z016", ColumnDescription = "基本单位", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z016 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z017", ColumnDescription = "计划交货天数", Length = 8, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z017 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z018", ColumnDescription = "自制生产天数", ColumnDataType = "decimal(18,2)", IsNullable = false)]
    public decimal D_SAP_ZCA1D_Z018 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z019", ColumnDescription = "检验到库存", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z019 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z020", ColumnDescription = "利润中心", Length = 5, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z020 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z021", ColumnDescription = "差异码", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z021 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z022", ColumnDescription = "批次管理", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z022 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z023", ColumnDescription = "制造商物料", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z023 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z024", ColumnDescription = "制造商", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z024 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z025", ColumnDescription = "评估类", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z025 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z026", ColumnDescription = "移动价格", ColumnDataType = "decimal(18,2)", IsNullable = false)]
    public decimal D_SAP_ZCA1D_Z026 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z027", ColumnDescription = "币种", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z027 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z028", ColumnDescription = "价格控制", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z028 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z029", ColumnDescription = "价格单位", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z029 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z030", ColumnDescription = "内部生产仓储", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z030 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z031", ColumnDescription = "外部采购仓储", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z031 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z032", ColumnDescription = "库存仓位", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z032 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z033", ColumnDescription = "库存", ColumnDataType = "decimal(18,2)", IsNullable = false)]
    public decimal D_SAP_ZCA1D_Z033 { get; set; }

    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z034", ColumnDescription = "跨工厂物料状态", Length = 2, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z034 { get; set; }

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
