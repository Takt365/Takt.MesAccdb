// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktPpSapModelDestDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 机种仕向 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// SAP 机种仕向。
/// </summary>
/// <remarks>
/// 对应实体 TaktPpSapModelDest，表 PP_SapModelDest。
/// 来源文件：model.accdb。第 1 列跳过，其后 3 列对应物料、机种、仕向。空行不写入。
/// </remarks>
public sealed class TaktPpSapModelDestDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// 物料。
    /// </summary>
    public string D_SAP_DEST_Z001 { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_DEST_Z002 { get; set; }

    /// <summary>
    /// 仕向。
    /// </summary>
    public string? D_SAP_DEST_Z003 { get; set; }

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
/// SAP 机种仕向查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktPpSapModelDestQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 物料。
    /// </summary>
    public string D_SAP_DEST_Z001 { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_DEST_Z002 { get; set; }

    /// <summary>
    /// 仕向。
    /// </summary>
    public string? D_SAP_DEST_Z003 { get; set; }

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
/// SAP 机种仕向新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// </remarks>
public class TaktPpSapModelDestCreateDto
{
    /// <summary>
    /// 物料。
    /// </summary>
    public string D_SAP_DEST_Z001 { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_DEST_Z002 { get; set; }

    /// <summary>
    /// 仕向。
    /// </summary>
    public string? D_SAP_DEST_Z003 { get; set; }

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
/// SAP 机种仕向更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Guid 更新。
/// </remarks>
public sealed class TaktPpSapModelDestUpdateDto : TaktPpSapModelDestCreateDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }
}

/// <summary>
/// SAP 机种仕向导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktPpSapModelDestImportDto
{
    /// <summary>
    /// 物料。
    /// </summary>
    public string D_SAP_DEST_Z001 { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_DEST_Z002 { get; set; }

    /// <summary>
    /// 仕向。
    /// </summary>
    public string? D_SAP_DEST_Z003 { get; set; }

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
/// SAP 机种仕向导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// </remarks>
public sealed class TaktPpSapModelDestExportDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// 物料。
    /// </summary>
    public string D_SAP_DEST_Z001 { get; set; } = string.Empty;

    /// <summary>
    /// 机种。
    /// </summary>
    public string? D_SAP_DEST_Z002 { get; set; }

    /// <summary>
    /// 仕向。
    /// </summary>
    public string? D_SAP_DEST_Z003 { get; set; }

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
