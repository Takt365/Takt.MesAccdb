// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktPpSapMaterialDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 工厂物料 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// SAP 工厂物料。
/// </summary>
/// <remarks>
/// 对应实体 TaktPpSapMaterial，表 PP_SapMaterial。
/// 来源文件：item.accdb。第 1 列跳过，其后 34 列对应 Z001–Z034。
/// C100 全量写入全部品目类型。H100 不新增，仅覆盖已有 C100 物料的 D_SAP_ZCA1D_Z019。C100 与 H100 分开统计。
/// </remarks>
public sealed class TaktPpSapMaterialDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// 工厂。
    /// </summary>
    public string? D_SAP_ZCA1D_Z001 { get; set; }

    /// <summary>
    /// 物料编码。
    /// </summary>
    public string D_SAP_ZCA1D_Z002 { get; set; } = string.Empty;

    /// <summary>
    /// 行业领域。
    /// </summary>
    public string? D_SAP_ZCA1D_Z003 { get; set; }

    /// <summary>
    /// 物料类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z004 { get; set; }

    /// <summary>
    /// 物料描述。
    /// </summary>
    public string? D_SAP_ZCA1D_Z005 { get; set; }

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z006 { get; set; }

    /// <summary>
    /// 阶层。
    /// </summary>
    public string? D_SAP_ZCA1D_Z007 { get; set; }

    /// <summary>
    /// 物料组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z008 { get; set; }

    /// <summary>
    /// 采购组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z009 { get; set; }

    /// <summary>
    /// 采购类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z010 { get; set; }

    /// <summary>
    /// 特殊采购。
    /// </summary>
    public string? D_SAP_ZCA1D_Z011 { get; set; }

    /// <summary>
    /// 散装物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z012 { get; set; }

    /// <summary>
    /// 最小起订量。
    /// </summary>
    public int D_SAP_ZCA1D_Z013 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z014 { get; set; }

    /// <summary>
    /// 舍入值。
    /// </summary>
    public int D_SAP_ZCA1D_Z015 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z016 { get; set; }

    /// <summary>
    /// 计划交货天数。
    /// </summary>
    public string? D_SAP_ZCA1D_Z017 { get; set; }

    /// <summary>
    /// 自制生产天数。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z018 { get; set; } = 0;

    /// <summary>
    /// 检验到库存。
    /// </summary>
    public string? D_SAP_ZCA1D_Z019 { get; set; }

    /// <summary>
    /// 利润中心。
    /// </summary>
    public string? D_SAP_ZCA1D_Z020 { get; set; }

    /// <summary>
    /// 差异码。
    /// </summary>
    public string? D_SAP_ZCA1D_Z021 { get; set; }

    /// <summary>
    /// 批次管理。
    /// </summary>
    public string? D_SAP_ZCA1D_Z022 { get; set; }

    /// <summary>
    /// 制造商物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z023 { get; set; }

    /// <summary>
    /// 制造商。
    /// </summary>
    public string? D_SAP_ZCA1D_Z024 { get; set; }

    /// <summary>
    /// 评估类。
    /// </summary>
    public string? D_SAP_ZCA1D_Z025 { get; set; }

    /// <summary>
    /// 移动价格。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z026 { get; set; } = 0;

    /// <summary>
    /// 币种。
    /// </summary>
    public string? D_SAP_ZCA1D_Z027 { get; set; }

    /// <summary>
    /// 价格控制。
    /// </summary>
    public string? D_SAP_ZCA1D_Z028 { get; set; }

    /// <summary>
    /// 价格单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z029 { get; set; }

    /// <summary>
    /// 内部生产仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z030 { get; set; }

    /// <summary>
    /// 外部采购仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z031 { get; set; }

    /// <summary>
    /// 库存仓位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z032 { get; set; }

    /// <summary>
    /// 库存。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z033 { get; set; } = 0;

    /// <summary>
    /// 跨工厂物料状态。
    /// </summary>
    public string? D_SAP_ZCA1D_Z034 { get; set; }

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
/// SAP 工厂物料查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktPpSapMaterialQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 工厂。
    /// </summary>
    public string? D_SAP_ZCA1D_Z001 { get; set; }

    /// <summary>
    /// 物料编码。
    /// </summary>
    public string D_SAP_ZCA1D_Z002 { get; set; } = string.Empty;

    /// <summary>
    /// 行业领域。
    /// </summary>
    public string? D_SAP_ZCA1D_Z003 { get; set; }

    /// <summary>
    /// 物料类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z004 { get; set; }

    /// <summary>
    /// 物料描述。
    /// </summary>
    public string? D_SAP_ZCA1D_Z005 { get; set; }

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z006 { get; set; }

    /// <summary>
    /// 阶层。
    /// </summary>
    public string? D_SAP_ZCA1D_Z007 { get; set; }

    /// <summary>
    /// 物料组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z008 { get; set; }

    /// <summary>
    /// 采购组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z009 { get; set; }

    /// <summary>
    /// 采购类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z010 { get; set; }

    /// <summary>
    /// 特殊采购。
    /// </summary>
    public string? D_SAP_ZCA1D_Z011 { get; set; }

    /// <summary>
    /// 散装物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z012 { get; set; }

    /// <summary>
    /// 最小起订量。
    /// </summary>
    public int? D_SAP_ZCA1D_Z013 { get; set; }

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z014 { get; set; }

    /// <summary>
    /// 舍入值。
    /// </summary>
    public int? D_SAP_ZCA1D_Z015 { get; set; }

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z016 { get; set; }

    /// <summary>
    /// 计划交货天数。
    /// </summary>
    public string? D_SAP_ZCA1D_Z017 { get; set; }

    /// <summary>
    /// 自制生产天数。
    /// </summary>
    public decimal? D_SAP_ZCA1D_Z018 { get; set; }

    /// <summary>
    /// 检验到库存。
    /// </summary>
    public string? D_SAP_ZCA1D_Z019 { get; set; }

    /// <summary>
    /// 利润中心。
    /// </summary>
    public string? D_SAP_ZCA1D_Z020 { get; set; }

    /// <summary>
    /// 差异码。
    /// </summary>
    public string? D_SAP_ZCA1D_Z021 { get; set; }

    /// <summary>
    /// 批次管理。
    /// </summary>
    public string? D_SAP_ZCA1D_Z022 { get; set; }

    /// <summary>
    /// 制造商物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z023 { get; set; }

    /// <summary>
    /// 制造商。
    /// </summary>
    public string? D_SAP_ZCA1D_Z024 { get; set; }

    /// <summary>
    /// 评估类。
    /// </summary>
    public string? D_SAP_ZCA1D_Z025 { get; set; }

    /// <summary>
    /// 移动价格。
    /// </summary>
    public decimal? D_SAP_ZCA1D_Z026 { get; set; }

    /// <summary>
    /// 币种。
    /// </summary>
    public string? D_SAP_ZCA1D_Z027 { get; set; }

    /// <summary>
    /// 价格控制。
    /// </summary>
    public string? D_SAP_ZCA1D_Z028 { get; set; }

    /// <summary>
    /// 价格单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z029 { get; set; }

    /// <summary>
    /// 内部生产仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z030 { get; set; }

    /// <summary>
    /// 外部采购仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z031 { get; set; }

    /// <summary>
    /// 库存仓位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z032 { get; set; }

    /// <summary>
    /// 库存。
    /// </summary>
    public decimal? D_SAP_ZCA1D_Z033 { get; set; }

    /// <summary>
    /// 跨工厂物料状态。
    /// </summary>
    public string? D_SAP_ZCA1D_Z034 { get; set; }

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
/// SAP 工厂物料新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// </remarks>
public class TaktPpSapMaterialCreateDto
{
    /// <summary>
    /// 工厂。
    /// </summary>
    public string? D_SAP_ZCA1D_Z001 { get; set; }

    /// <summary>
    /// 物料编码。
    /// </summary>
    public string D_SAP_ZCA1D_Z002 { get; set; } = string.Empty;

    /// <summary>
    /// 行业领域。
    /// </summary>
    public string? D_SAP_ZCA1D_Z003 { get; set; }

    /// <summary>
    /// 物料类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z004 { get; set; }

    /// <summary>
    /// 物料描述。
    /// </summary>
    public string? D_SAP_ZCA1D_Z005 { get; set; }

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z006 { get; set; }

    /// <summary>
    /// 阶层。
    /// </summary>
    public string? D_SAP_ZCA1D_Z007 { get; set; }

    /// <summary>
    /// 物料组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z008 { get; set; }

    /// <summary>
    /// 采购组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z009 { get; set; }

    /// <summary>
    /// 采购类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z010 { get; set; }

    /// <summary>
    /// 特殊采购。
    /// </summary>
    public string? D_SAP_ZCA1D_Z011 { get; set; }

    /// <summary>
    /// 散装物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z012 { get; set; }

    /// <summary>
    /// 最小起订量。
    /// </summary>
    public int D_SAP_ZCA1D_Z013 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z014 { get; set; }

    /// <summary>
    /// 舍入值。
    /// </summary>
    public int D_SAP_ZCA1D_Z015 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z016 { get; set; }

    /// <summary>
    /// 计划交货天数。
    /// </summary>
    public string? D_SAP_ZCA1D_Z017 { get; set; }

    /// <summary>
    /// 自制生产天数。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z018 { get; set; } = 0;

    /// <summary>
    /// 检验到库存。
    /// </summary>
    public string? D_SAP_ZCA1D_Z019 { get; set; }

    /// <summary>
    /// 利润中心。
    /// </summary>
    public string? D_SAP_ZCA1D_Z020 { get; set; }

    /// <summary>
    /// 差异码。
    /// </summary>
    public string? D_SAP_ZCA1D_Z021 { get; set; }

    /// <summary>
    /// 批次管理。
    /// </summary>
    public string? D_SAP_ZCA1D_Z022 { get; set; }

    /// <summary>
    /// 制造商物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z023 { get; set; }

    /// <summary>
    /// 制造商。
    /// </summary>
    public string? D_SAP_ZCA1D_Z024 { get; set; }

    /// <summary>
    /// 评估类。
    /// </summary>
    public string? D_SAP_ZCA1D_Z025 { get; set; }

    /// <summary>
    /// 移动价格。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z026 { get; set; } = 0;

    /// <summary>
    /// 币种。
    /// </summary>
    public string? D_SAP_ZCA1D_Z027 { get; set; }

    /// <summary>
    /// 价格控制。
    /// </summary>
    public string? D_SAP_ZCA1D_Z028 { get; set; }

    /// <summary>
    /// 价格单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z029 { get; set; }

    /// <summary>
    /// 内部生产仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z030 { get; set; }

    /// <summary>
    /// 外部采购仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z031 { get; set; }

    /// <summary>
    /// 库存仓位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z032 { get; set; }

    /// <summary>
    /// 库存。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z033 { get; set; } = 0;

    /// <summary>
    /// 跨工厂物料状态。
    /// </summary>
    public string? D_SAP_ZCA1D_Z034 { get; set; }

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
/// SAP 工厂物料更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Guid 更新。
/// </remarks>
public sealed class TaktPpSapMaterialUpdateDto : TaktPpSapMaterialCreateDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }
}

/// <summary>
/// SAP 工厂物料导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktPpSapMaterialImportDto
{
    /// <summary>
    /// 工厂。
    /// </summary>
    public string? D_SAP_ZCA1D_Z001 { get; set; }

    /// <summary>
    /// 物料编码。
    /// </summary>
    public string D_SAP_ZCA1D_Z002 { get; set; } = string.Empty;

    /// <summary>
    /// 行业领域。
    /// </summary>
    public string? D_SAP_ZCA1D_Z003 { get; set; }

    /// <summary>
    /// 物料类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z004 { get; set; }

    /// <summary>
    /// 物料描述。
    /// </summary>
    public string? D_SAP_ZCA1D_Z005 { get; set; }

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z006 { get; set; }

    /// <summary>
    /// 阶层。
    /// </summary>
    public string? D_SAP_ZCA1D_Z007 { get; set; }

    /// <summary>
    /// 物料组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z008 { get; set; }

    /// <summary>
    /// 采购组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z009 { get; set; }

    /// <summary>
    /// 采购类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z010 { get; set; }

    /// <summary>
    /// 特殊采购。
    /// </summary>
    public string? D_SAP_ZCA1D_Z011 { get; set; }

    /// <summary>
    /// 散装物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z012 { get; set; }

    /// <summary>
    /// 最小起订量。
    /// </summary>
    public int D_SAP_ZCA1D_Z013 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z014 { get; set; }

    /// <summary>
    /// 舍入值。
    /// </summary>
    public int D_SAP_ZCA1D_Z015 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z016 { get; set; }

    /// <summary>
    /// 计划交货天数。
    /// </summary>
    public string? D_SAP_ZCA1D_Z017 { get; set; }

    /// <summary>
    /// 自制生产天数。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z018 { get; set; } = 0;

    /// <summary>
    /// 检验到库存。
    /// </summary>
    public string? D_SAP_ZCA1D_Z019 { get; set; }

    /// <summary>
    /// 利润中心。
    /// </summary>
    public string? D_SAP_ZCA1D_Z020 { get; set; }

    /// <summary>
    /// 差异码。
    /// </summary>
    public string? D_SAP_ZCA1D_Z021 { get; set; }

    /// <summary>
    /// 批次管理。
    /// </summary>
    public string? D_SAP_ZCA1D_Z022 { get; set; }

    /// <summary>
    /// 制造商物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z023 { get; set; }

    /// <summary>
    /// 制造商。
    /// </summary>
    public string? D_SAP_ZCA1D_Z024 { get; set; }

    /// <summary>
    /// 评估类。
    /// </summary>
    public string? D_SAP_ZCA1D_Z025 { get; set; }

    /// <summary>
    /// 移动价格。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z026 { get; set; } = 0;

    /// <summary>
    /// 币种。
    /// </summary>
    public string? D_SAP_ZCA1D_Z027 { get; set; }

    /// <summary>
    /// 价格控制。
    /// </summary>
    public string? D_SAP_ZCA1D_Z028 { get; set; }

    /// <summary>
    /// 价格单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z029 { get; set; }

    /// <summary>
    /// 内部生产仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z030 { get; set; }

    /// <summary>
    /// 外部采购仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z031 { get; set; }

    /// <summary>
    /// 库存仓位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z032 { get; set; }

    /// <summary>
    /// 库存。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z033 { get; set; } = 0;

    /// <summary>
    /// 跨工厂物料状态。
    /// </summary>
    public string? D_SAP_ZCA1D_Z034 { get; set; }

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
/// SAP 工厂物料导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// </remarks>
public sealed class TaktPpSapMaterialExportDto
{
    /// <summary>
    /// 主键 GUID。
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// 工厂。
    /// </summary>
    public string? D_SAP_ZCA1D_Z001 { get; set; }

    /// <summary>
    /// 物料编码。
    /// </summary>
    public string D_SAP_ZCA1D_Z002 { get; set; } = string.Empty;

    /// <summary>
    /// 行业领域。
    /// </summary>
    public string? D_SAP_ZCA1D_Z003 { get; set; }

    /// <summary>
    /// 物料类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z004 { get; set; }

    /// <summary>
    /// 物料描述。
    /// </summary>
    public string? D_SAP_ZCA1D_Z005 { get; set; }

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z006 { get; set; }

    /// <summary>
    /// 阶层。
    /// </summary>
    public string? D_SAP_ZCA1D_Z007 { get; set; }

    /// <summary>
    /// 物料组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z008 { get; set; }

    /// <summary>
    /// 采购组。
    /// </summary>
    public string? D_SAP_ZCA1D_Z009 { get; set; }

    /// <summary>
    /// 采购类型。
    /// </summary>
    public string? D_SAP_ZCA1D_Z010 { get; set; }

    /// <summary>
    /// 特殊采购。
    /// </summary>
    public string? D_SAP_ZCA1D_Z011 { get; set; }

    /// <summary>
    /// 散装物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z012 { get; set; }

    /// <summary>
    /// 最小起订量。
    /// </summary>
    public int D_SAP_ZCA1D_Z013 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z014 { get; set; }

    /// <summary>
    /// 舍入值。
    /// </summary>
    public int D_SAP_ZCA1D_Z015 { get; set; } = 0;

    /// <summary>
    /// 基本单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z016 { get; set; }

    /// <summary>
    /// 计划交货天数。
    /// </summary>
    public string? D_SAP_ZCA1D_Z017 { get; set; }

    /// <summary>
    /// 自制生产天数。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z018 { get; set; } = 0;

    /// <summary>
    /// 检验到库存。
    /// </summary>
    public string? D_SAP_ZCA1D_Z019 { get; set; }

    /// <summary>
    /// 利润中心。
    /// </summary>
    public string? D_SAP_ZCA1D_Z020 { get; set; }

    /// <summary>
    /// 差异码。
    /// </summary>
    public string? D_SAP_ZCA1D_Z021 { get; set; }

    /// <summary>
    /// 批次管理。
    /// </summary>
    public string? D_SAP_ZCA1D_Z022 { get; set; }

    /// <summary>
    /// 制造商物料。
    /// </summary>
    public string? D_SAP_ZCA1D_Z023 { get; set; }

    /// <summary>
    /// 制造商。
    /// </summary>
    public string? D_SAP_ZCA1D_Z024 { get; set; }

    /// <summary>
    /// 评估类。
    /// </summary>
    public string? D_SAP_ZCA1D_Z025 { get; set; }

    /// <summary>
    /// 移动价格。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z026 { get; set; } = 0;

    /// <summary>
    /// 币种。
    /// </summary>
    public string? D_SAP_ZCA1D_Z027 { get; set; }

    /// <summary>
    /// 价格控制。
    /// </summary>
    public string? D_SAP_ZCA1D_Z028 { get; set; }

    /// <summary>
    /// 价格单位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z029 { get; set; }

    /// <summary>
    /// 内部生产仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z030 { get; set; }

    /// <summary>
    /// 外部采购仓储。
    /// </summary>
    public string? D_SAP_ZCA1D_Z031 { get; set; }

    /// <summary>
    /// 库存仓位。
    /// </summary>
    public string? D_SAP_ZCA1D_Z032 { get; set; }

    /// <summary>
    /// 库存。
    /// </summary>
    public decimal D_SAP_ZCA1D_Z033 { get; set; } = 0;

    /// <summary>
    /// 跨工厂物料状态。
    /// </summary>
    public string? D_SAP_ZCA1D_Z034 { get; set; }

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
