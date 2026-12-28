// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktPpSapEcn.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：Sap_Data.PP_SapEcn 主设变表实体（与库表完全匹配；仅同步用，禁止建表）。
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
/// SAP 主设变表（同步映射实体）。
/// </summary>
/// <remarks>
/// 表名：PP_SapEcn（库 Sap_Data）。结构与库脚本一致。
/// <para><b>仅</b>供「同步到设变数据库」读写既有表；<b>禁止</b> InitDb / CodeFirst 建表或改表。</para>
/// </remarks>
[SugarTable("PP_SapEcn", "SAP主设变表")]
public class TaktPpSapEcn
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    [SugarColumn(ColumnName = "GUID", ColumnDescription = "主键 GUID", ColumnDataType = "uniqueidentifier", IsPrimaryKey = true, IsNullable = false)]
    public Guid Guid { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z001", ColumnDescription = "设变号码", Length = 6, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z001 { get; set; }

    /// <summary>
    /// 机种。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z002", ColumnDescription = "机种", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z002 { get; set; }

    /// <summary>
    /// 标题。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z003", ColumnDescription = "标题", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z003 { get; set; }

    /// <summary>
    /// 状态。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z004", ColumnDescription = "状态", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z004 { get; set; }

    /// <summary>
    /// 发行日期（yyyyMMdd）。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z005", ColumnDescription = "发行日期", Length = 8, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z005 { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z006", ColumnDescription = "TCJ担当", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z006 { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z007", ColumnDescription = "TCJ依赖", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z007 { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z008", ColumnDescription = "设变会议", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z008 { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z009", ColumnDescription = "PP番号", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z009 { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z010", ColumnDescription = "技联书", Length = 10, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z010 { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z011", ColumnDescription = "实施", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z011 { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z012", ColumnDescription = "主变更理由", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z012 { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z013", ColumnDescription = "次变更理由", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z013 { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z014", ColumnDescription = "安规", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z014 { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z015", ColumnDescription = "进行状况", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z015 { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z016", ColumnDescription = "机番管理", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z016 { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z017", ColumnDescription = "客户承认", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z017 { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z018", ColumnDescription = "服务手册订正", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z018 { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z019", ColumnDescription = "用户手册订正", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z019 { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z020", ColumnDescription = "宣传手册订正", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z020 { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z021", ColumnDescription = "标准书订正", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z021 { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z022", ColumnDescription = "情报发行", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z022 { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z023", ColumnDescription = "成本变动", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z023 { get; set; }

    /// <summary>
    /// 成本单位。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z024", ColumnDescription = "成本单位", Length = 40, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z024 { get; set; }

    /// <summary>
    /// 模具改修费用。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z025", ColumnDescription = "模具改修费用", Length = 13, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z025 { get; set; }

    /// <summary>
    /// 相关图纸。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z026", ColumnDescription = "相关图纸", Length = 210, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z026 { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    [SugarColumn(ColumnName = "D_SAP_ZPABD_Z027", ColumnDescription = "设变内容", Length = 4000, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? D_SAP_ZPABD_Z027 { get; set; }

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
