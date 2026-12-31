// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Constants
// 文件名称：TaktEntityCatalog.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：实体表、字段与字典四语言种子目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 实体翻译种子目录。
/// </summary>
/// <remarks>
/// 每条依次给出语言代码、翻译键、译文。
/// 同一翻译键按 en-US、ja-JP、zh-CN、zh-HK 连续四行。
/// TransKey 使用 entity.table.*、entity.field.*、entity.user.*、entity.role.*、entity.dir.*、entity.menu.*、entity.btn.*、dict.*、culture.name.*。
/// </remarks>
public static class TaktEntityCatalog
{
    /// <summary>
    /// 实体翻译种子行。
    /// </summary>
    private static readonly TaktEntityText[] Texts =
    [
        new("en-US", "entity.table.takt_wpf_mesaccdb_loginlog", "Login log table", "Entity", "TaktAccdbLoginLog"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_loginlog", "ログインログテーブル", "Entity", "TaktAccdbLoginLog"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_loginlog", "登录日志表", "Entity", "TaktAccdbLoginLog"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_loginlog", "登入日誌表", "Entity", "TaktAccdbLoginLog"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.usercode", "Login user", "Entity", "TaktAccdbLoginLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.usercode", "ログインユーザー", "Entity", "TaktAccdbLoginLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.usercode", "登录用户", "Entity", "TaktAccdbLoginLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.usercode", "登入用戶", "Entity", "TaktAccdbLoginLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.systemuser", "System user", "Entity", "TaktAccdbLoginLog.SystemUser"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.systemuser", "システムユーザー", "Entity", "TaktAccdbLoginLog.SystemUser"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.systemuser", "系统用户", "Entity", "TaktAccdbLoginLog.SystemUser"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.systemuser", "系統用戶", "Entity", "TaktAccdbLoginLog.SystemUser"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.logintype", "Login type", "Entity", "TaktAccdbLoginLog.LoginType"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.logintype", "ログイン種別", "Entity", "TaktAccdbLoginLog.LoginType"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.logintype", "登录类型", "Entity", "TaktAccdbLoginLog.LoginType"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.logintype", "登入類型", "Entity", "TaktAccdbLoginLog.LoginType"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.loginstatus", "Login result", "Entity", "TaktAccdbLoginLog.LoginStatus"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.loginstatus", "ログイン結果", "Entity", "TaktAccdbLoginLog.LoginStatus"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.loginstatus", "登录结果", "Entity", "TaktAccdbLoginLog.LoginStatus"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.loginstatus", "登入結果", "Entity", "TaktAccdbLoginLog.LoginStatus"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.loginmessage", "Login message", "Entity", "TaktAccdbLoginLog.LoginMessage"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.loginmessage", "ログインメッセージ", "Entity", "TaktAccdbLoginLog.LoginMessage"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.loginmessage", "登录消息", "Entity", "TaktAccdbLoginLog.LoginMessage"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.loginmessage", "登入訊息", "Entity", "TaktAccdbLoginLog.LoginMessage"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.loginip", "Login IP", "Entity", "TaktAccdbLoginLog.LoginIp"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.loginip", "ログインIP", "Entity", "TaktAccdbLoginLog.LoginIp"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.loginip", "登录 IP", "Entity", "TaktAccdbLoginLog.LoginIp"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.loginip", "登入 IP", "Entity", "TaktAccdbLoginLog.LoginIp"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.loginat", "Login time", "Entity", "TaktAccdbLoginLog.LoginAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.loginat", "ログイン日時", "Entity", "TaktAccdbLoginLog.LoginAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.loginat", "登录时间", "Entity", "TaktAccdbLoginLog.LoginAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.loginat", "登入時間", "Entity", "TaktAccdbLoginLog.LoginAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.logoutat", "Logout time", "Entity", "TaktAccdbLoginLog.LogoutAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.logoutat", "ログアウト日時", "Entity", "TaktAccdbLoginLog.LogoutAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.logoutat", "退出时间", "Entity", "TaktAccdbLoginLog.LogoutAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.logoutat", "登出時間", "Entity", "TaktAccdbLoginLog.LogoutAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.sessionid", "Session ID", "Entity", "TaktAccdbLoginLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.sessionid", "セッションID", "Entity", "TaktAccdbLoginLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.sessionid", "会话标识", "Entity", "TaktAccdbLoginLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.sessionid", "會話標識", "Entity", "TaktAccdbLoginLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktAccdbLoginLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktAccdbLoginLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.elapsedms", "耗时毫秒", "Entity", "TaktAccdbLoginLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.elapsedms", "耗時毫秒", "Entity", "TaktAccdbLoginLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.hostname", "Host name", "Entity", "TaktAccdbLoginLog.HostName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.hostname", "ホスト名", "Entity", "TaktAccdbLoginLog.HostName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.hostname", "主机名", "Entity", "TaktAccdbLoginLog.HostName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.hostname", "主機名", "Entity", "TaktAccdbLoginLog.HostName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.macaddr", "MAC address", "Entity", "TaktAccdbLoginLog.MacAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.macaddr", "MACアドレス", "Entity", "TaktAccdbLoginLog.MacAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.macaddr", "MAC 地址", "Entity", "TaktAccdbLoginLog.MacAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.macaddr", "MAC 地址", "Entity", "TaktAccdbLoginLog.MacAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.cpuid", "CPUID", "Entity", "TaktAccdbLoginLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.cpuid", "CPUID", "Entity", "TaktAccdbLoginLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.cpuid", "CPUID", "Entity", "TaktAccdbLoginLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.cpuid", "CPUID", "Entity", "TaktAccdbLoginLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.machinename", "Machine name", "Entity", "TaktAccdbLoginLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.machinename", "マシン名", "Entity", "TaktAccdbLoginLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.machinename", "机器名", "Entity", "TaktAccdbLoginLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.machinename", "機器名", "Entity", "TaktAccdbLoginLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.systeminfo", "Operating system", "Entity", "TaktAccdbLoginLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.systeminfo", "オペレーティングシステム", "Entity", "TaktAccdbLoginLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.systeminfo", "操作系统", "Entity", "TaktAccdbLoginLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.systeminfo", "作業系統", "Entity", "TaktAccdbLoginLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.osuiculture", "System language", "Entity", "TaktAccdbLoginLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.osuiculture", "システム言語", "Entity", "TaktAccdbLoginLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.osuiculture", "系统语言", "Entity", "TaktAccdbLoginLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.osuiculture", "系統語言", "Entity", "TaktAccdbLoginLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.framework", "Framework", "Entity", "TaktAccdbLoginLog.Framework"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.framework", "フレームワーク", "Entity", "TaktAccdbLoginLog.Framework"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.framework", "运行框架", "Entity", "TaktAccdbLoginLog.Framework"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.framework", "執行框架", "Entity", "TaktAccdbLoginLog.Framework"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.appversion", "App version", "Entity", "TaktAccdbLoginLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.appversion", "アプリバージョン", "Entity", "TaktAccdbLoginLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.appversion", "程序版本", "Entity", "TaktAccdbLoginLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.appversion", "程式版本", "Entity", "TaktAccdbLoginLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.id", "Primary key ID", "Entity", "TaktAccdbLoginLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.id", "主キーID", "Entity", "TaktAccdbLoginLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.id", "主键 Id", "Entity", "TaktAccdbLoginLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.id", "主鍵 Id", "Entity", "TaktAccdbLoginLog.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.extfield", "Extra field", "Entity", "TaktAccdbLoginLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.extfield", "拡張フィールド", "Entity", "TaktAccdbLoginLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.extfield", "扩展字段", "Entity", "TaktAccdbLoginLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.extfield", "擴展欄位", "Entity", "TaktAccdbLoginLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.remark", "Remark", "Entity", "TaktAccdbLoginLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.remark", "備考", "Entity", "TaktAccdbLoginLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.remark", "备注", "Entity", "TaktAccdbLoginLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.remark", "備註", "Entity", "TaktAccdbLoginLog.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.createdby", "Creator", "Entity", "TaktAccdbLoginLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.createdby", "作成者", "Entity", "TaktAccdbLoginLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.createdby", "创建人", "Entity", "TaktAccdbLoginLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.createdby", "建立人", "Entity", "TaktAccdbLoginLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.createdipaddr", "Created IP", "Entity", "TaktAccdbLoginLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.createdipaddr", "作成IP", "Entity", "TaktAccdbLoginLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.createdipaddr", "创建 IP", "Entity", "TaktAccdbLoginLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.createdipaddr", "建立 IP", "Entity", "TaktAccdbLoginLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.createdat", "Creation Time", "Entity", "TaktAccdbLoginLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.createdat", "作成時間", "Entity", "TaktAccdbLoginLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.createdat", "创建时间", "Entity", "TaktAccdbLoginLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.createdat", "建立時間", "Entity", "TaktAccdbLoginLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.updatedby", "Updater", "Entity", "TaktAccdbLoginLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.updatedby", "更新者", "Entity", "TaktAccdbLoginLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.updatedby", "更新人", "Entity", "TaktAccdbLoginLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.updatedby", "更新人", "Entity", "TaktAccdbLoginLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.updatedipaddr", "Update IP", "Entity", "TaktAccdbLoginLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.updatedipaddr", "IPの更新", "Entity", "TaktAccdbLoginLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.updatedipaddr", "更新IP", "Entity", "TaktAccdbLoginLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.updatedipaddr", "更新IP", "Entity", "TaktAccdbLoginLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.updatedat", "Update time", "Entity", "TaktAccdbLoginLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.updatedat", "更新時間", "Entity", "TaktAccdbLoginLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.updatedat", "更新时间", "Entity", "TaktAccdbLoginLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.updatedat", "更新時間", "Entity", "TaktAccdbLoginLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.isdeleted", "Deleted", "Entity", "TaktAccdbLoginLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.isdeleted", "削除済み", "Entity", "TaktAccdbLoginLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.isdeleted", "是否删除", "Entity", "TaktAccdbLoginLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.isdeleted", "是否刪除", "Entity", "TaktAccdbLoginLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.deletedby", "Deleted by", "Entity", "TaktAccdbLoginLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.deletedby", "削除者", "Entity", "TaktAccdbLoginLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.deletedby", "删除人", "Entity", "TaktAccdbLoginLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.deletedby", "刪除人", "Entity", "TaktAccdbLoginLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.deletedipaddr", "Delete IP", "Entity", "TaktAccdbLoginLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbLoginLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.deletedipaddr", "删除IP", "Entity", "TaktAccdbLoginLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.deletedipaddr", "刪除IP", "Entity", "TaktAccdbLoginLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_loginlog.deletedat", "Delete time", "Entity", "TaktAccdbLoginLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_loginlog.deletedat", "削除日時", "Entity", "TaktAccdbLoginLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_loginlog.deletedat", "删除时间", "Entity", "TaktAccdbLoginLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_loginlog.deletedat", "刪除時間", "Entity", "TaktAccdbLoginLog.DeletedAt"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_runlog", "Run log table", "Entity", "TaktAccdbRunLog"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_runlog", "実行ログテーブル", "Entity", "TaktAccdbRunLog"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_runlog", "执行日志表", "Entity", "TaktAccdbRunLog"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_runlog", "執行日誌表", "Entity", "TaktAccdbRunLog"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.loggedat", "Log time", "Entity", "TaktAccdbRunLog.LoggedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.loggedat", "ログ日時", "Entity", "TaktAccdbRunLog.LoggedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.loggedat", "日志时间", "Entity", "TaktAccdbRunLog.LoggedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.loggedat", "日誌時間", "Entity", "TaktAccdbRunLog.LoggedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.loglevel", "Log level", "Entity", "TaktAccdbRunLog.LogLevel"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.loglevel", "ログレベル", "Entity", "TaktAccdbRunLog.LogLevel"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.loglevel", "日志级别", "Entity", "TaktAccdbRunLog.LogLevel"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.loglevel", "日誌級別", "Entity", "TaktAccdbRunLog.LogLevel"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.logsource", "Log source", "Entity", "TaktAccdbRunLog.LogSource"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.logsource", "ログ出力元", "Entity", "TaktAccdbRunLog.LogSource"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.logsource", "日志来源", "Entity", "TaktAccdbRunLog.LogSource"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.logsource", "日誌來源", "Entity", "TaktAccdbRunLog.LogSource"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.logmessage", "Log content", "Entity", "TaktAccdbRunLog.LogMessage"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.logmessage", "ログ内容", "Entity", "TaktAccdbRunLog.LogMessage"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.logmessage", "日志内容", "Entity", "TaktAccdbRunLog.LogMessage"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.logmessage", "日誌內容", "Entity", "TaktAccdbRunLog.LogMessage"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.exceptiontext", "Exception", "Entity", "TaktAccdbRunLog.ExceptionText"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.exceptiontext", "例外情報", "Entity", "TaktAccdbRunLog.ExceptionText"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.exceptiontext", "异常信息", "Entity", "TaktAccdbRunLog.ExceptionText"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.exceptiontext", "異常資訊", "Entity", "TaktAccdbRunLog.ExceptionText"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.usercode", "Login user", "Entity", "TaktAccdbRunLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.usercode", "ログインユーザー", "Entity", "TaktAccdbRunLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.usercode", "登录用户", "Entity", "TaktAccdbRunLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.usercode", "登入用戶", "Entity", "TaktAccdbRunLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.sessionid", "Session ID", "Entity", "TaktAccdbRunLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.sessionid", "セッションID", "Entity", "TaktAccdbRunLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.sessionid", "会话标识", "Entity", "TaktAccdbRunLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.sessionid", "會話標識", "Entity", "TaktAccdbRunLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.processid", "Process ID", "Entity", "TaktAccdbRunLog.ProcessId"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.processid", "プロセスID", "Entity", "TaktAccdbRunLog.ProcessId"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.processid", "进程 ID", "Entity", "TaktAccdbRunLog.ProcessId"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.processid", "處理程序 ID", "Entity", "TaktAccdbRunLog.ProcessId"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.threadid", "Thread ID", "Entity", "TaktAccdbRunLog.ThreadId"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.threadid", "スレッドID", "Entity", "TaktAccdbRunLog.ThreadId"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.threadid", "线程 ID", "Entity", "TaktAccdbRunLog.ThreadId"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.threadid", "執行緒 ID", "Entity", "TaktAccdbRunLog.ThreadId"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.logip", "Local IP", "Entity", "TaktAccdbRunLog.LogIp"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.logip", "ローカルIP", "Entity", "TaktAccdbRunLog.LogIp"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.logip", "本机 IP", "Entity", "TaktAccdbRunLog.LogIp"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.logip", "本機 IP", "Entity", "TaktAccdbRunLog.LogIp"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.machinename", "Machine name", "Entity", "TaktAccdbRunLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.machinename", "マシン名", "Entity", "TaktAccdbRunLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.machinename", "机器名", "Entity", "TaktAccdbRunLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.machinename", "機器名", "Entity", "TaktAccdbRunLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.appversion", "App version", "Entity", "TaktAccdbRunLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.appversion", "アプリバージョン", "Entity", "TaktAccdbRunLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.appversion", "程序版本", "Entity", "TaktAccdbRunLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.appversion", "程式版本", "Entity", "TaktAccdbRunLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.id", "Primary key ID", "Entity", "TaktAccdbRunLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.id", "主キーID", "Entity", "TaktAccdbRunLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.id", "主键 Id", "Entity", "TaktAccdbRunLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.id", "主鍵 Id", "Entity", "TaktAccdbRunLog.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.extfield", "Extra field", "Entity", "TaktAccdbRunLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.extfield", "拡張フィールド", "Entity", "TaktAccdbRunLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.extfield", "扩展字段", "Entity", "TaktAccdbRunLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.extfield", "擴展欄位", "Entity", "TaktAccdbRunLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.remark", "Remark", "Entity", "TaktAccdbRunLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.remark", "備考", "Entity", "TaktAccdbRunLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.remark", "备注", "Entity", "TaktAccdbRunLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.remark", "備註", "Entity", "TaktAccdbRunLog.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.createdby", "Creator", "Entity", "TaktAccdbRunLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.createdby", "作成者", "Entity", "TaktAccdbRunLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.createdby", "创建人", "Entity", "TaktAccdbRunLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.createdby", "建立人", "Entity", "TaktAccdbRunLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.createdipaddr", "Created IP", "Entity", "TaktAccdbRunLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.createdipaddr", "作成IP", "Entity", "TaktAccdbRunLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.createdipaddr", "创建 IP", "Entity", "TaktAccdbRunLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.createdipaddr", "建立 IP", "Entity", "TaktAccdbRunLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.createdat", "Creation Time", "Entity", "TaktAccdbRunLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.createdat", "作成時間", "Entity", "TaktAccdbRunLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.createdat", "创建时间", "Entity", "TaktAccdbRunLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.createdat", "建立時間", "Entity", "TaktAccdbRunLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.updatedby", "Updater", "Entity", "TaktAccdbRunLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.updatedby", "更新者", "Entity", "TaktAccdbRunLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.updatedby", "更新人", "Entity", "TaktAccdbRunLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.updatedby", "更新人", "Entity", "TaktAccdbRunLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.updatedipaddr", "Update IP", "Entity", "TaktAccdbRunLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.updatedipaddr", "IPの更新", "Entity", "TaktAccdbRunLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.updatedipaddr", "更新IP", "Entity", "TaktAccdbRunLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.updatedipaddr", "更新IP", "Entity", "TaktAccdbRunLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.updatedat", "Update time", "Entity", "TaktAccdbRunLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.updatedat", "更新時間", "Entity", "TaktAccdbRunLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.updatedat", "更新时间", "Entity", "TaktAccdbRunLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.updatedat", "更新時間", "Entity", "TaktAccdbRunLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.isdeleted", "Deleted", "Entity", "TaktAccdbRunLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.isdeleted", "削除済み", "Entity", "TaktAccdbRunLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.isdeleted", "是否删除", "Entity", "TaktAccdbRunLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.isdeleted", "是否刪除", "Entity", "TaktAccdbRunLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.deletedby", "Deleted by", "Entity", "TaktAccdbRunLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.deletedby", "削除者", "Entity", "TaktAccdbRunLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.deletedby", "删除人", "Entity", "TaktAccdbRunLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.deletedby", "刪除人", "Entity", "TaktAccdbRunLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.deletedipaddr", "Delete IP", "Entity", "TaktAccdbRunLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbRunLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.deletedipaddr", "删除IP", "Entity", "TaktAccdbRunLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.deletedipaddr", "刪除IP", "Entity", "TaktAccdbRunLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_runlog.deletedat", "Delete time", "Entity", "TaktAccdbRunLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_runlog.deletedat", "削除日時", "Entity", "TaktAccdbRunLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_runlog.deletedat", "删除时间", "Entity", "TaktAccdbRunLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_runlog.deletedat", "刪除時間", "Entity", "TaktAccdbRunLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.opermodule", "Operation module", "Entity", "TaktAccdbOperLog.OperModule"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.opermodule", "操作モジュール", "Entity", "TaktAccdbOperLog.OperModule"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.opermodule", "操作模块", "Entity", "TaktAccdbOperLog.OperModule"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.opermodule", "操作模組", "Entity", "TaktAccdbOperLog.OperModule"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.operuser", "Operator", "Entity", "TaktAccdbOperLog.OperUser"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.operuser", "操作ユーザー", "Entity", "TaktAccdbOperLog.OperUser"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.operuser", "操作用户", "Entity", "TaktAccdbOperLog.OperUser"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.operuser", "操作用戶", "Entity", "TaktAccdbOperLog.OperUser"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.operip", "Operation IP", "Entity", "TaktAccdbOperLog.OperIp"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.operip", "操作IP", "Entity", "TaktAccdbOperLog.OperIp"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.operip", "操作 IP", "Entity", "TaktAccdbOperLog.OperIp"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.operip", "操作 IP", "Entity", "TaktAccdbOperLog.OperIp"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.opertime", "Operation time", "Entity", "TaktAccdbOperLog.OperTime"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.opertime", "操作日時", "Entity", "TaktAccdbOperLog.OperTime"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.opertime", "操作时间", "Entity", "TaktAccdbOperLog.OperTime"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.opertime", "操作時間", "Entity", "TaktAccdbOperLog.OperTime"),

        new("en-US", "dict.menutype.dir", "Directory", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.dir", "ディレクトリ", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.dir", "目录", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.dir", "目錄", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.btn", "Button", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.btn", "ボタン", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.btn", "按钮", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.btn", "按鈕", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.menu", "Menu", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.menu", "メニュー", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.menu", "菜单", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.menu", "選單", "Dict", "菜单类型"),

        new("en-US", "dict.usertype.enduser", "End user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.enduser", "エンドユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.enduser", "终端用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.enduser", "終端用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.guest", "Guest user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.guest", "ゲストユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.guest", "来宾用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.guest", "來賓用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.super", "Super user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.super", "スーパーユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.super", "超级用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.super", "超級用戶", "Dict", "用户类型"),

        new("en-US", "entity.field.pp_sapecn.createtime", "New date", "Entity", "TaktPpSapEcn.CreateTime"),
        new("ja-JP", "entity.field.pp_sapecn.createtime", "作成日", "Entity", "TaktPpSapEcn.CreateTime"),
        new("zh-CN", "entity.field.pp_sapecn.createtime", "新建日期", "Entity", "TaktPpSapEcn.CreateTime"),
        new("zh-HK", "entity.field.pp_sapecn.createtime", "新建日期", "Entity", "TaktPpSapEcn.CreateTime"),

        new("en-US", "entity.field.pp_sapecn.creator", "New", "Entity", "TaktPpSapEcn.Creator"),
        new("ja-JP", "entity.field.pp_sapecn.creator", "新規作成", "Entity", "TaktPpSapEcn.Creator"),
        new("zh-CN", "entity.field.pp_sapecn.creator", "新建", "Entity", "TaktPpSapEcn.Creator"),
        new("zh-HK", "entity.field.pp_sapecn.creator", "新建", "Entity", "TaktPpSapEcn.Creator"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z001", "Ecn number", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z001"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z001", "設変番号", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z001"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z001", "设变号码", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z001"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z001", "設變號碼", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z001"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z002", "Model", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z002"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z002", "機種", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z002"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z002", "机种", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z002"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z002", "機種", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z002"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z003", "Title", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z003"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z003", "タイトル", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z003"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z003", "标题", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z003"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z003", "標題", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z003"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z004", "Status", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z004"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z004", "状態", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z004"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z004", "状态", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z004"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z004", "狀態", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z004"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z005", "Release date", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z005"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z005", "発売日", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z005"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z005", "发行日期", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z005"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z005", "發行日期", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z005"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z006", "TCJ Responsible", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z006"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z006", "TCJ担当", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z006"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z006", "TCJ担当", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z006"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z006", "TCJ擔當", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z006"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z007", "TCJ dependency", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z007"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z007", "TCJ依存", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z007"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z007", "TCJ依赖", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z007"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z007", "TCJ依賴", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z007"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z008", "Ecn meeting", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z008"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z008", "設変会議", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z008"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z008", "设变会议", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z008"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z008", "設變會議", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z008"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z009", "PP number", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z009"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z009", "PP番号", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z009"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z009", "PP番号", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z009"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z009", "PP番號", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z009"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z010", "Technical notice", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z010"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z010", "技連書", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z010"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z010", "技联书", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z010"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z010", "技聯書", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z010"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z011", "Implementation", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z011"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z011", "実施", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z011"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z011", "实施", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z011"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z011", "實施", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z011"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z012", "Main reason for change", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z012"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z012", "主変更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z012"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z012", "主变更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z012"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z012", "主變更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z012"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z013", "Reason for change", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z013"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z013", "二次変更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z013"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z013", "次变更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z013"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z013", "次變更理由", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z013"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z014", "Safety regulations", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z014"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z014", "安全規格", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z014"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z014", "安规", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z014"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z014", "安規", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z014"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z015", "Progress status", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z015"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z015", "進行状況", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z015"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z015", "进行状况", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z015"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z015", "進行狀況", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z015"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z016", "Flight management", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z016"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z016", "機番管理", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z016"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z016", "机番管理", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z016"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z016", "機番管理", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z016"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z017", "Customer acknowledges", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z017"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z017", "顧客承認", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z017"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z017", "客户承认", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z017"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z017", "客戶承認", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z017"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z018", "Service Manual Revision", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z018"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z018", "サービスマニュアル訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z018"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z018", "服务手册订正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z018"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z018", "服務手冊訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z018"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z019", "User manual revision", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z019"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z019", "ユーザーマニュアル訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z019"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z019", "用户手册订正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z019"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z019", "用戶手冊訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z019"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z020", "Revision of brochure", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z020"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z020", "パンフレット訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z020"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z020", "宣传手册订正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z020"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z020", "宣傳手冊訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z020"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z021", "Standard book revision", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z021"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z021", "標準書訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z021"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z021", "标准书订正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z021"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z021", "標準書訂正", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z021"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z022", "Information release", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z022"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z022", "情報発行", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z022"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z022", "情报发行", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z022"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z022", "情報發行", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z022"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z023", "Cost Changes", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z023"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z023", "原価変動", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z023"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z023", "成本变动", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z023"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z023", "成本變動", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z023"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z024", "Cost Unit", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z024"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z024", "原価単位", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z024"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z024", "成本单位", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z024"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z024", "成本單位", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z024"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z025", "Mold modification cost", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z025"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z025", "金型改修費用", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z025"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z025", "模具改修费用", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z025"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z025", "模具改修費用", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z025"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z026", "Related drawings", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z026"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z026", "関連図面", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z026"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z026", "相关图纸", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z026"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z026", "相關圖紙", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z026"),

        new("en-US", "entity.field.pp_sapecn.d_sap_zpabd_z027", "Engineering change content", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z027"),
        new("ja-JP", "entity.field.pp_sapecn.d_sap_zpabd_z027", "設変内容", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z027"),
        new("zh-CN", "entity.field.pp_sapecn.d_sap_zpabd_z027", "设变内容", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z027"),
        new("zh-HK", "entity.field.pp_sapecn.d_sap_zpabd_z027", "設變內容", "Entity", "TaktPpSapEcn.D_SAP_ZPABD_Z027"),

        new("en-US", "entity.field.pp_sapecn.guid", "Primary key GUID", "Entity", "TaktPpSapEcn.Guid"),
        new("ja-JP", "entity.field.pp_sapecn.guid", "主キーGUID", "Entity", "TaktPpSapEcn.Guid"),
        new("zh-CN", "entity.field.pp_sapecn.guid", "主键 GUID", "Entity", "TaktPpSapEcn.Guid"),
        new("zh-HK", "entity.field.pp_sapecn.guid", "主鍵 GUID", "Entity", "TaktPpSapEcn.Guid"),

        new("en-US", "entity.field.pp_sapecn.isdelete", "Delete Mark", "Entity", "TaktPpSapEcn.IsDelete"),
        new("ja-JP", "entity.field.pp_sapecn.isdelete", "削除フラグ", "Entity", "TaktPpSapEcn.IsDelete"),
        new("zh-CN", "entity.field.pp_sapecn.isdelete", "删除标记", "Entity", "TaktPpSapEcn.IsDelete"),
        new("zh-HK", "entity.field.pp_sapecn.isdelete", "刪除標記", "Entity", "TaktPpSapEcn.IsDelete"),

        new("en-US", "entity.field.pp_sapecn.modifier", "Modify", "Entity", "TaktPpSapEcn.Modifier"),
        new("ja-JP", "entity.field.pp_sapecn.modifier", "変更", "Entity", "TaktPpSapEcn.Modifier"),
        new("zh-CN", "entity.field.pp_sapecn.modifier", "修改", "Entity", "TaktPpSapEcn.Modifier"),
        new("zh-HK", "entity.field.pp_sapecn.modifier", "修改", "Entity", "TaktPpSapEcn.Modifier"),

        new("en-US", "entity.field.pp_sapecn.modifytime", "Modification date", "Entity", "TaktPpSapEcn.ModifyTime"),
        new("ja-JP", "entity.field.pp_sapecn.modifytime", "変更日", "Entity", "TaktPpSapEcn.ModifyTime"),
        new("zh-CN", "entity.field.pp_sapecn.modifytime", "修改日期", "Entity", "TaktPpSapEcn.ModifyTime"),
        new("zh-HK", "entity.field.pp_sapecn.modifytime", "修改日期", "Entity", "TaktPpSapEcn.ModifyTime"),

        new("en-US", "entity.field.pp_sapecn.remark", "Remarks", "Entity", "TaktPpSapEcn.Remark"),
        new("ja-JP", "entity.field.pp_sapecn.remark", "備考説明", "Entity", "TaktPpSapEcn.Remark"),
        new("zh-CN", "entity.field.pp_sapecn.remark", "备注说明", "Entity", "TaktPpSapEcn.Remark"),
        new("zh-HK", "entity.field.pp_sapecn.remark", "備註說明", "Entity", "TaktPpSapEcn.Remark"),

        new("en-US", "entity.field.pp_sapecnsub.createtime", "New date", "Entity", "TaktPpSapEcnSub.CreateTime"),
        new("ja-JP", "entity.field.pp_sapecnsub.createtime", "作成日", "Entity", "TaktPpSapEcnSub.CreateTime"),
        new("zh-CN", "entity.field.pp_sapecnsub.createtime", "新建日期", "Entity", "TaktPpSapEcnSub.CreateTime"),
        new("zh-HK", "entity.field.pp_sapecnsub.createtime", "新建日期", "Entity", "TaktPpSapEcnSub.CreateTime"),

        new("en-US", "entity.field.pp_sapecnsub.creator", "New", "Entity", "TaktPpSapEcnSub.Creator"),
        new("ja-JP", "entity.field.pp_sapecnsub.creator", "新規作成", "Entity", "TaktPpSapEcnSub.Creator"),
        new("zh-CN", "entity.field.pp_sapecnsub.creator", "新建", "Entity", "TaktPpSapEcnSub.Creator"),
        new("zh-HK", "entity.field.pp_sapecnsub.creator", "新建", "Entity", "TaktPpSapEcnSub.Creator"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s001", "Ecn number", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S001"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s001", "設変番号", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S001"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s001", "设变号码", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S001"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s001", "設變號碼", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S001"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s002", "Main Material", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S002"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s002", "主品目", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S002"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s002", "主物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S002"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s002", "主物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S002"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s003", "Upper level", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S003"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s003", "上位", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S003"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s003", "上阶", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S003"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s003", "上階", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S003"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s004", "Old Materials", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S004"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s004", "旧品目", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S004"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s004", "旧物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S004"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s004", "舊物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S004"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s005", "Old Description", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S005"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s005", "旧説明", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S005"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s005", "旧描述", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S005"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s005", "舊描述", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S005"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s006", "Old Quantity", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S006"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s006", "旧数量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S006"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s006", "旧数量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S006"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s006", "舊數量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S006"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s007", "Old Location", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S007"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s007", "旧位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S007"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s007", "旧位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S007"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s007", "舊位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S007"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s008", "New Material", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S008"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s008", "新品目", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S008"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s008", "新物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S008"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s008", "新物料", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S008"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s009", "New Description", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S009"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s009", "新説明", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S009"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s009", "新描述", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S009"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s009", "新描述", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S009"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s010", "New Quantity", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S010"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s010", "新数量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S010"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s010", "新数量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S010"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s010", "新數量", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S010"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s011", "New Location", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S011"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s011", "新位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S011"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s011", "新位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S011"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s011", "新位置", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S011"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s012", "BOM number", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S012"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s012", "BOM番号", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S012"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s012", "BOM番号", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S012"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s012", "BOM番號", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S012"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s013", "Interchangeability", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S013"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s013", "互換性", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S013"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s013", "互换性", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S013"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s013", "互換性", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S013"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s014", "Category", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S014"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s014", "区分", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S014"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s014", "区分", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S014"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s014", "區分", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S014"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s015", "Instructions", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S015"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s015", "指示", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S015"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s015", "指示", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S015"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s015", "指示", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S015"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s016", "Disposal of old parts", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S016"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s016", "旧部品処理", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S016"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s016", "旧部品处理", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S016"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s016", "舊部品處理", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S016"),

        new("en-US", "entity.field.pp_sapecnsub.d_sap_zpabd_s017", "BOM effective date", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S017"),
        new("ja-JP", "entity.field.pp_sapecnsub.d_sap_zpabd_s017", "BOM有効日", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S017"),
        new("zh-CN", "entity.field.pp_sapecnsub.d_sap_zpabd_s017", "BOM生效日期", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S017"),
        new("zh-HK", "entity.field.pp_sapecnsub.d_sap_zpabd_s017", "BOM生效日期", "Entity", "TaktPpSapEcnSub.D_SAP_ZPABD_S017"),

        new("en-US", "entity.field.pp_sapecnsub.guid", "Primary key GUID", "Entity", "TaktPpSapEcnSub.Guid"),
        new("ja-JP", "entity.field.pp_sapecnsub.guid", "主キーGUID", "Entity", "TaktPpSapEcnSub.Guid"),
        new("zh-CN", "entity.field.pp_sapecnsub.guid", "主键 GUID", "Entity", "TaktPpSapEcnSub.Guid"),
        new("zh-HK", "entity.field.pp_sapecnsub.guid", "主鍵 GUID", "Entity", "TaktPpSapEcnSub.Guid"),

        new("en-US", "entity.field.pp_sapecnsub.isdelete", "Delete Mark", "Entity", "TaktPpSapEcnSub.IsDelete"),
        new("ja-JP", "entity.field.pp_sapecnsub.isdelete", "削除フラグ", "Entity", "TaktPpSapEcnSub.IsDelete"),
        new("zh-CN", "entity.field.pp_sapecnsub.isdelete", "删除标记", "Entity", "TaktPpSapEcnSub.IsDelete"),
        new("zh-HK", "entity.field.pp_sapecnsub.isdelete", "刪除標記", "Entity", "TaktPpSapEcnSub.IsDelete"),

        new("en-US", "entity.field.pp_sapecnsub.modifier", "Modify", "Entity", "TaktPpSapEcnSub.Modifier"),
        new("ja-JP", "entity.field.pp_sapecnsub.modifier", "変更", "Entity", "TaktPpSapEcnSub.Modifier"),
        new("zh-CN", "entity.field.pp_sapecnsub.modifier", "修改", "Entity", "TaktPpSapEcnSub.Modifier"),
        new("zh-HK", "entity.field.pp_sapecnsub.modifier", "修改", "Entity", "TaktPpSapEcnSub.Modifier"),

        new("en-US", "entity.field.pp_sapecnsub.modifytime", "Modification date", "Entity", "TaktPpSapEcnSub.ModifyTime"),
        new("ja-JP", "entity.field.pp_sapecnsub.modifytime", "変更日", "Entity", "TaktPpSapEcnSub.ModifyTime"),
        new("zh-CN", "entity.field.pp_sapecnsub.modifytime", "修改日期", "Entity", "TaktPpSapEcnSub.ModifyTime"),
        new("zh-HK", "entity.field.pp_sapecnsub.modifytime", "修改日期", "Entity", "TaktPpSapEcnSub.ModifyTime"),

        new("en-US", "entity.field.pp_sapecnsub.remark", "Remarks", "Entity", "TaktPpSapEcnSub.Remark"),
        new("ja-JP", "entity.field.pp_sapecnsub.remark", "備考説明", "Entity", "TaktPpSapEcnSub.Remark"),
        new("zh-CN", "entity.field.pp_sapecnsub.remark", "备注说明", "Entity", "TaktPpSapEcnSub.Remark"),
        new("zh-HK", "entity.field.pp_sapecnsub.remark", "備註說明", "Entity", "TaktPpSapEcnSub.Remark"),

        new("en-US", "entity.field.pp_sapmanhour.createtime", "New date", "Entity", "TaktPpSapManhour.CreateTime"),
        new("ja-JP", "entity.field.pp_sapmanhour.createtime", "作成日", "Entity", "TaktPpSapManhour.CreateTime"),
        new("zh-CN", "entity.field.pp_sapmanhour.createtime", "新建日期", "Entity", "TaktPpSapManhour.CreateTime"),
        new("zh-HK", "entity.field.pp_sapmanhour.createtime", "新建日期", "Entity", "TaktPpSapManhour.CreateTime"),

        new("en-US", "entity.field.pp_sapmanhour.creator", "New", "Entity", "TaktPpSapManhour.Creator"),
        new("ja-JP", "entity.field.pp_sapmanhour.creator", "新規作成", "Entity", "TaktPpSapManhour.Creator"),
        new("zh-CN", "entity.field.pp_sapmanhour.creator", "新建", "Entity", "TaktPpSapManhour.Creator"),
        new("zh-HK", "entity.field.pp_sapmanhour.creator", "新建", "Entity", "TaktPpSapManhour.Creator"),

        new("en-US", "entity.field.pp_sapmanhour.d_sap_zpbld_z001", "Factory", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z001"),
        new("ja-JP", "entity.field.pp_sapmanhour.d_sap_zpbld_z001", "工場", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z001"),
        new("zh-CN", "entity.field.pp_sapmanhour.d_sap_zpbld_z001", "工厂", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z001"),
        new("zh-HK", "entity.field.pp_sapmanhour.d_sap_zpbld_z001", "工廠", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z001"),

        new("en-US", "entity.field.pp_sapmanhour.d_sap_zpbld_z002", "Material", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z002"),
        new("ja-JP", "entity.field.pp_sapmanhour.d_sap_zpbld_z002", "品目", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z002"),
        new("zh-CN", "entity.field.pp_sapmanhour.d_sap_zpbld_z002", "物料", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z002"),
        new("zh-HK", "entity.field.pp_sapmanhour.d_sap_zpbld_z002", "物料", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z002"),

        new("en-US", "entity.field.pp_sapmanhour.d_sap_zpbld_z003", "Work Center", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z003"),
        new("ja-JP", "entity.field.pp_sapmanhour.d_sap_zpbld_z003", "作業区", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z003"),
        new("zh-CN", "entity.field.pp_sapmanhour.d_sap_zpbld_z003", "工作中心", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z003"),
        new("zh-HK", "entity.field.pp_sapmanhour.d_sap_zpbld_z003", "工作中心", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z003"),

        new("en-US", "entity.field.pp_sapmanhour.d_sap_zpbld_z004", "Center Text", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z004"),
        new("ja-JP", "entity.field.pp_sapmanhour.d_sap_zpbld_z004", "センターテキスト", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z004"),
        new("zh-CN", "entity.field.pp_sapmanhour.d_sap_zpbld_z004", "中心文本", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z004"),
        new("zh-HK", "entity.field.pp_sapmanhour.d_sap_zpbld_z004", "中心文本", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z004"),

        new("en-US", "entity.field.pp_sapmanhour.d_sap_zpbld_z005", "Standard valueA", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z005"),
        new("ja-JP", "entity.field.pp_sapmanhour.d_sap_zpbld_z005", "基準値A", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z005"),
        new("zh-CN", "entity.field.pp_sapmanhour.d_sap_zpbld_z005", "标准值A", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z005"),
        new("zh-HK", "entity.field.pp_sapmanhour.d_sap_zpbld_z005", "標準值A", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z005"),

        new("en-US", "entity.field.pp_sapmanhour.d_sap_zpbld_z006", "Unit A", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z006"),
        new("ja-JP", "entity.field.pp_sapmanhour.d_sap_zpbld_z006", "単位A", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z006"),
        new("zh-CN", "entity.field.pp_sapmanhour.d_sap_zpbld_z006", "单位A", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z006"),
        new("zh-HK", "entity.field.pp_sapmanhour.d_sap_zpbld_z006", "單位A", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z006"),

        new("en-US", "entity.field.pp_sapmanhour.d_sap_zpbld_z007", "Standard value B", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z007"),
        new("ja-JP", "entity.field.pp_sapmanhour.d_sap_zpbld_z007", "基準値B", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z007"),
        new("zh-CN", "entity.field.pp_sapmanhour.d_sap_zpbld_z007", "标准值B", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z007"),
        new("zh-HK", "entity.field.pp_sapmanhour.d_sap_zpbld_z007", "標準值B", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z007"),

        new("en-US", "entity.field.pp_sapmanhour.d_sap_zpbld_z008", "Unit B", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z008"),
        new("ja-JP", "entity.field.pp_sapmanhour.d_sap_zpbld_z008", "単位B", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z008"),
        new("zh-CN", "entity.field.pp_sapmanhour.d_sap_zpbld_z008", "单位B", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z008"),
        new("zh-HK", "entity.field.pp_sapmanhour.d_sap_zpbld_z008", "單位B", "Entity", "TaktPpSapManhour.D_SAP_ZPBLD_Z008"),

        new("en-US", "entity.field.pp_sapmanhour.guid", "Primary key GUID", "Entity", "TaktPpSapManhour.Guid"),
        new("ja-JP", "entity.field.pp_sapmanhour.guid", "主キーGUID", "Entity", "TaktPpSapManhour.Guid"),
        new("zh-CN", "entity.field.pp_sapmanhour.guid", "主键 GUID", "Entity", "TaktPpSapManhour.Guid"),
        new("zh-HK", "entity.field.pp_sapmanhour.guid", "主鍵 GUID", "Entity", "TaktPpSapManhour.Guid"),

        new("en-US", "entity.field.pp_sapmanhour.isdelete", "Delete Mark", "Entity", "TaktPpSapManhour.IsDelete"),
        new("ja-JP", "entity.field.pp_sapmanhour.isdelete", "削除フラグ", "Entity", "TaktPpSapManhour.IsDelete"),
        new("zh-CN", "entity.field.pp_sapmanhour.isdelete", "删除标记", "Entity", "TaktPpSapManhour.IsDelete"),
        new("zh-HK", "entity.field.pp_sapmanhour.isdelete", "刪除標記", "Entity", "TaktPpSapManhour.IsDelete"),

        new("en-US", "entity.field.pp_sapmanhour.modifier", "Modify", "Entity", "TaktPpSapManhour.Modifier"),
        new("ja-JP", "entity.field.pp_sapmanhour.modifier", "変更", "Entity", "TaktPpSapManhour.Modifier"),
        new("zh-CN", "entity.field.pp_sapmanhour.modifier", "修改", "Entity", "TaktPpSapManhour.Modifier"),
        new("zh-HK", "entity.field.pp_sapmanhour.modifier", "修改", "Entity", "TaktPpSapManhour.Modifier"),

        new("en-US", "entity.field.pp_sapmanhour.modifytime", "Modification date", "Entity", "TaktPpSapManhour.ModifyTime"),
        new("ja-JP", "entity.field.pp_sapmanhour.modifytime", "変更日", "Entity", "TaktPpSapManhour.ModifyTime"),
        new("zh-CN", "entity.field.pp_sapmanhour.modifytime", "修改日期", "Entity", "TaktPpSapManhour.ModifyTime"),
        new("zh-HK", "entity.field.pp_sapmanhour.modifytime", "修改日期", "Entity", "TaktPpSapManhour.ModifyTime"),

        new("en-US", "entity.field.pp_sapmanhour.remark", "Remarks", "Entity", "TaktPpSapManhour.Remark"),
        new("ja-JP", "entity.field.pp_sapmanhour.remark", "備考説明", "Entity", "TaktPpSapManhour.Remark"),
        new("zh-CN", "entity.field.pp_sapmanhour.remark", "备注说明", "Entity", "TaktPpSapManhour.Remark"),
        new("zh-HK", "entity.field.pp_sapmanhour.remark", "備註說明", "Entity", "TaktPpSapManhour.Remark"),

        new("en-US", "entity.field.pp_sapmaterial.createtime", "New date", "Entity", "TaktPpSapMaterial.CreateTime"),
        new("ja-JP", "entity.field.pp_sapmaterial.createtime", "作成日", "Entity", "TaktPpSapMaterial.CreateTime"),
        new("zh-CN", "entity.field.pp_sapmaterial.createtime", "新建日期", "Entity", "TaktPpSapMaterial.CreateTime"),
        new("zh-HK", "entity.field.pp_sapmaterial.createtime", "新建日期", "Entity", "TaktPpSapMaterial.CreateTime"),

        new("en-US", "entity.field.pp_sapmaterial.creator", "New", "Entity", "TaktPpSapMaterial.Creator"),
        new("ja-JP", "entity.field.pp_sapmaterial.creator", "新規作成", "Entity", "TaktPpSapMaterial.Creator"),
        new("zh-CN", "entity.field.pp_sapmaterial.creator", "新建", "Entity", "TaktPpSapMaterial.Creator"),
        new("zh-HK", "entity.field.pp_sapmaterial.creator", "新建", "Entity", "TaktPpSapMaterial.Creator"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z001", "Factory", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z001"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z001", "工場", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z001"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z001", "工厂", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z001"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z001", "工廠", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z001"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z002", "Material code", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z002"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z002", "品目コード", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z002"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z002", "物料编码", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z002"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z002", "物料編碼", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z002"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z003", "Industry areas", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z003"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z003", "産業分野", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z003"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z003", "行业领域", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z003"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z003", "行業領域", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z003"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z004", "Material type", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z004"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z004", "品目タイプ", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z004"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z004", "物料类型", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z004"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z004", "物料類型", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z004"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z005", "Material description", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z005"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z005", "品目テキスト", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z005"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z005", "物料描述", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z005"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z005", "物料描述", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z005"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z006", "Basic Unit", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z006"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z006", "基本単位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z006"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z006", "基本单位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z006"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z006", "基本單位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z006"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z007", "Class", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z007"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z007", "階層", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z007"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z007", "阶层", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z007"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z007", "階層", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z007"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z008", "Material group", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z008"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z008", "品目グループ", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z008"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z008", "物料组", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z008"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z008", "物料組", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z008"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z009", "Purchasing group", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z009"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z009", "購買グループ", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z009"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z009", "采购组", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z009"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z009", "採購組", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z009"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z010", "Procurement type", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z010"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z010", "購買タイプ", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z010"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z010", "采购类型", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z010"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z010", "採購類型", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z010"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z011", "Special Purchase", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z011"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z011", "特殊調達", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z011"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z011", "特殊采购", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z011"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z011", "特殊採購", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z011"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z012", "Bulk materials", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z012"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z012", "ばら積み品目", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z012"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z012", "散装物料", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z012"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z012", "散裝物料", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z012"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z013", "MOQ", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z013"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z013", "最小注文数量", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z013"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z013", "最小起订量", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z013"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z013", "最小起訂量", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z013"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z014", "Basic Unit", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z014"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z014", "基本単位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z014"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z014", "基本单位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z014"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z014", "基本單位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z014"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z015", "Rounding value", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z015"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z015", "四捨五入値", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z015"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z015", "舍入值", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z015"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z015", "舍入值", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z015"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z016", "Basic Unit", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z016"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z016", "基本単位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z016"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z016", "基本单位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z016"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z016", "基本單位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z016"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z017", "Planned delivery days", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z017"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z017", "計画納入日数", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z017"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z017", "计划交货天数", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z017"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z017", "計劃交貨天數", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z017"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z018", "Homemade production days", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z018"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z018", "自社生産日数", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z018"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z018", "自制生产天数", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z018"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z018", "自制生產天數", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z018"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z019", "Inspection to stock", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z019"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z019", "検査後在庫", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z019"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z019", "检验到库存", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z019"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z019", "檢驗到庫存", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z019"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z020", "Profit Center", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z020"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z020", "利益センター", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z020"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z020", "利润中心", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z020"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z020", "利潤中心", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z020"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z021", "Difference Code", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z021"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z021", "差異コード", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z021"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z021", "差异码", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z021"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z021", "差異碼", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z021"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z022", "Batch management", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z022"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z022", "ロット管理", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z022"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z022", "批次管理", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z022"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z022", "批次管理", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z022"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z023", "Manufacturer Material", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z023"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z023", "メーカー品目", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z023"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z023", "制造商物料", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z023"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z023", "製造商物料", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z023"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z024", "Manufacturer", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z024"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z024", "メーカー", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z024"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z024", "制造商", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z024"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z024", "製造商", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z024"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z025", "Evaluation class", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z025"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z025", "評価クラス", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z025"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z025", "评估类", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z025"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z025", "評估類", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z025"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z026", "Moving Price", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z026"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z026", "移動平均価格", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z026"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z026", "移动价格", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z026"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z026", "移動價格", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z026"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z027", "Currency", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z027"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z027", "通貨", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z027"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z027", "币种", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z027"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z027", "幣種", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z027"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z028", "Price Control", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z028"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z028", "価格管理", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z028"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z028", "价格控制", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z028"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z028", "價格控制", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z028"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z029", "Price Unit", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z029"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z029", "価格単位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z029"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z029", "价格单位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z029"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z029", "價格單位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z029"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z030", "Internal production and warehousing", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z030"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z030", "内製保管場所", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z030"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z030", "内部生产仓储", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z030"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z030", "內部生產倉儲", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z030"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z031", "External procurement warehousing", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z031"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z031", "外部調達保管場所", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z031"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z031", "外部采购仓储", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z031"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z031", "外部採購倉儲", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z031"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z032", "Inventory position", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z032"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z032", "保管場所", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z032"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z032", "库存仓位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z032"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z032", "庫存倉位", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z032"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z033", "Inventory", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z033"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z033", "在庫", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z033"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z033", "库存", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z033"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z033", "庫存", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z033"),

        new("en-US", "entity.field.pp_sapmaterial.d_sap_zca1d_z034", "Cross-plant material status", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z034"),
        new("ja-JP", "entity.field.pp_sapmaterial.d_sap_zca1d_z034", "プラント間品目ステータス", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z034"),
        new("zh-CN", "entity.field.pp_sapmaterial.d_sap_zca1d_z034", "跨工厂物料状态", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z034"),
        new("zh-HK", "entity.field.pp_sapmaterial.d_sap_zca1d_z034", "跨工廠物料狀態", "Entity", "TaktPpSapMaterial.D_SAP_ZCA1D_Z034"),

        new("en-US", "entity.field.pp_sapmaterial.guid", "Primary key GUID", "Entity", "TaktPpSapMaterial.Guid"),
        new("ja-JP", "entity.field.pp_sapmaterial.guid", "主キーGUID", "Entity", "TaktPpSapMaterial.Guid"),
        new("zh-CN", "entity.field.pp_sapmaterial.guid", "主键 GUID", "Entity", "TaktPpSapMaterial.Guid"),
        new("zh-HK", "entity.field.pp_sapmaterial.guid", "主鍵 GUID", "Entity", "TaktPpSapMaterial.Guid"),

        new("en-US", "entity.field.pp_sapmaterial.isdelete", "Delete Mark", "Entity", "TaktPpSapMaterial.IsDelete"),
        new("ja-JP", "entity.field.pp_sapmaterial.isdelete", "削除フラグ", "Entity", "TaktPpSapMaterial.IsDelete"),
        new("zh-CN", "entity.field.pp_sapmaterial.isdelete", "删除标记", "Entity", "TaktPpSapMaterial.IsDelete"),
        new("zh-HK", "entity.field.pp_sapmaterial.isdelete", "刪除標記", "Entity", "TaktPpSapMaterial.IsDelete"),

        new("en-US", "entity.field.pp_sapmaterial.modifier", "Modify", "Entity", "TaktPpSapMaterial.Modifier"),
        new("ja-JP", "entity.field.pp_sapmaterial.modifier", "変更", "Entity", "TaktPpSapMaterial.Modifier"),
        new("zh-CN", "entity.field.pp_sapmaterial.modifier", "修改", "Entity", "TaktPpSapMaterial.Modifier"),
        new("zh-HK", "entity.field.pp_sapmaterial.modifier", "修改", "Entity", "TaktPpSapMaterial.Modifier"),

        new("en-US", "entity.field.pp_sapmaterial.modifytime", "Modification date", "Entity", "TaktPpSapMaterial.ModifyTime"),
        new("ja-JP", "entity.field.pp_sapmaterial.modifytime", "変更日", "Entity", "TaktPpSapMaterial.ModifyTime"),
        new("zh-CN", "entity.field.pp_sapmaterial.modifytime", "修改日期", "Entity", "TaktPpSapMaterial.ModifyTime"),
        new("zh-HK", "entity.field.pp_sapmaterial.modifytime", "修改日期", "Entity", "TaktPpSapMaterial.ModifyTime"),

        new("en-US", "entity.field.pp_sapmaterial.remark", "Remarks", "Entity", "TaktPpSapMaterial.Remark"),
        new("ja-JP", "entity.field.pp_sapmaterial.remark", "備考説明", "Entity", "TaktPpSapMaterial.Remark"),
        new("zh-CN", "entity.field.pp_sapmaterial.remark", "备注说明", "Entity", "TaktPpSapMaterial.Remark"),
        new("zh-HK", "entity.field.pp_sapmaterial.remark", "備註說明", "Entity", "TaktPpSapMaterial.Remark"),

        new("en-US", "entity.field.pp_sapmodeldest.createtime", "New date", "Entity", "TaktPpSapModelDest.CreateTime"),
        new("ja-JP", "entity.field.pp_sapmodeldest.createtime", "作成日", "Entity", "TaktPpSapModelDest.CreateTime"),
        new("zh-CN", "entity.field.pp_sapmodeldest.createtime", "新建日期", "Entity", "TaktPpSapModelDest.CreateTime"),
        new("zh-HK", "entity.field.pp_sapmodeldest.createtime", "新建日期", "Entity", "TaktPpSapModelDest.CreateTime"),

        new("en-US", "entity.field.pp_sapmodeldest.creator", "New", "Entity", "TaktPpSapModelDest.Creator"),
        new("ja-JP", "entity.field.pp_sapmodeldest.creator", "新規作成", "Entity", "TaktPpSapModelDest.Creator"),
        new("zh-CN", "entity.field.pp_sapmodeldest.creator", "新建", "Entity", "TaktPpSapModelDest.Creator"),
        new("zh-HK", "entity.field.pp_sapmodeldest.creator", "新建", "Entity", "TaktPpSapModelDest.Creator"),

        new("en-US", "entity.field.pp_sapmodeldest.d_sap_dest_z001", "Material", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z001"),
        new("ja-JP", "entity.field.pp_sapmodeldest.d_sap_dest_z001", "品目", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z001"),
        new("zh-CN", "entity.field.pp_sapmodeldest.d_sap_dest_z001", "物料", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z001"),
        new("zh-HK", "entity.field.pp_sapmodeldest.d_sap_dest_z001", "物料", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z001"),

        new("en-US", "entity.field.pp_sapmodeldest.d_sap_dest_z002", "Model", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z002"),
        new("ja-JP", "entity.field.pp_sapmodeldest.d_sap_dest_z002", "機種", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z002"),
        new("zh-CN", "entity.field.pp_sapmodeldest.d_sap_dest_z002", "机种", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z002"),
        new("zh-HK", "entity.field.pp_sapmodeldest.d_sap_dest_z002", "機種", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z002"),

        new("en-US", "entity.field.pp_sapmodeldest.d_sap_dest_z003", "Shipping destination", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z003"),
        new("ja-JP", "entity.field.pp_sapmodeldest.d_sap_dest_z003", "仕向", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z003"),
        new("zh-CN", "entity.field.pp_sapmodeldest.d_sap_dest_z003", "仕向", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z003"),
        new("zh-HK", "entity.field.pp_sapmodeldest.d_sap_dest_z003", "仕向", "Entity", "TaktPpSapModelDest.D_SAP_DEST_Z003"),

        new("en-US", "entity.field.pp_sapmodeldest.guid", "Primary key GUID", "Entity", "TaktPpSapModelDest.Guid"),
        new("ja-JP", "entity.field.pp_sapmodeldest.guid", "主キーGUID", "Entity", "TaktPpSapModelDest.Guid"),
        new("zh-CN", "entity.field.pp_sapmodeldest.guid", "主键 GUID", "Entity", "TaktPpSapModelDest.Guid"),
        new("zh-HK", "entity.field.pp_sapmodeldest.guid", "主鍵 GUID", "Entity", "TaktPpSapModelDest.Guid"),

        new("en-US", "entity.field.pp_sapmodeldest.isdelete", "Delete Mark", "Entity", "TaktPpSapModelDest.IsDelete"),
        new("ja-JP", "entity.field.pp_sapmodeldest.isdelete", "削除フラグ", "Entity", "TaktPpSapModelDest.IsDelete"),
        new("zh-CN", "entity.field.pp_sapmodeldest.isdelete", "删除标记", "Entity", "TaktPpSapModelDest.IsDelete"),
        new("zh-HK", "entity.field.pp_sapmodeldest.isdelete", "刪除標記", "Entity", "TaktPpSapModelDest.IsDelete"),

        new("en-US", "entity.field.pp_sapmodeldest.modifier", "Modify", "Entity", "TaktPpSapModelDest.Modifier"),
        new("ja-JP", "entity.field.pp_sapmodeldest.modifier", "変更", "Entity", "TaktPpSapModelDest.Modifier"),
        new("zh-CN", "entity.field.pp_sapmodeldest.modifier", "修改", "Entity", "TaktPpSapModelDest.Modifier"),
        new("zh-HK", "entity.field.pp_sapmodeldest.modifier", "修改", "Entity", "TaktPpSapModelDest.Modifier"),

        new("en-US", "entity.field.pp_sapmodeldest.modifytime", "Modification date", "Entity", "TaktPpSapModelDest.ModifyTime"),
        new("ja-JP", "entity.field.pp_sapmodeldest.modifytime", "変更日", "Entity", "TaktPpSapModelDest.ModifyTime"),
        new("zh-CN", "entity.field.pp_sapmodeldest.modifytime", "修改日期", "Entity", "TaktPpSapModelDest.ModifyTime"),
        new("zh-HK", "entity.field.pp_sapmodeldest.modifytime", "修改日期", "Entity", "TaktPpSapModelDest.ModifyTime"),

        new("en-US", "entity.field.pp_sapmodeldest.remark", "Remarks", "Entity", "TaktPpSapModelDest.Remark"),
        new("ja-JP", "entity.field.pp_sapmodeldest.remark", "備考説明", "Entity", "TaktPpSapModelDest.Remark"),
        new("zh-CN", "entity.field.pp_sapmodeldest.remark", "备注说明", "Entity", "TaktPpSapModelDest.Remark"),
        new("zh-HK", "entity.field.pp_sapmodeldest.remark", "備註說明", "Entity", "TaktPpSapModelDest.Remark"),

        new("en-US", "entity.field.pp_saporders.createtime", "New date", "Entity", "TaktPpSapOrders.CreateTime"),
        new("ja-JP", "entity.field.pp_saporders.createtime", "作成日", "Entity", "TaktPpSapOrders.CreateTime"),
        new("zh-CN", "entity.field.pp_saporders.createtime", "新建日期", "Entity", "TaktPpSapOrders.CreateTime"),
        new("zh-HK", "entity.field.pp_saporders.createtime", "新建日期", "Entity", "TaktPpSapOrders.CreateTime"),

        new("en-US", "entity.field.pp_saporders.creator", "New", "Entity", "TaktPpSapOrders.Creator"),
        new("ja-JP", "entity.field.pp_saporders.creator", "新規作成", "Entity", "TaktPpSapOrders.Creator"),
        new("zh-CN", "entity.field.pp_saporders.creator", "新建", "Entity", "TaktPpSapOrders.Creator"),
        new("zh-HK", "entity.field.pp_saporders.creator", "新建", "Entity", "TaktPpSapOrders.Creator"),

        new("en-US", "entity.field.pp_saporders.d_sap_coois_c001", "Factory", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C001"),
        new("ja-JP", "entity.field.pp_saporders.d_sap_coois_c001", "工場", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C001"),
        new("zh-CN", "entity.field.pp_saporders.d_sap_coois_c001", "工厂", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C001"),
        new("zh-HK", "entity.field.pp_saporders.d_sap_coois_c001", "工廠", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C001"),

        new("en-US", "entity.field.pp_saporders.d_sap_coois_c002", "Work Order", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C002"),
        new("ja-JP", "entity.field.pp_saporders.d_sap_coois_c002", "作業指図", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C002"),
        new("zh-CN", "entity.field.pp_saporders.d_sap_coois_c002", "工单", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C002"),
        new("zh-HK", "entity.field.pp_saporders.d_sap_coois_c002", "工單", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C002"),

        new("en-US", "entity.field.pp_saporders.d_sap_coois_c003", "Material", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C003"),
        new("ja-JP", "entity.field.pp_saporders.d_sap_coois_c003", "品目", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C003"),
        new("zh-CN", "entity.field.pp_saporders.d_sap_coois_c003", "物料", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C003"),
        new("zh-HK", "entity.field.pp_saporders.d_sap_coois_c003", "物料", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C003"),

        new("en-US", "entity.field.pp_saporders.d_sap_coois_c004", "Batch", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C004"),
        new("ja-JP", "entity.field.pp_saporders.d_sap_coois_c004", "ロット", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C004"),
        new("zh-CN", "entity.field.pp_saporders.d_sap_coois_c004", "批次", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C004"),
        new("zh-HK", "entity.field.pp_saporders.d_sap_coois_c004", "批次", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C004"),

        new("en-US", "entity.field.pp_saporders.d_sap_coois_c005", "Quantity", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C005"),
        new("ja-JP", "entity.field.pp_saporders.d_sap_coois_c005", "数量", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C005"),
        new("zh-CN", "entity.field.pp_saporders.d_sap_coois_c005", "数量", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C005"),
        new("zh-HK", "entity.field.pp_saporders.d_sap_coois_c005", "數量", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C005"),

        new("en-US", "entity.field.pp_saporders.d_sap_coois_c006", "Production", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C006"),
        new("ja-JP", "entity.field.pp_saporders.d_sap_coois_c006", "生産", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C006"),
        new("zh-CN", "entity.field.pp_saporders.d_sap_coois_c006", "生产", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C006"),
        new("zh-HK", "entity.field.pp_saporders.d_sap_coois_c006", "生產", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C006"),

        new("en-US", "entity.field.pp_saporders.d_sap_coois_c007", "Date", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C007"),
        new("ja-JP", "entity.field.pp_saporders.d_sap_coois_c007", "日付", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C007"),
        new("zh-CN", "entity.field.pp_saporders.d_sap_coois_c007", "日期", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C007"),
        new("zh-HK", "entity.field.pp_saporders.d_sap_coois_c007", "日期", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C007"),

        new("en-US", "entity.field.pp_saporders.d_sap_coois_c008", "Good luck", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C008"),
        new("ja-JP", "entity.field.pp_saporders.d_sap_coois_c008", "手順", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C008"),
        new("zh-CN", "entity.field.pp_saporders.d_sap_coois_c008", "手顺", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C008"),
        new("zh-HK", "entity.field.pp_saporders.d_sap_coois_c008", "手順", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C008"),

        new("en-US", "entity.field.pp_saporders.d_sap_coois_c009", "Category", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C009"),
        new("ja-JP", "entity.field.pp_saporders.d_sap_coois_c009", "区分", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C009"),
        new("zh-CN", "entity.field.pp_saporders.d_sap_coois_c009", "类别", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C009"),
        new("zh-HK", "entity.field.pp_saporders.d_sap_coois_c009", "類別", "Entity", "TaktPpSapOrders.D_SAP_COOIS_C009"),

        new("en-US", "entity.field.pp_saporders.guid", "Primary key GUID", "Entity", "TaktPpSapOrders.Guid"),
        new("ja-JP", "entity.field.pp_saporders.guid", "主キーGUID", "Entity", "TaktPpSapOrders.Guid"),
        new("zh-CN", "entity.field.pp_saporders.guid", "主键 GUID", "Entity", "TaktPpSapOrders.Guid"),
        new("zh-HK", "entity.field.pp_saporders.guid", "主鍵 GUID", "Entity", "TaktPpSapOrders.Guid"),

        new("en-US", "entity.field.pp_saporders.isdelete", "Delete Mark", "Entity", "TaktPpSapOrders.IsDelete"),
        new("ja-JP", "entity.field.pp_saporders.isdelete", "削除フラグ", "Entity", "TaktPpSapOrders.IsDelete"),
        new("zh-CN", "entity.field.pp_saporders.isdelete", "删除标记", "Entity", "TaktPpSapOrders.IsDelete"),
        new("zh-HK", "entity.field.pp_saporders.isdelete", "刪除標記", "Entity", "TaktPpSapOrders.IsDelete"),

        new("en-US", "entity.field.pp_saporders.modifier", "Modify", "Entity", "TaktPpSapOrders.Modifier"),
        new("ja-JP", "entity.field.pp_saporders.modifier", "変更", "Entity", "TaktPpSapOrders.Modifier"),
        new("zh-CN", "entity.field.pp_saporders.modifier", "修改", "Entity", "TaktPpSapOrders.Modifier"),
        new("zh-HK", "entity.field.pp_saporders.modifier", "修改", "Entity", "TaktPpSapOrders.Modifier"),

        new("en-US", "entity.field.pp_saporders.modifytime", "Modification date", "Entity", "TaktPpSapOrders.ModifyTime"),
        new("ja-JP", "entity.field.pp_saporders.modifytime", "変更日", "Entity", "TaktPpSapOrders.ModifyTime"),
        new("zh-CN", "entity.field.pp_saporders.modifytime", "修改日期", "Entity", "TaktPpSapOrders.ModifyTime"),
        new("zh-HK", "entity.field.pp_saporders.modifytime", "修改日期", "Entity", "TaktPpSapOrders.ModifyTime"),

        new("en-US", "entity.field.pp_saporders.remark", "Remarks", "Entity", "TaktPpSapOrders.Remark"),
        new("ja-JP", "entity.field.pp_saporders.remark", "備考説明", "Entity", "TaktPpSapOrders.Remark"),
        new("zh-CN", "entity.field.pp_saporders.remark", "备注说明", "Entity", "TaktPpSapOrders.Remark"),
        new("zh-HK", "entity.field.pp_saporders.remark", "備註說明", "Entity", "TaktPpSapOrders.Remark"),

        new("en-US", "entity.field.pp_saporderserial.createtime", "New date", "Entity", "TaktPpSapOrderSerial.CreateTime"),
        new("ja-JP", "entity.field.pp_saporderserial.createtime", "作成日", "Entity", "TaktPpSapOrderSerial.CreateTime"),
        new("zh-CN", "entity.field.pp_saporderserial.createtime", "新建日期", "Entity", "TaktPpSapOrderSerial.CreateTime"),
        new("zh-HK", "entity.field.pp_saporderserial.createtime", "新建日期", "Entity", "TaktPpSapOrderSerial.CreateTime"),

        new("en-US", "entity.field.pp_saporderserial.creator", "New", "Entity", "TaktPpSapOrderSerial.Creator"),
        new("ja-JP", "entity.field.pp_saporderserial.creator", "新規作成", "Entity", "TaktPpSapOrderSerial.Creator"),
        new("zh-CN", "entity.field.pp_saporderserial.creator", "新建", "Entity", "TaktPpSapOrderSerial.Creator"),
        new("zh-HK", "entity.field.pp_saporderserial.creator", "新建", "Entity", "TaktPpSapOrderSerial.Creator"),

        new("en-US", "entity.field.pp_saporderserial.d_sap_ser05_c001", "Factory", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C001"),
        new("ja-JP", "entity.field.pp_saporderserial.d_sap_ser05_c001", "工場", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C001"),
        new("zh-CN", "entity.field.pp_saporderserial.d_sap_ser05_c001", "工厂", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C001"),
        new("zh-HK", "entity.field.pp_saporderserial.d_sap_ser05_c001", "工廠", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C001"),

        new("en-US", "entity.field.pp_saporderserial.d_sap_ser05_c002", "Work Order", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C002"),
        new("ja-JP", "entity.field.pp_saporderserial.d_sap_ser05_c002", "作業指図", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C002"),
        new("zh-CN", "entity.field.pp_saporderserial.d_sap_ser05_c002", "工单", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C002"),
        new("zh-HK", "entity.field.pp_saporderserial.d_sap_ser05_c002", "工單", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C002"),

        new("en-US", "entity.field.pp_saporderserial.d_sap_ser05_c003", "Material", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C003"),
        new("ja-JP", "entity.field.pp_saporderserial.d_sap_ser05_c003", "品目", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C003"),
        new("zh-CN", "entity.field.pp_saporderserial.d_sap_ser05_c003", "物料", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C003"),
        new("zh-HK", "entity.field.pp_saporderserial.d_sap_ser05_c003", "物料", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C003"),

        new("en-US", "entity.field.pp_saporderserial.d_sap_ser05_c004", "Serial Number", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C004"),
        new("ja-JP", "entity.field.pp_saporderserial.d_sap_ser05_c004", "シリアル番号", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C004"),
        new("zh-CN", "entity.field.pp_saporderserial.d_sap_ser05_c004", "序列号", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C004"),
        new("zh-HK", "entity.field.pp_saporderserial.d_sap_ser05_c004", "序列號", "Entity", "TaktPpSapOrderSerial.D_SAP_SER05_C004"),

        new("en-US", "entity.field.pp_saporderserial.guid", "Primary key GUID", "Entity", "TaktPpSapOrderSerial.Guid"),
        new("ja-JP", "entity.field.pp_saporderserial.guid", "主キーGUID", "Entity", "TaktPpSapOrderSerial.Guid"),
        new("zh-CN", "entity.field.pp_saporderserial.guid", "主键 GUID", "Entity", "TaktPpSapOrderSerial.Guid"),
        new("zh-HK", "entity.field.pp_saporderserial.guid", "主鍵 GUID", "Entity", "TaktPpSapOrderSerial.Guid"),

        new("en-US", "entity.field.pp_saporderserial.isdelete", "Delete Mark", "Entity", "TaktPpSapOrderSerial.IsDelete"),
        new("ja-JP", "entity.field.pp_saporderserial.isdelete", "削除フラグ", "Entity", "TaktPpSapOrderSerial.IsDelete"),
        new("zh-CN", "entity.field.pp_saporderserial.isdelete", "删除标记", "Entity", "TaktPpSapOrderSerial.IsDelete"),
        new("zh-HK", "entity.field.pp_saporderserial.isdelete", "刪除標記", "Entity", "TaktPpSapOrderSerial.IsDelete"),

        new("en-US", "entity.field.pp_saporderserial.modifier", "Modify", "Entity", "TaktPpSapOrderSerial.Modifier"),
        new("ja-JP", "entity.field.pp_saporderserial.modifier", "変更", "Entity", "TaktPpSapOrderSerial.Modifier"),
        new("zh-CN", "entity.field.pp_saporderserial.modifier", "修改", "Entity", "TaktPpSapOrderSerial.Modifier"),
        new("zh-HK", "entity.field.pp_saporderserial.modifier", "修改", "Entity", "TaktPpSapOrderSerial.Modifier"),

        new("en-US", "entity.field.pp_saporderserial.modifytime", "Modification date", "Entity", "TaktPpSapOrderSerial.ModifyTime"),
        new("ja-JP", "entity.field.pp_saporderserial.modifytime", "変更日", "Entity", "TaktPpSapOrderSerial.ModifyTime"),
        new("zh-CN", "entity.field.pp_saporderserial.modifytime", "修改日期", "Entity", "TaktPpSapOrderSerial.ModifyTime"),
        new("zh-HK", "entity.field.pp_saporderserial.modifytime", "修改日期", "Entity", "TaktPpSapOrderSerial.ModifyTime"),

        new("en-US", "entity.field.pp_saporderserial.remark", "Remarks", "Entity", "TaktPpSapOrderSerial.Remark"),
        new("ja-JP", "entity.field.pp_saporderserial.remark", "備考説明", "Entity", "TaktPpSapOrderSerial.Remark"),
        new("zh-CN", "entity.field.pp_saporderserial.remark", "备注说明", "Entity", "TaktPpSapOrderSerial.Remark"),
        new("zh-HK", "entity.field.pp_saporderserial.remark", "備註說明", "Entity", "TaktPpSapOrderSerial.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.backupfilename", "Backup file name", "Entity", "TaktMesAccdbFileLog.BackupFileName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.backupfilename", "バックアップファイル名", "Entity", "TaktMesAccdbFileLog.BackupFileName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.backupfilename", "备份文件名", "Entity", "TaktMesAccdbFileLog.BackupFileName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.backupfilename", "備份檔案名", "Entity", "TaktMesAccdbFileLog.BackupFileName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.backuppath", "Backup path", "Entity", "TaktMesAccdbFileLog.BackupPath"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.backuppath", "バックアップパス", "Entity", "TaktMesAccdbFileLog.BackupPath"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.backuppath", "备份路径", "Entity", "TaktMesAccdbFileLog.BackupPath"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.backuppath", "備份路徑", "Entity", "TaktMesAccdbFileLog.BackupPath"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.createdat", "Creation Time", "Entity", "TaktMesAccdbFileLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.createdat", "作成時間", "Entity", "TaktMesAccdbFileLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.createdat", "创建时间", "Entity", "TaktMesAccdbFileLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.createdat", "建立時間", "Entity", "TaktMesAccdbFileLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.createdby", "Creator", "Entity", "TaktMesAccdbFileLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.createdby", "作成者", "Entity", "TaktMesAccdbFileLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.createdby", "创建人", "Entity", "TaktMesAccdbFileLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.createdby", "建立人", "Entity", "TaktMesAccdbFileLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.createdipaddr", "Created IP", "Entity", "TaktMesAccdbFileLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.createdipaddr", "作成IP", "Entity", "TaktMesAccdbFileLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.createdipaddr", "创建 IP", "Entity", "TaktMesAccdbFileLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.createdipaddr", "建立 IP", "Entity", "TaktMesAccdbFileLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.deletedat", "Delete time", "Entity", "TaktMesAccdbFileLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.deletedat", "削除日時", "Entity", "TaktMesAccdbFileLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.deletedat", "删除时间", "Entity", "TaktMesAccdbFileLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.deletedat", "刪除時間", "Entity", "TaktMesAccdbFileLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.deletedby", "Deleted by", "Entity", "TaktMesAccdbFileLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.deletedby", "削除者", "Entity", "TaktMesAccdbFileLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.deletedby", "删除人", "Entity", "TaktMesAccdbFileLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.deletedby", "刪除人", "Entity", "TaktMesAccdbFileLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.deletedipaddr", "Delete IP", "Entity", "TaktMesAccdbFileLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.deletedipaddr", "IPを削除する", "Entity", "TaktMesAccdbFileLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.deletedipaddr", "删除IP", "Entity", "TaktMesAccdbFileLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.deletedipaddr", "刪除IP", "Entity", "TaktMesAccdbFileLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.elapsedms", "Elapsed milliseconds", "Entity", "TaktMesAccdbFileLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktMesAccdbFileLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.elapsedms", "耗时毫秒", "Entity", "TaktMesAccdbFileLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.elapsedms", "耗時毫秒", "Entity", "TaktMesAccdbFileLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.extfield", "Extra field", "Entity", "TaktMesAccdbFileLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.extfield", "拡張フィールド", "Entity", "TaktMesAccdbFileLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.extfield", "扩展字段", "Entity", "TaktMesAccdbFileLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.extfield", "擴展欄位", "Entity", "TaktMesAccdbFileLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.id", "Primary key ID", "Entity", "TaktMesAccdbFileLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.id", "主キーID", "Entity", "TaktMesAccdbFileLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.id", "主键 Id", "Entity", "TaktMesAccdbFileLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.id", "主鍵 Id", "Entity", "TaktMesAccdbFileLog.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.inserted", "Number of new rows", "Entity", "TaktMesAccdbFileLog.Inserted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.inserted", "行数を追加", "Entity", "TaktMesAccdbFileLog.Inserted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.inserted", "新增行数", "Entity", "TaktMesAccdbFileLog.Inserted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.inserted", "新增行數", "Entity", "TaktMesAccdbFileLog.Inserted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.isdeleted", "Deleted", "Entity", "TaktMesAccdbFileLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.isdeleted", "削除済み", "Entity", "TaktMesAccdbFileLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.isdeleted", "是否删除", "Entity", "TaktMesAccdbFileLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.isdeleted", "是否刪除", "Entity", "TaktMesAccdbFileLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.message", "Process messages", "Entity", "TaktMesAccdbFileLog.Message"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.message", "プロセスメッセージ", "Entity", "TaktMesAccdbFileLog.Message"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.message", "处理消息", "Entity", "TaktMesAccdbFileLog.Message"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.message", "處理消息", "Entity", "TaktMesAccdbFileLog.Message"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.operstatus", "Operating Status", "Entity", "TaktMesAccdbFileLog.OperStatus"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.operstatus", "操作状態", "Entity", "TaktMesAccdbFileLog.OperStatus"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.operstatus", "操作状态", "Entity", "TaktMesAccdbFileLog.OperStatus"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.operstatus", "操作狀態", "Entity", "TaktMesAccdbFileLog.OperStatus"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.remark", "Remark", "Entity", "TaktMesAccdbFileLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.remark", "備考", "Entity", "TaktMesAccdbFileLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.remark", "备注", "Entity", "TaktMesAccdbFileLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.remark", "備註", "Entity", "TaktMesAccdbFileLog.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.remotefilename", "Remote File Name", "Entity", "TaktMesAccdbFileLog.RemoteFileName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.remotefilename", "リモートファイル名", "Entity", "TaktMesAccdbFileLog.RemoteFileName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.remotefilename", "远程文件名", "Entity", "TaktMesAccdbFileLog.RemoteFileName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.remotefilename", "遠端檔案名", "Entity", "TaktMesAccdbFileLog.RemoteFileName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.rowcount", "Number of lines", "Entity", "TaktMesAccdbFileLog.RowCount"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.rowcount", "行数", "Entity", "TaktMesAccdbFileLog.RowCount"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.rowcount", "行数", "Entity", "TaktMesAccdbFileLog.RowCount"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.rowcount", "行數", "Entity", "TaktMesAccdbFileLog.RowCount"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.targettable", "Target Table", "Entity", "TaktMesAccdbFileLog.TargetTable"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.targettable", "対象テーブル", "Entity", "TaktMesAccdbFileLog.TargetTable"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.targettable", "目标表", "Entity", "TaktMesAccdbFileLog.TargetTable"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.targettable", "目標表", "Entity", "TaktMesAccdbFileLog.TargetTable"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.updated", "Update row count", "Entity", "TaktMesAccdbFileLog.Updated"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.updated", "行数を更新する", "Entity", "TaktMesAccdbFileLog.Updated"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.updated", "更新行数", "Entity", "TaktMesAccdbFileLog.Updated"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.updated", "更新行數", "Entity", "TaktMesAccdbFileLog.Updated"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.updatedat", "Update time", "Entity", "TaktMesAccdbFileLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.updatedat", "更新時間", "Entity", "TaktMesAccdbFileLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.updatedat", "更新时间", "Entity", "TaktMesAccdbFileLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.updatedat", "更新時間", "Entity", "TaktMesAccdbFileLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.updatedby", "Updater", "Entity", "TaktMesAccdbFileLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.updatedby", "更新者", "Entity", "TaktMesAccdbFileLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.updatedby", "更新人", "Entity", "TaktMesAccdbFileLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.updatedby", "更新人", "Entity", "TaktMesAccdbFileLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_filelog.updatedipaddr", "Update IP", "Entity", "TaktMesAccdbFileLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_filelog.updatedipaddr", "IPの更新", "Entity", "TaktMesAccdbFileLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_filelog.updatedipaddr", "更新IP", "Entity", "TaktMesAccdbFileLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_filelog.updatedipaddr", "更新IP", "Entity", "TaktMesAccdbFileLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.createdat", "Creation Time", "Entity", "TaktAccdbCulture.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.createdat", "作成時間", "Entity", "TaktAccdbCulture.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.createdat", "创建时间", "Entity", "TaktAccdbCulture.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.createdat", "建立時間", "Entity", "TaktAccdbCulture.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.createdby", "Creator", "Entity", "TaktAccdbCulture.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.createdby", "作成者", "Entity", "TaktAccdbCulture.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.createdby", "创建人", "Entity", "TaktAccdbCulture.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.createdby", "建立人", "Entity", "TaktAccdbCulture.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.createdipaddr", "Created IP", "Entity", "TaktAccdbCulture.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.createdipaddr", "作成IP", "Entity", "TaktAccdbCulture.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.createdipaddr", "创建 IP", "Entity", "TaktAccdbCulture.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.createdipaddr", "建立 IP", "Entity", "TaktAccdbCulture.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.deletedat", "Delete time", "Entity", "TaktAccdbCulture.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.deletedat", "削除日時", "Entity", "TaktAccdbCulture.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.deletedat", "删除时间", "Entity", "TaktAccdbCulture.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.deletedat", "刪除時間", "Entity", "TaktAccdbCulture.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.deletedby", "Deleted by", "Entity", "TaktAccdbCulture.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.deletedby", "削除者", "Entity", "TaktAccdbCulture.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.deletedby", "删除人", "Entity", "TaktAccdbCulture.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.deletedby", "刪除人", "Entity", "TaktAccdbCulture.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.deletedipaddr", "Delete IP", "Entity", "TaktAccdbCulture.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbCulture.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.deletedipaddr", "删除IP", "Entity", "TaktAccdbCulture.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.deletedipaddr", "刪除IP", "Entity", "TaktAccdbCulture.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.extfield", "Extra field", "Entity", "TaktAccdbCulture.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.extfield", "拡張フィールド", "Entity", "TaktAccdbCulture.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.extfield", "扩展字段", "Entity", "TaktAccdbCulture.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.extfield", "擴展欄位", "Entity", "TaktAccdbCulture.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.id", "Primary key ID", "Entity", "TaktAccdbCulture.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.id", "主キーID", "Entity", "TaktAccdbCulture.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.id", "主键 Id", "Entity", "TaktAccdbCulture.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.id", "主鍵 Id", "Entity", "TaktAccdbCulture.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.isbuiltin", "Built-in", "Entity", "TaktAccdbCulture.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.isbuiltin", "組み込みかどうか", "Entity", "TaktAccdbCulture.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.isbuiltin", "是否内置", "Entity", "TaktAccdbCulture.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.isbuiltin", "是否內置", "Entity", "TaktAccdbCulture.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.isdefault", "Default", "Entity", "TaktAccdbCulture.IsDefault"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.isdefault", "既定かどうか", "Entity", "TaktAccdbCulture.IsDefault"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.isdefault", "是否默认", "Entity", "TaktAccdbCulture.IsDefault"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.isdefault", "是否預設", "Entity", "TaktAccdbCulture.IsDefault"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.isdeleted", "Deleted", "Entity", "TaktAccdbCulture.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.isdeleted", "削除済み", "Entity", "TaktAccdbCulture.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.isdeleted", "是否删除", "Entity", "TaktAccdbCulture.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.isdeleted", "是否刪除", "Entity", "TaktAccdbCulture.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.isenabled", "Enabled", "Entity", "TaktAccdbCulture.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.isenabled", "有効かどうか", "Entity", "TaktAccdbCulture.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.isenabled", "是否启用", "Entity", "TaktAccdbCulture.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.isenabled", "是否啟用", "Entity", "TaktAccdbCulture.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.culturecode", "Culture Code", "Entity", "TaktAccdbCulture.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.culturecode", "言語コード", "Entity", "TaktAccdbCulture.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.culturecode", "语言代码", "Entity", "TaktAccdbCulture.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.culturecode", "語言代碼", "Entity", "TaktAccdbCulture.CultureCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.cultureicon", "Culture Icon", "Entity", "TaktAccdbCulture.CultureIcon"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.cultureicon", "言語アイコン", "Entity", "TaktAccdbCulture.CultureIcon"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.cultureicon", "语言图标", "Entity", "TaktAccdbCulture.CultureIcon"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.cultureicon", "語言圖示", "Entity", "TaktAccdbCulture.CultureIcon"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.dateformat", "Date format", "Entity", "TaktAccdbCulture.DateFormat"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.dateformat", "日付形式", "Entity", "TaktAccdbCulture.DateFormat"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.dateformat", "日期格式", "Entity", "TaktAccdbCulture.DateFormat"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.dateformat", "日期格式", "Entity", "TaktAccdbCulture.DateFormat"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.currencycode", "Currency", "Entity", "TaktAccdbCulture.CurrencyCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.currencycode", "通貨", "Entity", "TaktAccdbCulture.CurrencyCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.currencycode", "货币", "Entity", "TaktAccdbCulture.CurrencyCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.currencycode", "貨幣", "Entity", "TaktAccdbCulture.CurrencyCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.calendar", "Calendar", "Entity", "TaktAccdbCulture.Calendar"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.calendar", "暦法", "Entity", "TaktAccdbCulture.Calendar"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.calendar", "历法", "Entity", "TaktAccdbCulture.Calendar"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.calendar", "曆法", "Entity", "TaktAccdbCulture.Calendar"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.culturename", "Culture name", "Entity", "TaktAccdbCulture.CultureName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.culturename", "言語名", "Entity", "TaktAccdbCulture.CultureName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.culturename", "语言名称", "Entity", "TaktAccdbCulture.CultureName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.culturename", "語言名稱", "Entity", "TaktAccdbCulture.CultureName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.nativename", "Local name", "Entity", "TaktAccdbCulture.NativeName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.nativename", "ローカル名", "Entity", "TaktAccdbCulture.NativeName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.nativename", "本地名称", "Entity", "TaktAccdbCulture.NativeName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.nativename", "本地名稱", "Entity", "TaktAccdbCulture.NativeName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.remark", "Remark", "Entity", "TaktAccdbCulture.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.remark", "備考", "Entity", "TaktAccdbCulture.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.remark", "备注", "Entity", "TaktAccdbCulture.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.remark", "備註", "Entity", "TaktAccdbCulture.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.sortorder", "Sort order", "Entity", "TaktAccdbCulture.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.sortorder", "並び順", "Entity", "TaktAccdbCulture.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.sortorder", "排序号", "Entity", "TaktAccdbCulture.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.sortorder", "排序號", "Entity", "TaktAccdbCulture.SortOrder"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.updatedat", "Update time", "Entity", "TaktAccdbCulture.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.updatedat", "更新時間", "Entity", "TaktAccdbCulture.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.updatedat", "更新时间", "Entity", "TaktAccdbCulture.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.updatedat", "更新時間", "Entity", "TaktAccdbCulture.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.updatedby", "Updater", "Entity", "TaktAccdbCulture.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.updatedby", "更新者", "Entity", "TaktAccdbCulture.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.updatedby", "更新人", "Entity", "TaktAccdbCulture.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.updatedby", "更新人", "Entity", "TaktAccdbCulture.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_culture.updatedipaddr", "Update IP", "Entity", "TaktAccdbCulture.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_culture.updatedipaddr", "IPの更新", "Entity", "TaktAccdbCulture.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_culture.updatedipaddr", "更新IP", "Entity", "TaktAccdbCulture.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_culture.updatedipaddr", "更新IP", "Entity", "TaktAccdbCulture.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.cpuid", "CPUID", "Entity", "TaktAccdbOperLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.cpuid", "CPUID", "Entity", "TaktAccdbOperLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.cpuid", "CPUID", "Entity", "TaktAccdbOperLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.cpuid", "CPUID", "Entity", "TaktAccdbOperLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.createdat", "Creation Time", "Entity", "TaktAccdbOperLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.createdat", "作成時間", "Entity", "TaktAccdbOperLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.createdat", "创建时间", "Entity", "TaktAccdbOperLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.createdat", "建立時間", "Entity", "TaktAccdbOperLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.createdby", "Creator", "Entity", "TaktAccdbOperLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.createdby", "作成者", "Entity", "TaktAccdbOperLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.createdby", "创建人", "Entity", "TaktAccdbOperLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.createdby", "建立人", "Entity", "TaktAccdbOperLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.createdipaddr", "Created IP", "Entity", "TaktAccdbOperLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.createdipaddr", "作成IP", "Entity", "TaktAccdbOperLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.createdipaddr", "创建 IP", "Entity", "TaktAccdbOperLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.createdipaddr", "建立 IP", "Entity", "TaktAccdbOperLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.deletedat", "Delete time", "Entity", "TaktAccdbOperLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.deletedat", "削除日時", "Entity", "TaktAccdbOperLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.deletedat", "删除时间", "Entity", "TaktAccdbOperLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.deletedat", "刪除時間", "Entity", "TaktAccdbOperLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.deletedby", "Deleted by", "Entity", "TaktAccdbOperLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.deletedby", "削除者", "Entity", "TaktAccdbOperLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.deletedby", "删除人", "Entity", "TaktAccdbOperLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.deletedby", "刪除人", "Entity", "TaktAccdbOperLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.deletedipaddr", "Delete IP", "Entity", "TaktAccdbOperLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbOperLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.deletedipaddr", "删除IP", "Entity", "TaktAccdbOperLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.deletedipaddr", "刪除IP", "Entity", "TaktAccdbOperLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktAccdbOperLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktAccdbOperLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.elapsedms", "耗时毫秒", "Entity", "TaktAccdbOperLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.elapsedms", "耗時毫秒", "Entity", "TaktAccdbOperLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.errormsg", "Error Message", "Entity", "TaktAccdbOperLog.ErrorMsg"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.errormsg", "エラーメッセージ", "Entity", "TaktAccdbOperLog.ErrorMsg"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.errormsg", "错误消息", "Entity", "TaktAccdbOperLog.ErrorMsg"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.errormsg", "錯誤消息", "Entity", "TaktAccdbOperLog.ErrorMsg"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.extfield", "Extra field", "Entity", "TaktAccdbOperLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.extfield", "拡張フィールド", "Entity", "TaktAccdbOperLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.extfield", "扩展字段", "Entity", "TaktAccdbOperLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.extfield", "擴展欄位", "Entity", "TaktAccdbOperLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.id", "Primary key ID", "Entity", "TaktAccdbOperLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.id", "主キーID", "Entity", "TaktAccdbOperLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.id", "主键 Id", "Entity", "TaktAccdbOperLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.id", "主鍵 Id", "Entity", "TaktAccdbOperLog.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.isdeleted", "Deleted", "Entity", "TaktAccdbOperLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.isdeleted", "削除済み", "Entity", "TaktAccdbOperLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.isdeleted", "是否删除", "Entity", "TaktAccdbOperLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.isdeleted", "是否刪除", "Entity", "TaktAccdbOperLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.jsonresult", "Return results", "Entity", "TaktAccdbOperLog.JsonResult"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.jsonresult", "結果を返す", "Entity", "TaktAccdbOperLog.JsonResult"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.jsonresult", "返回结果", "Entity", "TaktAccdbOperLog.JsonResult"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.jsonresult", "返回結果", "Entity", "TaktAccdbOperLog.JsonResult"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.machinename", "Machine name", "Entity", "TaktAccdbOperLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.machinename", "マシン名", "Entity", "TaktAccdbOperLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.machinename", "机器名", "Entity", "TaktAccdbOperLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.machinename", "機器名", "Entity", "TaktAccdbOperLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.opermethod", "How to operate", "Entity", "TaktAccdbOperLog.OperMethod"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.opermethod", "操作方法", "Entity", "TaktAccdbOperLog.OperMethod"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.opermethod", "操作方法", "Entity", "TaktAccdbOperLog.OperMethod"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.opermethod", "操作方法", "Entity", "TaktAccdbOperLog.OperMethod"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.operstatus", "Operating Status", "Entity", "TaktAccdbOperLog.OperStatus"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.operstatus", "操作状態", "Entity", "TaktAccdbOperLog.OperStatus"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.operstatus", "操作状态", "Entity", "TaktAccdbOperLog.OperStatus"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.operstatus", "操作狀態", "Entity", "TaktAccdbOperLog.OperStatus"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.opertype", "Operation type", "Entity", "TaktAccdbOperLog.OperType"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.opertype", "操作タイプ", "Entity", "TaktAccdbOperLog.OperType"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.opertype", "操作类型", "Entity", "TaktAccdbOperLog.OperType"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.opertype", "操作類型", "Entity", "TaktAccdbOperLog.OperType"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.osuiculture", "Culture", "Entity", "TaktAccdbOperLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.osuiculture", "言語", "Entity", "TaktAccdbOperLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.osuiculture", "语言", "Entity", "TaktAccdbOperLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.osuiculture", "語言", "Entity", "TaktAccdbOperLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.remark", "Remark", "Entity", "TaktAccdbOperLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.remark", "備考", "Entity", "TaktAccdbOperLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.remark", "备注", "Entity", "TaktAccdbOperLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.remark", "備註", "Entity", "TaktAccdbOperLog.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.requestparam", "Request parameters", "Entity", "TaktAccdbOperLog.RequestParam"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.requestparam", "リクエストパラメータ", "Entity", "TaktAccdbOperLog.RequestParam"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.requestparam", "请求参数", "Entity", "TaktAccdbOperLog.RequestParam"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.requestparam", "請求參數", "Entity", "TaktAccdbOperLog.RequestParam"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.systeminfo", "System", "Entity", "TaktAccdbOperLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.systeminfo", "システム", "Entity", "TaktAccdbOperLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.systeminfo", "系统", "Entity", "TaktAccdbOperLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.systeminfo", "系統", "Entity", "TaktAccdbOperLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.updatedat", "Update time", "Entity", "TaktAccdbOperLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.updatedat", "更新時間", "Entity", "TaktAccdbOperLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.updatedat", "更新时间", "Entity", "TaktAccdbOperLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.updatedat", "更新時間", "Entity", "TaktAccdbOperLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.updatedby", "Updater", "Entity", "TaktAccdbOperLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.updatedby", "更新者", "Entity", "TaktAccdbOperLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.updatedby", "更新人", "Entity", "TaktAccdbOperLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.updatedby", "更新人", "Entity", "TaktAccdbOperLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_operlog.updatedipaddr", "Update IP", "Entity", "TaktAccdbOperLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_operlog.updatedipaddr", "IPの更新", "Entity", "TaktAccdbOperLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_operlog.updatedipaddr", "更新IP", "Entity", "TaktAccdbOperLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_operlog.updatedipaddr", "更新IP", "Entity", "TaktAccdbOperLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.createdat", "Creation Time", "Entity", "TaktAccdbMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.createdat", "作成時間", "Entity", "TaktAccdbMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.createdat", "创建时间", "Entity", "TaktAccdbMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.createdat", "建立時間", "Entity", "TaktAccdbMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.createdby", "Creator", "Entity", "TaktAccdbMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.createdby", "作成者", "Entity", "TaktAccdbMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.createdby", "创建人", "Entity", "TaktAccdbMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.createdby", "建立人", "Entity", "TaktAccdbMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.createdipaddr", "Created IP", "Entity", "TaktAccdbMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.createdipaddr", "作成IP", "Entity", "TaktAccdbMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.createdipaddr", "创建 IP", "Entity", "TaktAccdbMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.createdipaddr", "建立 IP", "Entity", "TaktAccdbMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.deletedat", "Delete time", "Entity", "TaktAccdbMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.deletedat", "削除日時", "Entity", "TaktAccdbMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.deletedat", "删除时间", "Entity", "TaktAccdbMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.deletedat", "刪除時間", "Entity", "TaktAccdbMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.deletedby", "Deleted by", "Entity", "TaktAccdbMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.deletedby", "削除者", "Entity", "TaktAccdbMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.deletedby", "删除人", "Entity", "TaktAccdbMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.deletedby", "刪除人", "Entity", "TaktAccdbMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.deletedipaddr", "Delete IP", "Entity", "TaktAccdbMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.deletedipaddr", "删除IP", "Entity", "TaktAccdbMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.deletedipaddr", "刪除IP", "Entity", "TaktAccdbMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.extfield", "Extra field", "Entity", "TaktAccdbMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.extfield", "拡張フィールド", "Entity", "TaktAccdbMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.extfield", "扩展字段", "Entity", "TaktAccdbMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.extfield", "擴展欄位", "Entity", "TaktAccdbMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.id", "Primary key ID", "Entity", "TaktAccdbMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.id", "主キーID", "Entity", "TaktAccdbMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.id", "主键 Id", "Entity", "TaktAccdbMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.id", "主鍵 Id", "Entity", "TaktAccdbMenu.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.isdeleted", "Deleted", "Entity", "TaktAccdbMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.isdeleted", "削除済み", "Entity", "TaktAccdbMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.isdeleted", "是否删除", "Entity", "TaktAccdbMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.isdeleted", "是否刪除", "Entity", "TaktAccdbMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.isenabled", "Enabled", "Entity", "TaktAccdbMenu.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.isenabled", "有効かどうか", "Entity", "TaktAccdbMenu.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.isenabled", "是否启用", "Entity", "TaktAccdbMenu.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.isenabled", "是否啟用", "Entity", "TaktAccdbMenu.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.parentid", "Parent menu Id", "Entity", "TaktAccdbMenu.ParentId"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.parentid", "親メニュー Id", "Entity", "TaktAccdbMenu.ParentId"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.parentid", "父菜单 Id", "Entity", "TaktAccdbMenu.ParentId"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.parentid", "父選單 Id", "Entity", "TaktAccdbMenu.ParentId"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.menucode", "Menu code", "Entity", "TaktAccdbMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.menucode", "メニューコード", "Entity", "TaktAccdbMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.menucode", "菜单编码", "Entity", "TaktAccdbMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.menucode", "選單編碼", "Entity", "TaktAccdbMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.menuname", "Menu name", "Entity", "TaktAccdbMenu.MenuName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.menuname", "メニュー名", "Entity", "TaktAccdbMenu.MenuName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.menuname", "菜单名称", "Entity", "TaktAccdbMenu.MenuName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.menuname", "選單名稱", "Entity", "TaktAccdbMenu.MenuName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.menutype", "Menu type", "Entity", "TaktAccdbMenu.MenuType"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.menutype", "メニュータイプ", "Entity", "TaktAccdbMenu.MenuType"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.menutype", "菜单类型", "Entity", "TaktAccdbMenu.MenuType"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.menutype", "選單類型", "Entity", "TaktAccdbMenu.MenuType"),
        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.permission", "Permission code", "Entity", "TaktAccdbMenu.Permission"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.permission", "権限コード", "Entity", "TaktAccdbMenu.Permission"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.permission", "权限编码", "Entity", "TaktAccdbMenu.Permission"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.permission", "權限編碼", "Entity", "TaktAccdbMenu.Permission"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.i18nkey", "Translation key", "Entity", "TaktAccdbMenu.I18nKey"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.i18nkey", "多言語キー", "Entity", "TaktAccdbMenu.I18nKey"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.i18nkey", "多语言键", "Entity", "TaktAccdbMenu.I18nKey"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.i18nkey", "多語言鍵", "Entity", "TaktAccdbMenu.I18nKey"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.icon", "Icon", "Entity", "TaktAccdbMenu.Icon"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.icon", "アイコン", "Entity", "TaktAccdbMenu.Icon"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.icon", "图标", "Entity", "TaktAccdbMenu.Icon"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.icon", "圖示", "Entity", "TaktAccdbMenu.Icon"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.menulevel", "Menu level", "Entity", "TaktAccdbMenu.MenuLevel"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.menulevel", "メニュー階層", "Entity", "TaktAccdbMenu.MenuLevel"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.menulevel", "菜单层级", "Entity", "TaktAccdbMenu.MenuLevel"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.menulevel", "選單層級", "Entity", "TaktAccdbMenu.MenuLevel"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.menupath", "Menu path", "Entity", "TaktAccdbMenu.MenuPath"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.menupath", "メニューパス", "Entity", "TaktAccdbMenu.MenuPath"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.menupath", "菜单路径", "Entity", "TaktAccdbMenu.MenuPath"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.menupath", "選單路徑", "Entity", "TaktAccdbMenu.MenuPath"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.isleaf", "Is leaf", "Entity", "TaktAccdbMenu.IsLeaf"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.isleaf", "葉ノード", "Entity", "TaktAccdbMenu.IsLeaf"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.isleaf", "是否叶子", "Entity", "TaktAccdbMenu.IsLeaf"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.isleaf", "是否葉子", "Entity", "TaktAccdbMenu.IsLeaf"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.routepath", "Route path", "Entity", "TaktAccdbMenu.RoutePath"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.routepath", "ルートパス", "Entity", "TaktAccdbMenu.RoutePath"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.routepath", "路由路径", "Entity", "TaktAccdbMenu.RoutePath"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.routepath", "路由路徑", "Entity", "TaktAccdbMenu.RoutePath"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.isvisible", "Visible", "Entity", "TaktAccdbMenu.IsVisible"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.isvisible", "表示", "Entity", "TaktAccdbMenu.IsVisible"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.isvisible", "是否可见", "Entity", "TaktAccdbMenu.IsVisible"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.isvisible", "是否可見", "Entity", "TaktAccdbMenu.IsVisible"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.isbuiltin", "Built-in", "Entity", "TaktAccdbMenu.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.isbuiltin", "組み込み", "Entity", "TaktAccdbMenu.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.isbuiltin", "是否内置", "Entity", "TaktAccdbMenu.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.isbuiltin", "是否內置", "Entity", "TaktAccdbMenu.IsBuiltin"),


        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.remark", "Remark", "Entity", "TaktAccdbMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.remark", "備考", "Entity", "TaktAccdbMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.remark", "备注", "Entity", "TaktAccdbMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.remark", "備註", "Entity", "TaktAccdbMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.sortorder", "Sort order", "Entity", "TaktAccdbMenu.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.sortorder", "並び順", "Entity", "TaktAccdbMenu.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.sortorder", "排序号", "Entity", "TaktAccdbMenu.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.sortorder", "排序號", "Entity", "TaktAccdbMenu.SortOrder"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.updatedat", "Update time", "Entity", "TaktAccdbMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.updatedat", "更新時間", "Entity", "TaktAccdbMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.updatedat", "更新时间", "Entity", "TaktAccdbMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.updatedat", "更新時間", "Entity", "TaktAccdbMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.updatedby", "Updater", "Entity", "TaktAccdbMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.updatedby", "更新者", "Entity", "TaktAccdbMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.updatedby", "更新人", "Entity", "TaktAccdbMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.updatedby", "更新人", "Entity", "TaktAccdbMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_menu.updatedipaddr", "Update IP", "Entity", "TaktAccdbMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_menu.updatedipaddr", "IPの更新", "Entity", "TaktAccdbMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_menu.updatedipaddr", "更新IP", "Entity", "TaktAccdbMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_menu.updatedipaddr", "更新IP", "Entity", "TaktAccdbMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.createdat", "Creation Time", "Entity", "TaktAccdbRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.createdat", "作成時間", "Entity", "TaktAccdbRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.createdat", "创建时间", "Entity", "TaktAccdbRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.createdat", "建立時間", "Entity", "TaktAccdbRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.createdby", "Creator", "Entity", "TaktAccdbRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.createdby", "作成者", "Entity", "TaktAccdbRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.createdby", "创建人", "Entity", "TaktAccdbRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.createdby", "建立人", "Entity", "TaktAccdbRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.createdipaddr", "Created IP", "Entity", "TaktAccdbRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.createdipaddr", "作成IP", "Entity", "TaktAccdbRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.createdipaddr", "创建 IP", "Entity", "TaktAccdbRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.createdipaddr", "建立 IP", "Entity", "TaktAccdbRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.deletedat", "Delete time", "Entity", "TaktAccdbRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.deletedat", "削除日時", "Entity", "TaktAccdbRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.deletedat", "删除时间", "Entity", "TaktAccdbRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.deletedat", "刪除時間", "Entity", "TaktAccdbRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.deletedby", "Deleted by", "Entity", "TaktAccdbRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.deletedby", "削除者", "Entity", "TaktAccdbRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.deletedby", "删除人", "Entity", "TaktAccdbRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.deletedby", "刪除人", "Entity", "TaktAccdbRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.deletedipaddr", "Delete IP", "Entity", "TaktAccdbRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.deletedipaddr", "删除IP", "Entity", "TaktAccdbRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.deletedipaddr", "刪除IP", "Entity", "TaktAccdbRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.extfield", "Extra field", "Entity", "TaktAccdbRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.extfield", "拡張フィールド", "Entity", "TaktAccdbRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.extfield", "扩展字段", "Entity", "TaktAccdbRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.extfield", "擴展欄位", "Entity", "TaktAccdbRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.id", "Primary key ID", "Entity", "TaktAccdbRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.id", "主キーID", "Entity", "TaktAccdbRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.id", "主键 Id", "Entity", "TaktAccdbRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.id", "主鍵 Id", "Entity", "TaktAccdbRole.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.isbuiltin", "Built-in", "Entity", "TaktAccdbRole.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.isbuiltin", "組み込みかどうか", "Entity", "TaktAccdbRole.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.isbuiltin", "是否内置", "Entity", "TaktAccdbRole.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.isbuiltin", "是否內置", "Entity", "TaktAccdbRole.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.isdeleted", "Deleted", "Entity", "TaktAccdbRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.isdeleted", "削除済み", "Entity", "TaktAccdbRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.isdeleted", "是否删除", "Entity", "TaktAccdbRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.isdeleted", "是否刪除", "Entity", "TaktAccdbRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.isenabled", "Enabled", "Entity", "TaktAccdbRole.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.isenabled", "有効かどうか", "Entity", "TaktAccdbRole.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.isenabled", "是否启用", "Entity", "TaktAccdbRole.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.isenabled", "是否啟用", "Entity", "TaktAccdbRole.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.remark", "Remark", "Entity", "TaktAccdbRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.remark", "備考", "Entity", "TaktAccdbRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.remark", "备注", "Entity", "TaktAccdbRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.remark", "備註", "Entity", "TaktAccdbRole.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.rolecode", "Role Code", "Entity", "TaktAccdbRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.rolecode", "ロールコード", "Entity", "TaktAccdbRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.rolecode", "角色编码", "Entity", "TaktAccdbRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.rolecode", "角色編碼", "Entity", "TaktAccdbRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.rolename", "Role name", "Entity", "TaktAccdbRole.RoleName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.rolename", "ロール名", "Entity", "TaktAccdbRole.RoleName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.rolename", "角色名称", "Entity", "TaktAccdbRole.RoleName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.rolename", "角色名稱", "Entity", "TaktAccdbRole.RoleName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.sortorder", "Sort order", "Entity", "TaktAccdbRole.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.sortorder", "並び順", "Entity", "TaktAccdbRole.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.sortorder", "排序号", "Entity", "TaktAccdbRole.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.sortorder", "排序號", "Entity", "TaktAccdbRole.SortOrder"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.updatedat", "Update time", "Entity", "TaktAccdbRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.updatedat", "更新時間", "Entity", "TaktAccdbRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.updatedat", "更新时间", "Entity", "TaktAccdbRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.updatedat", "更新時間", "Entity", "TaktAccdbRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.updatedby", "Updater", "Entity", "TaktAccdbRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.updatedby", "更新者", "Entity", "TaktAccdbRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.updatedby", "更新人", "Entity", "TaktAccdbRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.updatedby", "更新人", "Entity", "TaktAccdbRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_role.updatedipaddr", "Update IP", "Entity", "TaktAccdbRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_role.updatedipaddr", "IPの更新", "Entity", "TaktAccdbRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_role.updatedipaddr", "更新IP", "Entity", "TaktAccdbRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_role.updatedipaddr", "更新IP", "Entity", "TaktAccdbRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.createdat", "Creation Time", "Entity", "TaktAccdbRoleMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.createdat", "作成時間", "Entity", "TaktAccdbRoleMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.createdat", "创建时间", "Entity", "TaktAccdbRoleMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.createdat", "建立時間", "Entity", "TaktAccdbRoleMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.createdby", "Creator", "Entity", "TaktAccdbRoleMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.createdby", "作成者", "Entity", "TaktAccdbRoleMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.createdby", "创建人", "Entity", "TaktAccdbRoleMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.createdby", "建立人", "Entity", "TaktAccdbRoleMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.createdipaddr", "Created IP", "Entity", "TaktAccdbRoleMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.createdipaddr", "作成IP", "Entity", "TaktAccdbRoleMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.createdipaddr", "创建 IP", "Entity", "TaktAccdbRoleMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.createdipaddr", "建立 IP", "Entity", "TaktAccdbRoleMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedat", "Delete time", "Entity", "TaktAccdbRoleMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedat", "削除日時", "Entity", "TaktAccdbRoleMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedat", "删除时间", "Entity", "TaktAccdbRoleMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedat", "刪除時間", "Entity", "TaktAccdbRoleMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedby", "Deleted by", "Entity", "TaktAccdbRoleMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedby", "削除者", "Entity", "TaktAccdbRoleMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedby", "删除人", "Entity", "TaktAccdbRoleMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedby", "刪除人", "Entity", "TaktAccdbRoleMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedipaddr", "Delete IP", "Entity", "TaktAccdbRoleMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbRoleMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedipaddr", "删除IP", "Entity", "TaktAccdbRoleMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.deletedipaddr", "刪除IP", "Entity", "TaktAccdbRoleMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.extfield", "Extra field", "Entity", "TaktAccdbRoleMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.extfield", "拡張フィールド", "Entity", "TaktAccdbRoleMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.extfield", "扩展字段", "Entity", "TaktAccdbRoleMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.extfield", "擴展欄位", "Entity", "TaktAccdbRoleMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.id", "Primary key ID", "Entity", "TaktAccdbRoleMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.id", "主キーID", "Entity", "TaktAccdbRoleMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.id", "主键 Id", "Entity", "TaktAccdbRoleMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.id", "主鍵 Id", "Entity", "TaktAccdbRoleMenu.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.isdeleted", "Deleted", "Entity", "TaktAccdbRoleMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.isdeleted", "削除済み", "Entity", "TaktAccdbRoleMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.isdeleted", "是否删除", "Entity", "TaktAccdbRoleMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.isdeleted", "是否刪除", "Entity", "TaktAccdbRoleMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.isgranted", "Granted", "Entity", "TaktAccdbRoleMenu.IsGranted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.isgranted", "付与済みかどうか", "Entity", "TaktAccdbRoleMenu.IsGranted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.isgranted", "是否授予", "Entity", "TaktAccdbRoleMenu.IsGranted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.isgranted", "是否授予", "Entity", "TaktAccdbRoleMenu.IsGranted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.menucode", "Menu code", "Entity", "TaktAccdbRoleMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.menucode", "メニューコード", "Entity", "TaktAccdbRoleMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.menucode", "菜单编码", "Entity", "TaktAccdbRoleMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.menucode", "選單編碼", "Entity", "TaktAccdbRoleMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.remark", "Remark", "Entity", "TaktAccdbRoleMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.remark", "備考", "Entity", "TaktAccdbRoleMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.remark", "备注", "Entity", "TaktAccdbRoleMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.remark", "備註", "Entity", "TaktAccdbRoleMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.rolecode", "Role Code", "Entity", "TaktAccdbRoleMenu.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.rolecode", "ロールコード", "Entity", "TaktAccdbRoleMenu.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.rolecode", "角色编码", "Entity", "TaktAccdbRoleMenu.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.rolecode", "角色編碼", "Entity", "TaktAccdbRoleMenu.RoleCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedat", "Update time", "Entity", "TaktAccdbRoleMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedat", "更新時間", "Entity", "TaktAccdbRoleMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedat", "更新时间", "Entity", "TaktAccdbRoleMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedat", "更新時間", "Entity", "TaktAccdbRoleMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedby", "Updater", "Entity", "TaktAccdbRoleMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedby", "更新者", "Entity", "TaktAccdbRoleMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedby", "更新人", "Entity", "TaktAccdbRoleMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedby", "更新人", "Entity", "TaktAccdbRoleMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedipaddr", "Update IP", "Entity", "TaktAccdbRoleMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedipaddr", "IPの更新", "Entity", "TaktAccdbRoleMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktAccdbRoleMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktAccdbRoleMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.createdat", "Creation Time", "Entity", "TaktAccdbTranslation.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.createdat", "作成時間", "Entity", "TaktAccdbTranslation.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.createdat", "创建时间", "Entity", "TaktAccdbTranslation.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.createdat", "建立時間", "Entity", "TaktAccdbTranslation.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.createdby", "Creator", "Entity", "TaktAccdbTranslation.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.createdby", "作成者", "Entity", "TaktAccdbTranslation.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.createdby", "创建人", "Entity", "TaktAccdbTranslation.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.createdby", "建立人", "Entity", "TaktAccdbTranslation.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.createdipaddr", "Created IP", "Entity", "TaktAccdbTranslation.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.createdipaddr", "作成IP", "Entity", "TaktAccdbTranslation.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.createdipaddr", "创建 IP", "Entity", "TaktAccdbTranslation.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.createdipaddr", "建立 IP", "Entity", "TaktAccdbTranslation.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.deletedat", "Delete time", "Entity", "TaktAccdbTranslation.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.deletedat", "削除日時", "Entity", "TaktAccdbTranslation.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.deletedat", "删除时间", "Entity", "TaktAccdbTranslation.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.deletedat", "刪除時間", "Entity", "TaktAccdbTranslation.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.deletedby", "Deleted by", "Entity", "TaktAccdbTranslation.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.deletedby", "削除者", "Entity", "TaktAccdbTranslation.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.deletedby", "删除人", "Entity", "TaktAccdbTranslation.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.deletedby", "刪除人", "Entity", "TaktAccdbTranslation.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.deletedipaddr", "Delete IP", "Entity", "TaktAccdbTranslation.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbTranslation.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.deletedipaddr", "删除IP", "Entity", "TaktAccdbTranslation.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.deletedipaddr", "刪除IP", "Entity", "TaktAccdbTranslation.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.description", "Description", "Entity", "TaktAccdbTranslation.Description"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.description", "説明", "Entity", "TaktAccdbTranslation.Description"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.description", "说明", "Entity", "TaktAccdbTranslation.Description"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.description", "說明", "Entity", "TaktAccdbTranslation.Description"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.extfield", "Extra field", "Entity", "TaktAccdbTranslation.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.extfield", "拡張フィールド", "Entity", "TaktAccdbTranslation.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.extfield", "扩展字段", "Entity", "TaktAccdbTranslation.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.extfield", "擴展欄位", "Entity", "TaktAccdbTranslation.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.id", "Primary key ID", "Entity", "TaktAccdbTranslation.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.id", "主キーID", "Entity", "TaktAccdbTranslation.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.id", "主键 Id", "Entity", "TaktAccdbTranslation.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.id", "主鍵 Id", "Entity", "TaktAccdbTranslation.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.isdeleted", "Deleted", "Entity", "TaktAccdbTranslation.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.isdeleted", "削除済み", "Entity", "TaktAccdbTranslation.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.isdeleted", "是否删除", "Entity", "TaktAccdbTranslation.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.isdeleted", "是否刪除", "Entity", "TaktAccdbTranslation.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.culturecode", "Culture Code", "Entity", "TaktAccdbTranslation.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.culturecode", "言語コード", "Entity", "TaktAccdbTranslation.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.culturecode", "语言代码", "Entity", "TaktAccdbTranslation.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.culturecode", "語言代碼", "Entity", "TaktAccdbTranslation.CultureCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.module", "Module", "Entity", "TaktAccdbTranslation.Module"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.module", "モジュール", "Entity", "TaktAccdbTranslation.Module"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.module", "模块", "Entity", "TaktAccdbTranslation.Module"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.module", "模組", "Entity", "TaktAccdbTranslation.Module"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.remark", "Remark", "Entity", "TaktAccdbTranslation.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.remark", "備考", "Entity", "TaktAccdbTranslation.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.remark", "备注", "Entity", "TaktAccdbTranslation.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.remark", "備註", "Entity", "TaktAccdbTranslation.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.sortorder", "Sort order", "Entity", "TaktAccdbTranslation.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.sortorder", "並び順", "Entity", "TaktAccdbTranslation.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.sortorder", "排序号", "Entity", "TaktAccdbTranslation.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.sortorder", "排序號", "Entity", "TaktAccdbTranslation.SortOrder"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.transkey", "Translation Key", "Entity", "TaktAccdbTranslation.TransKey"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.transkey", "翻訳キー", "Entity", "TaktAccdbTranslation.TransKey"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.transkey", "翻译键", "Entity", "TaktAccdbTranslation.TransKey"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.transkey", "翻譯鍵", "Entity", "TaktAccdbTranslation.TransKey"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.transvalue", "Translation Value", "Entity", "TaktAccdbTranslation.TransValue"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.transvalue", "翻訳値", "Entity", "TaktAccdbTranslation.TransValue"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.transvalue", "翻译值", "Entity", "TaktAccdbTranslation.TransValue"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.transvalue", "翻譯值", "Entity", "TaktAccdbTranslation.TransValue"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.updatedat", "Update time", "Entity", "TaktAccdbTranslation.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.updatedat", "更新時間", "Entity", "TaktAccdbTranslation.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.updatedat", "更新时间", "Entity", "TaktAccdbTranslation.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.updatedat", "更新時間", "Entity", "TaktAccdbTranslation.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.updatedby", "Updater", "Entity", "TaktAccdbTranslation.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.updatedby", "更新者", "Entity", "TaktAccdbTranslation.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.updatedby", "更新人", "Entity", "TaktAccdbTranslation.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.updatedby", "更新人", "Entity", "TaktAccdbTranslation.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_translation.updatedipaddr", "Update IP", "Entity", "TaktAccdbTranslation.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_translation.updatedipaddr", "IPの更新", "Entity", "TaktAccdbTranslation.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_translation.updatedipaddr", "更新IP", "Entity", "TaktAccdbTranslation.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_translation.updatedipaddr", "更新IP", "Entity", "TaktAccdbTranslation.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.avatar", "Avatar", "Entity", "TaktAccdbUser.Avatar"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.avatar", "アバター", "Entity", "TaktAccdbUser.Avatar"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.avatar", "头像", "Entity", "TaktAccdbUser.Avatar"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.avatar", "頭像", "Entity", "TaktAccdbUser.Avatar"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.createdat", "Creation Time", "Entity", "TaktAccdbUser.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.createdat", "作成時間", "Entity", "TaktAccdbUser.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.createdat", "创建时间", "Entity", "TaktAccdbUser.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.createdat", "建立時間", "Entity", "TaktAccdbUser.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.createdby", "Creator", "Entity", "TaktAccdbUser.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.createdby", "作成者", "Entity", "TaktAccdbUser.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.createdby", "创建人", "Entity", "TaktAccdbUser.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.createdby", "建立人", "Entity", "TaktAccdbUser.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.createdipaddr", "Created IP", "Entity", "TaktAccdbUser.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.createdipaddr", "作成IP", "Entity", "TaktAccdbUser.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.createdipaddr", "创建 IP", "Entity", "TaktAccdbUser.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.createdipaddr", "建立 IP", "Entity", "TaktAccdbUser.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.deletedat", "Delete time", "Entity", "TaktAccdbUser.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.deletedat", "削除日時", "Entity", "TaktAccdbUser.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.deletedat", "删除时间", "Entity", "TaktAccdbUser.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.deletedat", "刪除時間", "Entity", "TaktAccdbUser.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.deletedby", "Deleted by", "Entity", "TaktAccdbUser.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.deletedby", "削除者", "Entity", "TaktAccdbUser.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.deletedby", "删除人", "Entity", "TaktAccdbUser.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.deletedby", "刪除人", "Entity", "TaktAccdbUser.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.deletedipaddr", "Delete IP", "Entity", "TaktAccdbUser.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbUser.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.deletedipaddr", "删除IP", "Entity", "TaktAccdbUser.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.deletedipaddr", "刪除IP", "Entity", "TaktAccdbUser.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.email", "Email address", "Entity", "TaktAccdbUser.Email"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.email", "メールアドレス", "Entity", "TaktAccdbUser.Email"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.email", "邮件地址", "Entity", "TaktAccdbUser.Email"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.email", "郵件地址", "Entity", "TaktAccdbUser.Email"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.displayname", "Display name", "Entity", "TaktAccdbUser.DisplayName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.displayname", "表示名", "Entity", "TaktAccdbUser.DisplayName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.displayname", "显示名称", "Entity", "TaktAccdbUser.DisplayName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.displayname", "顯示名稱", "Entity", "TaktAccdbUser.DisplayName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.extfield", "Extra field", "Entity", "TaktAccdbUser.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.extfield", "拡張フィールド", "Entity", "TaktAccdbUser.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.extfield", "扩展字段", "Entity", "TaktAccdbUser.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.extfield", "擴展欄位", "Entity", "TaktAccdbUser.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.id", "Primary key ID", "Entity", "TaktAccdbUser.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.id", "主キーID", "Entity", "TaktAccdbUser.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.id", "主键 Id", "Entity", "TaktAccdbUser.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.id", "主鍵 Id", "Entity", "TaktAccdbUser.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.isbuiltin", "Built-in", "Entity", "TaktAccdbUser.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.isbuiltin", "組み込みかどうか", "Entity", "TaktAccdbUser.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.isbuiltin", "是否内置", "Entity", "TaktAccdbUser.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.isbuiltin", "是否內置", "Entity", "TaktAccdbUser.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.isdeleted", "Deleted", "Entity", "TaktAccdbUser.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.isdeleted", "削除済み", "Entity", "TaktAccdbUser.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.isdeleted", "是否删除", "Entity", "TaktAccdbUser.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.isdeleted", "是否刪除", "Entity", "TaktAccdbUser.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.isenabled", "Enabled", "Entity", "TaktAccdbUser.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.isenabled", "有効かどうか", "Entity", "TaktAccdbUser.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.isenabled", "是否启用", "Entity", "TaktAccdbUser.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.isenabled", "是否啟用", "Entity", "TaktAccdbUser.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.passwordhash", "Password hash", "Entity", "TaktAccdbUser.PasswordHash"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.passwordhash", "パスワードハッシュ", "Entity", "TaktAccdbUser.PasswordHash"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.passwordhash", "密码哈希", "Entity", "TaktAccdbUser.PasswordHash"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.passwordhash", "密碼雜湊", "Entity", "TaktAccdbUser.PasswordHash"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.remark", "Remark", "Entity", "TaktAccdbUser.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.remark", "備考", "Entity", "TaktAccdbUser.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.remark", "备注", "Entity", "TaktAccdbUser.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.remark", "備註", "Entity", "TaktAccdbUser.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.sortorder", "Sort order", "Entity", "TaktAccdbUser.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.sortorder", "並び順", "Entity", "TaktAccdbUser.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.sortorder", "排序号", "Entity", "TaktAccdbUser.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.sortorder", "排序號", "Entity", "TaktAccdbUser.SortOrder"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.updatedat", "Update time", "Entity", "TaktAccdbUser.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.updatedat", "更新時間", "Entity", "TaktAccdbUser.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.updatedat", "更新时间", "Entity", "TaktAccdbUser.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.updatedat", "更新時間", "Entity", "TaktAccdbUser.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.updatedby", "Updater", "Entity", "TaktAccdbUser.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.updatedby", "更新者", "Entity", "TaktAccdbUser.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.updatedby", "更新人", "Entity", "TaktAccdbUser.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.updatedby", "更新人", "Entity", "TaktAccdbUser.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.updatedipaddr", "Update IP", "Entity", "TaktAccdbUser.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.updatedipaddr", "IPの更新", "Entity", "TaktAccdbUser.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.updatedipaddr", "更新IP", "Entity", "TaktAccdbUser.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.updatedipaddr", "更新IP", "Entity", "TaktAccdbUser.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.username", "User code", "Entity", "TaktAccdbUser.UserName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.username", "ユーザーコード", "Entity", "TaktAccdbUser.UserName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.username", "用户编码", "Entity", "TaktAccdbUser.UserName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.username", "用戶編碼", "Entity", "TaktAccdbUser.UserName"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_user.usertype", "User type", "Entity", "TaktAccdbUser.UserType"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_user.usertype", "ユーザータイプ", "Entity", "TaktAccdbUser.UserType"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_user.usertype", "用户类型", "Entity", "TaktAccdbUser.UserType"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_user.usertype", "用戶類型", "Entity", "TaktAccdbUser.UserType"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.createdat", "Creation Time", "Entity", "TaktAccdbUserRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.createdat", "作成時間", "Entity", "TaktAccdbUserRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.createdat", "创建时间", "Entity", "TaktAccdbUserRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.createdat", "建立時間", "Entity", "TaktAccdbUserRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.createdby", "Creator", "Entity", "TaktAccdbUserRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.createdby", "作成者", "Entity", "TaktAccdbUserRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.createdby", "创建人", "Entity", "TaktAccdbUserRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.createdby", "建立人", "Entity", "TaktAccdbUserRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.createdipaddr", "Created IP", "Entity", "TaktAccdbUserRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.createdipaddr", "作成IP", "Entity", "TaktAccdbUserRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.createdipaddr", "创建 IP", "Entity", "TaktAccdbUserRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.createdipaddr", "建立 IP", "Entity", "TaktAccdbUserRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.deletedat", "Delete time", "Entity", "TaktAccdbUserRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.deletedat", "削除日時", "Entity", "TaktAccdbUserRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.deletedat", "删除时间", "Entity", "TaktAccdbUserRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.deletedat", "刪除時間", "Entity", "TaktAccdbUserRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.deletedby", "Deleted by", "Entity", "TaktAccdbUserRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.deletedby", "削除者", "Entity", "TaktAccdbUserRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.deletedby", "删除人", "Entity", "TaktAccdbUserRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.deletedby", "刪除人", "Entity", "TaktAccdbUserRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.deletedipaddr", "Delete IP", "Entity", "TaktAccdbUserRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.deletedipaddr", "IPを削除する", "Entity", "TaktAccdbUserRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.deletedipaddr", "删除IP", "Entity", "TaktAccdbUserRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.deletedipaddr", "刪除IP", "Entity", "TaktAccdbUserRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.extfield", "Extra field", "Entity", "TaktAccdbUserRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.extfield", "拡張フィールド", "Entity", "TaktAccdbUserRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.extfield", "扩展字段", "Entity", "TaktAccdbUserRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.extfield", "擴展欄位", "Entity", "TaktAccdbUserRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.id", "Primary key ID", "Entity", "TaktAccdbUserRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.id", "主キーID", "Entity", "TaktAccdbUserRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.id", "主键 Id", "Entity", "TaktAccdbUserRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.id", "主鍵 Id", "Entity", "TaktAccdbUserRole.Id"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.isdeleted", "Deleted", "Entity", "TaktAccdbUserRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.isdeleted", "削除済み", "Entity", "TaktAccdbUserRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.isdeleted", "是否删除", "Entity", "TaktAccdbUserRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.isdeleted", "是否刪除", "Entity", "TaktAccdbUserRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.remark", "Remark", "Entity", "TaktAccdbUserRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.remark", "備考", "Entity", "TaktAccdbUserRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.remark", "备注", "Entity", "TaktAccdbUserRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.remark", "備註", "Entity", "TaktAccdbUserRole.Remark"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.rolecode", "Role Code", "Entity", "TaktAccdbUserRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.rolecode", "ロールコード", "Entity", "TaktAccdbUserRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.rolecode", "角色编码", "Entity", "TaktAccdbUserRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.rolecode", "角色編碼", "Entity", "TaktAccdbUserRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.updatedat", "Update time", "Entity", "TaktAccdbUserRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.updatedat", "更新時間", "Entity", "TaktAccdbUserRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.updatedat", "更新时间", "Entity", "TaktAccdbUserRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.updatedat", "更新時間", "Entity", "TaktAccdbUserRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.updatedby", "Updater", "Entity", "TaktAccdbUserRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.updatedby", "更新者", "Entity", "TaktAccdbUserRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.updatedby", "更新人", "Entity", "TaktAccdbUserRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.updatedby", "更新人", "Entity", "TaktAccdbUserRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.updatedipaddr", "Update IP", "Entity", "TaktAccdbUserRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.updatedipaddr", "IPの更新", "Entity", "TaktAccdbUserRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.updatedipaddr", "更新IP", "Entity", "TaktAccdbUserRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.updatedipaddr", "更新IP", "Entity", "TaktAccdbUserRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_mesaccdb_userrole.username", "User code", "Entity", "TaktAccdbUserRole.UserName"),
        new("ja-JP", "entity.field.takt_wpf_mesaccdb_userrole.username", "ユーザーコード", "Entity", "TaktAccdbUserRole.UserName"),
        new("zh-CN", "entity.field.takt_wpf_mesaccdb_userrole.username", "用户编码", "Entity", "TaktAccdbUserRole.UserName"),
        new("zh-HK", "entity.field.takt_wpf_mesaccdb_userrole.username", "用戶編碼", "Entity", "TaktAccdbUserRole.UserName"),











        new("en-US", "entity.role.enduser", "End user", "User", "角色用户"),
        new("ja-JP", "entity.role.enduser", "エンドユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.enduser", "终端用户", "User", "角色用户"),
        new("zh-HK", "entity.role.enduser", "終端用戶", "User", "角色用户"),

        new("en-US", "entity.role.guest", "Guest user", "User", "角色用户"),
        new("ja-JP", "entity.role.guest", "ゲストユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.guest", "来宾用户", "User", "角色用户"),
        new("zh-HK", "entity.role.guest", "來賓用戶", "User", "角色用户"),

        new("en-US", "entity.role.super", "Super user", "User", "角色用户"),
        new("ja-JP", "entity.role.super", "スーパーユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.super", "超级用户", "User", "角色用户"),
        new("zh-HK", "entity.role.super", "超級用戶", "User", "角色用户"),

        new("en-US", "entity.table.pp_sapecn", "SAP master engineering change table", "Entity", "TaktPpSapEcn"),
        new("ja-JP", "entity.table.pp_sapecn", "SAP主設計変更表", "Entity", "TaktPpSapEcn"),
        new("zh-CN", "entity.table.pp_sapecn", "SAP主设变表", "Entity", "TaktPpSapEcn"),
        new("zh-HK", "entity.table.pp_sapecn", "SAP主設變表", "Entity", "TaktPpSapEcn"),

        new("en-US", "entity.table.pp_sapecnsub", "SAP secondary engineering change table", "Entity", "TaktPpSapEcnSub"),
        new("ja-JP", "entity.table.pp_sapecnsub", "SAP二次設計変更表", "Entity", "TaktPpSapEcnSub"),
        new("zh-CN", "entity.table.pp_sapecnsub", "SAP次设变表", "Entity", "TaktPpSapEcnSub"),
        new("zh-HK", "entity.table.pp_sapecnsub", "SAP次設變表", "Entity", "TaktPpSapEcnSub"),

        new("en-US", "entity.table.pp_sapmanhour", "SAP standard timesheet", "Entity", "TaktPpSapManhour"),
        new("ja-JP", "entity.table.pp_sapmanhour", "SAP標準工数表", "Entity", "TaktPpSapManhour"),
        new("zh-CN", "entity.table.pp_sapmanhour", "SAP标准工时表", "Entity", "TaktPpSapManhour"),
        new("zh-HK", "entity.table.pp_sapmanhour", "SAP標準工時表", "Entity", "TaktPpSapManhour"),

        new("en-US", "entity.table.pp_sapmaterial", "SAP factory material table", "Entity", "TaktPpSapMaterial"),
        new("ja-JP", "entity.table.pp_sapmaterial", "SAP工場品目表", "Entity", "TaktPpSapMaterial"),
        new("zh-CN", "entity.table.pp_sapmaterial", "SAP工厂物料表", "Entity", "TaktPpSapMaterial"),
        new("zh-HK", "entity.table.pp_sapmaterial", "SAP工廠物料表", "Entity", "TaktPpSapMaterial"),

        new("en-US", "entity.table.pp_sapmodeldest", "SAP machine model specification list", "Entity", "TaktPpSapModelDest"),
        new("ja-JP", "entity.table.pp_sapmodeldest", "SAP機種仕向表", "Entity", "TaktPpSapModelDest"),
        new("zh-CN", "entity.table.pp_sapmodeldest", "SAP机种仕向表", "Entity", "TaktPpSapModelDest"),
        new("zh-HK", "entity.table.pp_sapmodeldest", "SAP機種仕向表", "Entity", "TaktPpSapModelDest"),

        new("en-US", "entity.table.pp_saporders", "SAP work order form", "Entity", "TaktPpSapOrders"),
        new("ja-JP", "entity.table.pp_saporders", "SAP指図表", "Entity", "TaktPpSapOrders"),
        new("zh-CN", "entity.table.pp_saporders", "SAP工单表", "Entity", "TaktPpSapOrders"),
        new("zh-HK", "entity.table.pp_saporders", "SAP工單表", "Entity", "TaktPpSapOrders"),

        new("en-US", "entity.table.pp_saporderserial", "SAP work order serial number table", "Entity", "TaktPpSapOrderSerial"),
        new("ja-JP", "entity.table.pp_saporderserial", "SAP指図シリアル番号表", "Entity", "TaktPpSapOrderSerial"),
        new("zh-CN", "entity.table.pp_saporderserial", "SAP工单序列号表", "Entity", "TaktPpSapOrderSerial"),
        new("zh-HK", "entity.table.pp_saporderserial", "SAP工單序列號表", "Entity", "TaktPpSapOrderSerial"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_filelog", "File log table", "Entity", "TaktMesAccdbFileLog"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_filelog", "ファイルログテーブル", "Entity", "TaktMesAccdbFileLog"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_filelog", "文件日志表", "Entity", "TaktMesAccdbFileLog"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_filelog", "檔案日誌表", "Entity", "TaktMesAccdbFileLog"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_culture", "Culture Information Table", "Entity", "TaktAccdbCulture"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_culture", "言語情報表", "Entity", "TaktAccdbCulture"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_culture", "语言信息表", "Entity", "TaktAccdbCulture"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_culture", "語言資訊表", "Entity", "TaktAccdbCulture"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_operlog", "Operation log table", "Entity", "TaktAccdbOperLog"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_operlog", "操作ログテーブル", "Entity", "TaktAccdbOperLog"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_operlog", "操作日志表", "Entity", "TaktAccdbOperLog"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_operlog", "操作日誌表", "Entity", "TaktAccdbOperLog"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_menu", "Menu information table", "Entity", "TaktAccdbMenu"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_menu", "メニュー情報表", "Entity", "TaktAccdbMenu"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_menu", "系统菜单表", "Entity", "TaktAccdbMenu"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_menu", "系統選單表", "Entity", "TaktAccdbMenu"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_role", "Role information table", "Entity", "TaktAccdbRole"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_role", "ロール情報テーブル", "Entity", "TaktAccdbRole"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_role", "系统角色表", "Entity", "TaktAccdbRole"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_role", "系統角色表", "Entity", "TaktAccdbRole"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_rolemenu", "Role Menus table", "Entity", "TaktAccdbRoleMenu"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_rolemenu", "ロールメニュー表", "Entity", "TaktAccdbRoleMenu"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_rolemenu", "角色菜单表", "Entity", "TaktAccdbRoleMenu"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_rolemenu", "角色選單表", "Entity", "TaktAccdbRoleMenu"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_translation", "Translation information table", "Entity", "TaktAccdbTranslation"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_translation", "翻訳情報テーブル", "Entity", "TaktAccdbTranslation"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_translation", "翻译信息表", "Entity", "TaktAccdbTranslation"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_translation", "翻譯資訊表", "Entity", "TaktAccdbTranslation"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_user", "User information table", "Entity", "TaktAccdbUser"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_user", "ユーザー情報表", "Entity", "TaktAccdbUser"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_user", "系统用户表", "Entity", "TaktAccdbUser"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_user", "系統用戶表", "Entity", "TaktAccdbUser"),

        new("en-US", "entity.table.takt_wpf_mesaccdb_userrole", "User Roles table", "Entity", "TaktAccdbUserRole"),
        new("ja-JP", "entity.table.takt_wpf_mesaccdb_userrole", "ユーザーロールテーブル", "Entity", "TaktAccdbUserRole"),
        new("zh-CN", "entity.table.takt_wpf_mesaccdb_userrole", "角色用户表", "Entity", "TaktAccdbUserRole"),
        new("zh-HK", "entity.table.takt_wpf_mesaccdb_userrole", "角色用戶表", "Entity", "TaktAccdbUserRole"),

        new("en-US", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100313", "100313", "User", "用户显示名称"),

        new("en-US", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100315", "100315", "User", "用户显示名称"),

        new("en-US", "entity.user.admin", "Administrator", "User", "用户显示名称"),
        new("ja-JP", "entity.user.admin", "管理者", "User", "用户显示名称"),
        new("zh-CN", "entity.user.admin", "管理员", "User", "用户显示名称"),
        new("zh-HK", "entity.user.admin", "管理員", "User", "用户显示名称"),

        new("en-US", "entity.user.guest", "Guest user", "User", "用户显示名称"),
        new("ja-JP", "entity.user.guest", "ゲストユーザー", "User", "用户显示名称"),
        new("zh-CN", "entity.user.guest", "来宾用户", "User", "用户显示名称"),
        new("zh-HK", "entity.user.guest", "來賓用戶", "User", "用户显示名称"),

        new("en-US", "culture.name.en_us", "English", "Culture", "语言名称"),
        new("ja-JP", "culture.name.en_us", "英語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.en_us", "英语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.en_us", "英語", "Culture", "语言名称"),

        new("en-US", "culture.name.ja_jp", "Japanese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.ja_jp", "日本語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.ja_jp", "日语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.ja_jp", "日語", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_cn", "Simplified Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_cn", "簡体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_cn", "简体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_cn", "簡體中文", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_hk", "Traditional Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_hk", "繁体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_hk", "繁体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_hk", "繁體中文", "Culture", "语言名称"),

        new("en-US", "dict.currency.usd", "USD - US dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.usd", "USD - 米ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.usd", "USD - 美元", "Dict", "货币"),
        new("zh-HK", "dict.currency.usd", "USD - 美元", "Dict", "货币"),

        new("en-US", "dict.currency.cny", "CNY - Chinese yuan", "Dict", "货币"),
        new("ja-JP", "dict.currency.cny", "CNY - 人民元", "Dict", "货币"),
        new("zh-CN", "dict.currency.cny", "CNY - 人民币", "Dict", "货币"),
        new("zh-HK", "dict.currency.cny", "CNY - 人民幣", "Dict", "货币"),

        new("en-US", "dict.currency.jpy", "JPY - Japanese yen", "Dict", "货币"),
        new("ja-JP", "dict.currency.jpy", "JPY - 日本円", "Dict", "货币"),
        new("zh-CN", "dict.currency.jpy", "JPY - 日元", "Dict", "货币"),
        new("zh-HK", "dict.currency.jpy", "JPY - 日圓", "Dict", "货币"),

        new("en-US", "dict.currency.hkd", "HKD - Hong Kong dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.hkd", "HKD - 香港ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),
        new("zh-HK", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),

        new("en-US", "dict.currency.eur", "EUR - Euro", "Dict", "货币"),
        new("ja-JP", "dict.currency.eur", "EUR - ユーロ", "Dict", "货币"),
        new("zh-CN", "dict.currency.eur", "EUR - 欧元", "Dict", "货币"),
        new("zh-HK", "dict.currency.eur", "EUR - 歐元", "Dict", "货币"),

        new("en-US", "dict.currency.gbp", "GBP - British pound", "Dict", "货币"),
        new("ja-JP", "dict.currency.gbp", "GBP - 英ポンド", "Dict", "货币"),
        new("zh-CN", "dict.currency.gbp", "GBP - 英镑", "Dict", "货币"),
        new("zh-HK", "dict.currency.gbp", "GBP - 英鎊", "Dict", "货币"),

        new("en-US", "dict.currency.twd", "TWD - New Taiwan dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.twd", "TWD - 新台湾ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.twd", "TWD - 新台币", "Dict", "货币"),
        new("zh-HK", "dict.currency.twd", "TWD - 新台幣", "Dict", "货币"),

        new("en-US", "dict.currency.mop", "MOP - Macanese pataca", "Dict", "货币"),
        new("ja-JP", "dict.currency.mop", "MOP - マカオ・パタカ", "Dict", "货币"),
        new("zh-CN", "dict.currency.mop", "MOP - 澳门元", "Dict", "货币"),
        new("zh-HK", "dict.currency.mop", "MOP - 澳門元", "Dict", "货币"),

        new("en-US", "dict.currency.krw", "KRW - South Korean won", "Dict", "货币"),
        new("ja-JP", "dict.currency.krw", "KRW - 韓国ウォン", "Dict", "货币"),
        new("zh-CN", "dict.currency.krw", "KRW - 韩元", "Dict", "货币"),
        new("zh-HK", "dict.currency.krw", "KRW - 韓圜", "Dict", "货币"),

        new("en-US", "dict.currency.sgd", "SGD - Singapore dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.sgd", "SGD - シンガポールドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),
        new("zh-HK", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),

        new("en-US", "dict.currency.thb", "THB - Thai baht", "Dict", "货币"),
        new("ja-JP", "dict.currency.thb", "THB - タイバーツ", "Dict", "货币"),
        new("zh-CN", "dict.currency.thb", "THB - 泰铢", "Dict", "货币"),
        new("zh-HK", "dict.currency.thb", "THB - 泰銖", "Dict", "货币"),

        new("en-US", "dict.currency.myr", "MYR - Malaysian ringgit", "Dict", "货币"),
        new("ja-JP", "dict.currency.myr", "MYR - マレーシアリンギット", "Dict", "货币"),
        new("zh-CN", "dict.currency.myr", "MYR - 马来西亚林吉特", "Dict", "货币"),
        new("zh-HK", "dict.currency.myr", "MYR - 馬來西亞令吉", "Dict", "货币"),

        new("en-US", "dict.currency.vnd", "VND - Vietnamese dong", "Dict", "货币"),
        new("ja-JP", "dict.currency.vnd", "VND - ベトナムドン", "Dict", "货币"),
        new("zh-CN", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),

        new("en-US", "dict.currency.idr", "IDR - Indonesian rupiah", "Dict", "货币"),
        new("ja-JP", "dict.currency.idr", "IDR - インドネシアルピア", "Dict", "货币"),
        new("zh-CN", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),

        new("en-US", "dict.currency.php", "PHP - Philippine peso", "Dict", "货币"),
        new("ja-JP", "dict.currency.php", "PHP - フィリピンペソ", "Dict", "货币"),
        new("zh-CN", "dict.currency.php", "PHP - 菲律宾比索", "Dict", "货币"),
        new("zh-HK", "dict.currency.php", "PHP - 菲律賓披索", "Dict", "货币"),

        new("en-US", "dict.currency.inr", "INR - Indian rupee", "Dict", "货币"),
        new("ja-JP", "dict.currency.inr", "INR - インドルピー", "Dict", "货币"),
        new("zh-CN", "dict.currency.inr", "INR - 印度卢比", "Dict", "货币"),
        new("zh-HK", "dict.currency.inr", "INR - 印度盧比", "Dict", "货币"),

        new("en-US", "dict.currency.aud", "AUD - Australian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.aud", "AUD - 豪ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),
        new("zh-HK", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),

        new("en-US", "dict.currency.cad", "CAD - Canadian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.cad", "CAD - カナダドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),
        new("zh-HK", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),

        new("en-US", "dict.currency.chf", "CHF - Swiss franc", "Dict", "货币"),
        new("ja-JP", "dict.currency.chf", "CHF - スイスフラン", "Dict", "货币"),
        new("zh-CN", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),
        new("zh-HK", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),

        new("en-US", "dict.calendar.gregorian", "Gregorian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.gregorian", "グレゴリオ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.gregorian", "公历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.gregorian", "公曆", "Dict", "历法"),

        new("en-US", "dict.calendar.japanese", "Japanese calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.japanese", "和暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.japanese", "日本和历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.japanese", "日本和曆", "Dict", "历法"),

        new("en-US", "dict.calendar.korean", "Korean calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.korean", "檀君紀元", "Dict", "历法"),
        new("zh-CN", "dict.calendar.korean", "韩国檀君纪年", "Dict", "历法"),
        new("zh-HK", "dict.calendar.korean", "韓國檀君紀年", "Dict", "历法"),

        new("en-US", "dict.calendar.thaibuddhist", "Thai Buddhist calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.thaibuddhist", "タイ仏暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.thaibuddhist", "泰国佛历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.thaibuddhist", "泰國佛曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hijri", "Hijri calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hijri", "ヒジュラ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hijri", "伊斯兰历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hijri", "伊斯蘭曆", "Dict", "历法"),

        new("en-US", "dict.calendar.umalqura", "Umm al-Qura calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.umalqura", "ウンム・アル＝クラー暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.umalqura", "乌姆库拉历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.umalqura", "烏姆庫拉曆", "Dict", "历法"),

        new("en-US", "dict.calendar.persian", "Persian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.persian", "ペルシャ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.persian", "波斯历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.persian", "波斯曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hebrew", "Hebrew calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hebrew", "ヘブライ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hebrew", "希伯来历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hebrew", "希伯來曆", "Dict", "历法"),

        new("en-US", "dict.transmodule.frontend", "Frontend - Frontend", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.frontend", "Frontend - フロントエンド", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.ui", "Ui - UI text", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.ui", "Ui - 画面文言", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.ui", "Ui - 界面文案", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.ui", "Ui - 介面文案", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.entity", "Entity - Entities and fields", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.entity", "Entity - エンティティと項目", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.entity", "Entity - 实体与字段", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.entity", "Entity - 實體與欄位", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.dict", "Dict - Dictionary data", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.dict", "Dict - 辞書データ", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.dict", "Dict - 字典数据", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.dict", "Dict - 字典資料", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.user", "User - Roles and users", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.user", "User - ロールとユーザー", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.user", "User - 角色与用户", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.user", "User - 角色與用戶", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.culture", "Culture - Culture names", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.culture", "Culture - 言語名", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.culture", "Culture - 语言名称", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.culture", "Culture - 語言名稱", "Dict", "翻译模块"),

    ];

    /// <summary>
    /// 生成实体翻译种子。
    /// </summary>
    /// <param name="startSort">
    /// 起始排序号。
    /// </param>
    /// <returns>
    /// 四语言翻译行。
    /// </returns>
    public static IReadOnlyList<TaktAccdbTranslation> Rows(int startSort)
    {
        var rows = new List<TaktAccdbTranslation>();
        var sort = startSort;
        foreach (var item in Texts)
            rows.Add(Row(item.CultureCode, item.Key, item.Value, item.Module, item.Description, sort++));

        return rows;
    }

    /// <summary>
    /// 构造一条翻译种子。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="transValue">
    /// 翻译值。
    /// </param>
    /// <param name="module">
    /// 模块。
    /// </param>
    /// <param name="description">
    /// 说明。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    private static TaktAccdbTranslation Row(
        string cultureCode,
        string transKey,
        string transValue,
        string module,
        string description,
        int sortOrder) =>
        new()
        {
            CultureCode = cultureCode,
            TransKey = transKey,
            TransValue = transValue,
            Module = module,
            Description = description,
            SortOrder = sortOrder
        };
}

/// <summary>
/// 一条实体翻译种子。
/// </summary>
/// <param name="CultureCode">
/// 语言代码。
/// </param>
/// <param name="Key">
/// 翻译键。
/// </param>
/// <param name="Value">
/// 译文。
/// </param>
/// <param name="Module">
/// 模块。
/// </param>
/// <param name="Description">
/// 说明。
/// </param>
internal readonly record struct TaktEntityText(string CultureCode, string Key, string Value, string Module, string Description);

