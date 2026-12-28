// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktPpSapEcnSubDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 次设变表（同步映射实体） Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// SAP 次设变表（同步映射实体）。
/// </summary>
/// <remarks>
/// 对应实体 TaktPpSapEcnSub，表 PP_SapEcnSub。
/// &lt;para&gt;&lt;b&gt;仅&lt;/b&gt;供「同步到设变数据库」读写既有表；&lt;b&gt;禁止&lt;/b&gt; InitDb / CodeFirst 建表或改表。&lt;/para&gt;
/// </remarks>
public sealed class TaktPpSapEcnSubDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_S001 { get; set; }

    /// <summary>
    /// 主物料。
    /// </summary>
    public string? D_SAP_ZPABD_S002 { get; set; }

    /// <summary>
    /// 上阶。
    /// </summary>
    public string? D_SAP_ZPABD_S003 { get; set; }

    /// <summary>
    /// 旧物料。
    /// </summary>
    public string? D_SAP_ZPABD_S004 { get; set; }

    /// <summary>
    /// 旧描述。
    /// </summary>
    public string? D_SAP_ZPABD_S005 { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    public decimal D_SAP_ZPABD_S006 { get; set; } = 0;

    /// <summary>
    /// 旧位置。
    /// </summary>
    public string? D_SAP_ZPABD_S007 { get; set; }

    /// <summary>
    /// 新物料。
    /// </summary>
    public string? D_SAP_ZPABD_S008 { get; set; }

    /// <summary>
    /// 新描述。
    /// </summary>
    public string? D_SAP_ZPABD_S009 { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    public decimal D_SAP_ZPABD_S010 { get; set; } = 0;

    /// <summary>
    /// 新位置。
    /// </summary>
    public string? D_SAP_ZPABD_S011 { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    public string? D_SAP_ZPABD_S012 { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    public string? D_SAP_ZPABD_S013 { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    public string? D_SAP_ZPABD_S014 { get; set; }

    /// <summary>
    /// 指示。
    /// </summary>
    public string? D_SAP_ZPABD_S015 { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    public string? D_SAP_ZPABD_S016 { get; set; }

    /// <summary>
    /// BOM生效日期（yyyyMMdd）。
    /// </summary>
    public string? D_SAP_ZPABD_S017 { get; set; }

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
/// SAP 次设变表（同步映射实体）查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktPpSapEcnSubQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_S001 { get; set; }

    /// <summary>
    /// 主物料。
    /// </summary>
    public string? D_SAP_ZPABD_S002 { get; set; }

    /// <summary>
    /// 上阶。
    /// </summary>
    public string? D_SAP_ZPABD_S003 { get; set; }

    /// <summary>
    /// 旧物料。
    /// </summary>
    public string? D_SAP_ZPABD_S004 { get; set; }

    /// <summary>
    /// 旧描述。
    /// </summary>
    public string? D_SAP_ZPABD_S005 { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    public decimal? D_SAP_ZPABD_S006 { get; set; }

    /// <summary>
    /// 旧位置。
    /// </summary>
    public string? D_SAP_ZPABD_S007 { get; set; }

    /// <summary>
    /// 新物料。
    /// </summary>
    public string? D_SAP_ZPABD_S008 { get; set; }

    /// <summary>
    /// 新描述。
    /// </summary>
    public string? D_SAP_ZPABD_S009 { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    public decimal? D_SAP_ZPABD_S010 { get; set; }

    /// <summary>
    /// 新位置。
    /// </summary>
    public string? D_SAP_ZPABD_S011 { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    public string? D_SAP_ZPABD_S012 { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    public string? D_SAP_ZPABD_S013 { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    public string? D_SAP_ZPABD_S014 { get; set; }

    /// <summary>
    /// 指示。
    /// </summary>
    public string? D_SAP_ZPABD_S015 { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    public string? D_SAP_ZPABD_S016 { get; set; }

    /// <summary>
    /// BOM生效日期（yyyyMMdd）期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? D_SAP_ZPABD_S017Start { get; set; }

    /// <summary>
    /// BOM生效日期（yyyyMMdd）期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? D_SAP_ZPABD_S017End { get; set; }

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
/// SAP 次设变表（同步映射实体）新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// </remarks>
public class TaktPpSapEcnSubCreateDto
{
    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_S001 { get; set; }

    /// <summary>
    /// 主物料。
    /// </summary>
    public string? D_SAP_ZPABD_S002 { get; set; }

    /// <summary>
    /// 上阶。
    /// </summary>
    public string? D_SAP_ZPABD_S003 { get; set; }

    /// <summary>
    /// 旧物料。
    /// </summary>
    public string? D_SAP_ZPABD_S004 { get; set; }

    /// <summary>
    /// 旧描述。
    /// </summary>
    public string? D_SAP_ZPABD_S005 { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    public decimal D_SAP_ZPABD_S006 { get; set; } = 0;

    /// <summary>
    /// 旧位置。
    /// </summary>
    public string? D_SAP_ZPABD_S007 { get; set; }

    /// <summary>
    /// 新物料。
    /// </summary>
    public string? D_SAP_ZPABD_S008 { get; set; }

    /// <summary>
    /// 新描述。
    /// </summary>
    public string? D_SAP_ZPABD_S009 { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    public decimal D_SAP_ZPABD_S010 { get; set; } = 0;

    /// <summary>
    /// 新位置。
    /// </summary>
    public string? D_SAP_ZPABD_S011 { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    public string? D_SAP_ZPABD_S012 { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    public string? D_SAP_ZPABD_S013 { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    public string? D_SAP_ZPABD_S014 { get; set; }

    /// <summary>
    /// 指示。
    /// </summary>
    public string? D_SAP_ZPABD_S015 { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    public string? D_SAP_ZPABD_S016 { get; set; }

    /// <summary>
    /// BOM生效日期（yyyyMMdd）。
    /// </summary>
    public string? D_SAP_ZPABD_S017 { get; set; }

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
/// SAP 次设变表（同步映射实体）更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Guid 更新。
/// </remarks>
public sealed class TaktPpSapEcnSubUpdateDto : TaktPpSapEcnSubCreateDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }
}

/// <summary>
/// SAP 次设变表（同步映射实体）导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktPpSapEcnSubImportDto
{
    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_S001 { get; set; }

    /// <summary>
    /// 主物料。
    /// </summary>
    public string? D_SAP_ZPABD_S002 { get; set; }

    /// <summary>
    /// 上阶。
    /// </summary>
    public string? D_SAP_ZPABD_S003 { get; set; }

    /// <summary>
    /// 旧物料。
    /// </summary>
    public string? D_SAP_ZPABD_S004 { get; set; }

    /// <summary>
    /// 旧描述。
    /// </summary>
    public string? D_SAP_ZPABD_S005 { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    public decimal D_SAP_ZPABD_S006 { get; set; } = 0;

    /// <summary>
    /// 旧位置。
    /// </summary>
    public string? D_SAP_ZPABD_S007 { get; set; }

    /// <summary>
    /// 新物料。
    /// </summary>
    public string? D_SAP_ZPABD_S008 { get; set; }

    /// <summary>
    /// 新描述。
    /// </summary>
    public string? D_SAP_ZPABD_S009 { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    public decimal D_SAP_ZPABD_S010 { get; set; } = 0;

    /// <summary>
    /// 新位置。
    /// </summary>
    public string? D_SAP_ZPABD_S011 { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    public string? D_SAP_ZPABD_S012 { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    public string? D_SAP_ZPABD_S013 { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    public string? D_SAP_ZPABD_S014 { get; set; }

    /// <summary>
    /// 指示。
    /// </summary>
    public string? D_SAP_ZPABD_S015 { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    public string? D_SAP_ZPABD_S016 { get; set; }

    /// <summary>
    /// BOM生效日期（yyyyMMdd）。
    /// </summary>
    public string? D_SAP_ZPABD_S017 { get; set; }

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
/// SAP 次设变表（同步映射实体）导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// </remarks>
public sealed class TaktPpSapEcnSubExportDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// 设变号码。
    /// </summary>
    public string? D_SAP_ZPABD_S001 { get; set; }

    /// <summary>
    /// 主物料。
    /// </summary>
    public string? D_SAP_ZPABD_S002 { get; set; }

    /// <summary>
    /// 上阶。
    /// </summary>
    public string? D_SAP_ZPABD_S003 { get; set; }

    /// <summary>
    /// 旧物料。
    /// </summary>
    public string? D_SAP_ZPABD_S004 { get; set; }

    /// <summary>
    /// 旧描述。
    /// </summary>
    public string? D_SAP_ZPABD_S005 { get; set; }

    /// <summary>
    /// 旧数量。
    /// </summary>
    public decimal D_SAP_ZPABD_S006 { get; set; } = 0;

    /// <summary>
    /// 旧位置。
    /// </summary>
    public string? D_SAP_ZPABD_S007 { get; set; }

    /// <summary>
    /// 新物料。
    /// </summary>
    public string? D_SAP_ZPABD_S008 { get; set; }

    /// <summary>
    /// 新描述。
    /// </summary>
    public string? D_SAP_ZPABD_S009 { get; set; }

    /// <summary>
    /// 新数量。
    /// </summary>
    public decimal D_SAP_ZPABD_S010 { get; set; } = 0;

    /// <summary>
    /// 新位置。
    /// </summary>
    public string? D_SAP_ZPABD_S011 { get; set; }

    /// <summary>
    /// BOM番号。
    /// </summary>
    public string? D_SAP_ZPABD_S012 { get; set; }

    /// <summary>
    /// 互换性。
    /// </summary>
    public string? D_SAP_ZPABD_S013 { get; set; }

    /// <summary>
    /// 区分。
    /// </summary>
    public string? D_SAP_ZPABD_S014 { get; set; }

    /// <summary>
    /// 指示。
    /// </summary>
    public string? D_SAP_ZPABD_S015 { get; set; }

    /// <summary>
    /// 旧部品处理。
    /// </summary>
    public string? D_SAP_ZPABD_S016 { get; set; }

    /// <summary>
    /// BOM生效日期（yyyyMMdd）。
    /// </summary>
    public string? D_SAP_ZPABD_S017 { get; set; }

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
