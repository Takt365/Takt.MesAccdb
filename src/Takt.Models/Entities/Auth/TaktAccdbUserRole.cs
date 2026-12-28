// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktAccdbUserRole.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：角色用户表 Takt_Wpf_MesAccdb_UserRole。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 角色用户表。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_MesAccdb_UserRole。
/// UserName 与 RoleCode 联合唯一。
/// IsDeleted：0=未删除，1=已删除。
/// </remarks>
[SugarTable("Takt_Wpf_MesAccdb_UserRole", "角色用户表")]
[SugarIndex("IX_Takt_Wpf_MesAccdb_UserRole_User_Role", nameof(UserName), OrderByType.Asc, nameof(RoleCode), OrderByType.Asc, true)]
public class TaktAccdbUserRole : TaktAuditEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 用户编码。
    /// </summary>
    [SugarColumn(ColumnName = "UserName", ColumnDescription = "用户编码", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 角色编码。
    /// </summary>
    [SugarColumn(ColumnName = "RoleCode", ColumnDescription = "角色编码", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 角色名称。
    /// </summary>
    /// <remarks>
    /// 由角色表填充，不落库。
    /// </remarks>
    [SugarColumn(IsIgnore = true)]
    public string RoleName { get; set; } = string.Empty;

}

