// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktPpSapMaterial.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 工厂物料实体，对应既有表 PP_SapMaterial（禁止 CodeFirst 建表）。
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
/// SAP 工厂物料。
/// </summary>
/// <remarks>
/// 表名：PP_SapMaterial。只读写既有表，禁止 CodeFirst 建表。
/// 来源文件：item.accdb。第 1 列跳过，其后 34 列对应 Z001–Z034。
/// C100 全量写入全部品目类型。H100 不新增，仅覆盖已有 C100 物料的 D_SAP_ZCA1D_Z019。C100 与 H100 分开统计。
/// </remarks>
[SugarTable("PP_SapMaterial", "SAP工厂物料表")]
public class TaktPpSapMaterial
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    [SugarColumn(ColumnName = "GUID", ColumnDescription = "主键 GUID", ColumnDataType = "uniqueidentifier", IsPrimaryKey = true, IsNullable = false)]
    public Guid Guid { get; set; }

    /// <summary>
    /// 工厂。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z001", ColumnDescription = "工厂", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z001 { get; set; }

    /// <summary>
    /// 物料编码。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z002", ColumnDescription = "物料编码", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string D_SAP_ZCA1D_Z002 { get; set; } = string.Empty;

    /// <summary>
    /// 行业领域。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z003", ColumnDescription = "行业领域", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z003 { get; set; }

    /// <summary>
    /// 物料类型。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z004", ColumnDescription = "物料类型", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z004 { get; set; }

    /// <summary>
    /// 物料描述。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z005", ColumnDescription = "物料描述", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z005 { get; set; }

    /// <summary>
    /// 基本单位。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z006", ColumnDescription = "基本单位", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z006 { get; set; }

    /// <summary>
    /// 阶层。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z007", ColumnDescription = "阶层", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z007 { get; set; }

    /// <summary>
    /// 物料组。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z008", ColumnDescription = "物料组", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z008 { get; set; }

    /// <summary>
    /// 采购组。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z009", ColumnDescription = "采购组", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z009 { get; set; }

    /// <summary>
    /// 采购类型。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z010", ColumnDescription = "采购类型", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z010 { get; set; }

    /// <summary>
    /// 特殊采购。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z011", ColumnDescription = "特殊采购", Length = 2, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z011 { get; set; }

    /// <summary>
    /// 散装物料。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z012", ColumnDescription = "散装物料", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z012 { get; set; }

    /// <summary>
    /// 最小起订量。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z013", ColumnDescription = "最小起订量", ColumnDataType = "int", IsNullable = false)]
    public int D_SAP_ZCA1D_Z013 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z014", ColumnDescription = "基本单位", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z014 { get; set; }

    /// <summary>
    /// 舍入值。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z015", ColumnDescription = "舍入值", ColumnDataType = "int", IsNullable = false)]
    public int D_SAP_ZCA1D_Z015 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z016", ColumnDescription = "基本单位", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z016 { get; set; }

    /// <summary>
    /// 计划交货天数。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z017", ColumnDescription = "计划交货天数", Length = 8, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z017 { get; set; }

    /// <summary>
    /// 自制生产天数。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z018", ColumnDescription = "自制生产天数", Length = 18, DecimalDigits = 2, ColumnDataType = "decimal", IsNullable = false)]
    public decimal D_SAP_ZCA1D_Z018 { get; set; } = 0;

    /// <summary>
    /// 检验到库存。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z019", ColumnDescription = "检验到库存", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z019 { get; set; }

    /// <summary>
    /// 利润中心。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z020", ColumnDescription = "利润中心", Length = 5, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z020 { get; set; }

    /// <summary>
    /// 差异码。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z021", ColumnDescription = "差异码", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z021 { get; set; }

    /// <summary>
    /// 批次管理。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z022", ColumnDescription = "批次管理", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z022 { get; set; }

    /// <summary>
    /// 制造商物料。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z023", ColumnDescription = "制造商物料", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z023 { get; set; }

    /// <summary>
    /// 制造商。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z024", ColumnDescription = "制造商", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z024 { get; set; }

    /// <summary>
    /// 评估类。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z025", ColumnDescription = "评估类", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z025 { get; set; }

    /// <summary>
    /// 移动价格。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z026", ColumnDescription = "移动价格", Length = 18, DecimalDigits = 2, ColumnDataType = "decimal", IsNullable = false)]
    public decimal D_SAP_ZCA1D_Z026 { get; set; } = 0;

    /// <summary>
    /// 币种。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z027", ColumnDescription = "币种", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z027 { get; set; }

    /// <summary>
    /// 价格控制。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z028", ColumnDescription = "价格控制", Length = 1, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z028 { get; set; }

    /// <summary>
    /// 价格单位。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z029", ColumnDescription = "价格单位", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z029 { get; set; }

    /// <summary>
    /// 内部生产仓储。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z030", ColumnDescription = "内部生产仓储", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z030 { get; set; }

    /// <summary>
    /// 外部采购仓储。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z031", ColumnDescription = "外部采购仓储", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z031 { get; set; }

    /// <summary>
    /// 库存仓位。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z032", ColumnDescription = "库存仓位", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z032 { get; set; }

    /// <summary>
    /// 库存。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z033", ColumnDescription = "库存", Length = 18, DecimalDigits = 2, ColumnDataType = "decimal", IsNullable = false)]
    public decimal D_SAP_ZCA1D_Z033 { get; set; } = 0;

    /// <summary>
    /// 跨工厂物料状态。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZCA1D_Z034", ColumnDescription = "跨工厂物料状态", Length = 2, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZCA1D_Z034 { get; set; }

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
