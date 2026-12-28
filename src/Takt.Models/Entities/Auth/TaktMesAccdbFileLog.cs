// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktMesAccdbFileLog.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：accdb 下载与本地备份日志，对应数据表 Takt_Wpf_MesAccdb_FileLog。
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
/// accdb 下载与本地备份日志（MesAccdbFileLog）。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_MesAccdb_FileLog。
/// 备份文件名取本表写入时的日期：yyyyMMdd_远程文件名。同名已存在时追加 _序号。
/// InitDb 开启时与 Takt_Wpf_MesAccdb_OperLog、权限表、多语言表一起 CodeFirst。
/// </remarks>
[SugarTable("Takt_Wpf_MesAccdb_FileLog", "accdb备份日志")]
public class TaktMesAccdbFileLog : TaktAuditEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 远程文件名。
    /// </summary>
    [SugarColumn(ColumnName = "RemoteFileName", ColumnDescription = "远程文件名", Length = 260, ColumnDataType = "nvarchar", IsNullable = false)]
    public string RemoteFileName { get; set; } = string.Empty;

    /// <summary>
    /// 备份文件名。
    /// </summary>
    [SugarColumn(ColumnName = "BackupFileName", ColumnDescription = "备份文件名", Length = 260, ColumnDataType = "nvarchar", IsNullable = false)]
    public string BackupFileName { get; set; } = string.Empty;

    /// <summary>
    /// 备份路径。
    /// </summary>
    [SugarColumn(ColumnName = "BackupPath", ColumnDescription = "备份路径", Length = 500, ColumnDataType = "nvarchar", IsNullable = false)]
    public string BackupPath { get; set; } = string.Empty;

    /// <summary>
    /// 目标表。
    /// </summary>
    /// <remarks>
    /// 导入成功时写入 PP_SapEcn、PP_SapEcnSub、PP_SapOrders、PP_SapOrderSerial、PP_SapManhour、PP_SapMaterial 或 PP_SapModelDest。
    /// 连接探测、缺文件或失败记录可写入空字符串。
    /// </remarks>
    [SugarColumn(ColumnName = "TargetTable", ColumnDescription = "目标表", Length = 80, ColumnDataType = "nvarchar", IsNullable = false)]
    public string TargetTable { get; set; } = string.Empty;

    /// <summary>
    /// 行数。
    /// </summary>
    [SugarColumn(ColumnName = "RowCount", ColumnDescription = "行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int RowCount { get; set; } = 0;

    /// <summary>
    /// 新增行数。
    /// </summary>
    [SugarColumn(ColumnName = "Inserted", ColumnDescription = "新增行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int Inserted { get; set; } = 0;

    /// <summary>
    /// 更新行数。
    /// </summary>
    [SugarColumn(ColumnName = "Updated", ColumnDescription = "更新行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int Updated { get; set; } = 0;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    [SugarColumn(ColumnName = "ElapsedMs", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 操作状态。
    /// </summary>
    /// <remarks>
    /// 0=失败，1=成功。
    /// </remarks>
    [SugarColumn(ColumnName = "OperStatus", ColumnDescription = "操作状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int OperStatus { get; set; } = 0;

    /// <summary>
    /// 处理消息。
    /// </summary>
    [SugarColumn(ColumnName = "Message", ColumnDescription = "处理消息", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    [SugarColumn(ColumnName = "CreatedIpAddr", ColumnDescription = "创建IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    [SugarColumn(ColumnName = "UpdatedIpAddr", ColumnDescription = "更新IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    [SugarColumn(ColumnName = "DeletedIpAddr", ColumnDescription = "删除IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? DeletedIpAddr { get; set; }

}
