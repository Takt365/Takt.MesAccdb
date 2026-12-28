// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Options
// 文件名称：TaktAccdbOptions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：accdb 下载、落盘、备份与 FTP 删源配置（对应 Accdb 节点）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Models.Options;

/// <summary>
/// accdb 下载与本地备份配置。
/// </summary>
/// <remarks>
/// 对应 appsettings.json 节点 <c>Accdb</c>。
/// 默认按序处理：item.accdb、ec.accdb、ec_sub.accdb、order.accdb、serial.accdb、st.accdb、model.accdb。
/// </remarks>
public sealed class TaktAccdbOptions
{
    /// <summary>
    /// 配置节名称。
    /// </summary>
    public const string SectionName = "Accdb";

    /// <summary>
    /// 按顺序处理的远程文件名。
    /// </summary>
    /// <remarks>
    /// 对应配置键：Accdb:Files。
    /// 默认：item.accdb、ec.accdb、ec_sub.accdb、order.accdb、serial.accdb、st.accdb、model.accdb。
    /// </remarks>
    public string[] Files { get; set; } =
    [
        "item.accdb",
        "ec.accdb",
        "ec_sub.accdb",
        "order.accdb",
        "serial.accdb",
        "st.accdb",
        "model.accdb"
    ];

    /// <summary>
    /// 下载落盘目录。
    /// </summary>
    /// <remarks>
    /// 对应配置键：Accdb:DownloadDirectory。登录成功选数据根后解析为根\DownFile；也会写入 MesAccdbDirs.xml。
    /// </remarks>
    public string DownloadDirectory { get; set; } = string.Empty;

    /// <summary>
    /// 备份目录。
    /// </summary>
    /// <remarks>
    /// 对应配置键：Accdb:BackupDirectory。登录成功选数据根后解析为根\BackFile；也会写入 MesAccdbDirs.xml。
    /// 备份文件名为 <c>yyyyMMdd_原文件名</c>。同名已存在时追加 <c>_序号</c>。按月压缩：定时 <c>yyyyMM_task.zip</c>、手工 <c>yyyyMM_manual.zip</c>，已存在再加序号。
    /// </remarks>
    public string BackupDirectory { get; set; } = string.Empty;

    /// <summary>
    /// 导入成功后是否删除 FTP 上的源文件。
    /// </summary>
    /// <remarks>
    /// 对应配置键：Accdb:DeleteRemoteAfterSuccess。默认 true。
    /// </remarks>
    public bool DeleteRemoteAfterSuccess { get; set; } = true;

    /// <summary>
    /// 解析下载目录的绝对路径。
    /// </summary>
    public string ResolveDownloadDirectory()
        => ResolveDirectory(DownloadDirectory, "DownFile");

    /// <summary>
    /// 解析备份目录的绝对路径。
    /// </summary>
    public string ResolveBackupDirectory()
        => ResolveDirectory(BackupDirectory, "BackFile");

    /// <summary>
    /// 配置非空则规范化为绝对路径，否则落到程序目录下指定子目录。
    /// </summary>
    private static string ResolveDirectory(string configured, string folderName)
    {
        if (!TaktStringHelper.IsNullOrWhiteSpace(configured))
            return Takt.Models.Security.TaktPathGuard.RequireLocalPath(configured);

        return Takt.Models.Security.TaktPathGuard.CombineInside(AppContext.BaseDirectory, folderName);
    }
}
