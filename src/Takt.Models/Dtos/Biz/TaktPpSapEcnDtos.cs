// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktPpSapEcnDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 主设变表（同步映射实体） Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// SAP 主设变表（同步映射实体）。
/// </summary>
/// <remarks>
/// 对应实体 TaktPpSapEcn，表 PP_SapEcn。
/// &lt;para&gt;&lt;b&gt;仅&lt;/b&gt;供「同步到设变数据库」读写既有表；&lt;b&gt;禁止&lt;/b&gt; InitDb / CodeFirst 建表或改表。&lt;/para&gt;
/// </remarks>
public sealed class TaktPpSapEcnDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_Z001 { get; set; }

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_ZPABD_Z002 { get; set; }

    /// <summary>
    /// 标题。
    /// </summary>
    public string? D_SAP_ZPABD_Z003 { get; set; }

    /// <summary>
    /// 状态。
    /// </summary>
    public string? D_SAP_ZPABD_Z004 { get; set; }

    /// <summary>
    /// 发行日期（yyyyMMdd）。
    /// </summary>
    public string? D_SAP_ZPABD_Z005 { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    public string? D_SAP_ZPABD_Z006 { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    public string? D_SAP_ZPABD_Z007 { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    public string? D_SAP_ZPABD_Z008 { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    public string? D_SAP_ZPABD_Z009 { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    public string? D_SAP_ZPABD_Z010 { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    public string? D_SAP_ZPABD_Z011 { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z012 { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z013 { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    public string? D_SAP_ZPABD_Z014 { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    public string? D_SAP_ZPABD_Z015 { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    public string? D_SAP_ZPABD_Z016 { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    public string? D_SAP_ZPABD_Z017 { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z018 { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z019 { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z020 { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z021 { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    public string? D_SAP_ZPABD_Z022 { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    public string? D_SAP_ZPABD_Z023 { get; set; }

    /// <summary>
    /// 成本单位。
    /// </summary>
    public string? D_SAP_ZPABD_Z024 { get; set; }

    /// <summary>
    /// 模具改修费用。
    /// </summary>
    public string? D_SAP_ZPABD_Z025 { get; set; }

    /// <summary>
    /// 相关图纸。
    /// </summary>
    public string? D_SAP_ZPABD_Z026 { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    public string? D_SAP_ZPABD_Z027 { get; set; }

    /// <summary>
    /// 备注说明。
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 删除标记。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public byte IsDelete { get; set; } = 0;

    /// <summary>
    /// 新建人。
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 新建日期。
    /// </summary>
    public DateTime? CreateTime { get; set; }

    /// <summary>
    /// 修改人。
    /// </summary>
    public string? Modifier { get; set; }

    /// <summary>
    /// 修改日期。
    /// </summary>
    public DateTime? ModifyTime { get; set; }
}

/// <summary>
/// SAP 主设变表（同步映射实体）查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktPpSapEcnQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_Z001 { get; set; }

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_ZPABD_Z002 { get; set; }

    /// <summary>
    /// 标题。
    /// </summary>
    public string? D_SAP_ZPABD_Z003 { get; set; }

    /// <summary>
    /// 状态。
    /// </summary>
    public string? D_SAP_ZPABD_Z004 { get; set; }

    /// <summary>
    /// 发行日期（yyyyMMdd）期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? D_SAP_ZPABD_Z005Start { get; set; }

    /// <summary>
    /// 发行日期（yyyyMMdd）期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? D_SAP_ZPABD_Z005End { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    public string? D_SAP_ZPABD_Z006 { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    public string? D_SAP_ZPABD_Z007 { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    public string? D_SAP_ZPABD_Z008 { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    public string? D_SAP_ZPABD_Z009 { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    public string? D_SAP_ZPABD_Z010 { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    public string? D_SAP_ZPABD_Z011 { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z012 { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z013 { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    public string? D_SAP_ZPABD_Z014 { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    public string? D_SAP_ZPABD_Z015 { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    public string? D_SAP_ZPABD_Z016 { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    public string? D_SAP_ZPABD_Z017 { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z018 { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z019 { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z020 { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z021 { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    public string? D_SAP_ZPABD_Z022 { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    public string? D_SAP_ZPABD_Z023 { get; set; }

    /// <summary>
    /// 成本单位。
    /// </summary>
    public string? D_SAP_ZPABD_Z024 { get; set; }

    /// <summary>
    /// 模具改修费用。
    /// </summary>
    public string? D_SAP_ZPABD_Z025 { get; set; }

    /// <summary>
    /// 相关图纸。
    /// </summary>
    public string? D_SAP_ZPABD_Z026 { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    public string? D_SAP_ZPABD_Z027 { get; set; }

    /// <summary>
    /// 备注说明。
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 删除标记。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public byte? IsDelete { get; set; }

    /// <summary>
    /// 新建人。
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 新建日期期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? CreateTimeStart { get; set; }

    /// <summary>
    /// 新建日期期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? CreateTimeEnd { get; set; }

    /// <summary>
    /// 修改人。
    /// </summary>
    public string? Modifier { get; set; }

    /// <summary>
    /// 修改日期期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? ModifyTimeStart { get; set; }

    /// <summary>
    /// 修改日期期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? ModifyTimeEnd { get; set; }
}

/// <summary>
/// SAP 主设变表（同步映射实体）新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// </remarks>
public class TaktPpSapEcnCreateDto
{
    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_Z001 { get; set; }

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_ZPABD_Z002 { get; set; }

    /// <summary>
    /// 标题。
    /// </summary>
    public string? D_SAP_ZPABD_Z003 { get; set; }

    /// <summary>
    /// 状态。
    /// </summary>
    public string? D_SAP_ZPABD_Z004 { get; set; }

    /// <summary>
    /// 发行日期（yyyyMMdd）。
    /// </summary>
    public string? D_SAP_ZPABD_Z005 { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    public string? D_SAP_ZPABD_Z006 { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    public string? D_SAP_ZPABD_Z007 { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    public string? D_SAP_ZPABD_Z008 { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    public string? D_SAP_ZPABD_Z009 { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    public string? D_SAP_ZPABD_Z010 { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    public string? D_SAP_ZPABD_Z011 { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z012 { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z013 { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    public string? D_SAP_ZPABD_Z014 { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    public string? D_SAP_ZPABD_Z015 { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    public string? D_SAP_ZPABD_Z016 { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    public string? D_SAP_ZPABD_Z017 { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z018 { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z019 { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z020 { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z021 { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    public string? D_SAP_ZPABD_Z022 { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    public string? D_SAP_ZPABD_Z023 { get; set; }

    /// <summary>
    /// 成本单位。
    /// </summary>
    public string? D_SAP_ZPABD_Z024 { get; set; }

    /// <summary>
    /// 模具改修费用。
    /// </summary>
    public string? D_SAP_ZPABD_Z025 { get; set; }

    /// <summary>
    /// 相关图纸。
    /// </summary>
    public string? D_SAP_ZPABD_Z026 { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    public string? D_SAP_ZPABD_Z027 { get; set; }

    /// <summary>
    /// 备注说明。
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 新建人。
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 新建日期。
    /// </summary>
    public DateTime? CreateTime { get; set; }
}

/// <summary>
/// SAP 主设变表（同步映射实体）更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Guid 更新。
/// </remarks>
public sealed class TaktPpSapEcnUpdateDto : TaktPpSapEcnCreateDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }
}

/// <summary>
/// SAP 主设变表（同步映射实体）导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktPpSapEcnImportDto
{
    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_Z001 { get; set; }

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_ZPABD_Z002 { get; set; }

    /// <summary>
    /// 标题。
    /// </summary>
    public string? D_SAP_ZPABD_Z003 { get; set; }

    /// <summary>
    /// 状态。
    /// </summary>
    public string? D_SAP_ZPABD_Z004 { get; set; }

    /// <summary>
    /// 发行日期（yyyyMMdd）。
    /// </summary>
    public string? D_SAP_ZPABD_Z005 { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    public string? D_SAP_ZPABD_Z006 { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    public string? D_SAP_ZPABD_Z007 { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    public string? D_SAP_ZPABD_Z008 { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    public string? D_SAP_ZPABD_Z009 { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    public string? D_SAP_ZPABD_Z010 { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    public string? D_SAP_ZPABD_Z011 { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z012 { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z013 { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    public string? D_SAP_ZPABD_Z014 { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    public string? D_SAP_ZPABD_Z015 { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    public string? D_SAP_ZPABD_Z016 { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    public string? D_SAP_ZPABD_Z017 { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z018 { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z019 { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z020 { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z021 { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    public string? D_SAP_ZPABD_Z022 { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    public string? D_SAP_ZPABD_Z023 { get; set; }

    /// <summary>
    /// 成本单位。
    /// </summary>
    public string? D_SAP_ZPABD_Z024 { get; set; }

    /// <summary>
    /// 模具改修费用。
    /// </summary>
    public string? D_SAP_ZPABD_Z025 { get; set; }

    /// <summary>
    /// 相关图纸。
    /// </summary>
    public string? D_SAP_ZPABD_Z026 { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    public string? D_SAP_ZPABD_Z027 { get; set; }

    /// <summary>
    /// 备注说明。
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 新建人。
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 新建日期。
    /// </summary>
    public DateTime? CreateTime { get; set; }
}

/// <summary>
/// SAP 主设变表（同步映射实体）导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// </remarks>
public sealed class TaktPpSapEcnExportDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_Z001 { get; set; }

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_ZPABD_Z002 { get; set; }

    /// <summary>
    /// 标题。
    /// </summary>
    public string? D_SAP_ZPABD_Z003 { get; set; }

    /// <summary>
    /// 状态。
    /// </summary>
    public string? D_SAP_ZPABD_Z004 { get; set; }

    /// <summary>
    /// 发行日期（yyyyMMdd）。
    /// </summary>
    public string? D_SAP_ZPABD_Z005 { get; set; }

    /// <summary>
    /// TCJ担当。
    /// </summary>
    public string? D_SAP_ZPABD_Z006 { get; set; }

    /// <summary>
    /// TCJ依赖。
    /// </summary>
    public string? D_SAP_ZPABD_Z007 { get; set; }

    /// <summary>
    /// 设变会议。
    /// </summary>
    public string? D_SAP_ZPABD_Z008 { get; set; }

    /// <summary>
    /// PP番号。
    /// </summary>
    public string? D_SAP_ZPABD_Z009 { get; set; }

    /// <summary>
    /// 技联书。
    /// </summary>
    public string? D_SAP_ZPABD_Z010 { get; set; }

    /// <summary>
    /// 实施。
    /// </summary>
    public string? D_SAP_ZPABD_Z011 { get; set; }

    /// <summary>
    /// 主变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z012 { get; set; }

    /// <summary>
    /// 次变更理由。
    /// </summary>
    public string? D_SAP_ZPABD_Z013 { get; set; }

    /// <summary>
    /// 安规。
    /// </summary>
    public string? D_SAP_ZPABD_Z014 { get; set; }

    /// <summary>
    /// 进行状况。
    /// </summary>
    public string? D_SAP_ZPABD_Z015 { get; set; }

    /// <summary>
    /// 机番管理。
    /// </summary>
    public string? D_SAP_ZPABD_Z016 { get; set; }

    /// <summary>
    /// 客户承认。
    /// </summary>
    public string? D_SAP_ZPABD_Z017 { get; set; }

    /// <summary>
    /// 服务手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z018 { get; set; }

    /// <summary>
    /// 用户手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z019 { get; set; }

    /// <summary>
    /// 宣传手册订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z020 { get; set; }

    /// <summary>
    /// 标准书订正。
    /// </summary>
    public string? D_SAP_ZPABD_Z021 { get; set; }

    /// <summary>
    /// 情报发行。
    /// </summary>
    public string? D_SAP_ZPABD_Z022 { get; set; }

    /// <summary>
    /// 成本变动。
    /// </summary>
    public string? D_SAP_ZPABD_Z023 { get; set; }

    /// <summary>
    /// 成本单位。
    /// </summary>
    public string? D_SAP_ZPABD_Z024 { get; set; }

    /// <summary>
    /// 模具改修费用。
    /// </summary>
    public string? D_SAP_ZPABD_Z025 { get; set; }

    /// <summary>
    /// 相关图纸。
    /// </summary>
    public string? D_SAP_ZPABD_Z026 { get; set; }

    /// <summary>
    /// 设变内容。
    /// </summary>
    public string? D_SAP_ZPABD_Z027 { get; set; }

    /// <summary>
    /// 备注说明。
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 删除标记。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public byte IsDelete { get; set; } = 0;

    /// <summary>
    /// 新建人。
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 新建日期。
    /// </summary>
    public DateTime? CreateTime { get; set; }

    /// <summary>
    /// 修改人。
    /// </summary>
    public string? Modifier { get; set; }

    /// <summary>
    /// 修改日期。
    /// </summary>
    public DateTime? ModifyTime { get; set; }
}
