// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktPpSapEcnSub.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：Sap_Data.PP_SapEcnSub 次设变表实体（与库表完全匹配；仅同步用，禁止建表）。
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
/// SAP 次设变表（同步映射实体）。
/// </summary>
/// <remarks>
/// 表名：PP_SapEcnSub（库 Sap_Data）。结构与库脚本一致。
/// <para><b>仅</b>供「同步到设变数据库」读写既有表；<b>禁止</b> InitDb / CodeFirst 建表或改表。</para>
/// </remarks>
[SugarTable("PP_SapEcnSub", "SAP次设变表")]
public class TaktPpSapEcnSub
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    [SugarColumn(ColumnName = "GUID", ColumnDescription = "主键 GUID", ColumnDataType = "uniqueidentifier", IsPrimaryKey = true, IsNullable = false)]
    public Guid Guid { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S001", ColumnDescription = "设变号码", Length = 6, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S001 { get; set; }

    /// <summary>
    /// 主物料。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S002", ColumnDescription = "主物料", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S002 { get; set; }

    /// <summary>
    /// 上阶。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S003", ColumnDescription = "上阶", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S003 { get; set; }

    /// <summary>
    /// 旧物料。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S004", ColumnDescription = "旧物料", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S004 { get; set; }

    /// <summary>
    /// 旧描述。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S005", ColumnDescription = "旧描述", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S005 { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S006", ColumnDescription = "旧数量", Length = 18, DecimalDigits = 2, ColumnDataType = "decimal", IsNullable = false)]
    public decimal D_SAP_ZPABD_S006 { get; set; } = 0;

    /// <summary>
    /// 旧位置。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S007", ColumnDescription = "旧位置", Length = 120, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S007 { get; set; }

    /// <summary>
    /// 新物料。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S008", ColumnDescription = "新物料", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S008 { get; set; }

    /// <summary>
    /// 新描述。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S009", ColumnDescription = "新描述", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S009 { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S010", ColumnDescription = "新数量", Length = 18, DecimalDigits = 2, ColumnDataType = "decimal", IsNullable = false)]
    public decimal D_SAP_ZPABD_S010 { get; set; } = 0;

    /// <summary>
    /// 新位置。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S011", ColumnDescription = "新位置", Length = 120, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S011 { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S012", ColumnDescription = "BOM番号", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S012 { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S013", ColumnDescription = "互换性", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S013 { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S014", ColumnDescription = "区分", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S014 { get; set; }

    /// <summary>
    /// 指示。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S015", ColumnDescription = "指示", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S015 { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S016", ColumnDescription = "旧部品处理", Length = 4, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S016 { get; set; }

    /// <summary>
    /// BOM生效日期（yyyyMMdd）。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_S017", ColumnDescription = "BOM生效日期", Length = 8, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_S017 { get; set; }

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
