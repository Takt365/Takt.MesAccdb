// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Constants
// 文件名称：TaktUiCatalog.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：界面文案四语言种子目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 界面文案种子目录。
/// </summary>
/// <remarks>
/// 每条依次给出语言代码、翻译键、译文。
/// 同一翻译键按 en-US、ja-JP、zh-CN、zh-HK 连续四行。
/// 启动时写入翻译表，界面只按键取值。
/// </remarks>
public static class TaktUiCatalog
{
    /// <summary>
    /// 界面翻译种子行。
    /// </summary>
    private static readonly TaktUiText[] Texts =
    [
        new("en-US", "ui.text.a1.invalid", "Unit A cannot exceed 1 character"),
        new("ja-JP", "ui.text.a1.invalid", "単位Aは1文字を超えることはできません"),
        new("zh-CN", "ui.text.a1.invalid", "单位A长度不能超过1个字符"),
        new("zh-HK", "ui.text.a1.invalid", "單位A長度不能超過1個字元"),

        new("en-US", "ui.text.about.hint", "About"),
        new("ja-JP", "ui.text.about.hint", "情報"),
        new("zh-CN", "ui.text.about.hint", "关于"),
        new("zh-HK", "ui.text.about.hint", "關於"),

        new("en-US", "ui.text.about.message", "About"),
        new("ja-JP", "ui.text.about.message", "情報"),
        new("zh-CN", "ui.text.about.message", "关于"),
        new("zh-HK", "ui.text.about.message", "關於"),

        new("en-US", "ui.text.abouttheprogram.message", "About this program"),
        new("ja-JP", "ui.text.abouttheprogram.message", "プログラムについて"),
        new("zh-CN", "ui.text.abouttheprogram.message", "关于程序"),
        new("zh-HK", "ui.text.abouttheprogram.message", "關於程式"),

        new("en-US", "ui.text.aboutthissoftware.message", "About this software"),
        new("ja-JP", "ui.text.aboutthissoftware.message", "このソフトウェアについて"),
        new("zh-CN", "ui.text.aboutthissoftware.message", "关于本软件"),
        new("zh-HK", "ui.text.aboutthissoftware.message", "關於本軟件"),

        new("en-US", "ui.text.accdbbackuplog.message", "Accdb backup log"),
        new("ja-JP", "ui.text.accdbbackuplog.message", "accdbバックアップログ"),
        new("zh-CN", "ui.text.accdbbackuplog.message", "accdb备份日志"),
        new("zh-HK", "ui.text.accdbbackuplog.message", "accdb備份日誌"),

        new("en-US", "ui.text.accdbcontainsmultipleusertablesusethefirf760b2.message", "Accdb contains multiple user tables, use the first file={File} table={Table} all=[{All}]"),
        new("ja-JP", "ui.text.accdbcontainsmultipleusertablesusethefirf760b2.message", "accdbには複数のユーザーテーブルが含まれています。最初のテーブルを使用します。ファイル={File} テーブル={Table} すべて=[{All}]"),
        new("zh-CN", "ui.text.accdbcontainsmultipleusertablesusethefirf760b2.message", "accdb 含多张用户表，使用第一张 文件={File} 表={Table} 全部=[{All}]"),
        new("zh-HK", "ui.text.accdbcontainsmultipleusertablesusethefirf760b2.message", "accdb 含多張用戶表，使用第一張 檔案={File} 表={Table} 全部=[{All}]"),

        new("en-US", "ui.text.accdbdoesnotexist.message", "Accdb does not exist."),
        new("ja-JP", "ui.text.accdbdoesnotexist.message", "accdbが存在しません。"),
        new("zh-CN", "ui.text.accdbdoesnotexist.message", "accdb 不存在。"),
        new("zh-HK", "ui.text.accdbdoesnotexist.message", "accdb 不存在。"),

        new("en-US", "ui.text.accessbitnumbercheckprocessprocessbitsbi5443ae.message", "Access bit number check process={ProcessBits} bit ACE64={Ace64} ACE32={Ace32}"),
        new("ja-JP", "ui.text.accessbitnumbercheckprocessprocessbitsbi5443ae.message", "Accessのビット数の確認 プロセス={ProcessBits}ビット ACE64={Ace64} ACE32={Ace32}"),
        new("zh-CN", "ui.text.accessbitnumbercheckprocessprocessbitsbi5443ae.message", "Access 位数核对 进程={ProcessBits}位 ACE64={Ace64} ACE32={Ace32}"),
        new("zh-HK", "ui.text.accessbitnumbercheckprocessprocessbitsbi5443ae.message", "Access 位數核對 進程={ProcessBits}位 ACE64={Ace64} ACE32={Ace32}"),

        new("en-US", "ui.text.acebitace32.fragment", "; ACE 32-bit={ace32}"),
        new("ja-JP", "ui.text.acebitace32.fragment", "；ACE 32 ビット={ace32}"),
        new("zh-CN", "ui.text.acebitace32.fragment", "；ACE 32 位={ace32}"),
        new("zh-HK", "ui.text.acebitace32.fragment", "；ACE 32 位={ace32}"),

        new("en-US", "ui.text.acebitaceace32.fragment", "ACE 32-bit {ace32}"),
        new("ja-JP", "ui.text.acebitaceace32.fragment", "ACE 32 ビット {ace32}"),
        new("zh-CN", "ui.text.acebitaceace32.fragment", "ACE 32 位 {ace32}"),
        new("zh-HK", "ui.text.acebitaceace32.fragment", "ACE 32 位 {ace32}"),

        new("en-US", "ui.text.acematchstatusdetail.message", "Microsoft.ACE.OLEDB match: process {processBits}-bit; ACE 64-bit={ace64}; ACE 32-bit={ace32}; result={result}; Provider={provider}. Runtime probes 16.0 / 15.0 / 12.0."),
        new("ja-JP", "ui.text.acematchstatusdetail.message", "Microsoft.ACE.OLEDB 照合状況：プロセス {processBits} ビット、ACE 64 ビット={ace64}、ACE 32 ビット={ace32}、結果={result}、Provider={provider}。実行時は 16.0 / 15.0 / 12.0 を検出します。"),
        new("zh-CN", "ui.text.acematchstatusdetail.message", "Microsoft.ACE.OLEDB 匹配状况：程序 {processBits} 位；ACE 64 位={ace64}；ACE 32 位={ace32}；结果={result}；Provider={provider}。运行时按 16.0 / 15.0 / 12.0 探测。"),
        new("zh-HK", "ui.text.acematchstatusdetail.message", "Microsoft.ACE.OLEDB 匹配狀況：程式 {processBits} 位；ACE 64 位={ace64}；ACE 32 位={ace32}；結果={result}；Provider={provider}。運行時按 16.0 / 15.0 / 12.0 探測。"),

        new("en-US", "ui.text.acemismatchenvironment.message", "Mismatch  process {processBits}-bit  ACE 64-bit {ace64}  ACE 32-bit {ace32}"),
        new("ja-JP", "ui.text.acemismatchenvironment.message", "不一致  プロセス {processBits} ビット  ACE 64 ビット {ace64}  ACE 32 ビット {ace32}"),
        new("zh-CN", "ui.text.acemismatchenvironment.message", "不匹配  程序 {processBits} 位  ACE 64 位 {ace64}  ACE 32 位 {ace32}"),
        new("zh-HK", "ui.text.acemismatchenvironment.message", "不匹配  程式 {processBits} 位  ACE 64 位 {ace64}  ACE 32 位 {ace32}"),

        new("en-US", "ui.text.acompressednotificationemailhasbeensent.message", "A compressed notification email has been sent."),
        new("ja-JP", "ui.text.acompressednotificationemailhasbeensent.message", "圧縮通知メールが送信されました。"),
        new("zh-CN", "ui.text.acompressednotificationemailhasbeensent.message", "压缩通知邮件已发送。"),
        new("zh-HK", "ui.text.acompressednotificationemailhasbeensent.message", "壓縮通知郵件已發送。"),

        new("en-US", "ui.text.add.fragment", ", add"),
        new("ja-JP", "ui.text.add.fragment", "、追加"),
        new("zh-CN", "ui.text.add.fragment", "，新增 "),
        new("zh-HK", "ui.text.add.fragment", "，新增 "),

        new("en-US", "ui.text.add2.message", "Add"),
        new("ja-JP", "ui.text.add2.message", "追加"),
        new("zh-CN", "ui.text.add2.message", "移入"),
        new("zh-HK", "ui.text.add2.message", "移入"),

        new("en-US", "ui.text.addnewpermissions.message", "Add system menu"),
        new("ja-JP", "ui.text.addnewpermissions.message", "システムメニューを追加"),
        new("zh-CN", "ui.text.addnewpermissions.message", "新增系统菜单"),
        new("zh-HK", "ui.text.addnewpermissions.message", "新增系統選單"),

        new("en-US", "ui.text.addnewrole.message", "Add new role"),
        new("ja-JP", "ui.text.addnewrole.message", "ロールを追加"),
        new("zh-CN", "ui.text.addnewrole.message", "新增角色"),
        new("zh-HK", "ui.text.addnewrole.message", "新增角色"),

        new("en-US", "ui.text.addnewuser.message", "Add new user"),
        new("ja-JP", "ui.text.addnewuser.message", "ユーザーを追加"),
        new("zh-CN", "ui.text.addnewuser.message", "新增用户"),
        new("zh-HK", "ui.text.addnewuser.message", "新增用戶"),

        new("en-US", "ui.text.addnewuserrole.message", "Add new user role"),
        new("ja-JP", "ui.text.addnewuserrole.message", "ユーザーロールを追加"),
        new("zh-CN", "ui.text.addnewuserrole.message", "新增角色用户"),
        new("zh-HK", "ui.text.addnewuserrole.message", "新增角色用戶"),

        new("en-US", "ui.text.addrolepermissions.message", "Add role menus"),
        new("ja-JP", "ui.text.addrolepermissions.message", "ロールメニューを追加する"),
        new("zh-CN", "ui.text.addrolepermissions.message", "新增角色菜单"),
        new("zh-HK", "ui.text.addrolepermissions.message", "新增角色選單"),

        new("en-US", "ui.text.admincannotbedeleted.message", "Admin cannot be deleted."),
        new("ja-JP", "ui.text.admincannotbedeleted.message", "adminは削除できません。"),
        new("zh-CN", "ui.text.admincannotbedeleted.message", "admin 不能删除。"),
        new("zh-HK", "ui.text.admincannotbedeleted.message", "admin 不能刪除。"),

        new("en-US", "ui.text.admincannotbedisabled.message", "Admin cannot be disabled."),
        new("ja-JP", "ui.text.admincannotbedisabled.message", "adminは無効にできません。"),
        new("zh-CN", "ui.text.admincannotbedisabled.message", "admin 不能停用。"),
        new("zh-HK", "ui.text.admincannotbedisabled.message", "admin 不能停用。"),

        new("en-US", "ui.text.administrator.message", "Administrator"),
        new("ja-JP", "ui.text.administrator.message", "管理者"),
        new("zh-CN", "ui.text.administrator.message", "管理员"),
        new("zh-HK", "ui.text.administrator.message", "管理員"),

        new("en-US", "ui.text.adminmustmaintainthesuperuserrole.message", "Admin must maintain the superuser role."),
        new("ja-JP", "ui.text.adminmustmaintainthesuperuserrole.message", "adminはスーパーユーザーの役割を維持する必要があります。"),
        new("zh-CN", "ui.text.adminmustmaintainthesuperuserrole.message", "admin 必须保持超级角色用户。"),
        new("zh-HK", "ui.text.adminmustmaintainthesuperuserrole.message", "admin 必須保持超級角色用戶。"),

        new("en-US", "ui.text.advancedquery.hint", "Advanced query"),
        new("ja-JP", "ui.text.advancedquery.hint", "高度なクエリ"),
        new("zh-CN", "ui.text.advancedquery.hint", "高级查询"),
        new("zh-HK", "ui.text.advancedquery.hint", "進階查詢"),

        new("en-US", "ui.text.afterlogginginloadusersrolespermissionsu606ee8.message", "After logging in, load system users, system roles, system menus, user roles and role menus."),
        new("ja-JP", "ui.text.afterlogginginloadusersrolespermissionsu606ee8.message", "ログイン後、システムユーザー、システムロール、システムメニュー、ユーザーロール、およびロールメニューを読み込みます。"),
        new("zh-CN", "ui.text.afterlogginginloadusersrolespermissionsu606ee8.message", "登录后加载系统用户、系统角色、系统菜单、用户角色与角色菜单。"),
        new("zh-HK", "ui.text.afterlogginginloadusersrolespermissionsu606ee8.message", "登入後載入系統用戶、系統角色、系統選單、用戶角色與角色選單。"),

        new("en-US", "ui.text.aftertheuploadiscompletedithasbeenmovedt52b29b.success", "After the upload is completed, it has been moved to the backup directory. Source={Src} Target={Dest}"),
        new("ja-JP", "ui.text.aftertheuploadiscompletedithasbeenmovedt52b29b.success", "アップロードが完了し、バックアップディレクトリに移動されました。ソース={Src} ターゲット={Dest}"),
        new("zh-CN", "ui.text.aftertheuploadiscompletedithasbeenmovedt52b29b.success", "上传完成后已移到备份目录 源={Src} 目标={Dest}"),
        new("zh-HK", "ui.text.aftertheuploadiscompletedithasbeenmovedt52b29b.success", "上傳完成後已移到備份目錄 源={Src} 目標={Dest}"),

        new("en-US", "ui.text.ahangfiretaskhasbeendelayeddelaydelay.message", "A Hangfire task has been delayed Delay={Delay}"),
        new("ja-JP", "ui.text.ahangfiretaskhasbeendelayeddelaydelay.message", "Hangfire 単発タスクを延期しました Delay={Delay}"),
        new("zh-CN", "ui.text.ahangfiretaskhasbeendelayeddelaydelay.message", "Hangfire 一次任务已延后 Delay={Delay}"),
        new("zh-HK", "ui.text.ahangfiretaskhasbeendelayeddelaydelay.message", "Hangfire 一次任務已延後 Delay={Delay}"),

        new("en-US", "ui.text.ahangfiretaskhasbeenscheduledatattimezonezone.message", "A Hangfire task has been scheduled At={At} Time zone={Zone}"),
        new("ja-JP", "ui.text.ahangfiretaskhasbeenscheduledatattimezonezone.message", "Hangfire 単発タスクを予約しました At={At} タイムゾーン={Zone}"),
        new("zh-CN", "ui.text.ahangfiretaskhasbeenscheduledatattimezonezone.message", "Hangfire 一次任务已安排 At={At} 时区={Zone}"),
        new("zh-HK", "ui.text.ahangfiretaskhasbeenscheduledatattimezonezone.message", "Hangfire 一次任務已安排 At={At} 時區={Zone}"),

        new("en-US", "ui.text.all.hint", "All"),
        new("ja-JP", "ui.text.all.hint", "すべて"),
        new("zh-CN", "ui.text.all.hint", "全部"),
        new("zh-HK", "ui.text.all.hint", "全部"),

        new("en-US", "ui.text.all.message", "All"),
        new("ja-JP", "ui.text.all.message", "すべて"),
        new("zh-CN", "ui.text.all.message", "全部"),
        new("zh-HK", "ui.text.all.message", "全部"),

        new("en-US", "ui.text.all2.message", "All("),
        new("ja-JP", "ui.text.all2.message", "すべて("),
        new("zh-CN", "ui.text.all2.message", "全部("),
        new("zh-HK", "ui.text.all2.message", "全部("),

        new("en-US", "ui.text.allocate.message", "Allocate"),
        new("ja-JP", "ui.text.allocate.message", "割り当てる"),
        new("zh-CN", "ui.text.allocate.message", "分配"),
        new("zh-HK", "ui.text.allocate.message", "分配"),

        new("en-US", "ui.text.allow.label", "Allow"),
        new("ja-JP", "ui.text.allow.label", "許可"),
        new("zh-CN", "ui.text.allow.label", "允许"),
        new("zh-HK", "ui.text.allow.label", "允許"),

        new("en-US", "ui.text.allpermissions.message", "All menus"),
        new("ja-JP", "ui.text.allpermissions.message", "すべてのメニュー"),
        new("zh-CN", "ui.text.allpermissions.message", "全部菜单"),
        new("zh-HK", "ui.text.allpermissions.message", "全部選單"),

        new("en-US", "ui.text.allpermissionscannotbedeleted.message", "All menus cannot be deleted."),
        new("ja-JP", "ui.text.allpermissionscannotbedeleted.message", "すべてのメニューは削除できません。"),
        new("zh-CN", "ui.text.allpermissionscannotbedeleted.message", "全部菜单不能删除。"),
        new("zh-HK", "ui.text.allpermissionscannotbedeleted.message", "全部選單不能刪除。"),

        new("en-US", "ui.text.applicationinfo.label", "Application"),
        new("ja-JP", "ui.text.applicationinfo.label", "アプリケーション"),
        new("zh-CN", "ui.text.applicationinfo.label", "程序信息"),
        new("zh-HK", "ui.text.applicationinfo.label", "程式資訊"),

        new("en-US", "ui.text.architecture.label", "Architecture"),
        new("ja-JP", "ui.text.architecture.label", "構造"),
        new("zh-CN", "ui.text.architecture.label", "架构"),
        new("zh-HK", "ui.text.architecture.label", "架構"),

        new("en-US", "ui.text.article.fragment", " records."),
        new("ja-JP", "ui.text.article.fragment", " 件。"),
        new("zh-CN", "ui.text.article.fragment", " 条。"),
        new("zh-HK", "ui.text.article.fragment", " 條。"),

        new("en-US", "ui.text.article2.fragment", " records:"),
        new("ja-JP", "ui.text.article2.fragment", " 件："),
        new("zh-CN", "ui.text.article2.fragment", " 条："),
        new("zh-HK", "ui.text.article2.fragment", " 條："),

        new("en-US", "ui.text.articleauthority.fragment", " records, system menus "),
        new("ja-JP", "ui.text.articleauthority.fragment", " 件、システムメニュー "),
        new("zh-CN", "ui.text.articleauthority.fragment", " 条，系统菜单 "),
        new("zh-HK", "ui.text.articleauthority.fragment", " 條，系統選單 "),

        new("en-US", "ui.text.articlerolepermissions.fragment", " records, role menus "),
        new("ja-JP", "ui.text.articlerolepermissions.fragment", " 件、ロールメニュー "),
        new("zh-CN", "ui.text.articlerolepermissions.fragment", " 条，角色菜单 "),
        new("zh-HK", "ui.text.articlerolepermissions.fragment", " 條，角色選單 "),

        new("en-US", "ui.text.assignedpermissions.message", "Assigned system menus:"),
        new("ja-JP", "ui.text.assignedpermissions.message", "割り当て済みシステムメニュー："),
        new("zh-CN", "ui.text.assignedpermissions.message", "已分配系统菜单："),
        new("zh-HK", "ui.text.assignedpermissions.message", "已分配系統選單："),

        new("en-US", "ui.text.assignedrolepermissions.message", "Assigned role menus:"),
        new("ja-JP", "ui.text.assignedrolepermissions.message", "割り当てられたロールメニュー："),
        new("zh-CN", "ui.text.assignedrolepermissions.message", "已分配角色菜单："),
        new("zh-HK", "ui.text.assignedrolepermissions.message", "已分配角色選單："),

        new("en-US", "ui.text.assignedroles.message", "Assigned roles:"),
        new("ja-JP", "ui.text.assignedroles.message", "割り当てられたロール："),
        new("zh-CN", "ui.text.assignedroles.message", "已分配角色："),
        new("zh-HK", "ui.text.assignedroles.message", "已分配角色："),

        new("en-US", "ui.text.assignedusers.message", "Assigned users:"),
        new("ja-JP", "ui.text.assignedusers.message", "割り当て済みユーザー："),
        new("zh-CN", "ui.text.assignedusers.message", "已分配用户："),
        new("zh-HK", "ui.text.assignedusers.message", "已分配用戶："),

        new("en-US", "ui.text.assignpermissions.hint", "Assign system menus"),
        new("ja-JP", "ui.text.assignpermissions.hint", "システムメニューを割り当てる"),
        new("zh-CN", "ui.text.assignpermissions.hint", "分配系统菜单"),
        new("zh-HK", "ui.text.assignpermissions.hint", "分配系統選單"),

        new("en-US", "ui.text.assignpermissions.message", "Assign system menus"),
        new("ja-JP", "ui.text.assignpermissions.message", "システムメニューを割り当てる"),
        new("zh-CN", "ui.text.assignpermissions.message", "分配系统菜单"),
        new("zh-HK", "ui.text.assignpermissions.message", "分配系統選單"),

        new("en-US", "ui.text.assignrolepermissions.message", "Assign role menus"),
        new("ja-JP", "ui.text.assignrolepermissions.message", "ロールメニューを割り当てる"),
        new("zh-CN", "ui.text.assignrolepermissions.message", "分配角色菜单"),
        new("zh-HK", "ui.text.assignrolepermissions.message", "分配角色選單"),

        new("en-US", "ui.text.assignroles.hint", "Assign roles"),
        new("ja-JP", "ui.text.assignroles.hint", "役割を割り当てる"),
        new("zh-CN", "ui.text.assignroles.hint", "分配角色"),
        new("zh-HK", "ui.text.assignroles.hint", "分配角色"),

        new("en-US", "ui.text.assignroles.message", "Assign roles"),
        new("ja-JP", "ui.text.assignroles.message", "役割を割り当てる"),
        new("zh-CN", "ui.text.assignroles.message", "分配角色"),
        new("zh-HK", "ui.text.assignroles.message", "分配角色"),

        new("en-US", "ui.text.assignusers.hint", "Assign users"),
        new("ja-JP", "ui.text.assignusers.hint", "ユーザーの割り当て"),
        new("zh-CN", "ui.text.assignusers.hint", "分配用户"),
        new("zh-HK", "ui.text.assignusers.hint", "分配用戶"),

        new("en-US", "ui.text.assignusers.message", "Assign users"),
        new("ja-JP", "ui.text.assignusers.message", "ユーザーの割り当て"),
        new("zh-CN", "ui.text.assignusers.message", "分配用户"),
        new("zh-HK", "ui.text.assignusers.message", "分配用戶"),

        new("en-US", "ui.text.authenticationpassworderrorthelocalpassw381a37.error", "Authentication password error: The local password has been decrypted successfully (plain text length ="),
        new("ja-JP", "ui.text.authenticationpassworderrorthelocalpassw381a37.error", "認証パスワードエラー：ローカルパスワードの復号化に成功しました（平文の長さ="),
        new("zh-CN", "ui.text.authenticationpassworderrorthelocalpassw381a37.error", "认证密码错误：本地密码已解密成功（明文长度="),
        new("zh-HK", "ui.text.authenticationpassworderrorthelocalpassw381a37.error", "認證密碼錯誤：本地密碼已解密成功（明文長度="),

        new("en-US", "ui.text.authorize.message", "Authorize"),
        new("ja-JP", "ui.text.authorize.message", "権限付与"),
        new("zh-CN", "ui.text.authorize.message", "授权"),
        new("zh-HK", "ui.text.authorize.message", "授權"),

        new("en-US", "ui.text.avatar.label", "Avatar"),
        new("ja-JP", "ui.text.avatar.label", "アバター"),
        new("zh-CN", "ui.text.avatar.label", "头像"),
        new("zh-HK", "ui.text.avatar.label", "頭像"),

        new("en-US", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "Avatar contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "アバターに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "头像包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.avatarcontainsspecialcharacterspleas.invalid", "頭像包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.avatarfiledoesnotexist.message", "Avatar file does not exist."),
        new("ja-JP", "ui.text.avatarfiledoesnotexist.message", "アバターファイルが存在しません。"),
        new("zh-CN", "ui.text.avatarfiledoesnotexist.message", "头像文件不存在。"),
        new("zh-HK", "ui.text.avatarfiledoesnotexist.message", "頭像檔案不存在。"),

        new("en-US", "ui.text.avataronlysupportssvggifpngandjpg.message", "Avatar only supports svg, gif, png, and jpg."),
        new("ja-JP", "ui.text.avataronlysupportssvggifpngandjpg.message", "アバターは svg、gif、png、jpg のみ対応しています。"),
        new("zh-CN", "ui.text.avataronlysupportssvggifpngandjpg.message", "头像只支持 svg、gif、png、jpg。"),
        new("zh-HK", "ui.text.avataronlysupportssvggifpngandjpg.message", "頭像只支援 svg、gif、png、jpg。"),

        new("en-US", "ui.text.b3.invalid", "Unit B cannot exceed 3 characters"),
        new("ja-JP", "ui.text.b3.invalid", "単位Bは3文字を超えることはできません"),
        new("zh-CN", "ui.text.b3.invalid", "单位B长度不能超过3个字符"),
        new("zh-HK", "ui.text.b3.invalid", "單位B長度不能超過3個字元"),

        new("en-US", "ui.text.backfilecompressesbymonthskippingduplicab2ecdf.message", "BackFile Compresses by month skipping duplicate entries (does not overwrite) Entry={Entry} File={File}"),
        new("ja-JP", "ui.text.backfilecompressesbymonthskippingduplicab2ecdf.message", "BackFile 月次圧縮で重複エントリをスキップ（上書きしない） Entry={Entry} File={File}"),
        new("zh-CN", "ui.text.backfilecompressesbymonthskippingduplicab2ecdf.message", "BackFile 按月压缩跳过重复条目（不覆盖） Entry={Entry} File={File}"),
        new("zh-HK", "ui.text.backfilecompressesbymonthskippingduplicab2ecdf.message", "BackFile 按月壓縮跳過重複條目（不覆蓋） Entry={Entry} File={File}"),

        new("en-US", "ui.text.backfilecompressesunprocessedbulkfilesonfddf6d.message", "BackFile Compresses unprocessed bulk files on a monthly basis Dir={Dir}"),
        new("ja-JP", "ui.text.backfilecompressesunprocessedbulkfilesonfddf6d.message", "BackFile 月次圧縮の対象個別ファイルなし Dir={Dir}"),
        new("zh-CN", "ui.text.backfilecompressesunprocessedbulkfilesonfddf6d.message", "BackFile 按月压缩无待处理散文件 Dir={Dir}"),
        new("zh-HK", "ui.text.backfilecompressesunprocessedbulkfilesonfddf6d.message", "BackFile 按月壓縮無待處理散檔案 Dir={Dir}"),

        new("en-US", "ui.text.backfilecompresseswrittenentriesbymonthe1370eb.message", "BackFile compresses written entries by month Entry={Entry} File={File} Bytes={Bytes}"),
        new("ja-JP", "ui.text.backfilecompresseswrittenentriesbymonthe1370eb.message", "BackFile 月次圧縮でエントリを書き込み Entry={Entry} File={File} Bytes={Bytes}"),
        new("zh-CN", "ui.text.backfilecompresseswrittenentriesbymonthe1370eb.message", "BackFile 按月压缩写入条目 Entry={Entry} File={File} Bytes={Bytes}"),
        new("zh-HK", "ui.text.backfilecompresseswrittenentriesbymonthe1370eb.message", "BackFile 按月壓縮寫入條目 Entry={Entry} File={File} Bytes={Bytes}"),

        new("en-US", "ui.text.backfilecompressioncompletedonamonthlyba2442c9.success", "BackFile Compression completed on a monthly basis Zip={Zip} Packed={Packed} Deleted={Deleted}"),
        new("ja-JP", "ui.text.backfilecompressioncompletedonamonthlyba2442c9.success", "BackFile 月次圧縮完了 Zip={Zip} Packed={Packed} Deleted={Deleted}"),
        new("zh-CN", "ui.text.backfilecompressioncompletedonamonthlyba2442c9.success", "BackFile 按月压缩完成 Zip={Zip} Packed={Packed} Deleted={Deleted}"),
        new("zh-HK", "ui.text.backfilecompressioncompletedonamonthlyba2442c9.success", "BackFile 按月壓縮完成 Zip={Zip} Packed={Packed} Deleted={Deleted}"),

        new("en-US", "ui.text.backfilecompressionendsbymonthzipszips.message", "BackFile compression ends by month Zips=[{Zips}]"),
        new("ja-JP", "ui.text.backfilecompressionendsbymonthzipszips.message", "BackFile 月次圧縮終了 Zips=[{Zips}]"),
        new("zh-CN", "ui.text.backfilecompressionendsbymonthzipszips.message", "BackFile 按月压缩结束 Zips=[{Zips}]"),
        new("zh-HK", "ui.text.backfilecompressionendsbymonthzipszips.message", "BackFile 按月壓縮結束 Zips=[{Zips}]"),

        new("en-US", "ui.text.backfilecompressionfailedtriggertrigger.error", "BackFile compression failed Trigger={Trigger}"),
        new("ja-JP", "ui.text.backfilecompressionfailedtriggertrigger.error", "BackFile 圧縮失敗 Trigger={Trigger}"),
        new("zh-CN", "ui.text.backfilecompressionfailedtriggertrigger.error", "BackFile 压缩失败 Trigger={Trigger}"),
        new("zh-HK", "ui.text.backfilecompressionfailedtriggertrigger.error", "BackFile 壓縮失敗 Trigger={Trigger}"),

        new("en-US", "ui.text.backfilecompressionresulttriggertriggert38bcab.message", "BackFile compression result Trigger={Trigger} Tag={Tag} Month={Month} Zips=[{Zips}]"),
        new("ja-JP", "ui.text.backfilecompressionresulttriggertriggert38bcab.message", "BackFile 圧縮結果 Trigger={Trigger} Tag={Tag} Month={Month} Zips=[{Zips}]"),
        new("zh-CN", "ui.text.backfilecompressionresulttriggertriggert38bcab.message", "BackFile 压缩结果 Trigger={Trigger} Tag={Tag} Month={Month} Zips=[{Zips}]"),
        new("zh-HK", "ui.text.backfilecompressionresulttriggertriggert38bcab.message", "BackFile 壓縮結果 Trigger={Trigger} Tag={Tag} Month={Month} Zips=[{Zips}]"),

        new("en-US", "ui.text.backfiledeleteloosefilesaftermonthlycomp493faa.message", "BackFile Delete loose files after monthly compression File={File}"),
        new("ja-JP", "ui.text.backfiledeleteloosefilesaftermonthlycomp493faa.message", "BackFile 月次圧縮後に個別ファイルを削除 File={File}"),
        new("zh-CN", "ui.text.backfiledeleteloosefilesaftermonthlycomp493faa.message", "BackFile 按月压缩后删除散文件 File={File}"),
        new("zh-HK", "ui.text.backfiledeleteloosefilesaftermonthlycomp493faa.message", "BackFile 按月壓縮後刪除散檔案 File={File}"),

        new("en-US", "ui.text.backfilefailedtodeletebulkfilesaftermontc17950.error", "BackFile failed to delete bulk files after monthly compression File={File}"),
        new("ja-JP", "ui.text.backfilefailedtodeletebulkfilesaftermontc17950.error", "BackFile 月次圧縮後の個別ファイル削除に失敗 File={File}"),
        new("zh-CN", "ui.text.backfilefailedtodeletebulkfilesaftermontc17950.error", "BackFile 按月压缩后删除散文件失败 File={File}"),
        new("zh-HK", "ui.text.backfilefailedtodeletebulkfilesaftermontc17950.error", "BackFile 按月壓縮後刪除散檔案失敗 File={File}"),

        new("en-US", "ui.text.backfileiscompressedbymonthmonthmonthzip3be507.message", "BackFile is compressed by month Month={Month} Zip={Zip} Tag={Tag} Mode=Create Files={Count} Bytes={Bytes} List=[{List}]"),
        new("ja-JP", "ui.text.backfileiscompressedbymonthmonthmonthzip3be507.message", "BackFileを月ごとに圧縮処理 Month={Month} Zip={Zip} Tag={Tag} Mode=Create Files={Count} Bytes={Bytes} List=[{List}]"),
        new("zh-CN", "ui.text.backfileiscompressedbymonthmonthmonthzip3be507.message", "BackFile 按月压缩处理 Month={Month} Zip={Zip} Tag={Tag} Mode=Create Files={Count} Bytes={Bytes} List=[{List}]"),
        new("zh-HK", "ui.text.backfileiscompressedbymonthmonthmonthzip3be507.message", "BackFile 按月壓縮處理 Month={Month} Zip={Zip} Tag={Tag} Mode=Create Files={Count} Bytes={Bytes} List=[{List}]"),

        new("en-US", "ui.text.backfilemonthlycompressionarchivecomplet1958d0.success", "BackFile Monthly compression archive completed Zip={Zip} ZipBytes={ZipBytes} Entries={Count}"),
        new("ja-JP", "ui.text.backfilemonthlycompressionarchivecomplet1958d0.success", "BackFile 月次圧縮アーカイブ完了 Zip={Zip} ZipBytes={ZipBytes} Entries={Count}"),
        new("zh-CN", "ui.text.backfilemonthlycompressionarchivecomplet1958d0.success", "BackFile 按月压缩归档完成 Zip={Zip} ZipBytes={ZipBytes} Entries={Count}"),
        new("zh-HK", "ui.text.backfilemonthlycompressionarchivecomplet1958d0.success", "BackFile 按月壓縮歸檔完成 Zip={Zip} ZipBytes={ZipBytes} Entries={Count}"),

        new("en-US", "ui.text.backfilemonthlycompressiondeleteemptyzip9c96d6.error", "BackFile monthly compression delete empty Zip failed Zip={Zip}"),
        new("ja-JP", "ui.text.backfilemonthlycompressiondeleteemptyzip9c96d6.error", "BackFile 月次圧縮で空の Zip 削除に失敗 Zip={Zip}"),
        new("zh-CN", "ui.text.backfilemonthlycompressiondeleteemptyzip9c96d6.error", "BackFile 按月压缩删除空 Zip 失败 Zip={Zip}"),
        new("zh-HK", "ui.text.backfilemonthlycompressiondeleteemptyzip9c96d6.error", "BackFile 按月壓縮刪除空 Zip 失敗 Zip={Zip}"),

        new("en-US", "ui.text.backfilemonthlycompressionhasnovalidentr0f6b42.message", "BackFile monthly compression has no valid entries, empty Zip={Zip} has been deleted"),
        new("ja-JP", "ui.text.backfilemonthlycompressionhasnovalidentr0f6b42.message", "BackFile 月次圧縮に有効なエントリがないため空の Zip を削除 Zip={Zip}"),
        new("zh-CN", "ui.text.backfilemonthlycompressionhasnovalidentr0f6b42.message", "BackFile 按月压缩无有效条目，已删除空 Zip={Zip}"),
        new("zh-HK", "ui.text.backfilemonthlycompressionhasnovalidentr0f6b42.message", "BackFile 按月壓縮無有效條目，已刪除空 Zip={Zip}"),

        new("en-US", "ui.text.backfilemonthlycompressionscancompleteds22b947.success", "BackFile Monthly compression scan completed Scanned={Scanned} Months={Months} SkipZip={SkipZip} SkipName={SkipName} SkipFilter={SkipFilter}"),
        new("ja-JP", "ui.text.backfilemonthlycompressionscancompleteds22b947.success", "BackFile 月次圧縮スキャン完了 Scanned={Scanned} Months={Months} SkipZip={SkipZip} SkipName={SkipName} SkipFilter={SkipFilter}"),
        new("zh-CN", "ui.text.backfilemonthlycompressionscancompleteds22b947.success", "BackFile 按月压缩扫描完成 Scanned={Scanned} Months={Months} SkipZip={SkipZip} SkipName={SkipName} SkipFilter={SkipFilter}"),
        new("zh-HK", "ui.text.backfilemonthlycompressionscancompleteds22b947.success", "BackFile 按月壓縮掃描完成 Scanned={Scanned} Months={Months} SkipZip={SkipZip} SkipName={SkipName} SkipFilter={SkipFilter}"),

        new("en-US", "ui.text.backfilemonthlycompressionskipdirectoryd58698c.message", "BackFile monthly compression skip: directory does not exist Dir={Dir}"),
        new("ja-JP", "ui.text.backfilemonthlycompressionskipdirectoryd58698c.message", "BackFile 月次圧縮をスキップ：ディレクトリが存在しません Dir={Dir}"),
        new("zh-CN", "ui.text.backfilemonthlycompressionskipdirectoryd58698c.message", "BackFile 按月压缩跳过：目录不存在 Dir={Dir}"),
        new("zh-HK", "ui.text.backfilemonthlycompressionskipdirectoryd58698c.message", "BackFile 按月壓縮跳過：目錄不存在 Dir={Dir}"),

        new("en-US", "ui.text.backfilemonthlycompressionskippedbackupd967842.message", "BackFile monthly compression skipped: backup directory empty"),
        new("ja-JP", "ui.text.backfilemonthlycompressionskippedbackupd967842.message", "BackFile 月次圧縮をスキップ：バックアップディレクトリが空です"),
        new("zh-CN", "ui.text.backfilemonthlycompressionskippedbackupd967842.message", "BackFile 按月压缩跳过：备份目录为空"),
        new("zh-HK", "ui.text.backfilemonthlycompressionskippedbackupd967842.message", "BackFile 按月壓縮跳過：備份目錄為空"),

        new("en-US", "ui.text.backfilemonthlycompressionstartsdirdircu6742cf.message", "BackFile Monthly compression starts Dir={Dir} CurrentMonth={Month} Mode={Mode} Filter={Filter} Tag={Tag}"),
        new("ja-JP", "ui.text.backfilemonthlycompressionstartsdirdircu6742cf.message", "BackFile 月次圧縮開始 Dir={Dir} CurrentMonth={Month} Mode={Mode} Filter={Filter} Tag={Tag}"),
        new("zh-CN", "ui.text.backfilemonthlycompressionstartsdirdircu6742cf.message", "BackFile 按月压缩开始 Dir={Dir} CurrentMonth={Month} Mode={Mode} Filter={Filter} Tag={Tag}"),
        new("zh-HK", "ui.text.backfilemonthlycompressionstartsdirdircu6742cf.message", "BackFile 按月壓縮開始 Dir={Dir} CurrentMonth={Month} Mode={Mode} Filter={Filter} Tag={Tag}"),

        new("en-US", "ui.text.backup.label", "Backup"),
        new("ja-JP", "ui.text.backup.label", "バックアップ"),
        new("zh-CN", "ui.text.backup.label", "备份"),
        new("zh-HK", "ui.text.backup.label", "備份"),

        new("en-US", "ui.text.backupcompressing.message", "Backup compressing"),
        new("ja-JP", "ui.text.backupcompressing.message", "バックアップの圧縮"),
        new("zh-CN", "ui.text.backupcompressing.message", "备份压缩中"),
        new("zh-HK", "ui.text.backupcompressing.message", "備份壓縮中"),

        new("en-US", "ui.text.backupcompression.label", "Backup compression"),
        new("ja-JP", "ui.text.backupcompression.label", "バックアップの圧縮"),
        new("zh-CN", "ui.text.backupcompression.label", "备份压缩"),
        new("zh-HK", "ui.text.backupcompression.label", "備份壓縮"),

        new("en-US", "ui.text.backupcompressioncompleted.success", "Backup compression completed"),
        new("ja-JP", "ui.text.backupcompressioncompleted.success", "バックアップの圧縮が完了しました"),
        new("zh-CN", "ui.text.backupcompressioncompleted.success", "备份压缩完成"),
        new("zh-HK", "ui.text.backupcompressioncompleted.success", "備份壓縮完成"),

        new("en-US", "ui.text.backupcompressioncompleted2.success", "Backup compression completed ("),
        new("ja-JP", "ui.text.backupcompressioncompleted2.success", "バックアップ圧縮が完了しました ("),
        new("zh-CN", "ui.text.backupcompressioncompleted2.success", "备份压缩已完成（"),
        new("zh-HK", "ui.text.backupcompressioncompleted2.success", "備份壓縮已完成（"),

        new("en-US", "ui.text.backupcompressionfailed.fragment", "Backup compression failed ("),
        new("ja-JP", "ui.text.backupcompressionfailed.fragment", "バックアップ圧縮に失敗しました ("),
        new("zh-CN", "ui.text.backupcompressionfailed.fragment", " 备份压缩失败（"),
        new("zh-HK", "ui.text.backupcompressionfailed.fragment", " 備份壓縮失敗（"),

        new("en-US", "ui.text.backupcompressionfailed2.error", "Backup compression failed ("),
        new("ja-JP", "ui.text.backupcompressionfailed2.error", "バックアップ圧縮に失敗しました ("),
        new("zh-CN", "ui.text.backupcompressionfailed2.error", "备份压缩失败（"),
        new("zh-HK", "ui.text.backupcompressionfailed2.error", "備份壓縮失敗（"),

        new("en-US", "ui.text.backupcompressionsuccessful.fragment", "Backup compression successful ("),
        new("ja-JP", "ui.text.backupcompressionsuccessful.fragment", "バックアップ圧縮が成功しました ("),
        new("zh-CN", "ui.text.backupcompressionsuccessful.fragment", " 备份压缩成功（"),
        new("zh-HK", "ui.text.backupcompressionsuccessful.fragment", " 備份壓縮成功（"),

        new("en-US", "ui.text.backupdirectory.message", "Backup directory:"),
        new("ja-JP", "ui.text.backupdirectory.message", "バックアップディレクトリ:"),
        new("zh-CN", "ui.text.backupdirectory.message", "备份目录："),
        new("zh-HK", "ui.text.backupdirectory.message", "備份目錄："),

        new("en-US", "ui.text.backupfilename.message", "Backup file name"),
        new("ja-JP", "ui.text.backupfilename.message", "バックアップファイル名"),
        new("zh-CN", "ui.text.backupfilename.message", "备份文件名"),
        new("zh-HK", "ui.text.backupfilename.message", "備份檔案名"),

        new("en-US", "ui.text.backupfilenamecontainsspecialcharact.invalid", "Backup file name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.backupfilenamecontainsspecialcharact.invalid", "バックアップファイル名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.backupfilenamecontainsspecialcharact.invalid", "备份文件名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.backupfilenamecontainsspecialcharact.invalid", "備份檔案名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.backuppath.message", "Backup path"),
        new("ja-JP", "ui.text.backuppath.message", "バックアップパス"),
        new("zh-CN", "ui.text.backuppath.message", "备份路径"),
        new("zh-HK", "ui.text.backuppath.message", "備份路徑"),

        new("en-US", "ui.text.backuppathcontainsspecialcharactersp.invalid", "Backup path contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.backuppathcontainsspecialcharactersp.invalid", "バックアップパスに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.backuppathcontainsspecialcharactersp.invalid", "备份路径包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.backuppathcontainsspecialcharactersp.invalid", "備份路徑包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.bannednamedisableinitdbcodefirstfromcrea2f3fc2.message", "{banned.Name} Disable InitDb/CodeFirst from creating tables. Initialization only allows Takt_Wpf_MesAccdb_OperLog and Takt_Wpf_MesAccdb_FileLog."),
        new("ja-JP", "ui.text.bannednamedisableinitdbcodefirstfromcrea2f3fc2.message", "{banned.Name} InitDb/CodeFirst によるテーブルの作成を無効にします。初期化では、Takt_Wpf_MesAccdb_OperLog と Takt_Wpf_MesAccdb_FileLog のみが許可されます。"),
        new("zh-CN", "ui.text.bannednamedisableinitdbcodefirstfromcrea2f3fc2.message", "{banned.Name} 禁止 InitDb / CodeFirst 建表。初始化只允许 Takt_Wpf_MesAccdb_OperLog 与 Takt_Wpf_MesAccdb_FileLog。"),
        new("zh-HK", "ui.text.bannednamedisableinitdbcodefirstfromcrea2f3fc2.message", "{banned.Name} 禁止 InitDb / CodeFirst 建表。初始化只允許 Takt_Wpf_MesAccdb_OperLog 與 Takt_Wpf_MesAccdb_FileLog。"),

        new("en-US", "ui.text.baruserrole.fragment", " records, user roles "),
        new("ja-JP", "ui.text.baruserrole.fragment", " 件、ユーザーロール "),
        new("zh-CN", "ui.text.baruserrole.fragment", " 条，角色用户 "),
        new("zh-HK", "ui.text.baruserrole.fragment", " 條，角色用戶 "),

        new("en-US", "ui.text.basicunit.message", "Basic unit"),
        new("ja-JP", "ui.text.basicunit.message", "基本単位"),
        new("zh-CN", "ui.text.basicunit.message", "基本单位"),
        new("zh-HK", "ui.text.basicunit.message", "基本單位"),

        new("en-US", "ui.text.basicunitcontainsspecialcharacterspl.invalid", "Basic unit contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.basicunitcontainsspecialcharacterspl.invalid", "基本単位に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.basicunitcontainsspecialcharacterspl.invalid", "基本单位包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.basicunitcontainsspecialcharacterspl.invalid", "基本單位包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.batch.message", "Batch"),
        new("ja-JP", "ui.text.batch.message", "ロット"),
        new("zh-CN", "ui.text.batch.message", "批次"),
        new("zh-HK", "ui.text.batch.message", "批次"),

        new("en-US", "ui.text.batchcontainsspecialcharactersplease.invalid", "Batch contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.batchcontainsspecialcharactersplease.invalid", "ロットに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.batchcontainsspecialcharactersplease.invalid", "批次包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.batchcontainsspecialcharactersplease.invalid", "批次包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.batchmanagement.message", "Batch management"),
        new("ja-JP", "ui.text.batchmanagement.message", "ロット管理"),
        new("zh-CN", "ui.text.batchmanagement.message", "批次管理"),
        new("zh-HK", "ui.text.batchmanagement.message", "批次管理"),

        new("en-US", "ui.text.batchmanagementcontainsspecialcharac.invalid", "Batch management contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.batchmanagementcontainsspecialcharac.invalid", "ロット管理に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.batchmanagementcontainsspecialcharac.invalid", "批次管理包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.batchmanagementcontainsspecialcharac.invalid", "批次管理包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.beattechnologycoltd.message", "Takt Technologies Co., Ltd."),
        new("ja-JP", "ui.text.beattechnologycoltd.message", "節拍科技有限公司"),
        new("zh-CN", "ui.text.beattechnologycoltd.message", "节拍科技有限公司"),
        new("zh-HK", "ui.text.beattechnologycoltd.message", "節拍科技有限公司"),

        new("en-US", "ui.text.bindlocalpasswords.hint", "Enter every password that the current Windows user cannot decrypt"),
        new("ja-JP", "ui.text.bindlocalpasswords.hint", "現在の Windows ユーザーが復号できないパスワードをすべて入力"),
        new("zh-CN", "ui.text.bindlocalpasswords.hint", "一次输入当前 Windows 用户无法解密的全部密码"),
        new("zh-HK", "ui.text.bindlocalpasswords.hint", "一次輸入目前 Windows 用戶無法解密的全部密碼"),

        new("en-US", "ui.text.bindlocalpasswords.message", "Passwords in the installer were encrypted under another computer's Windows user, so the current user cannot decrypt them. Enter all required passwords in this dialog. The program will re-encrypt them with the current Windows user and write them back to the configuration. After success, reopen the program."),
        new("ja-JP", "ui.text.bindlocalpasswords.message", "インストールパッケージ内のパスワードは別のコンピューターの Windows ユーザーで暗号化されているため、現在のユーザーでは復号できません。必要なパスワードをこの画面で一度に入力してください。プログラムは現在の Windows ユーザーで再暗号化して設定に書き戻します。成功したらプログラムを再度開いてください。"),
        new("zh-CN", "ui.text.bindlocalpasswords.message", "安装包中的密码是在另一台电脑的 Windows 用户下加密的，当前用户无法解密。请在此一次输入需要的密码，程序会用当前 Windows 用户重新加密并写回配置。成功后请重新打开程序。"),
        new("zh-HK", "ui.text.bindlocalpasswords.message", "安裝包中的密碼是在另一台電腦的 Windows 用戶下加密的，目前用戶無法解密。請在此一次輸入需要的密碼，程式會用目前 Windows 用戶重新加密並寫回設定。成功後請重新開啟程式。"),

        new("en-US", "ui.text.bindlocalpasswords.title", "Bind local passwords"),
        new("ja-JP", "ui.text.bindlocalpasswords.title", "本機パスワードを登録"),
        new("zh-CN", "ui.text.bindlocalpasswords.title", "绑定本机密码"),
        new("zh-HK", "ui.text.bindlocalpasswords.title", "綁定本機密碼"),

        new("en-US", "ui.text.bindlocalpasswordscancelled.error", "Password re-encryption was cancelled. The current Windows user cannot decrypt the packaged secrets."),
        new("ja-JP", "ui.text.bindlocalpasswordscancelled.error", "パスワードの再暗号化がキャンセルされました。現在の Windows ユーザーではパッケージ内の暗号文を復号できません。"),
        new("zh-CN", "ui.text.bindlocalpasswordscancelled.error", "已取消重新加密密码，当前 Windows 用户无法解密安装包中的密文。"),
        new("zh-HK", "ui.text.bindlocalpasswordscancelled.error", "已取消重新加密密碼，目前 Windows 用戶無法解密安裝包中的密文。"),

        new("en-US", "ui.text.bindlocalpasswordssaved.success", "Password input succeeded"),
        new("ja-JP", "ui.text.bindlocalpasswordssaved.success", "パスワードの入力に成功しました"),
        new("zh-CN", "ui.text.bindlocalpasswordssaved.success", "密码输入成功"),
        new("zh-HK", "ui.text.bindlocalpasswordssaved.success", "密碼輸入成功"),

        new("en-US", "ui.text.biz.message", "Biz validation DTO is not configured:"),
        new("ja-JP", "ui.text.biz.message", "Biz 検証転送オブジェクトが設定されていません："),
        new("zh-CN", "ui.text.biz.message", "未配置 Biz 校验传输对象："),
        new("zh-HK", "ui.text.biz.message", "未設定 Biz 校驗傳輸對象："),

        new("en-US", "ui.text.bom4.invalid", "BOM number cannot exceed 4 characters"),
        new("ja-JP", "ui.text.bom4.invalid", "BOM番号は4文字を超えることはできません"),
        new("zh-CN", "ui.text.bom4.invalid", "BOM番号长度不能超过4个字符"),
        new("zh-HK", "ui.text.bom4.invalid", "BOM番號長度不能超過4個字元"),

        new("en-US", "ui.text.bomeffectivedate.message", "BOM effective date"),
        new("ja-JP", "ui.text.bomeffectivedate.message", "BOM有効日"),
        new("zh-CN", "ui.text.bomeffectivedate.message", "BOM生效日期"),
        new("zh-HK", "ui.text.bomeffectivedate.message", "BOM生效日期"),

        new("en-US", "ui.text.bomeffectivedateyyyymmddcontainsspec.invalid", "BOM effective date（yyyyMMdd） contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.bomeffectivedateyyyymmddcontainsspec.invalid", "BOM有効日（yyyyMMdd）に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.bomeffectivedateyyyymmddcontainsspec.invalid", "BOM生效日期（yyyyMMdd）包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.bomeffectivedateyyyymmddcontainsspec.invalid", "BOM生效日期（yyyyMMdd）包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.bomnumber.message", "BOM number"),
        new("ja-JP", "ui.text.bomnumber.message", "BOM番号"),
        new("zh-CN", "ui.text.bomnumber.message", "BOM番号"),
        new("zh-HK", "ui.text.bomnumber.message", "BOM番號"),

        new("en-US", "ui.text.bomnumbercontainsspecialcharacterspl.invalid", "BOM number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.bomnumbercontainsspecialcharacterspl.invalid", "BOM番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.bomnumbercontainsspecialcharacterspl.invalid", "BOM番号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.bomnumbercontainsspecialcharacterspl.invalid", "BOM番號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.bomyyyymmdd8.invalid", "BOM effective date (yyyyMMdd) cannot exceed 8 characters"),
        new("ja-JP", "ui.text.bomyyyymmdd8.invalid", "BOM有効日（yyyyMMdd）は8文字を超えることはできません"),
        new("zh-CN", "ui.text.bomyyyymmdd8.invalid", "BOM生效日期（yyyyMMdd）长度不能超过8个字符"),
        new("zh-HK", "ui.text.bomyyyymmdd8.invalid", "BOM生效日期（yyyyMMdd）長度不能超過8個字元"),

        new("en-US", "ui.text.bouncycastledecryptedsuccessfullyciphert7f17cd.success", "BouncyCastle decrypted successfully. Ciphertext length={CipherLen} Plaintext length={PlainLen}"),
        new("ja-JP", "ui.text.bouncycastledecryptedsuccessfullyciphert7f17cd.success", "BouncyCastle 復号成功 暗号文長={CipherLen} 平文長={PlainLen}"),
        new("zh-CN", "ui.text.bouncycastledecryptedsuccessfullyciphert7f17cd.success", "BouncyCastle 解密成功 密文长度={CipherLen} 明文长度={PlainLen}"),
        new("zh-HK", "ui.text.bouncycastledecryptedsuccessfullyciphert7f17cd.success", "BouncyCastle 解密成功 密文長度={CipherLen} 明文長度={PlainLen}"),

        new("en-US", "ui.text.bouncycastledecryptionbc1ciphertextisnot011364.message", "BouncyCastle decryption: BC1 ciphertext is not legal Base64 ciphertext length={Len}"),
        new("ja-JP", "ui.text.bouncycastledecryptionbc1ciphertextisnot011364.message", "BouncyCastle 復号：BC1 暗号文が有効な Base64 ではありません 暗号文長={Len}"),
        new("zh-CN", "ui.text.bouncycastledecryptionbc1ciphertextisnot011364.message", "BouncyCastle 解密：BC1 密文不是合法 Base64 密文长度={Len}"),
        new("zh-HK", "ui.text.bouncycastledecryptionbc1ciphertextisnot011364.message", "BouncyCastle 解密：BC1 密文不是合法 Base64 密文長度={Len}"),

        new("en-US", "ui.text.bouncycastledecryptionbc1ciphertextlengt377738.message", "BouncyCastle decryption: BC1 ciphertext length is insufficient. Ciphertext length={Len}"),
        new("ja-JP", "ui.text.bouncycastledecryptionbc1ciphertextlengt377738.message", "BouncyCastle 復号：BC1 暗号文の長さが不足しています 暗号文長={Len}"),
        new("zh-CN", "ui.text.bouncycastledecryptionbc1ciphertextlengt377738.message", "BouncyCastle 解密：BC1 密文长度不足 密文长度={Len}"),
        new("zh-HK", "ui.text.bouncycastledecryptionbc1ciphertextlengt377738.message", "BouncyCastle 解密：BC1 密文長度不足 密文長度={Len}"),

        new("en-US", "ui.text.bouncycastledecryptionciphertextisnotinbea06f2.message", "BouncyCastle decryption: ciphertext is not in BC1 format. Ciphertext length={Len}"),
        new("ja-JP", "ui.text.bouncycastledecryptionciphertextisnotinbea06f2.message", "BouncyCastle 復号：暗号文が BC1 形式ではありません 暗号文長={Len}"),
        new("zh-CN", "ui.text.bouncycastledecryptionciphertextisnotinbea06f2.message", "BouncyCastle 解密：密文不是 BC1 格式 密文长度={Len}"),
        new("zh-HK", "ui.text.bouncycastledecryptionciphertextisnotinbea06f2.message", "BouncyCastle 解密：密文不是 BC1 格式 密文長度={Len}"),

        new("en-US", "ui.text.bouncycastledecryptionfailedciphertextlengthlen.error", "BouncyCastle decryption failed ciphertext length={Len}"),
        new("ja-JP", "ui.text.bouncycastledecryptionfailedciphertextlengthlen.error", "BouncyCastle 復号失敗 暗号文長={Len}"),
        new("zh-CN", "ui.text.bouncycastledecryptionfailedciphertextlengthlen.error", "BouncyCastle 解密失败 密文长度={Len}"),
        new("zh-HK", "ui.text.bouncycastledecryptionfailedciphertextlengthlen.error", "BouncyCastle 解密失敗 密文長度={Len}"),

        new("en-US", "ui.text.bouncycastledecryptiontheciphertextisempty.message", "BouncyCastle decryption: the ciphertext is empty"),
        new("ja-JP", "ui.text.bouncycastledecryptiontheciphertextisempty.message", "BouncyCastle 復号：暗号文が空です"),
        new("zh-CN", "ui.text.bouncycastledecryptiontheciphertextisempty.message", "BouncyCastle 解密：密文为空"),
        new("zh-HK", "ui.text.bouncycastledecryptiontheciphertextisempty.message", "BouncyCastle 解密：密文為空"),

        new("en-US", "ui.text.bouncycastledecryptssuccessfullybutplaine54180.success", "BouncyCastle decrypts successfully but plaintext is empty. Ciphertext length={Len}"),
        new("ja-JP", "ui.text.bouncycastledecryptssuccessfullybutplaine54180.success", "BouncyCastle 復号成功ですが平文が空です 暗号文長={Len}"),
        new("zh-CN", "ui.text.bouncycastledecryptssuccessfullybutplaine54180.success", "BouncyCastle 解密成功但明文为空 密文长度={Len}"),
        new("zh-HK", "ui.text.bouncycastledecryptssuccessfullybutplaine54180.success", "BouncyCastle 解密成功但明文為空 密文長度={Len}"),

        new("en-US", "ui.text.builtin.label", "Built-in"),
        new("ja-JP", "ui.text.builtin.label", "組み込みかどうか"),
        new("zh-CN", "ui.text.builtin.label", "是否内置"),
        new("zh-HK", "ui.text.builtin.label", "是否內置"),

        new("en-US", "ui.text.builtinrolescannotbeadded.message", "Built-in roles cannot be added:"),
        new("ja-JP", "ui.text.builtinrolescannotbeadded.message", "組み込みの役割は追加できません："),
        new("zh-CN", "ui.text.builtinrolescannotbeadded.message", "内置角色不能新增："),
        new("zh-HK", "ui.text.builtinrolescannotbeadded.message", "內置角色不能新增："),

        new("en-US", "ui.text.builtinrolescannotbedeleted.message", "Built-in roles cannot be deleted:"),
        new("ja-JP", "ui.text.builtinrolescannotbedeleted.message", "組み込みの役割は削除できません："),
        new("zh-CN", "ui.text.builtinrolescannotbedeleted.message", "内置角色不能删除："),
        new("zh-HK", "ui.text.builtinrolescannotbedeleted.message", "內置角色不能刪除："),

        new("en-US", "ui.text.bulkmaterials.message", "Bulk materials"),
        new("ja-JP", "ui.text.bulkmaterials.message", "ばら積み品目"),
        new("zh-CN", "ui.text.bulkmaterials.message", "散装物料"),
        new("zh-HK", "ui.text.bulkmaterials.message", "散裝物料"),

        new("en-US", "ui.text.bulkmaterialscontainsspecialcharacte.invalid", "Bulk materials contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.bulkmaterialscontainsspecialcharacte.invalid", "ばら積み品目に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.bulkmaterialscontainsspecialcharacte.invalid", "散装物料包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.bulkmaterialscontainsspecialcharacte.invalid", "散裝物料包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.butthesmtpserverrefusedauthentication.fragment", "), but the SMTP server refused authentication."),
        new("ja-JP", "ui.text.butthesmtpserverrefusedauthentication.fragment", ")、しかし SMTP サーバーは認証を拒否しました。"),
        new("zh-CN", "ui.text.butthesmtpserverrefusedauthentication.fragment", "），但 SMTP 服务器拒绝认证。"),
        new("zh-HK", "ui.text.butthesmtpserverrefusedauthentication.fragment", "），但 SMTP 伺服器拒絕認證。"),

        new("en-US", "ui.text.button.message", "Button"),
        new("ja-JP", "ui.text.button.message", "ボタン"),
        new("zh-CN", "ui.text.button.message", "按钮"),
        new("zh-HK", "ui.text.button.message", "按鈕"),

        new("en-US", "ui.text.buttonstylenotfound.message", "Button style not found `"),
        new("ja-JP", "ui.text.buttonstylenotfound.message", "ボタンのスタイルが見つかりません `"),
        new("zh-CN", "ui.text.buttonstylenotfound.message", "未找到按钮样式 `"),
        new("zh-HK", "ui.text.buttonstylenotfound.message", "未找到按鈕樣式 `"),

        new("en-US", "ui.text.byusingthissoftwareyouagreetoabidebythef67d199.message", "By using this software, you agree to abide by the following terms of service:"),
        new("ja-JP", "ui.text.byusingthissoftwareyouagreetoabidebythef67d199.message", "本ソフトウェアを使用することにより、以下のサービス利用規約に同意したものとみなされます。"),
        new("zh-CN", "ui.text.byusingthissoftwareyouagreetoabidebythef67d199.message", "使用本软件即表示您同意遵守以下服务条款："),
        new("zh-HK", "ui.text.byusingthissoftwareyouagreetoabidebythef67d199.message", "使用本軟件即表示您同意遵守以下服務條款："),

        new("en-US", "ui.text.cache.label", "Cache "),
        new("ja-JP", "ui.text.cache.label", "キャッシュ "),
        new("zh-CN", "ui.text.cache.label", "缓存 "),
        new("zh-HK", "ui.text.cache.label", "緩存 "),

        new("en-US", "ui.text.calculaterhythmadjustbalanceandstabilize59b46b.label", "Calculate takt · Balance the line · Stabilize production"),
        new("ja-JP", "ui.text.calculaterhythmadjustbalanceandstabilize59b46b.label", "タクトを算出 · バランスを調整 · 生産ラインを安定化"),
        new("zh-CN", "ui.text.calculaterhythmadjustbalanceandstabilize59b46b.label", "算节拍 · 调平衡 · 稳产线"),
        new("zh-HK", "ui.text.calculaterhythmadjustbalanceandstabilize59b46b.label", "算節拍 · 調平衡 · 穩產線"),

        new("en-US", "ui.text.cancel.hint", "Cancel"),
        new("ja-JP", "ui.text.cancel.hint", "キャンセル"),
        new("zh-CN", "ui.text.cancel.hint", "取消"),
        new("zh-HK", "ui.text.cancel.hint", "取消"),

        new("en-US", "ui.text.cancel.label", "Cancel"),
        new("ja-JP", "ui.text.cancel.label", "キャンセル"),
        new("zh-CN", "ui.text.cancel.label", "取消"),
        new("zh-HK", "ui.text.cancel.label", "取消"),

        new("en-US", "ui.text.cannotbeblank.required", "Cannot be blank."),
        new("ja-JP", "ui.text.cannotbeblank.required", "空白にすることはできません。"),
        new("zh-CN", "ui.text.cannotbeblank.required", "不可空白。"),
        new("zh-HK", "ui.text.cannotbeblank.required", "不可空白。"),

        new("en-US", "ui.text.category.message", "Category"),
        new("ja-JP", "ui.text.category.message", "区分"),
        new("zh-CN", "ui.text.category.message", "类别"),
        new("zh-HK", "ui.text.category.message", "類別"),

        new("en-US", "ui.text.categorycontainsspecialcharactersple.invalid", "Category contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.categorycontainsspecialcharactersple.invalid", "区分に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.categorycontainsspecialcharactersple.invalid", "类别包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.categorycontainsspecialcharactersple.invalid", "類別包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.centertext.message", "Center text"),
        new("ja-JP", "ui.text.centertext.message", "センターテキスト"),
        new("zh-CN", "ui.text.centertext.message", "中心文本"),
        new("zh-HK", "ui.text.centertext.message", "中心文本"),

        new("en-US", "ui.text.centertextcontainsspecialcharactersp.invalid", "Center text contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.centertextcontainsspecialcharactersp.invalid", "センターテキストに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.centertextcontainsspecialcharactersp.invalid", "中心文本包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.centertextcontainsspecialcharactersp.invalid", "中心文本包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.changecontent.message", "Engineering change content"),
        new("ja-JP", "ui.text.changecontent.message", "設変内容"),
        new("zh-CN", "ui.text.changecontent.message", "设变内容"),
        new("zh-HK", "ui.text.changecontent.message", "設變內容"),

        new("en-US", "ui.text.changecontentcontainsspecialcharacte.invalid", "Engineering change content contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.changecontentcontainsspecialcharacte.invalid", "設変内容に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.changecontentcontainsspecialcharacte.invalid", "设变内容包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.changecontentcontainsspecialcharacte.invalid", "設變內容包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.charactername.label", "Role name"),
        new("ja-JP", "ui.text.charactername.label", "ロール名"),
        new("zh-CN", "ui.text.charactername.label", "角色名称"),
        new("zh-HK", "ui.text.charactername.label", "角色名稱"),

        new("en-US", "ui.text.chooseavatar.message", "Choose avatar"),
        new("ja-JP", "ui.text.chooseavatar.message", "アバターを選択"),
        new("zh-CN", "ui.text.chooseavatar.message", "选择头像"),
        new("zh-HK", "ui.text.chooseavatar.message", "選擇頭像"),

        new("en-US", "ui.text.class.message", "Class"),
        new("ja-JP", "ui.text.class.message", "階層"),
        new("zh-CN", "ui.text.class.message", "阶层"),
        new("zh-HK", "ui.text.class.message", "階層"),

        new("en-US", "ui.text.classcontainsspecialcharactersplease.invalid", "Class contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.classcontainsspecialcharactersplease.invalid", "階層に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.classcontainsspecialcharactersplease.invalid", "阶层包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.classcontainsspecialcharactersplease.invalid", "階層包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.clearavatar.message", "Clear avatar"),
        new("ja-JP", "ui.text.clearavatar.message", "アバターをクリア"),
        new("zh-CN", "ui.text.clearavatar.message", "清除头像"),
        new("zh-HK", "ui.text.clearavatar.message", "清除頭像"),

        new("en-US", "ui.text.close.message", "Close"),
        new("ja-JP", "ui.text.close.message", "閉じる"),
        new("zh-CN", "ui.text.close.message", "关闭"),
        new("zh-HK", "ui.text.close.message", "關閉"),

        new("en-US", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "Closing the login window cancels login."),
        new("ja-JP", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "ログイン画面を閉じるとログインは完了しません。"),
        new("zh-CN", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "关闭登录窗，未完成登录。"),
        new("zh-HK", "ui.text.closetheloginwindowandtheloginisnotcompleted.error", "關閉登入窗，未完成登入。"),

        new("en-US", "ui.text.collectiontime.label", "Collection time"),
        new("ja-JP", "ui.text.collectiontime.label", "収集時間"),
        new("zh-CN", "ui.text.collectiontime.label", "采集时间"),
        new("zh-HK", "ui.text.collectiontime.label", "采集時間"),

        new("en-US", "ui.text.column.label", "Column"),
        new("ja-JP", "ui.text.column.label", "列"),
        new("zh-CN", "ui.text.column.label", "列"),
        new("zh-HK", "ui.text.column.label", "列"),

        new("en-US", "ui.text.columnshouldbe.fragment", "Column should be"),
        new("ja-JP", "ui.text.columnshouldbe.fragment", "列は次のようにする必要があります"),
        new("zh-CN", "ui.text.columnshouldbe.fragment", " 列应为 "),
        new("zh-HK", "ui.text.columnshouldbe.fragment", " 列應為 "),

        new("en-US", "ui.text.columnvisibilitysettings.hint", "Column visibility settings"),
        new("ja-JP", "ui.text.columnvisibilitysettings.hint", "列の表示/非表示設定"),
        new("zh-CN", "ui.text.columnvisibilitysettings.hint", "列显隐设置"),
        new("zh-HK", "ui.text.columnvisibilitysettings.hint", "列顯隱設定"),

        new("en-US", "ui.text.completionnotificationemail.success", "Completion notification email"),
        new("ja-JP", "ui.text.completionnotificationemail.success", "完了通知メール"),
        new("zh-CN", "ui.text.completionnotificationemail.success", "完成通知邮件"),
        new("zh-HK", "ui.text.completionnotificationemail.success", "完成通知郵件"),

        new("en-US", "ui.text.completionnotificationemailsent.fragment", "Completion notification email sent."),
        new("ja-JP", "ui.text.completionnotificationemailsent.fragment", "完了通知メールを送信しました。"),
        new("zh-CN", "ui.text.completionnotificationemailsent.fragment", " 完成通知邮件已发送。"),
        new("zh-HK", "ui.text.completionnotificationemailsent.fragment", " 完成通知郵件已發送。"),

        new("en-US", "ui.text.completionnotificationemailskippedrootup370cb1.success", "Completion notification email skipped: /Root/Upload of MesAccdbMail.xml is not fully configured"),
        new("ja-JP", "ui.text.completionnotificationemailskippedrootup370cb1.success", "完了通知メールのスキップ：MesAccdbMail.xmlの/Root/Uploadが完全に構成されていません"),
        new("zh-CN", "ui.text.completionnotificationemailskippedrootup370cb1.success", "完成通知邮件跳过：MesAccdbMail.xml 的 /Root/Upload 未配置完整"),
        new("zh-HK", "ui.text.completionnotificationemailskippedrootup370cb1.success", "完成通知郵件跳過：MesAccdbMail.xml 的 /Root/Upload 未設定完整"),

        new("en-US", "ui.text.completionsuccessokfailurefailedskipskipped.error", "Completion: Success {ok}, Failure {failed}, Skip {skipped}."),
        new("ja-JP", "ui.text.completionsuccessokfailurefailedskipskipped.error", "完了：成功 {ok}、失敗 {failed}、スキップ {skipped}。"),
        new("zh-CN", "ui.text.completionsuccessokfailurefailedskipskipped.error", "完成：成功 {ok}，失败 {failed}，跳过 {skipped}。"),
        new("zh-HK", "ui.text.completionsuccessokfailurefailedskipskipped.error", "完成：成功 {ok}，失敗 {failed}，跳過 {skipped}。"),

        new("en-US", "ui.text.compression.hint", "Compression"),
        new("ja-JP", "ui.text.compression.hint", "圧縮"),
        new("zh-CN", "ui.text.compression.hint", "压缩"),
        new("zh-HK", "ui.text.compression.hint", "壓縮"),

        new("en-US", "ui.text.compression.label", "Compression"),
        new("ja-JP", "ui.text.compression.label", "圧縮"),
        new("zh-CN", "ui.text.compression.label", "压缩"),
        new("zh-HK", "ui.text.compression.label", "壓縮"),

        new("en-US", "ui.text.compressioncompleted.success", "Compression completed"),
        new("ja-JP", "ui.text.compressioncompleted.success", "圧縮完了"),
        new("zh-CN", "ui.text.compressioncompleted.success", "压缩完成"),
        new("zh-HK", "ui.text.compressioncompleted.success", "壓縮完成"),

        new("en-US", "ui.text.compressioncompleted2.success", "Compression completed:"),
        new("ja-JP", "ui.text.compressioncompleted2.success", "圧縮完了："),
        new("zh-CN", "ui.text.compressioncompleted2.success", "压缩完成："),
        new("zh-HK", "ui.text.compressioncompleted2.success", "壓縮完成："),

        new("en-US", "ui.text.compressionfailed.error", "Compression failed"),
        new("ja-JP", "ui.text.compressionfailed.error", "圧縮に失敗しました"),
        new("zh-CN", "ui.text.compressionfailed.error", "压缩失败"),
        new("zh-HK", "ui.text.compressionfailed.error", "壓縮失敗"),

        new("en-US", "ui.text.compressionfailurenotification.error", "Compression failure notification"),
        new("ja-JP", "ui.text.compressionfailurenotification.error", "圧縮失敗通知"),
        new("zh-CN", "ui.text.compressionfailurenotification.error", "压缩失败通知"),
        new("zh-HK", "ui.text.compressionfailurenotification.error", "壓縮失敗通知"),

        new("en-US", "ui.text.compressionfailurenotificationemailhasbeensent.error", "Compression failure notification email has been sent."),
        new("ja-JP", "ui.text.compressionfailurenotificationemailhasbeensent.error", "圧縮失敗通知メールが送信されました。"),
        new("zh-CN", "ui.text.compressionfailurenotificationemailhasbeensent.error", "压缩失败通知邮件已发送。"),
        new("zh-HK", "ui.text.compressionfailurenotificationemailhasbeensent.error", "壓縮失敗通知郵件已發送。"),

        new("en-US", "ui.text.compressionfailurenotificationemailskippcb287d.error", "Compression failure notification email skipped: /Root/Upload of MesAccdbMail.xml is not fully configured"),
        new("ja-JP", "ui.text.compressionfailurenotificationemailskippcb287d.error", "圧縮失敗通知メールがスキップされました：MesAccdbMail.xmlの/Root/Uploadが完全に構成されていません"),
        new("zh-CN", "ui.text.compressionfailurenotificationemailskippcb287d.error", "压缩失败通知邮件跳过：MesAccdbMail.xml 的 /Root/Upload 未配置完整"),
        new("zh-HK", "ui.text.compressionfailurenotificationemailskippcb287d.error", "壓縮失敗通知郵件跳過：MesAccdbMail.xml 的 /Root/Upload 未設定完整"),

        new("en-US", "ui.text.compressionskipped.message", "Compression skipped"),
        new("ja-JP", "ui.text.compressionskipped.message", "圧縮はスキップされました"),
        new("zh-CN", "ui.text.compressionskipped.message", "压缩已跳过"),
        new("zh-HK", "ui.text.compressionskipped.message", "壓縮已跳過"),

        new("en-US", "ui.text.compressionsuccessnotification.success", "Compression success notification"),
        new("ja-JP", "ui.text.compressionsuccessnotification.success", "圧縮成功通知"),
        new("zh-CN", "ui.text.compressionsuccessnotification.success", "压缩成功通知"),
        new("zh-HK", "ui.text.compressionsuccessnotification.success", "壓縮成功通知"),

        new("en-US", "ui.text.computername.label", "Computer Name"),
        new("ja-JP", "ui.text.computername.label", "コンピュータ名"),
        new("zh-CN", "ui.text.computername.label", "计算机名"),
        new("zh-HK", "ui.text.computername.label", "計算機名"),

        new("en-US", "ui.text.conclusionitsnotthatdpapilocaldecryptionc7fd2a.fragment", ". Conclusion: It’s not that DPAPI/local decryption failed, it’s that the server thinks that the account or password is incorrect."),
        new("ja-JP", "ui.text.conclusionitsnotthatdpapilocaldecryptionc7fd2a.fragment", "。結論: DPAPI/ローカル復号化が失敗したのではなく、サーバーがアカウントまたはパスワードが間違っていると判断したのです。"),
        new("zh-CN", "ui.text.conclusionitsnotthatdpapilocaldecryptionc7fd2a.fragment", "。结论：不是 DPAPI/本地解密失败，是服务器认为账号或密码不正确。"),
        new("zh-HK", "ui.text.conclusionitsnotthatdpapilocaldecryptionc7fd2a.fragment", "。結論：不是 DPAPI/本地解密失敗，是伺服器認為帳號或密碼不正確。"),

        new("en-US", "ui.text.configurationerrorsmtpserverisnotconfigured.error", "Configuration error: SMTP Server is not configured."),
        new("ja-JP", "ui.text.configurationerrorsmtpserverisnotconfigured.error", "設定エラー：SMTPサーバーが設定されていません。"),
        new("zh-CN", "ui.text.configurationerrorsmtpserverisnotconfigured.error", "配置错误：SMTP Server 未配置。"),
        new("zh-HK", "ui.text.configurationerrorsmtpserverisnotconfigured.error", "設定錯誤：SMTP Server 未設定。"),

        new("en-US", "ui.text.configurationerrorsmtpuserisnotconfigured.error", "Configuration error: SMTP user is not configured."),
        new("ja-JP", "ui.text.configurationerrorsmtpuserisnotconfigured.error", "設定エラー：SMTPユーザーが設定されていません。"),
        new("zh-CN", "ui.text.configurationerrorsmtpuserisnotconfigured.error", "配置错误：SMTP 用户未配置。"),
        new("zh-HK", "ui.text.configurationerrorsmtpuserisnotconfigured.error", "設定錯誤：SMTP 用戶未設定。"),

        new("en-US", "ui.text.confirm.confirm", "Confirm"),
        new("ja-JP", "ui.text.confirm.confirm", "確認"),
        new("zh-CN", "ui.text.confirm.confirm", "确认"),
        new("zh-HK", "ui.text.confirm.confirm", "確認"),

        new("en-US", "ui.text.confirm.hint", "Confirm"),
        new("ja-JP", "ui.text.confirm.hint", "確認"),
        new("zh-CN", "ui.text.confirm.hint", "确认"),
        new("zh-HK", "ui.text.confirm.hint", "確認"),

        new("en-US", "ui.text.confirmationdialogfailedtodisplaytitle.error", "Confirmation dialog failed to display: {Title}"),
        new("ja-JP", "ui.text.confirmationdialogfailedtodisplaytitle.error", "確認ダイアログの表示に失敗しました：{Title}"),
        new("zh-CN", "ui.text.confirmationdialogfailedtodisplaytitle.error", "确认对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.confirmationdialogfailedtodisplaytitle.error", "確認對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.confirmdeletepermission.confirm", "Confirm delete system menu"),
        new("ja-JP", "ui.text.confirmdeletepermission.confirm", "システムメニューの削除を確認する"),
        new("zh-CN", "ui.text.confirmdeletepermission.confirm", "确认删除系统菜单 "),
        new("zh-HK", "ui.text.confirmdeletepermission.confirm", "確認刪除系統選單 "),

        new("en-US", "ui.text.confirmdeleteselected.confirm", "Confirm deletion of the selected "),
        new("ja-JP", "ui.text.confirmdeleteselected.confirm", "選択した "),
        new("zh-CN", "ui.text.confirmdeleteselected.confirm", "确认删除选中的 "),
        new("zh-HK", "ui.text.confirmdeleteselected.confirm", "確認刪除選中的 "),

        new("en-US", "ui.text.confirmdeletionlanguage.confirm", "Confirm deletionLanguage "),
        new("ja-JP", "ui.text.confirmdeletionlanguage.confirm", "言語の削除を確認 "),
        new("zh-CN", "ui.text.confirmdeletionlanguage.confirm", "确认删除语言 "),
        new("zh-HK", "ui.text.confirmdeletionlanguage.confirm", "確認刪除語言 "),

        new("en-US", "ui.text.confirmdeletionofuserrole.confirm", "Confirm deletion of user role"),
        new("ja-JP", "ui.text.confirmdeletionofuserrole.confirm", "ユーザーロールの削除を確認する"),
        new("zh-CN", "ui.text.confirmdeletionofuserrole.confirm", "确认删除角色用户 "),
        new("zh-HK", "ui.text.confirmdeletionofuserrole.confirm", "確認刪除角色用戶 "),

        new("en-US", "ui.text.confirmdeletiontranslationkey.confirm", "Confirm deletiontranslation key "),
        new("ja-JP", "ui.text.confirmdeletiontranslationkey.confirm", "翻訳キーの削除を確認 "),
        new("zh-CN", "ui.text.confirmdeletiontranslationkey.confirm", "确认删除翻译键 "),
        new("zh-HK", "ui.text.confirmdeletiontranslationkey.confirm", "確認刪除翻譯鍵 "),

        new("en-US", "ui.text.confirmimport.confirm", "Confirm import"),
        new("ja-JP", "ui.text.confirmimport.confirm", "インポートを確認"),
        new("zh-CN", "ui.text.confirmimport.confirm", "确认导入"),
        new("zh-HK", "ui.text.confirmimport.confirm", "確認匯入"),

        new("en-US", "ui.text.confirmroledeletion.confirm", "Confirm role deletion"),
        new("ja-JP", "ui.text.confirmroledeletion.confirm", "ロールの削除を確認する"),
        new("zh-CN", "ui.text.confirmroledeletion.confirm", "确认删除角色 "),
        new("zh-HK", "ui.text.confirmroledeletion.confirm", "確認刪除角色 "),

        new("en-US", "ui.text.confirmtodeleterolepermissions.confirm", "Confirm to delete role menus"),
        new("ja-JP", "ui.text.confirmtodeleterolepermissions.confirm", "ロールメニューの削除を確認する"),
        new("zh-CN", "ui.text.confirmtodeleterolepermissions.confirm", "确认删除角色菜单 "),
        new("zh-HK", "ui.text.confirmtodeleterolepermissions.confirm", "確認刪除角色選單 "),

        new("en-US", "ui.text.confirmuserdeletion.confirm", "Confirm user deletion"),
        new("ja-JP", "ui.text.confirmuserdeletion.confirm", "ユーザーの削除を確認する"),
        new("zh-CN", "ui.text.confirmuserdeletion.confirm", "确认删除用户 "),
        new("zh-HK", "ui.text.confirmuserdeletion.confirm", "確認刪除用戶 "),

        new("en-US", "ui.text.connecting.status", "Connecting"),
        new("ja-JP", "ui.text.connecting.status", "接続中"),
        new("zh-CN", "ui.text.connecting.status", "正在连接"),
        new("zh-HK", "ui.text.connecting.status", "正在連線"),

        new("en-US", "ui.text.connectingftp.status", "Connecting FTP"),
        new("ja-JP", "ui.text.connectingftp.status", "FTPに接続中"),
        new("zh-CN", "ui.text.connectingftp.status", "正在连接 FTP "),
        new("zh-HK", "ui.text.connectingftp.status", "正在連線 FTP "),

        new("en-US", "ui.text.connectingserverdatabase.status", "Connecting: {Server} / {Database}"),
        new("ja-JP", "ui.text.connectingserverdatabase.status", "接続中：{Server} / {Database}"),
        new("zh-CN", "ui.text.connectingserverdatabase.status", "正在连接：{Server} / {Database}"),
        new("zh-HK", "ui.text.connectingserverdatabase.status", "正在連線：{Server} / {Database}"),

        new("en-US", "ui.text.connectionfailed.error", "Connection failed"),
        new("ja-JP", "ui.text.connectionfailed.error", "接続に失敗しました"),
        new("zh-CN", "ui.text.connectionfailed.error", "连接失败"),
        new("zh-HK", "ui.text.connectionfailed.error", "連線失敗"),

        new("en-US", "ui.text.connectionfailed2.error", "Connection failed:"),
        new("ja-JP", "ui.text.connectionfailed2.error", "接続に失敗しました："),
        new("zh-CN", "ui.text.connectionfailed2.error", "连接失败："),
        new("zh-HK", "ui.text.connectionfailed2.error", "連線失敗："),

        new("en-US", "ui.text.connectioninformation.message", "Connection information"),
        new("ja-JP", "ui.text.connectioninformation.message", "接続情報"),
        new("zh-CN", "ui.text.connectioninformation.message", "连接信息"),
        new("zh-HK", "ui.text.connectioninformation.message", "連線資訊"),

        new("en-US", "ui.text.connectionorsendingfailednotpassworddete146dbf.error", "Connection or sending failed (not password determination during authentication phase). stage="),
        new("ja-JP", "ui.text.connectionorsendingfailednotpassworddete146dbf.error", "接続または送信に失敗しました（認証段階のパスワード判定ではありません）。段階="),
        new("zh-CN", "ui.text.connectionorsendingfailednotpassworddete146dbf.error", "连接或发送失败（不是认证阶段的密码判定）。阶段="),
        new("zh-HK", "ui.text.connectionorsendingfailednotpassworddete146dbf.error", "連線或發送失敗（不是認證階段的密碼判定）。階段="),

        new("en-US", "ui.text.connectionresults.message", "Connection results"),
        new("ja-JP", "ui.text.connectionresults.message", "接続結果"),
        new("zh-CN", "ui.text.connectionresults.message", "连接结果"),
        new("zh-HK", "ui.text.connectionresults.message", "連線結果"),

        new("en-US", "ui.text.connectionsuccessful.success", "Connection successful"),
        new("ja-JP", "ui.text.connectionsuccessful.success", "接続に成功しました"),
        new("zh-CN", "ui.text.connectionsuccessful.success", "连接成功"),
        new("zh-HK", "ui.text.connectionsuccessful.success", "連線成功"),

        new("en-US", "ui.text.containsspecialcharactersretry.invalid", "Contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.containsspecialcharactersretry.invalid", "に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.containsspecialcharactersretry.invalid", "包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.containsspecialcharactersretry.invalid", "包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.copy.hint", "Copy system information"),
        new("ja-JP", "ui.text.copy.hint", "システム情報をコピー"),
        new("zh-CN", "ui.text.copy.hint", "复制系统信息"),
        new("zh-HK", "ui.text.copy.hint", "複製系統資訊"),

        new("en-US", "ui.text.copy.label", "Copy"),
        new("ja-JP", "ui.text.copy.label", "コピー"),
        new("zh-CN", "ui.text.copy.label", "复制"),
        new("zh-HK", "ui.text.copy.label", "複製"),

        new("en-US", "ui.text.copyrightcdatetimenowyyyybeattechnologycd625c5.message", "Copyright (c) 2025-{DateTime.Now:yyyy} Takt Technologies Co., Ltd. All rights reserved."),
        new("ja-JP", "ui.text.copyrightcdatetimenowyyyybeattechnologycd625c5.message", "Copyright (c) 2025-{DateTime.Now:yyyy} 節拍科技有限公司。All rights reserved."),
        new("zh-CN", "ui.text.copyrightcdatetimenowyyyybeattechnologycd625c5.message", "Copyright (c) 2025-{DateTime.Now:yyyy} 节拍科技有限公司。保留所有权利。"),
        new("zh-HK", "ui.text.copyrightcdatetimenowyyyybeattechnologycd625c5.message", "Copyright (c) 2025-{DateTime.Now:yyyy} 節拍科技有限公司。保留所有權利。"),

        new("en-US", "ui.text.costchanges.message", "Cost changes"),
        new("ja-JP", "ui.text.costchanges.message", "原価変動"),
        new("zh-CN", "ui.text.costchanges.message", "成本变动"),
        new("zh-HK", "ui.text.costchanges.message", "成本變動"),

        new("en-US", "ui.text.costchangescontainsspecialcharacters.invalid", "Cost changes contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.costchangescontainsspecialcharacters.invalid", "原価変動に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.costchangescontainsspecialcharacters.invalid", "成本变动包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.costchangescontainsspecialcharacters.invalid", "成本變動包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.costunit.message", "Cost unit"),
        new("ja-JP", "ui.text.costunit.message", "原価単位"),
        new("zh-CN", "ui.text.costunit.message", "成本单位"),
        new("zh-HK", "ui.text.costunit.message", "成本單位"),

        new("en-US", "ui.text.costunitcontainsspecialcharactersple.invalid", "Cost unit contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.costunitcontainsspecialcharactersple.invalid", "原価単位に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.costunitcontainsspecialcharactersple.invalid", "成本单位包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.costunitcontainsspecialcharactersple.invalid", "成本單位包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cover.message", "Cover"),
        new("ja-JP", "ui.text.cover.message", "カバー"),
        new("zh-CN", "ui.text.cover.message", "覆盖"),
        new("zh-HK", "ui.text.cover.message", "覆蓋"),

        new("en-US", "ui.text.cpuid200.invalid", "CPU ID cannot exceed 200 characters"),
        new("ja-JP", "ui.text.cpuid200.invalid", "CPU IDは200文字を超えることはできません"),
        new("zh-CN", "ui.text.cpuid200.invalid", "CPU ID长度不能超过200个字符"),
        new("zh-HK", "ui.text.cpuid200.invalid", "CPU ID長度不能超過200個字元"),

        new("en-US", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU ID contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU IDに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU ID包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.cpuidcontainsspecialcharactersplease.invalid", "CPU ID包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.cpuusage.label", "CPU usage"),
        new("ja-JP", "ui.text.cpuusage.label", "CPU 使用率"),
        new("zh-CN", "ui.text.cpuusage.label", "CPU使用率"),
        new("zh-HK", "ui.text.cpuusage.label", "CPU使用率"),

        new("en-US", "ui.text.createdatabaseisnotcompletedcontinuetocr90699b.error", "CreateDatabase did not finish. Continuing to create the MesAccdb application tables."),
        new("ja-JP", "ui.text.createdatabaseisnotcompletedcontinuetocr90699b.error", "CreateDatabase が未完了のため、MesAccdb アプリテーブルの作成を続行します"),
        new("zh-CN", "ui.text.createdatabaseisnotcompletedcontinuetocr90699b.error", "CreateDatabase 未完成，继续创建 MesAccdb 应用表"),
        new("zh-HK", "ui.text.createdatabaseisnotcompletedcontinuetocr90699b.error", "CreateDatabase 未完成，繼續建立 MesAccdb 應用表"),

        new("en-US", "ui.text.createip.message", "Created IP"),
        new("ja-JP", "ui.text.createip.message", "作成IP"),
        new("zh-CN", "ui.text.createip.message", "创建 IP"),
        new("zh-HK", "ui.text.createip.message", "建立 IP"),

        new("en-US", "ui.text.creationtime.message", "Creation time"),
        new("ja-JP", "ui.text.creationtime.message", "作成時間"),
        new("zh-CN", "ui.text.creationtime.message", "创建时间"),
        new("zh-HK", "ui.text.creationtime.message", "建立時間"),

        new("en-US", "ui.text.creator.message", "Creator"),
        new("ja-JP", "ui.text.creator.message", "作成者"),
        new("zh-CN", "ui.text.creator.message", "创建人"),
        new("zh-HK", "ui.text.creator.message", "建立人"),

        new("en-US", "ui.text.creatorcontainsspecialcharactersplea.invalid", "Creator contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.creatorcontainsspecialcharactersplea.invalid", "作成者に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.creatorcontainsspecialcharactersplea.invalid", "创建人包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.creatorcontainsspecialcharactersplea.invalid", "建立人包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.crossplantmaterialstatus.message", "Cross-plant material status"),
        new("ja-JP", "ui.text.crossplantmaterialstatus.message", "プラント間品目ステータス"),
        new("zh-CN", "ui.text.crossplantmaterialstatus.message", "跨工厂物料状态"),
        new("zh-HK", "ui.text.crossplantmaterialstatus.message", "跨工廠物料狀態"),

        new("en-US", "ui.text.crossplantmaterialstatuscontainsspec.invalid", "Cross-plant material status contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.crossplantmaterialstatuscontainsspec.invalid", "プラント間品目ステータスに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.crossplantmaterialstatuscontainsspec.invalid", "跨工厂物料状态包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.crossplantmaterialstatuscontainsspec.invalid", "跨工廠物料狀態包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.csvfile.message", "CSV file"),
        new("ja-JP", "ui.text.csvfile.message", "CSV ファイル"),
        new("zh-CN", "ui.text.csvfile.message", "CSV 文件"),
        new("zh-HK", "ui.text.csvfile.message", "CSV 檔案"),

        new("en-US", "ui.text.currency.message", "Currency"),
        new("ja-JP", "ui.text.currency.message", "通貨"),
        new("zh-CN", "ui.text.currency.message", "币种"),
        new("zh-HK", "ui.text.currency.message", "幣種"),

        new("en-US", "ui.text.currencycontainsspecialcharactersple.invalid", "Currency contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.currencycontainsspecialcharactersple.invalid", "通貨に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.currencycontainsspecialcharactersple.invalid", "币种包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.currencycontainsspecialcharactersple.invalid", "幣種包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.current.hint", "Current"),
        new("ja-JP", "ui.text.current.hint", "現在"),
        new("zh-CN", "ui.text.current.hint", "当前"),
        new("zh-HK", "ui.text.current.hint", "目前"),

        new("en-US", "ui.text.current.message", "Current ("),
        new("ja-JP", "ui.text.current.message", "現在("),
        new("zh-CN", "ui.text.current.message", "当前("),
        new("zh-HK", "ui.text.current.message", "目前("),

        new("en-US", "ui.text.currentdirectory.label", "Current directory:"),
        new("ja-JP", "ui.text.currentdirectory.label", "現在のディレクトリ:"),
        new("zh-CN", "ui.text.currentdirectory.label", "当前目录："),
        new("zh-HK", "ui.text.currentdirectory.label", "目前目錄："),

        new("en-US", "ui.text.currentenvironment.label", "Current environment:"),
        new("ja-JP", "ui.text.currentenvironment.label", "現在の環境:"),
        new("zh-CN", "ui.text.currentenvironment.label", "当前环境："),
        new("zh-HK", "ui.text.currentenvironment.label", "目前環境："),

        new("en-US", "ui.text.currentloggedinuserandmachineinformation.hint", "Current logged in user and machine information"),
        new("ja-JP", "ui.text.currentloggedinuserandmachineinformation.hint", "現在ログインしているユーザーとマシンの情報"),
        new("zh-CN", "ui.text.currentloggedinuserandmachineinformation.hint", "当前登录用户与本机信息"),
        new("zh-HK", "ui.text.currentloggedinuserandmachineinformation.hint", "目前登入用戶與本機資訊"),

        new("en-US", "ui.text.currentremoteftpserver.label", "Current remote FTP server:"),
        new("ja-JP", "ui.text.currentremoteftpserver.label", "現在のリモート FTP サーバー:"),
        new("zh-CN", "ui.text.currentremoteftpserver.label", "当前远程FTP服务器："),
        new("zh-HK", "ui.text.currentremoteftpserver.label", "目前遠端FTP伺服器："),

        new("en-US", "ui.text.currentscheduledtasks.label", "Current scheduled tasks:"),
        new("ja-JP", "ui.text.currentscheduledtasks.label", "現在スケジュールされているタスク:"),
        new("zh-CN", "ui.text.currentscheduledtasks.label", "当前定时任务："),
        new("zh-HK", "ui.text.currentscheduledtasks.label", "目前定時任務："),

        new("en-US", "ui.text.customeracknowledges.message", "Customer acknowledges"),
        new("ja-JP", "ui.text.customeracknowledges.message", "顧客承認"),
        new("zh-CN", "ui.text.customeracknowledges.message", "客户承认"),
        new("zh-HK", "ui.text.customeracknowledges.message", "客戶承認"),

        new("en-US", "ui.text.customeracknowledgescontainsspecialc.invalid", "Customer acknowledges contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.customeracknowledgescontainsspecialc.invalid", "顧客承認に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.customeracknowledgescontainsspecialc.invalid", "客户承认包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.customeracknowledgescontainsspecialc.invalid", "客戶承認包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.dark.message", "Dark"),
        new("ja-JP", "ui.text.dark.message", "ダーク"),
        new("zh-CN", "ui.text.dark.message", "暗黑"),
        new("zh-HK", "ui.text.dark.message", "暗黑"),

        new("en-US", "ui.text.database.message", "Database"),
        new("ja-JP", "ui.text.database.message", "データベース"),
        new("zh-CN", "ui.text.database.message", "数据库"),
        new("zh-HK", "ui.text.database.message", "資料庫"),

        new("en-US", "ui.text.databaseconfig.label", "Database settings"),
        new("ja-JP", "ui.text.databaseconfig.label", "データベース設定"),
        new("zh-CN", "ui.text.databaseconfig.label", "数据库配置"),
        new("zh-HK", "ui.text.databaseconfig.label", "資料庫設定"),

        new("en-US", "ui.text.databaseconfigsaved.success", "Database settings saved."),
        new("ja-JP", "ui.text.databaseconfigsaved.success", "データベース設定を保存しました。"),
        new("zh-CN", "ui.text.databaseconfigsaved.success", "数据库配置已保存。"),
        new("zh-HK", "ui.text.databaseconfigsaved.success", "資料庫設定已儲存。"),

        new("en-US", "ui.text.databaseconnectionfailed.error", "Database connection failed."),
        new("ja-JP", "ui.text.databaseconnectionfailed.error", "データベースへの接続に失敗しました。"),
        new("zh-CN", "ui.text.databaseconnectionfailed.error", "数据库连接失败。"),
        new("zh-HK", "ui.text.databaseconnectionfailed.error", "資料庫連線失敗。"),

        new("en-US", "ui.text.databasedatabase.message", "Database: {database}"),
        new("ja-JP", "ui.text.databasedatabase.message", "データベース：{database}"),
        new("zh-CN", "ui.text.databasedatabase.message", "数据库：{database}"),
        new("zh-HK", "ui.text.databasedatabase.message", "資料庫：{database}"),

        new("en-US", "ui.text.databasedbtypeonlysupportssqlservermysql64c0e1.message", "Database:DbType only supports SqlServer, MySql, PostgreSQL, Oracle, Dm, currently"),
        new("ja-JP", "ui.text.databasedbtypeonlysupportssqlservermysql64c0e1.message", "Database:DbType は SqlServer、MySql、PostgreSQL、Oracle、Dm のみ対応しています。現在は "),
        new("zh-CN", "ui.text.databasedbtypeonlysupportssqlservermysql64c0e1.message", "Database:DbType 只支持 SqlServer、MySql、PostgreSQL、Oracle、Dm，当前是 "),
        new("zh-HK", "ui.text.databasedbtypeonlysupportssqlservermysql64c0e1.message", "Database:DbType 只支援 SqlServer、MySql、PostgreSQL、Oracle、Dm，目前是 "),

        new("en-US", "ui.text.databaseinitializationfailed.error", "Database initialization failed."),
        new("ja-JP", "ui.text.databaseinitializationfailed.error", "データベースの初期化に失敗しました"),
        new("zh-CN", "ui.text.databaseinitializationfailed.error", "数据库初始化失败"),
        new("zh-HK", "ui.text.databaseinitializationfailed.error", "資料庫初始化失敗"),

        new("en-US", "ui.text.databasesqlsugardbtypeonlysupportssqlser472950.message", "Database:SqlSugar.DbType only supports SqlServer, MySql, PostgreSQL, Oracle, Dm, currently"),
        new("ja-JP", "ui.text.databasesqlsugardbtypeonlysupportssqlser472950.message", "Database:SqlSugar.DbType は SqlServer、MySql、PostgreSQL、Oracle、Dm のみ対応しています。現在は "),
        new("zh-CN", "ui.text.databasesqlsugardbtypeonlysupportssqlser472950.message", "Database:SqlSugar.DbType 只支持 SqlServer、MySql、PostgreSQL、Oracle、Dm，当前是 "),
        new("zh-HK", "ui.text.databasesqlsugardbtypeonlysupportssqlser472950.message", "Database:SqlSugar.DbType 只支援 SqlServer、MySql、PostgreSQL、Oracle、Dm，目前是 "),

        new("en-US", "ui.text.databasepassword.hint", "Enter the database password to re-encrypt with the current Windows user"),
        new("ja-JP", "ui.text.databasepassword.hint", "現在の Windows ユーザーで再暗号化するデータベースパスワードを入力"),
        new("zh-CN", "ui.text.databasepassword.hint", "输入要用当前 Windows 用户重新加密的数据库密码"),
        new("zh-HK", "ui.text.databasepassword.hint", "輸入要用目前 Windows 用戶重新加密的資料庫密碼"),

        new("en-US", "ui.text.databasepassword.label", "Database password"),
        new("ja-JP", "ui.text.databasepassword.label", "データベースパスワード"),
        new("zh-CN", "ui.text.databasepassword.label", "数据库密码"),
        new("zh-HK", "ui.text.databasepassword.label", "資料庫密碼"),

        new("en-US", "ui.text.databasepassword.placeholder", "Enter the database password"),
        new("ja-JP", "ui.text.databasepassword.placeholder", "データベースパスワードを入力"),
        new("zh-CN", "ui.text.databasepassword.placeholder", "请输入数据库密码"),
        new("zh-HK", "ui.text.databasepassword.placeholder", "請輸入資料庫密碼"),

        new("en-US", "ui.text.databasepassword.required", "Enter the database password."),
        new("ja-JP", "ui.text.databasepassword.required", "データベースパスワードを入力してください。"),
        new("zh-CN", "ui.text.databasepassword.required", "请输入数据库密码。"),
        new("zh-HK", "ui.text.databasepassword.required", "請輸入資料庫密碼。"),

        new("en-US", "ui.text.databasepasswordupdated.success", "Database password updated."),
        new("ja-JP", "ui.text.databasepasswordupdated.success", "データベースパスワードを更新しました。"),
        new("zh-CN", "ui.text.databasepasswordupdated.success", "数据库密码已更新。"),
        new("zh-HK", "ui.text.databasepasswordupdated.success", "資料庫密碼已更新。"),

        new("en-US", "ui.text.databasetype.hint", "Select the database type"),
        new("ja-JP", "ui.text.databasetype.hint", "データベースの種類を選択"),
        new("zh-CN", "ui.text.databasetype.hint", "选择数据库类型"),
        new("zh-HK", "ui.text.databasetype.hint", "選擇資料庫類型"),

        new("en-US", "ui.text.databasetype.label", "Database type"),
        new("ja-JP", "ui.text.databasetype.label", "データベースの種類"),
        new("zh-CN", "ui.text.databasetype.label", "数据库类型"),
        new("zh-HK", "ui.text.databasetype.label", "資料庫類型"),

        new("en-US", "ui.text.dataprocessing.message", "Data processing"),
        new("ja-JP", "ui.text.dataprocessing.message", "データ処理中"),
        new("zh-CN", "ui.text.dataprocessing.message", "数据处理中"),
        new("zh-HK", "ui.text.dataprocessing.message", "資料處理中"),

        new("en-US", "ui.text.datarootdirectoryhasbeenswitched.message", "Data root directory has been switched:"),
        new("ja-JP", "ui.text.datarootdirectoryhasbeenswitched.message", "データルートディレクトリを切り替えました："),
        new("zh-CN", "ui.text.datarootdirectoryhasbeenswitched.message", "已切换数据根目录："),
        new("zh-HK", "ui.text.datarootdirectoryhasbeenswitched.message", "已切換資料根目錄："),

        new("en-US", "ui.text.date.message", "Date"),
        new("ja-JP", "ui.text.date.message", "日付"),
        new("zh-CN", "ui.text.date.message", "日期"),
        new("zh-HK", "ui.text.date.message", "日期"),

        new("en-US", "ui.text.datecontainsspecialcharacterspleaser.invalid", "Date contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.datecontainsspecialcharacterspleaser.invalid", "日付に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.datecontainsspecialcharacterspleaser.invalid", "日期包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.datecontainsspecialcharacterspleaser.invalid", "日期包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.day.message", "Day"),
        new("ja-JP", "ui.text.day.message", "日"),
        new("zh-CN", "ui.text.day.message", "日"),
        new("zh-HK", "ui.text.day.message", "日"),

        new("en-US", "ui.text.default.label", "Default"),
        new("ja-JP", "ui.text.default.label", "既定かどうか"),
        new("zh-CN", "ui.text.default.label", "是否默认"),
        new("zh-HK", "ui.text.default.label", "是否預設"),

        new("en-US", "ui.text.defaulticon.message", "Default icon"),
        new("ja-JP", "ui.text.defaulticon.message", "既定アイコン"),
        new("zh-CN", "ui.text.defaulticon.message", "默认图标"),
        new("zh-HK", "ui.text.defaulticon.message", "預設圖示"),

        new("en-US", "ui.text.defaultprinter.label", "Default printer"),
        new("ja-JP", "ui.text.defaultprinter.label", "既定のプリンター"),
        new("zh-CN", "ui.text.defaultprinter.label", "默认打印机"),
        new("zh-HK", "ui.text.defaultprinter.label", "預設印表機"),

        new("en-US", "ui.text.delete.hint", "Delete"),
        new("ja-JP", "ui.text.delete.hint", "削除"),
        new("zh-CN", "ui.text.delete.hint", "删除"),
        new("zh-HK", "ui.text.delete.hint", "刪除"),

        new("en-US", "ui.text.delete.label", "Delete"),
        new("ja-JP", "ui.text.delete.label", "削除"),
        new("zh-CN", "ui.text.delete.label", "删除"),
        new("zh-HK", "ui.text.delete.label", "刪除"),

        new("en-US", "ui.text.deleted.confirm", "Deleted"),
        new("ja-JP", "ui.text.deleted.confirm", "削除済み"),
        new("zh-CN", "ui.text.deleted.confirm", "是否删除"),
        new("zh-HK", "ui.text.deleted.confirm", "是否刪除"),

        new("en-US", "ui.text.deletedrecords.message", "Deleted "),
        new("ja-JP", "ui.text.deletedrecords.message", "削除しました "),
        new("zh-CN", "ui.text.deletedrecords.message", "已删除 "),
        new("zh-HK", "ui.text.deletedrecords.message", "已刪除 "),

        new("en-US", "ui.text.deletedrole.message", "Deleted role:"),
        new("ja-JP", "ui.text.deletedrole.message", "削除されたロール："),
        new("zh-CN", "ui.text.deletedrole.message", "已删除角色："),
        new("zh-HK", "ui.text.deletedrole.message", "已刪除角色："),

        new("en-US", "ui.text.deleteduser.message", "Deleted user:"),
        new("ja-JP", "ui.text.deleteduser.message", "削除されたユーザー："),
        new("zh-CN", "ui.text.deleteduser.message", "已删除用户："),
        new("zh-HK", "ui.text.deleteduser.message", "已刪除用戶："),

        new("en-US", "ui.text.deleteip.message", "Delete IP"),
        new("ja-JP", "ui.text.deleteip.message", "IPを削除する"),
        new("zh-CN", "ui.text.deleteip.message", "删除IP"),
        new("zh-HK", "ui.text.deleteip.message", "刪除IP"),

        new("en-US", "ui.text.deletelanguage.label", "DeleteLanguage"),
        new("ja-JP", "ui.text.deletelanguage.label", "言語を削除"),
        new("zh-CN", "ui.text.deletelanguage.label", "删除语言"),
        new("zh-HK", "ui.text.deletelanguage.label", "刪除語言"),

        new("en-US", "ui.text.deletelanguagefailed.error", "DeleteLanguagefailed"),
        new("ja-JP", "ui.text.deletelanguagefailed.error", "言語の削除に失敗しました"),
        new("zh-CN", "ui.text.deletelanguagefailed.error", "删除语言失败"),
        new("zh-HK", "ui.text.deletelanguagefailed.error", "刪除語言失敗"),

        new("en-US", "ui.text.deletemark.message", "Delete mark"),
        new("ja-JP", "ui.text.deletemark.message", "削除フラグ"),
        new("zh-CN", "ui.text.deletemark.message", "删除标记"),
        new("zh-HK", "ui.text.deletemark.message", "刪除標記"),

        new("en-US", "ui.text.deletepermissions.message", "Delete system menus"),
        new("ja-JP", "ui.text.deletepermissions.message", "システムメニューを削除する"),
        new("zh-CN", "ui.text.deletepermissions.message", "删除系统菜单"),
        new("zh-HK", "ui.text.deletepermissions.message", "刪除系統選單"),

        new("en-US", "ui.text.deleteperson.message", "Deleted by"),
        new("ja-JP", "ui.text.deleteperson.message", "削除者"),
        new("zh-CN", "ui.text.deleteperson.message", "删除人"),
        new("zh-HK", "ui.text.deleteperson.message", "刪除人"),

        new("en-US", "ui.text.deleterole.message", "Delete role"),
        new("ja-JP", "ui.text.deleterole.message", "ロールを削除"),
        new("zh-CN", "ui.text.deleterole.message", "删除角色"),
        new("zh-HK", "ui.text.deleterole.message", "刪除角色"),

        new("en-US", "ui.text.deletetime.message", "Delete time"),
        new("ja-JP", "ui.text.deletetime.message", "削除日時"),
        new("zh-CN", "ui.text.deletetime.message", "删除时间"),
        new("zh-HK", "ui.text.deletetime.message", "刪除時間"),

        new("en-US", "ui.text.deletetranslation.label", "DeleteTranslation"),
        new("ja-JP", "ui.text.deletetranslation.label", "翻訳を削除"),
        new("zh-CN", "ui.text.deletetranslation.label", "删除翻译"),
        new("zh-HK", "ui.text.deletetranslation.label", "刪除翻譯"),

        new("en-US", "ui.text.deletetranslationfailed.error", "DeleteTranslationfailed"),
        new("ja-JP", "ui.text.deletetranslationfailed.error", "翻訳の削除に失敗しました"),
        new("zh-CN", "ui.text.deletetranslationfailed.error", "删除翻译失败"),
        new("zh-HK", "ui.text.deletetranslationfailed.error", "刪除翻譯失敗"),

        new("en-US", "ui.text.deleteuser.message", "Delete user"),
        new("ja-JP", "ui.text.deleteuser.message", "ユーザーを削除"),
        new("zh-CN", "ui.text.deleteuser.message", "删除用户"),
        new("zh-HK", "ui.text.deleteuser.message", "刪除用戶"),

        new("en-US", "ui.text.deleteuserrole.message", "Delete user role"),
        new("ja-JP", "ui.text.deleteuserrole.message", "ユーザーの役割を削除"),
        new("zh-CN", "ui.text.deleteuserrole.message", "删除角色用户"),
        new("zh-HK", "ui.text.deleteuserrole.message", "刪除角色用戶"),

        new("en-US", "ui.text.description.label", "Description"),
        new("ja-JP", "ui.text.description.label", "説明"),
        new("zh-CN", "ui.text.description.label", "说明"),
        new("zh-HK", "ui.text.description.label", "說明"),

        new("en-US", "ui.text.descriptioncontainsspecialcharacters.invalid", "Description contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.descriptioncontainsspecialcharacters.invalid", "説明に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.descriptioncontainsspecialcharacters.invalid", "说明包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.descriptioncontainsspecialcharacters.invalid", "說明包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.designdbsystem.message", "[engineering change database system]"),
        new("ja-JP", "ui.text.designdbsystem.message", "【設計変更データベースシステム】"),
        new("zh-CN", "ui.text.designdbsystem.message", "[设变数据库系统] "),
        new("zh-HK", "ui.text.designdbsystem.message", "[設變資料庫系統] "),

        new("en-US", "ui.text.details.hint", "Details"),
        new("ja-JP", "ui.text.details.hint", "明細"),
        new("zh-CN", "ui.text.details.hint", "明细"),
        new("zh-HK", "ui.text.details.hint", "明細"),

        new("en-US", "ui.text.detailtable.label", "Subtable"),
        new("ja-JP", "ui.text.detailtable.label", "サブテーブル"),
        new("zh-CN", "ui.text.detailtable.label", "子表"),
        new("zh-HK", "ui.text.detailtable.label", "子表"),

        new("en-US", "ui.text.developer.message", "Developer:"),
        new("ja-JP", "ui.text.developer.message", "開発者："),
        new("zh-CN", "ui.text.developer.message", "开发者："),
        new("zh-HK", "ui.text.developer.message", "開發者："),

        new("en-US", "ui.text.developersmayupdatethesetermswhennecessa0e81e2.message", "5. Developers may update these terms when necessary; continued use shall be deemed acceptance of the updated terms."),
        new("ja-JP", "ui.text.developersmayupdatethesetermswhennecessa0e81e2.message", "5. 開発者は必要に応じてこれらの規約を更新できます。継続して使用すると、更新された規約に同意したものとみなされます。"),
        new("zh-CN", "ui.text.developersmayupdatethesetermswhennecessa0e81e2.message", "5. 开发者可在必要时更新本条款；继续使用即视为接受更新后的条款。"),
        new("zh-HK", "ui.text.developersmayupdatethesetermswhennecessa0e81e2.message", "5. 開發者可在必要時更新本條款；繼續使用即視為接受更新後的條款。"),

        new("en-US", "ui.text.differencecode.message", "Difference code"),
        new("ja-JP", "ui.text.differencecode.message", "差異コード"),
        new("zh-CN", "ui.text.differencecode.message", "差异码"),
        new("zh-HK", "ui.text.differencecode.message", "差異碼"),

        new("en-US", "ui.text.differencecodecontainsspecialcharact.invalid", "Difference code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.differencecodecontainsspecialcharact.invalid", "差異コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.differencecodecontainsspecialcharact.invalid", "差异码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.differencecodecontainsspecialcharact.invalid", "差異碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.directorychanged.message", "Directory changed:"),
        new("ja-JP", "ui.text.directorychanged.message", "ディレクトリを切り替えました："),
        new("zh-CN", "ui.text.directorychanged.message", "已切换目录："),
        new("zh-HK", "ui.text.directorychanged.message", "已切換目錄："),

        new("en-US", "ui.text.directoryemptynotification.fragment", "Directory empty notification"),
        new("ja-JP", "ui.text.directoryemptynotification.fragment", "ディレクトリが空の通知"),
        new("zh-CN", "ui.text.directoryemptynotification.fragment", " 目录为空通知"),
        new("zh-HK", "ui.text.directoryemptynotification.fragment", " 目錄為空通知"),

        new("en-US", "ui.text.directoryemptynotification2.message", "Directory empty notification"),
        new("ja-JP", "ui.text.directoryemptynotification2.message", "ディレクトリが空であることの通知"),
        new("zh-CN", "ui.text.directoryemptynotification2.message", "目录为空通知"),
        new("zh-HK", "ui.text.directoryemptynotification2.message", "目錄為空通知"),

        new("en-US", "ui.text.directorysavedfilefilerootrootdownloaddo754c20.message", "Directory saved File={File} Root={Root} Download={Download} Backup={Backup}"),
        new("ja-JP", "ui.text.directorysavedfilefilerootrootdownloaddo754c20.message", "ディレクトリが保存されました File={File} Root={Root} Download={Download} Backup={Backup}"),
        new("zh-CN", "ui.text.directorysavedfilefilerootrootdownloaddo754c20.message", "目录已保存 File={File} Root={Root} Download={Download} Backup={Backup}"),
        new("zh-HK", "ui.text.directorysavedfilefilerootrootdownloaddo754c20.message", "目錄已儲存 File={File} Root={Root} Download={Download} Backup={Backup}"),

        new("en-US", "ui.text.disk.label", "Disk "),
        new("ja-JP", "ui.text.disk.label", "ディスク "),
        new("zh-CN", "ui.text.disk.label", "硬盘 "),
        new("zh-HK", "ui.text.disk.label", "硬盤 "),

        new("en-US", "ui.text.diskinfo.label", "Disk information"),
        new("ja-JP", "ui.text.diskinfo.label", "ディスク情報"),
        new("zh-CN", "ui.text.diskinfo.label", "硬盘信息"),
        new("zh-HK", "ui.text.diskinfo.label", "硬盤資訊"),

        new("en-US", "ui.text.diskusage.label", "Disk usage"),
        new("ja-JP", "ui.text.diskusage.label", "ディスク使用率"),
        new("zh-CN", "ui.text.diskusage.label", "硬盘使用率"),
        new("zh-HK", "ui.text.diskusage.label", "硬盤使用率"),

        new("en-US", "ui.text.displayname.invalid", "Display name format is invalid."),
        new("ja-JP", "ui.text.displayname.invalid", "表示名の形式が正しくありません。"),
        new("zh-CN", "ui.text.displayname.invalid", "显示名称格式不正确。"),
        new("zh-HK", "ui.text.displayname.invalid", "顯示名稱格式不正確。"),

        new("en-US", "ui.text.displayname.label", "Display name"),
        new("ja-JP", "ui.text.displayname.label", "表示名"),
        new("zh-CN", "ui.text.displayname.label", "显示名称"),
        new("zh-HK", "ui.text.displayname.label", "顯示名稱"),

        new("en-US", "ui.text.displaynamecannotbeempty.required", "Display name cannot be empty."),
        new("ja-JP", "ui.text.displaynamecannotbeempty.required", "表示名は空にできません。"),
        new("zh-CN", "ui.text.displaynamecannotbeempty.required", "显示名称不能为空。"),
        new("zh-HK", "ui.text.displaynamecannotbeempty.required", "顯示名稱不能為空。"),

        new("en-US", "ui.text.displaynamecontainsspecialcharacters.invalid", "Display name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.displaynamecontainsspecialcharacters.invalid", "表示名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.displaynamecontainsspecialcharacters.invalid", "显示名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.displaynamecontainsspecialcharacters.invalid", "顯示名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.displayordashhostosarchitectureprocessdi070406.message", "{DisplayOrDash(host.OsArchitecture)} / process {DisplayOrDash(host.ProcessArchitecture)}"),
        new("ja-JP", "ui.text.displayordashhostosarchitectureprocessdi070406.message", "{DisplayOrDash(host.OsArchitecture)} / プロセス {DisplayOrDash(host.ProcessArchitecture)}"),
        new("zh-CN", "ui.text.displayordashhostosarchitectureprocessdi070406.message", "{DisplayOrDash(host.OsArchitecture)} / 进程 {DisplayOrDash(host.ProcessArchitecture)}"),
        new("zh-HK", "ui.text.displayordashhostosarchitectureprocessdi070406.message", "{DisplayOrDash(host.OsArchitecture)} / 進程 {DisplayOrDash(host.ProcessArchitecture)}"),

        new("en-US", "ui.text.disposalofoldparts.message", "Disposal of old parts"),
        new("ja-JP", "ui.text.disposalofoldparts.message", "旧部品処理"),
        new("zh-CN", "ui.text.disposalofoldparts.message", "旧部品处理"),
        new("zh-HK", "ui.text.disposalofoldparts.message", "舊部品處理"),

        new("en-US", "ui.text.disposalofoldpartscontainsspecialcha.invalid", "Disposal of old parts contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.disposalofoldpartscontainsspecialcha.invalid", "旧部品処理に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.disposalofoldpartscontainsspecialcha.invalid", "旧部品处理包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.disposalofoldpartscontainsspecialcha.invalid", "舊部品處理包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.distinguish.message", "Category"),
        new("ja-JP", "ui.text.distinguish.message", "区分"),
        new("zh-CN", "ui.text.distinguish.message", "区分"),
        new("zh-HK", "ui.text.distinguish.message", "區分"),

        new("en-US", "ui.text.distinguishcontainsspecialcharacters.invalid", "Category contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.distinguishcontainsspecialcharacters.invalid", "区分に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.distinguishcontainsspecialcharacters.invalid", "区分包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.distinguishcontainsspecialcharacters.invalid", "區分包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.download.hint", "Download"),
        new("ja-JP", "ui.text.download.hint", "ダウンロード"),
        new("zh-CN", "ui.text.download.hint", "下载"),
        new("zh-HK", "ui.text.download.hint", "下載"),

        new("en-US", "ui.text.download.label", "Download"),
        new("ja-JP", "ui.text.download.label", "ダウンロード"),
        new("zh-CN", "ui.text.download.label", "下载"),
        new("zh-HK", "ui.text.download.label", "下載"),

        new("en-US", "ui.text.downloadaceprocessbitsbitdriver.message", "Download {ace.ProcessBits} bit driver"),
        new("ja-JP", "ui.text.downloadaceprocessbitsbitdriver.message", "{ace.ProcessBits}ビットのドライバーをダウンロード"),
        new("zh-CN", "ui.text.downloadaceprocessbitsbitdriver.message", "下载 {ace.ProcessBits} 位驱动"),
        new("zh-HK", "ui.text.downloadaceprocessbitsbitdriver.message", "下載 {ace.ProcessBits} 位驅動"),

        new("en-US", "ui.text.downloadanduploadarealreadybeingexecuteda709b7.message", "Download and upload are already being executed, and this timed compression is delayed."),
        new("ja-JP", "ui.text.downloadanduploadarealreadybeingexecuteda709b7.message", "ダウンロードとアップロードが既に実行されているため、今回のスケジュールされた圧縮は延期されます"),
        new("zh-CN", "ui.text.downloadanduploadarealreadybeingexecuteda709b7.message", "已有下载上传在执行，本次定时压缩延后 "),
        new("zh-HK", "ui.text.downloadanduploadarealreadybeingexecuteda709b7.message", "已有下載上傳在執行，本次定時壓縮延後 "),

        new("en-US", "ui.text.downloaddirectory.message", "Download directory:"),
        new("ja-JP", "ui.text.downloaddirectory.message", "ダウンロードディレクトリ："),
        new("zh-CN", "ui.text.downloaddirectory.message", "下载目录："),
        new("zh-HK", "ui.text.downloaddirectory.message", "下載目錄："),

        new("en-US", "ui.text.downloaded.message", "Downloaded"),
        new("ja-JP", "ui.text.downloaded.message", "ダウンロード済み"),
        new("zh-CN", "ui.text.downloaded.message", "已下载 "),
        new("zh-HK", "ui.text.downloaded.message", "已下載 "),

        new("en-US", "ui.text.downloading.status", "Downloading"),
        new("ja-JP", "ui.text.downloading.status", "ダウンロード中"),
        new("zh-CN", "ui.text.downloading.status", "正在下载 "),
        new("zh-HK", "ui.text.downloading.status", "正在下載 "),

        new("en-US", "ui.text.dpapidecryptionciphertextisnotlegalbase64ec765.message", "DPAPI decryption: ciphertext is not legal Base64 ciphertext length={Len}"),
        new("ja-JP", "ui.text.dpapidecryptionciphertextisnotlegalbase64ec765.message", "DPAPI 復号：暗号文が有効な Base64 ではありません 暗号文長={Len}"),
        new("zh-CN", "ui.text.dpapidecryptionciphertextisnotlegalbase64ec765.message", "DPAPI 解密：密文不是合法 Base64 密文长度={Len}"),
        new("zh-HK", "ui.text.dpapidecryptionciphertextisnotlegalbase64ec765.message", "DPAPI 解密：密文不是合法 Base64 密文長度={Len}"),

        new("en-US", "ui.text.dpapidecryptionfailedthecurrentwindowsus2b7bca.error", "DPAPI decryption failed (the current Windows user cannot decrypt the ciphertext because the local password is wrong) ciphertext length = {Len}"),
        new("ja-JP", "ui.text.dpapidecryptionfailedthecurrentwindowsus2b7bca.error", "DPAPI 復号失敗（現在の Windows ユーザーでは暗号文を解除できません。ローカルパスワード誤り）暗号文長={Len}"),
        new("zh-CN", "ui.text.dpapidecryptionfailedthecurrentwindowsus2b7bca.error", "DPAPI 解密失败（当前 Windows 用户解不开密文，属本地密码错误）密文长度={Len}"),
        new("zh-HK", "ui.text.dpapidecryptionfailedthecurrentwindowsus2b7bca.error", "DPAPI 解密失敗（目前 Windows 用戶解不開密文，屬本地密碼錯誤）密文長度={Len}"),

        new("en-US", "ui.text.dpapidecryptionissuccessfulbuttheplainte9123f6.success", "DPAPI decryption is successful but the plaintext is empty. Ciphertext length={Len}"),
        new("ja-JP", "ui.text.dpapidecryptionissuccessfulbuttheplainte9123f6.success", "DPAPI 復号成功ですが平文が空です 暗号文長={Len}"),
        new("zh-CN", "ui.text.dpapidecryptionissuccessfulbuttheplainte9123f6.success", "DPAPI 解密成功但明文为空 密文长度={Len}"),
        new("zh-HK", "ui.text.dpapidecryptionissuccessfulbuttheplainte9123f6.success", "DPAPI 解密成功但明文為空 密文長度={Len}"),

        new("en-US", "ui.text.dpapidecryptionsuccessfulciphertextlengtebb9a2.success", "DPAPI decryption successful Ciphertext length={CipherLen} Plaintext length={PlainLen}"),
        new("ja-JP", "ui.text.dpapidecryptionsuccessfulciphertextlengtebb9a2.success", "DPAPI 復号成功 暗号文長={CipherLen} 平文長={PlainLen}"),
        new("zh-CN", "ui.text.dpapidecryptionsuccessfulciphertextlengtebb9a2.success", "DPAPI 解密成功 密文长度={CipherLen} 明文长度={PlainLen}"),
        new("zh-HK", "ui.text.dpapidecryptionsuccessfulciphertextlengtebb9a2.success", "DPAPI 解密成功 密文長度={CipherLen} 明文長度={PlainLen}"),

        new("en-US", "ui.text.dpapidecryptiontheciphertextisemptyandth5223e6.message", "DPAPI decryption: the ciphertext is empty and the configuration password cannot be obtained"),
        new("ja-JP", "ui.text.dpapidecryptiontheciphertextisemptyandth5223e6.message", "DPAPI 復号：暗号文が空のため設定パスワードを取得できません"),
        new("zh-CN", "ui.text.dpapidecryptiontheciphertextisemptyandth5223e6.message", "DPAPI 解密：密文为空，无法得到配置密码"),
        new("zh-HK", "ui.text.dpapidecryptiontheciphertextisemptyandth5223e6.message", "DPAPI 解密：密文為空，無法得到設定密碼"),

        new("en-US", "ui.text.driveletter.label", "Drive"),
        new("ja-JP", "ui.text.driveletter.label", "ドライブ"),
        new("zh-CN", "ui.text.driveletter.label", "盘符"),
        new("zh-HK", "ui.text.driveletter.label", "盤符"),

        new("en-US", "ui.text.drivername.label", "Driver"),
        new("ja-JP", "ui.text.drivername.label", "ドライバー"),
        new("zh-CN", "ui.text.drivername.label", "驱动"),
        new("zh-HK", "ui.text.drivername.label", "驅動"),

        new("en-US", "ui.text.driverversion.label", "Driver version"),
        new("ja-JP", "ui.text.driverversion.label", "ドライバーバージョン"),
        new("zh-CN", "ui.text.driverversion.label", "驱动版本"),
        new("zh-HK", "ui.text.driverversion.label", "驅動版本"),

        new("en-US", "ui.text.dtaitdepartmentdbproductiondata.message", "DTA IT Department - database production data"),
        new("ja-JP", "ui.text.dtaitdepartmentdbproductiondata.message", "DTA IT部 - データベース生産データ"),
        new("zh-CN", "ui.text.dtaitdepartmentdbproductiondata.message", "DTA IT部 - 数据库生产数据"),
        new("zh-HK", "ui.text.dtaitdepartmentdbproductiondata.message", "DTA IT部 - 資料庫生產資料"),

        new("en-US", "ui.text.ecnmailpassword.hint", "Enter the engineering-change mail password to re-encrypt with the current Windows user"),
        new("ja-JP", "ui.text.ecnmailpassword.hint", "現在の Windows ユーザーで再暗号化する設変メールパスワードを入力"),
        new("zh-CN", "ui.text.ecnmailpassword.hint", "输入要用当前 Windows 用户重新加密的设变邮件密码"),
        new("zh-HK", "ui.text.ecnmailpassword.hint", "輸入要用目前 Windows 用戶重新加密的設變郵件密碼"),

        new("en-US", "ui.text.ecnmailpassword.label", "Engineering-change mail password"),
        new("ja-JP", "ui.text.ecnmailpassword.label", "設変メールパスワード"),
        new("zh-CN", "ui.text.ecnmailpassword.label", "设变邮件密码"),
        new("zh-HK", "ui.text.ecnmailpassword.label", "設變郵件密碼"),

        new("en-US", "ui.text.ecnmailpassword.placeholder", "Enter the engineering-change mail password"),
        new("ja-JP", "ui.text.ecnmailpassword.placeholder", "設変メールパスワードを入力"),
        new("zh-CN", "ui.text.ecnmailpassword.placeholder", "请输入设变邮件密码"),
        new("zh-HK", "ui.text.ecnmailpassword.placeholder", "請輸入設變郵件密碼"),

        new("en-US", "ui.text.ecnmailpassword.required", "Enter the engineering-change mail password."),
        new("ja-JP", "ui.text.ecnmailpassword.required", "設変メールパスワードを入力してください。"),
        new("zh-CN", "ui.text.ecnmailpassword.required", "请输入设变邮件密码。"),
        new("zh-HK", "ui.text.ecnmailpassword.required", "請輸入設變郵件密碼。"),

        new("en-US", "ui.text.ecnmailpasswordupdated.success", "Engineering-change mail password updated."),
        new("ja-JP", "ui.text.ecnmailpasswordupdated.success", "設変メールパスワードを更新しました。"),
        new("zh-CN", "ui.text.ecnmailpasswordupdated.success", "设变邮件密码已更新。"),
        new("zh-HK", "ui.text.ecnmailpasswordupdated.success", "設變郵件密碼已更新。"),

        new("en-US", "ui.text.ecnmeeting.message", "ECN meeting"),
        new("ja-JP", "ui.text.ecnmeeting.message", "設変会議"),
        new("zh-CN", "ui.text.ecnmeeting.message", "设变会议"),
        new("zh-HK", "ui.text.ecnmeeting.message", "設變會議"),

        new("en-US", "ui.text.ecnmeetingcontainsspecialcharactersp.invalid", "ECN meeting contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ecnmeetingcontainsspecialcharactersp.invalid", "設変会議に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ecnmeetingcontainsspecialcharactersp.invalid", "设变会议包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ecnmeetingcontainsspecialcharactersp.invalid", "設變會議包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.ecnnumber.message", "ECN number"),
        new("ja-JP", "ui.text.ecnnumber.message", "設変番号"),
        new("zh-CN", "ui.text.ecnnumber.message", "设变号码"),
        new("zh-HK", "ui.text.ecnnumber.message", "設變號碼"),

        new("en-US", "ui.text.ecnnumbercontainsspecialcharacterspl.invalid", "ECN number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ecnnumbercontainsspecialcharacterspl.invalid", "設変番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ecnnumbercontainsspecialcharacterspl.invalid", "设变号码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ecnnumbercontainsspecialcharacterspl.invalid", "設變號碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.edit.hint", "Edit"),
        new("ja-JP", "ui.text.edit.hint", "編集"),
        new("zh-CN", "ui.text.edit.hint", "编辑"),
        new("zh-HK", "ui.text.edit.hint", "編輯"),

        new("en-US", "ui.text.edit.label", "Edit"),
        new("ja-JP", "ui.text.edit.label", "編集"),
        new("zh-CN", "ui.text.edit.label", "编辑"),
        new("zh-HK", "ui.text.edit.label", "編輯"),

        new("en-US", "ui.text.editlanguage.label", "EditLanguage"),
        new("ja-JP", "ui.text.editlanguage.label", "言語を編集"),
        new("zh-CN", "ui.text.editlanguage.label", "编辑语言"),
        new("zh-HK", "ui.text.editlanguage.label", "編輯語言"),

        new("en-US", "ui.text.editpermissions.message", "Edit system menus"),
        new("ja-JP", "ui.text.editpermissions.message", "システムメニューの編集"),
        new("zh-CN", "ui.text.editpermissions.message", "编辑系统菜单"),
        new("zh-HK", "ui.text.editpermissions.message", "編輯系統選單"),

        new("en-US", "ui.text.editrole.message", "Edit role"),
        new("ja-JP", "ui.text.editrole.message", "役割の編集"),
        new("zh-CN", "ui.text.editrole.message", "编辑角色"),
        new("zh-HK", "ui.text.editrole.message", "編輯角色"),

        new("en-US", "ui.text.editrolepermissions.message", "Edit role menus"),
        new("ja-JP", "ui.text.editrolepermissions.message", "ロールメニューの編集"),
        new("zh-CN", "ui.text.editrolepermissions.message", "编辑角色菜单"),
        new("zh-HK", "ui.text.editrolepermissions.message", "編輯角色選單"),

        new("en-US", "ui.text.edittranslation.label", "EditTranslation"),
        new("ja-JP", "ui.text.edittranslation.label", "翻訳を編集"),
        new("zh-CN", "ui.text.edittranslation.label", "编辑翻译"),
        new("zh-HK", "ui.text.edittranslation.label", "編輯翻譯"),

        new("en-US", "ui.text.edituser.message", "Edit user"),
        new("ja-JP", "ui.text.edituser.message", "ユーザーの編集"),
        new("zh-CN", "ui.text.edituser.message", "编辑用户"),
        new("zh-HK", "ui.text.edituser.message", "編輯用戶"),

        new("en-US", "ui.text.edituserrole.message", "Edit user role"),
        new("ja-JP", "ui.text.edituserrole.message", "ユーザー役割の編集"),
        new("zh-CN", "ui.text.edituserrole.message", "编辑角色用户"),
        new("zh-HK", "ui.text.edituserrole.message", "編輯角色用戶"),

        new("en-US", "ui.text.emailaddress.message", "Email address:"),
        new("ja-JP", "ui.text.emailaddress.message", "メールアドレス："),
        new("zh-CN", "ui.text.emailaddress.message", "邮件地址："),
        new("zh-HK", "ui.text.emailaddress.message", "郵件地址："),

        new("en-US", "ui.text.emailsendingdiagnosisauthenticatesuccess9ad12f.success", "Email sending diagnosis: Authenticate successful user={User}"),
        new("ja-JP", "ui.text.emailsendingdiagnosisauthenticatesuccess9ad12f.success", "メール送信診断：認証成功　ユーザー={User}"),
        new("zh-CN", "ui.text.emailsendingdiagnosisauthenticatesuccess9ad12f.success", "邮件发送诊断: Authenticate 成功 用户{User}"),
        new("zh-HK", "ui.text.emailsendingdiagnosisauthenticatesuccess9ad12f.success", "郵件發送診斷: Authenticate 成功 用戶{User}"),

        new("en-US", "ui.text.emailsendingdiagnosisauthenticationmechanismmech.message", "Email sending diagnosis: Authentication mechanism=[{Mech}]"),
        new("ja-JP", "ui.text.emailsendingdiagnosisauthenticationmechanismmech.message", "メール送信診断：認証メカニズム=[{Mech}]"),
        new("zh-CN", "ui.text.emailsendingdiagnosisauthenticationmechanismmech.message", "邮件发送诊断: 认证机制=[{Mech}]"),
        new("zh-HK", "ui.text.emailsendingdiagnosisauthenticationmechanismmech.message", "郵件發送診斷: 認證機制=[{Mech}]"),

        new("en-US", "ui.text.emailsendingdiagnosisconclusionconnectio8303d3.error", "Email sending diagnosis: Conclusion=Connection or sending failed Stage={Stage} SMTP={Smtp}:{Port} Security={Security} User={User} PasswordLoad={PwdStatus} Plaintext length={PwdLen}"),
        new("ja-JP", "ui.text.emailsendingdiagnosisconclusionconnectio8303d3.error", "メール送信診断：結論=接続または送信に失敗　段階={Stage} SMTP={Smtp}:{Port} Security={Security} ユーザー={User} PasswordLoad={PwdStatus} 平文の長さ={PwdLen}"),
        new("zh-CN", "ui.text.emailsendingdiagnosisconclusionconnectio8303d3.error", "邮件发送诊断: 结论=连接或发送失败 阶段={Stage} SMTP={Smtp}:{Port} Security={Security} 用户{User} PasswordLoad={PwdStatus} 明文长度={PwdLen}"),
        new("zh-HK", "ui.text.emailsendingdiagnosisconclusionconnectio8303d3.error", "郵件發送診斷: 結論=連線或發送失敗 階段={Stage} SMTP={Smtp}:{Port} Security={Security} 用戶{User} PasswordLoad={PwdStatus} 明文長度={PwdLen}"),

        new("en-US", "ui.text.emailsendingdiagnosisconclusionincorrect4c6024.error", "Email sending diagnosis: Conclusion=Incorrect authentication password PasswordLoad={PwdStatus} Plain text length={PwdLen} User={User} SMTP={Smtp}:{Port} Security={Security} StatusCode={Code} Server return={SmtpMsg}"),
        new("ja-JP", "ui.text.emailsendingdiagnosisconclusionincorrect4c6024.error", "メール送信診断：結論=認証パスワードが間違っています PasswordLoad={PwdStatus} 平文の長さ={PwdLen} ユーザー={User} SMTP={Smtp}:{Port} Security={Security} StatusCode={Code} サーバーの応答={SmtpMsg}"),
        new("zh-CN", "ui.text.emailsendingdiagnosisconclusionincorrect4c6024.error", "邮件发送诊断: 结论=认证密码错误 PasswordLoad={PwdStatus} 明文长度={PwdLen} 用户{User} SMTP={Smtp}:{Port} Security={Security} StatusCode={Code} 服务器返回={SmtpMsg}"),
        new("zh-HK", "ui.text.emailsendingdiagnosisconclusionincorrect4c6024.error", "郵件發送診斷: 結論=認證密碼錯誤 PasswordLoad={PwdStatus} 明文長度={PwdLen} 用戶{User} SMTP={Smtp}:{Port} Security={Security} StatusCode={Code} 伺服器返回={SmtpMsg}"),

        new("en-US", "ui.text.emailsendingdiagnosisconclusionreasonpas510ab7.message", "Email sending diagnosis: Conclusion={Reason} PasswordLoad={PwdStatus} Plain text length={PwdLen}"),
        new("ja-JP", "ui.text.emailsendingdiagnosisconclusionreasonpas510ab7.message", "メール送信診断：結論={Reason} PasswordLoad={PwdStatus} 平文の長さ={PwdLen}"),
        new("zh-CN", "ui.text.emailsendingdiagnosisconclusionreasonpas510ab7.message", "邮件发送诊断: 结论={Reason} PasswordLoad={PwdStatus} 明文长度={PwdLen}"),
        new("zh-HK", "ui.text.emailsendingdiagnosisconclusionreasonpas510ab7.message", "郵件發送診斷: 結論={Reason} PasswordLoad={PwdStatus} 明文長度={PwdLen}"),

        new("en-US", "ui.text.emailsendingdiagnosisconnectsuccessfulis0f2258.success", "Email sending diagnosis: Connect successful IsSecure={Secure} IsAuthenticated={Authed} Capabilities={Caps}"),
        new("ja-JP", "ui.text.emailsendingdiagnosisconnectsuccessfulis0f2258.success", "メール送信診断：接続に成功しました　IsSecure={Secure}　IsAuthenticated={Authed}　Capabilities={Caps}"),
        new("zh-CN", "ui.text.emailsendingdiagnosisconnectsuccessfulis0f2258.success", "邮件发送诊断: Connect 成功 IsSecure={Secure} IsAuthenticated={Authed} Capabilities={Caps}"),
        new("zh-HK", "ui.text.emailsendingdiagnosisconnectsuccessfulis0f2258.success", "郵件發送診斷: Connect 成功 IsSecure={Secure} IsAuthenticated={Authed} Capabilities={Caps}"),

        new("en-US", "ui.text.emailsendingdiagnosislocalpasswordisreade9d3c5.message", "Email sending diagnosis: Local password is ready PasswordLoad=Ok Plain text length={PwdLen}. Next connect to SMTP and authenticate."),
        new("ja-JP", "ui.text.emailsendingdiagnosislocalpasswordisreade9d3c5.message", "メール送信診断：ローカルパスワードの準備ができました PasswordLoad=Ok 平文の長さ={PwdLen}。次に、SMTPに接続して認証を行います。"),
        new("zh-CN", "ui.text.emailsendingdiagnosislocalpasswordisreade9d3c5.message", "邮件发送诊断: 本地密码已就绪 PasswordLoad=Ok 明文长度={PwdLen}。接下来连接 SMTP 并做认证。"),
        new("zh-HK", "ui.text.emailsendingdiagnosislocalpasswordisreade9d3c5.message", "郵件發送診斷: 本地密碼已就緒 PasswordLoad=Ok 明文長度={PwdLen}。接下來連線 SMTP 並做認證。"),

        new("en-US", "ui.text.emailsendingdiagnosistypekindsmtpsmtppor9c8994.message", "Email sending diagnosis: Type={Kind} SMTP={Smtp}:{Port} Security={Security} From={From} User={User} PasswordLoad={PwdStatus} Ciphertext length={CipherLen} Plaintext length={PwdLen} Recipient={To} Subject={Subject}"),
        new("ja-JP", "ui.text.emailsendingdiagnosistypekindsmtpsmtppor9c8994.message", "メール送信診断：タイプ={Kind} SMTP={Smtp}:{Port} セキュリティ={Security} 送信元={From} ユーザー={User} PasswordLoad={PwdStatus} 暗号文の長さ={CipherLen} 平文の長さ={PwdLen} 受信者={To} 件名={Subject}"),
        new("zh-CN", "ui.text.emailsendingdiagnosistypekindsmtpsmtppor9c8994.message", "邮件发送诊断: 类型={Kind} SMTP={Smtp}:{Port} Security={Security} From={From} 用户{User} PasswordLoad={PwdStatus} 密文长度={CipherLen} 明文长度={PwdLen} 收件人={To} 主题={Subject}"),
        new("zh-HK", "ui.text.emailsendingdiagnosistypekindsmtpsmtppor9c8994.message", "郵件發送診斷: 類型={Kind} SMTP={Smtp}:{Port} Security={Security} From={From} 用戶{User} PasswordLoad={PwdStatus} 密文長度={CipherLen} 明文長度={PwdLen} 收件人={To} 主題={Subject}"),

        new("en-US", "ui.text.emailsendingfailed.error", "Email sending failed:"),
        new("ja-JP", "ui.text.emailsendingfailed.error", "メールの送信に失敗しました："),
        new("zh-CN", "ui.text.emailsendingfailed.error", "邮件发送失败："),
        new("zh-HK", "ui.text.emailsendingfailed.error", "郵件發送失敗："),

        new("en-US", "ui.text.emailsendingtypekindresultfailedreason.error", "Email sending: Type={Kind} Result=Failed {Reason}"),
        new("ja-JP", "ui.text.emailsendingtypekindresultfailedreason.error", "メール送信：タイプ={Kind} 結果=失敗 {Reason}"),
        new("zh-CN", "ui.text.emailsendingtypekindresultfailedreason.error", "邮件发送: 类型={Kind} 结果=失败 {Reason}"),
        new("zh-HK", "ui.text.emailsendingtypekindresultfailedreason.error", "郵件發送: 類型={Kind} 結果=失敗 {Reason}"),

        new("en-US", "ui.text.emailsendingtypekindresultsuccessfulrecipientto.success", "Email sending: Type={Kind} Result=Successful Recipient={To}"),
        new("ja-JP", "ui.text.emailsendingtypekindresultsuccessfulrecipientto.success", "メール送信：タイプ={Kind} 結果=成功 宛先={To}"),
        new("zh-CN", "ui.text.emailsendingtypekindresultsuccessfulrecipientto.success", "邮件发送: 类型={Kind} 结果=成功 收件人={To}"),
        new("zh-HK", "ui.text.emailsendingtypekindresultsuccessfulrecipientto.success", "郵件發送: 類型={Kind} 結果=成功 收件人={To}"),

        new("en-US", "ui.text.empty.message", "(empty)"),
        new("ja-JP", "ui.text.empty.message", "(空)"),
        new("zh-CN", "ui.text.empty.message", "（空）"),
        new("zh-HK", "ui.text.empty.message", "（空）"),

        new("en-US", "ui.text.emptydirectorynotificationemailsareskippafb3bc.message", "Empty directory notification emails are skipped: /Root/Upload of MesAccdbMail.xml is not fully configured"),
        new("ja-JP", "ui.text.emptydirectorynotificationemailsareskippafb3bc.message", "ディレクトリが空であることの通知メールをスキップ：MesAccdbMail.xmlの/Root/Uploadが完全に構成されていません"),
        new("zh-CN", "ui.text.emptydirectorynotificationemailsareskippafb3bc.message", "目录为空通知邮件跳过：MesAccdbMail.xml 的 /Root/Upload 未配置完整"),
        new("zh-HK", "ui.text.emptydirectorynotificationemailsareskippafb3bc.message", "目錄為空通知郵件跳過：MesAccdbMail.xml 的 /Root/Upload 未設定完整"),

        new("en-US", "ui.text.enabled.label", "Enabled"),
        new("ja-JP", "ui.text.enabled.label", "有効かどうか"),
        new("zh-CN", "ui.text.enabled.label", "是否启用"),
        new("zh-HK", "ui.text.enabled.label", "是否啟用"),

        new("en-US", "ui.text.enddate.placeholder", "End date"),
        new("ja-JP", "ui.text.enddate.placeholder", "終了日"),
        new("zh-CN", "ui.text.enddate.placeholder", "结束日期"),
        new("zh-HK", "ui.text.enddate.placeholder", "結束日期"),

        new("en-US", "ui.text.endofproductiondatamessage.message", "End of production data {Message}"),
        new("ja-JP", "ui.text.endofproductiondatamessage.message", "生産データの終了 {Message}"),
        new("zh-CN", "ui.text.endofproductiondatamessage.message", "生产数据结束 {Message}"),
        new("zh-HK", "ui.text.endofproductiondatamessage.message", "生產資料結束 {Message}"),

        new("en-US", "ui.text.endtime.placeholder", "End time"),
        new("ja-JP", "ui.text.endtime.placeholder", "終了時刻"),
        new("zh-CN", "ui.text.endtime.placeholder", "结束时间"),
        new("zh-HK", "ui.text.endtime.placeholder", "結束時間"),

        new("en-US", "ui.text.enduser.message", "End user"),
        new("ja-JP", "ui.text.enduser.message", "エンドユーザー"),
        new("zh-CN", "ui.text.enduser.message", "终端用户"),
        new("zh-HK", "ui.text.enduser.message", "終端用戶"),

        new("en-US", "ui.text.engineering.message", "Engineering:"),
        new("ja-JP", "ui.text.engineering.message", "エンジニアリング:"),
        new("zh-CN", "ui.text.engineering.message", "工程："),
        new("zh-HK", "ui.text.engineering.message", "工程："),

        new("en-US", "ui.text.enter.message", "Enter"),
        new("ja-JP", "ui.text.enter.message", "入力"),
        new("zh-CN", "ui.text.enter.message", "录入"),
        new("zh-HK", "ui.text.enter.message", "錄入"),

        new("en-US", "ui.text.enterthepagenumberandpressenterorclickjump.message", "Enter the page number and press Enter or click Jump"),
        new("ja-JP", "ui.text.enterthepagenumberandpressenterorclickjump.message", "ページ番号を入力してからEnterキーを押すか、ジャンプをクリックしてください"),
        new("zh-CN", "ui.text.enterthepagenumberandpressenterorclickjump.message", "输入页码后回车或点跳转"),
        new("zh-HK", "ui.text.enterthepagenumberandpressenterorclickjump.message", "輸入頁碼後回車或點跳轉"),

        new("en-US", "ui.text.error.error", "Error"),
        new("ja-JP", "ui.text.error.error", "エラー"),
        new("zh-CN", "ui.text.error.error", "错误"),
        new("zh-HK", "ui.text.error.error", "錯誤"),

        new("en-US", "ui.text.errormessage.error", "Error message"),
        new("ja-JP", "ui.text.errormessage.error", "エラーメッセージ"),
        new("zh-CN", "ui.text.errormessage.error", "错误消息"),
        new("zh-HK", "ui.text.errormessage.error", "錯誤消息"),

        new("en-US", "ui.text.evaluationclass.message", "Evaluation class"),
        new("ja-JP", "ui.text.evaluationclass.message", "評価クラス"),
        new("zh-CN", "ui.text.evaluationclass.message", "评估类"),
        new("zh-HK", "ui.text.evaluationclass.message", "評估類"),

        new("en-US", "ui.text.evaluationclasscontainsspecialcharac.invalid", "Evaluation class contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.evaluationclasscontainsspecialcharac.invalid", "評価クラスに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.evaluationclasscontainsspecialcharac.invalid", "评估类包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.evaluationclasscontainsspecialcharac.invalid", "評估類包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.everyday.message", "Every day"),
        new("ja-JP", "ui.text.everyday.message", "毎日"),
        new("zh-CN", "ui.text.everyday.message", "每天"),
        new("zh-HK", "ui.text.everyday.message", "每天"),

        new("en-US", "ui.text.everydayclockstartsdateyyyymmdd.message", "Every day {clock} starts {Date:yyyy-MM-dd}"),
        new("ja-JP", "ui.text.everydayclockstartsdateyyyymmdd.message", "毎日  {clock}  開始 {Date:yyyy-MM-dd}"),
        new("zh-CN", "ui.text.everydayclockstartsdateyyyymmdd.message", "每天  {clock}  开始 {Date:yyyy-MM-dd}"),
        new("zh-HK", "ui.text.everydayclockstartsdateyyyymmdd.message", "每天  {clock}  開始 {Date:yyyy-MM-dd}"),

        new("en-US", "ui.text.everymonthmonthdaystartsdateyyyymmddonclock.message", "Every month {MonthDay} starts {Date:yyyy-MM-dd} on {clock}"),
        new("ja-JP", "ui.text.everymonthmonthdaystartsdateyyyymmddonclock.message", "毎月{MonthDay}日  {clock}  開始 {Date:yyyy-MM-dd}"),
        new("zh-CN", "ui.text.everymonthmonthdaystartsdateyyyymmddonclock.message", "每月 {MonthDay} 日  {clock}  开始 {Date:yyyy-MM-dd}"),
        new("zh-HK", "ui.text.everymonthmonthdaystartsdateyyyymmddonclock.message", "每月 {MonthDay} 日  {clock}  開始 {Date:yyyy-MM-dd}"),

        new("en-US", "ui.text.excel.message", "The Excel file is empty."),
        new("ja-JP", "ui.text.excel.message", "Excel ファイルが空です。"),
        new("zh-CN", "ui.text.excel.message", "Excel 文件为空。"),
        new("zh-HK", "ui.text.excel.message", "Excel 檔案為空。"),

        new("en-US", "ui.text.excelworkbook.message", "Excel workbook"),
        new("ja-JP", "ui.text.excelworkbook.message", "Excel ブック"),
        new("zh-CN", "ui.text.excelworkbook.message", "Excel 工作簿"),
        new("zh-HK", "ui.text.excelworkbook.message", "Excel 工作簿"),

        new("en-US", "ui.text.exception.fragment", "|Exception="),
        new("ja-JP", "ui.text.exception.fragment", "|例外="),
        new("zh-CN", "ui.text.exception.fragment", " | 异常="),
        new("zh-HK", "ui.text.exception.fragment", " | 異常="),

        new("en-US", "ui.text.exception2.fragment", "Exception ="),
        new("ja-JP", "ui.text.exception2.fragment", "例外 ="),
        new("zh-CN", "ui.text.exception2.fragment", " 异常="),
        new("zh-HK", "ui.text.exception2.fragment", " 異常="),

        new("en-US", "ui.text.exceptioncaughtsourcesource.message", "Exception caught Source={Source}"),
        new("ja-JP", "ui.text.exceptioncaughtsourcesource.message", "例外がキャッチされました Source={Source}"),
        new("zh-CN", "ui.text.exceptioncaughtsourcesource.message", "异常已捕获 Source={Source}"),
        new("zh-HK", "ui.text.exceptioncaughtsourcesource.message", "異常已捕獲 Source={Source}"),

        new("en-US", "ui.text.execute.hint", "Execute"),
        new("ja-JP", "ui.text.execute.hint", "実行"),
        new("zh-CN", "ui.text.execute.hint", "执行"),
        new("zh-HK", "ui.text.execute.hint", "執行"),

        new("en-US", "ui.text.execute.label", "Execute"),
        new("ja-JP", "ui.text.execute.label", "実行"),
        new("zh-CN", "ui.text.execute.label", "执行"),
        new("zh-HK", "ui.text.execute.label", "執行"),

        new("en-US", "ui.text.executeatstarttimeeverydaystartingfromstartdate.message", "Execute at start time every day starting from start date."),
        new("ja-JP", "ui.text.executeatstarttimeeverydaystartingfromstartdate.message", "開始日から毎日開始時刻に実行します。"),
        new("zh-CN", "ui.text.executeatstarttimeeverydaystartingfromstartdate.message", "从开始日期起，每天在开始时间执行。"),
        new("zh-HK", "ui.text.executeatstarttimeeverydaystartingfromstartdate.message", "從開始日期起，每天在開始時間執行。"),

        new("en-US", "ui.text.executedontheselectedweekdayandstarttime.message", "Executed on the selected weekday and start time."),
        new("ja-JP", "ui.text.executedontheselectedweekdayandstarttime.message", "選択した曜日、開始時刻に実行します。"),
        new("zh-CN", "ui.text.executedontheselectedweekdayandstarttime.message", "在选定的星期、开始时间执行。"),
        new("zh-HK", "ui.text.executedontheselectedweekdayandstarttime.message", "在選定的星期、開始時間執行。"),

        new("en-US", "ui.text.executedonthespecifieddateandstarttimeof50f5c8.message", "Executed on the specified date and start time of each month."),
        new("ja-JP", "ui.text.executedonthespecifieddateandstarttimeof50f5c8.message", "毎月の指定日、開始時刻に実行します。"),
        new("zh-CN", "ui.text.executedonthespecifieddateandstarttimeof50f5c8.message", "在每月指定日期、开始时间执行。"),
        new("zh-HK", "ui.text.executedonthespecifieddateandstarttimeof50f5c8.message", "在每月指定日期、開始時間執行。"),

        new("en-US", "ui.text.executemanuallyonce.hint", "Execute manually once"),
        new("ja-JP", "ui.text.executemanuallyonce.hint", "手動で1回実行する"),
        new("zh-CN", "ui.text.executemanuallyonce.hint", "手工执行一次"),
        new("zh-HK", "ui.text.executemanuallyonce.hint", "手工執行一次"),

        new("en-US", "ui.text.executeonceatthespecifieddateandtime.message", "Execute once at the specified date and time."),
        new("ja-JP", "ui.text.executeonceatthespecifieddateandtime.message", "指定された日時に1回実行します。"),
        new("zh-CN", "ui.text.executeonceatthespecifieddateandtime.message", "在指定日期和时间执行一次。"),
        new("zh-HK", "ui.text.executeonceatthespecifieddateandtime.message", "在指定日期和時間執行一次。"),

        new("en-US", "ui.text.executionlog.placeholder", "Execution log"),
        new("ja-JP", "ui.text.executionlog.placeholder", "実行ログ"),
        new("zh-CN", "ui.text.executionlog.placeholder", "执行日志"),
        new("zh-HK", "ui.text.executionlog.placeholder", "執行日誌"),

        new("en-US", "ui.text.executionlogexecutionlog.message", "Execution log: {ExecutionLog}"),
        new("ja-JP", "ui.text.executionlogexecutionlog.message", "実行ログ：{ExecutionLog}"),
        new("zh-CN", "ui.text.executionlogexecutionlog.message", "执行日志：{ExecutionLog}"),
        new("zh-HK", "ui.text.executionlogexecutionlog.message", "執行日誌：{ExecutionLog}"),

        new("en-US", "ui.text.executionplan.label", "Execution Plan"),
        new("ja-JP", "ui.text.executionplan.label", "計画を実行する"),
        new("zh-CN", "ui.text.executionplan.label", "执行计划"),
        new("zh-HK", "ui.text.executionplan.label", "執行計劃"),

        new("en-US", "ui.text.exitprogram.hint", "Exit program"),
        new("ja-JP", "ui.text.exitprogram.hint", "プログラムを終了する"),
        new("zh-CN", "ui.text.exitprogram.hint", "退出程序"),
        new("zh-HK", "ui.text.exitprogram.hint", "退出程式"),

        new("en-US", "ui.text.export.hint", "Export"),
        new("ja-JP", "ui.text.export.hint", "エクスポート"),
        new("zh-CN", "ui.text.export.hint", "导出"),
        new("zh-HK", "ui.text.export.hint", "匯出"),

        new("en-US", "ui.text.export.label", "Export"),
        new("ja-JP", "ui.text.export.label", "エクスポート"),
        new("zh-CN", "ui.text.export.label", "导出"),
        new("zh-HK", "ui.text.export.label", "匯出"),

        new("en-US", "ui.text.exportcanceled.message", "Export canceled"),
        new("ja-JP", "ui.text.exportcanceled.message", "エクスポートがキャンセルされました"),
        new("zh-CN", "ui.text.exportcanceled.message", "已取消导出"),
        new("zh-HK", "ui.text.exportcanceled.message", "已取消匯出"),

        new("en-US", "ui.text.exportcanceledexecutionlog.success", "Export canceledexecution log"),
        new("ja-JP", "ui.text.exportcanceledexecutionlog.success", "実行ログのエクスポートをキャンセルしました"),
        new("zh-CN", "ui.text.exportcanceledexecutionlog.success", "已取消导出执行日志"),
        new("zh-HK", "ui.text.exportcanceledexecutionlog.success", "已取消匯出執行日誌"),

        new("en-US", "ui.text.exportcanceledexecutionlog2.success", "Export canceledexecution log。"),
        new("ja-JP", "ui.text.exportcanceledexecutionlog2.success", "実行ログのエクスポートをキャンセルしました。"),
        new("zh-CN", "ui.text.exportcanceledexecutionlog2.success", "已取消导出执行日志。"),
        new("zh-HK", "ui.text.exportcanceledexecutionlog2.success", "已取消匯出執行日誌。"),

        new("en-US", "ui.text.exportcanceledlanguage.success", "Export canceledLanguage。"),
        new("ja-JP", "ui.text.exportcanceledlanguage.success", "言語のエクスポートをキャンセルしました。"),
        new("zh-CN", "ui.text.exportcanceledlanguage.success", "已取消导出语言。"),
        new("zh-HK", "ui.text.exportcanceledlanguage.success", "已取消匯出語言。"),

        new("en-US", "ui.text.exportcanceledtranslation.success", "Export canceledTranslation。"),
        new("ja-JP", "ui.text.exportcanceledtranslation.success", "翻訳のエクスポートをキャンセルしました。"),
        new("zh-CN", "ui.text.exportcanceledtranslation.success", "已取消导出翻译。"),
        new("zh-HK", "ui.text.exportcanceledtranslation.success", "已取消匯出翻譯。"),

        new("en-US", "ui.text.exportdialogshowsfailedtitle.error", "Export dialog shows failed: {Title}"),
        new("ja-JP", "ui.text.exportdialogshowsfailedtitle.error", "エクスポートダイアログに失敗したと表示される: {Title}"),
        new("zh-CN", "ui.text.exportdialogshowsfailedtitle.error", "导出对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.exportdialogshowsfailedtitle.error", "匯出對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.exportexecutionlogfailed.error", "Exportexecution logfailed"),
        new("ja-JP", "ui.text.exportexecutionlogfailed.error", "実行ログのエクスポートに失敗しました"),
        new("zh-CN", "ui.text.exportexecutionlogfailed.error", "导出执行日志失败"),
        new("zh-HK", "ui.text.exportexecutionlogfailed.error", "匯出執行日誌失敗"),

        new("en-US", "ui.text.exportexecutionlogfailure.error", "Exportexecution logFailure:"),
        new("ja-JP", "ui.text.exportexecutionlogfailure.error", "実行ログのエクスポートに失敗しました："),
        new("zh-CN", "ui.text.exportexecutionlogfailure.error", "导出执行日志失败："),
        new("zh-HK", "ui.text.exportexecutionlogfailure.error", "匯出執行日誌失敗："),

        new("en-US", "ui.text.exportfailed.error", "Export failed"),
        new("ja-JP", "ui.text.exportfailed.error", "エクスポートに失敗しました"),
        new("zh-CN", "ui.text.exportfailed.error", "导出失败"),
        new("zh-HK", "ui.text.exportfailed.error", "匯出失敗"),

        new("en-US", "ui.text.exportlanguagefailed.error", "ExportLanguagefailed"),
        new("ja-JP", "ui.text.exportlanguagefailed.error", "言語のエクスポートに失敗しました"),
        new("zh-CN", "ui.text.exportlanguagefailed.error", "导出语言失败"),
        new("zh-HK", "ui.text.exportlanguagefailed.error", "匯出語言失敗"),

        new("en-US", "ui.text.exportresults.message", "Export results"),
        new("ja-JP", "ui.text.exportresults.message", "結果のエクスポート"),
        new("zh-CN", "ui.text.exportresults.message", "导出结果"),
        new("zh-HK", "ui.text.exportresults.message", "匯出結果"),

        new("en-US", "ui.text.exportsuccessful.success", "Export successful:"),
        new("ja-JP", "ui.text.exportsuccessful.success", "エクスポートが成功しました:"),
        new("zh-CN", "ui.text.exportsuccessful.success", "导出成功："),
        new("zh-HK", "ui.text.exportsuccessful.success", "匯出成功："),

        new("en-US", "ui.text.exporttranslationfailed.error", "ExportTranslationfailed"),
        new("ja-JP", "ui.text.exporttranslationfailed.error", "翻訳のエクスポートに失敗しました"),
        new("zh-CN", "ui.text.exporttranslationfailed.error", "导出翻译失败"),
        new("zh-HK", "ui.text.exporttranslationfailed.error", "匯出翻譯失敗"),

        new("en-US", "ui.text.externalprocurementwarehousing.message", "External procurement warehousing"),
        new("ja-JP", "ui.text.externalprocurementwarehousing.message", "外部調達保管場所"),
        new("zh-CN", "ui.text.externalprocurementwarehousing.message", "外部采购仓储"),
        new("zh-HK", "ui.text.externalprocurementwarehousing.message", "外部採購倉儲"),

        new("en-US", "ui.text.externalprocurementwarehousingcontai.invalid", "External procurement warehousing contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.externalprocurementwarehousingcontai.invalid", "外部調達保管場所に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.externalprocurementwarehousingcontai.invalid", "外部采购仓储包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.externalprocurementwarehousingcontai.invalid", "外部採購倉儲包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.factory.message", "Factory"),
        new("ja-JP", "ui.text.factory.message", "工場"),
        new("zh-CN", "ui.text.factory.message", "工厂"),
        new("zh-HK", "ui.text.factory.message", "工廠"),

        new("en-US", "ui.text.factorycontainsspecialcharactersplea.invalid", "Factory contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.factorycontainsspecialcharactersplea.invalid", "工場に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.factorycontainsspecialcharactersplea.invalid", "工厂包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.factorycontainsspecialcharactersplea.invalid", "工廠包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.factorymaterials.message", "Factory materials"),
        new("ja-JP", "ui.text.factorymaterials.message", "工場の材料"),
        new("zh-CN", "ui.text.factorymaterials.message", "工厂物料"),
        new("zh-HK", "ui.text.factorymaterials.message", "工廠物料"),

        new("en-US", "ui.text.failed.error", "Failed"),
        new("ja-JP", "ui.text.failed.error", "失敗"),
        new("zh-CN", "ui.text.failed.error", "失败"),
        new("zh-HK", "ui.text.failed.error", "失敗"),

        new("en-US", "ui.text.failedtoaddcharacter.error", "Failed to add character"),
        new("ja-JP", "ui.text.failedtoaddcharacter.error", "ロールの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoaddcharacter.error", "新增角色失败"),
        new("zh-HK", "ui.text.failedtoaddcharacter.error", "新增角色失敗"),

        new("en-US", "ui.text.failedtoaddpermission.error", "Failed to add system menu"),
        new("ja-JP", "ui.text.failedtoaddpermission.error", "システムメニューの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoaddpermission.error", "新增系统菜单失败"),
        new("zh-HK", "ui.text.failedtoaddpermission.error", "新增系統選單失敗"),

        new("en-US", "ui.text.failedtoaddrolepermissions.error", "Failed to add role menus"),
        new("ja-JP", "ui.text.failedtoaddrolepermissions.error", "ロールメニューの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoaddrolepermissions.error", "新增角色菜单失败"),
        new("zh-HK", "ui.text.failedtoaddrolepermissions.error", "新增角色選單失敗"),

        new("en-US", "ui.text.failedtoadduser.error", "Failed to add user"),
        new("ja-JP", "ui.text.failedtoadduser.error", "ユーザーの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoadduser.error", "新增用户失败"),
        new("zh-HK", "ui.text.failedtoadduser.error", "新增用戶失敗"),

        new("en-US", "ui.text.failedtoadduserrole.error", "Failed to add user role"),
        new("ja-JP", "ui.text.failedtoadduserrole.error", "ユーザーロールの追加に失敗しました"),
        new("zh-CN", "ui.text.failedtoadduserrole.error", "新增角色用户失败"),
        new("zh-HK", "ui.text.failedtoadduserrole.error", "新增角色用戶失敗"),

        new("en-US", "ui.text.failedtoapplythemethemetheme.error", "Failed to apply theme Theme={Theme}"),
        new("ja-JP", "ui.text.failedtoapplythemethemetheme.error", "テーマの適用に失敗しました Theme={Theme}"),
        new("zh-CN", "ui.text.failedtoapplythemethemetheme.error", "套用主题失败 Theme={Theme}"),
        new("zh-HK", "ui.text.failedtoapplythemethemetheme.error", "套用主題失敗 Theme={Theme}"),

        new("en-US", "ui.text.failedtoapplythemetohelppagemodemode.error", "Failed to apply theme to help page Mode={Mode}"),
        new("ja-JP", "ui.text.failedtoapplythemetohelppagemodemode.error", "テーマをヘルプ ページに適用できませんでした Mode={Mode}"),
        new("zh-CN", "ui.text.failedtoapplythemetohelppagemodemode.error", "帮助页套用主题失败 Mode={Mode}"),
        new("zh-HK", "ui.text.failedtoapplythemetohelppagemodemode.error", "幫助頁套用主題失敗 Mode={Mode}"),

        new("en-US", "ui.text.failedtoassignpermissions.error", "Failed to assign system menus"),
        new("ja-JP", "ui.text.failedtoassignpermissions.error", "システムメニューの割り当てに失敗しました"),
        new("zh-CN", "ui.text.failedtoassignpermissions.error", "分配系统菜单失败"),
        new("zh-HK", "ui.text.failedtoassignpermissions.error", "分配系統選單失敗"),

        new("en-US", "ui.text.failedtoassignrole.error", "Failed to assign role"),
        new("ja-JP", "ui.text.failedtoassignrole.error", "役割の割り当てに失敗しました"),
        new("zh-CN", "ui.text.failedtoassignrole.error", "分配角色失败"),
        new("zh-HK", "ui.text.failedtoassignrole.error", "分配角色失敗"),

        new("en-US", "ui.text.failedtoassignrolepermissions.error", "Failed to assign role menus"),
        new("ja-JP", "ui.text.failedtoassignrolepermissions.error", "ロールメニューの割り当てに失敗しました"),
        new("zh-CN", "ui.text.failedtoassignrolepermissions.error", "分配角色菜单失败"),
        new("zh-HK", "ui.text.failedtoassignrolepermissions.error", "分配角色選單失敗"),

        new("en-US", "ui.text.failedtoassignuser.error", "Failed to assign user"),
        new("ja-JP", "ui.text.failedtoassignuser.error", "ユーザーの割り当てに失敗しました"),
        new("zh-CN", "ui.text.failedtoassignuser.error", "分配用户失败"),
        new("zh-HK", "ui.text.failedtoassignuser.error", "分配用戶失敗"),

        new("en-US", "ui.text.failedtodeletepermission.error", "Failed to delete system menu"),
        new("ja-JP", "ui.text.failedtodeletepermission.error", "システムメニューの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeletepermission.error", "删除系统菜单失败"),
        new("zh-HK", "ui.text.failedtodeletepermission.error", "刪除系統選單失敗"),

        new("en-US", "ui.text.failedtodeleterole.error", "Failed to delete role"),
        new("ja-JP", "ui.text.failedtodeleterole.error", "ロールの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleterole.error", "删除角色失败"),
        new("zh-HK", "ui.text.failedtodeleterole.error", "刪除角色失敗"),

        new("en-US", "ui.text.failedtodeleterolepermissions.error", "Failed to delete role menus"),
        new("ja-JP", "ui.text.failedtodeleterolepermissions.error", "ロールメニューの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleterolepermissions.error", "删除角色菜单失败"),
        new("zh-HK", "ui.text.failedtodeleterolepermissions.error", "刪除角色選單失敗"),

        new("en-US", "ui.text.failedtodeleteuser.error", "Failed to delete user"),
        new("ja-JP", "ui.text.failedtodeleteuser.error", "ユーザーの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleteuser.error", "删除用户失败"),
        new("zh-HK", "ui.text.failedtodeleteuser.error", "刪除用戶失敗"),

        new("en-US", "ui.text.failedtodeleteuserrole.error", "Failed to delete user role"),
        new("ja-JP", "ui.text.failedtodeleteuserrole.error", "ユーザーロールの削除に失敗しました"),
        new("zh-CN", "ui.text.failedtodeleteuserrole.error", "删除角色用户失败"),
        new("zh-HK", "ui.text.failedtodeleteuserrole.error", "刪除角色用戶失敗"),

        new("en-US", "ui.text.failedtoloadhelppathpath.error", "Failed to load help Path={Path}"),
        new("ja-JP", "ui.text.failedtoloadhelppathpath.error", "ヘルプの読み込みに失敗しました Path={Path}"),
        new("zh-CN", "ui.text.failedtoloadhelppathpath.error", "加载帮助失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoloadhelppathpath.error", "載入幫助失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoloadpermissions.error", "Failed to load system menus:"),
        new("ja-JP", "ui.text.failedtoloadpermissions.error", "システムメニューの読み込みに失敗しました："),
        new("zh-CN", "ui.text.failedtoloadpermissions.error", "加载系统菜单失败："),
        new("zh-HK", "ui.text.failedtoloadpermissions.error", "載入系統選單失敗："),

        new("en-US", "ui.text.failedtoopenhelp.error", "Failed to open help:"),
        new("ja-JP", "ui.text.failedtoopenhelp.error", "ヘルプを開けませんでした:"),
        new("zh-CN", "ui.text.failedtoopenhelp.error", "打开帮助失败："),
        new("zh-HK", "ui.text.failedtoopenhelp.error", "開啟幫助失敗："),

        new("en-US", "ui.text.failedtoopenhelppathpath.error", "Failed to open help Path={Path}"),
        new("ja-JP", "ui.text.failedtoopenhelppathpath.error", "ヘルプ パス={Path}を開けませんでした"),
        new("zh-CN", "ui.text.failedtoopenhelppathpath.error", "打开帮助失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoopenhelppathpath.error", "開啟幫助失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoreademailrecipientpathpathxpathxpath.error", "Failed to read email recipient Path={Path} XPath={XPath}"),
        new("ja-JP", "ui.text.failedtoreademailrecipientpathpathxpathxpath.error", "電子メール受信者の読み取りに失敗しました Path={Path} XPath={XPath}"),
        new("zh-CN", "ui.text.failedtoreademailrecipientpathpathxpathxpath.error", "读取邮件收件人失败 Path={Path} XPath={XPath}"),
        new("zh-HK", "ui.text.failedtoreademailrecipientpathpathxpathxpath.error", "讀取郵件收件人失敗 Path={Path} XPath={XPath}"),

        new("en-US", "ui.text.failedtoreadlanguagepathpath.error", "Failed to read language Path={Path}"),
        new("ja-JP", "ui.text.failedtoreadlanguagepathpath.error", "言語の読み取りに失敗しました Path={Path}"),
        new("zh-CN", "ui.text.failedtoreadlanguagepathpath.error", "读取语言失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoreadlanguagepathpath.error", "讀取語言失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoreadtopicpathpath.error", "Failed to read topic Path={Path}"),
        new("ja-JP", "ui.text.failedtoreadtopicpathpath.error", "テーマの読み取りに失敗しました Path={Path}"),
        new("zh-CN", "ui.text.failedtoreadtopicpathpath.error", "读取主题失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtoreadtopicpathpath.error", "讀取主題失敗 Path={Path}"),

        new("en-US", "ui.text.failedtoreadxmlpathpathnodenodeattrattr.error", "Failed to read XML Path={Path} Node={Node} Attr={Attr}"),
        new("ja-JP", "ui.text.failedtoreadxmlpathpathnodenodeattrattr.error", "XML パス={Path} ノード={Node} 属性={Attr} の読み取りに失敗しました"),
        new("zh-CN", "ui.text.failedtoreadxmlpathpathnodenodeattrattr.error", "读取 XML 失败 Path={Path} Node={Node} Attr={Attr}"),
        new("zh-HK", "ui.text.failedtoreadxmlpathpathnodenodeattrattr.error", "讀取 XML 失敗 Path={Path} Node={Node} Attr={Attr}"),

        new("en-US", "ui.text.failedtosavecharacter.error", "Failed to save character"),
        new("ja-JP", "ui.text.failedtosavecharacter.error", "キャラクターの保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosavecharacter.error", "保存角色失败"),
        new("zh-HK", "ui.text.failedtosavecharacter.error", "儲存角色失敗"),

        new("en-US", "ui.text.failedtosavelanguagepathpath.error", "Failed to save language Path={Path}"),
        new("ja-JP", "ui.text.failedtosavelanguagepathpath.error", "言語パス={Path}の保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosavelanguagepathpath.error", "保存语言失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtosavelanguagepathpath.error", "儲存語言失敗 Path={Path}"),

        new("en-US", "ui.text.failedtosavepermissions.error", "Failed to save system menus"),
        new("ja-JP", "ui.text.failedtosavepermissions.error", "システムメニューを保存できませんでした"),
        new("zh-CN", "ui.text.failedtosavepermissions.error", "保存系统菜单失败"),
        new("zh-HK", "ui.text.failedtosavepermissions.error", "儲存系統選單失敗"),

        new("en-US", "ui.text.failedtosaverolepermissions.error", "Failed to save role menus"),
        new("ja-JP", "ui.text.failedtosaverolepermissions.error", "ロールメニューを保存できませんでした"),
        new("zh-CN", "ui.text.failedtosaverolepermissions.error", "保存角色菜单失败"),
        new("zh-HK", "ui.text.failedtosaverolepermissions.error", "儲存角色選單失敗"),

        new("en-US", "ui.text.failedtosavetopicpathpath.error", "Failed to save topic Path={Path}"),
        new("ja-JP", "ui.text.failedtosavetopicpathpath.error", "トピックのパス={Path}を保存できませんでした"),
        new("zh-CN", "ui.text.failedtosavetopicpathpath.error", "保存主题失败 Path={Path}"),
        new("zh-HK", "ui.text.failedtosavetopicpathpath.error", "儲存主題失敗 Path={Path}"),

        new("en-US", "ui.text.failedtosaveuser.error", "Failed to save user"),
        new("ja-JP", "ui.text.failedtosaveuser.error", "ユーザーの保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosaveuser.error", "保存用户失败"),
        new("zh-HK", "ui.text.failedtosaveuser.error", "儲存用戶失敗"),

        new("en-US", "ui.text.failedtosaveuserrole.error", "Failed to save user role"),
        new("ja-JP", "ui.text.failedtosaveuserrole.error", "ユーザー役割の保存に失敗しました"),
        new("zh-CN", "ui.text.failedtosaveuserrole.error", "保存角色用户失败"),
        new("zh-HK", "ui.text.failedtosaveuserrole.error", "儲存角色用戶失敗"),

        new("en-US", "ui.text.failedtoswitchlanguagecodecode.error", "Failed to switch language Code={Code}"),
        new("ja-JP", "ui.text.failedtoswitchlanguagecodecode.error", "言語の切り替えに失敗しました Code={Code}"),
        new("zh-CN", "ui.text.failedtoswitchlanguagecodecode.error", "切换语言失败 Code={Code}"),
        new("zh-HK", "ui.text.failedtoswitchlanguagecodecode.error", "切換語言失敗 Code={Code}"),

        new("en-US", "ui.text.failure.error", "Failure:"),
        new("ja-JP", "ui.text.failure.error", "失敗："),
        new("zh-CN", "ui.text.failure.error", "失败："),
        new("zh-HK", "ui.text.failure.error", "失敗："),

        new("en-US", "ui.text.failure.fragment", "Failure:"),
        new("ja-JP", "ui.text.failure.fragment", "失敗:"),
        new("zh-CN", "ui.text.failure.fragment", " 失败："),
        new("zh-HK", "ui.text.failure.fragment", " 失敗："),

        new("en-US", "ui.text.failure2.error", "Failure:"),
        new("ja-JP", "ui.text.failure2.error", "失敗："),
        new("zh-CN", "ui.text.failure2.error", "失败："),
        new("zh-HK", "ui.text.failure2.error", "失敗："),

        new("en-US", "ui.text.fielddialogdisplayfailedtitle.error", "Field dialog display failed: {Title}"),
        new("ja-JP", "ui.text.fielddialogdisplayfailedtitle.error", "フィールドダイアログの表示に失敗しました：{Title}"),
        new("zh-CN", "ui.text.fielddialogdisplayfailedtitle.error", "字段对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.fielddialogdisplayfailedtitle.error", "字段對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.fieldnamecontainsillegalcharactersandcon82cc81.message", "{fieldName} contains illegal characters (; ' \" and control characters are prohibited)."),
        new("ja-JP", "ui.text.fieldnamecontainsillegalcharactersandcon82cc81.message", "{fieldName} には不正な文字が含まれています (; ' \" および制御文字は禁止されています)。"),
        new("zh-CN", "ui.text.fieldnamecontainsillegalcharactersandcon82cc81.message", "{fieldName}含非法字符（禁止 ; ' \" 与控制符）。"),
        new("zh-HK", "ui.text.fieldnamecontainsillegalcharactersandcon82cc81.message", "{fieldName}含非法字元（禁止 ; ' \" 與控制符）。"),

        new("en-US", "ui.text.filedoesnotexistnotification.message", "File does not exist notification"),
        new("ja-JP", "ui.text.filedoesnotexistnotification.message", "ファイルが存在しない旨の通知"),
        new("zh-CN", "ui.text.filedoesnotexistnotification.message", "文件不存在通知"),
        new("zh-HK", "ui.text.filedoesnotexistnotification.message", "檔案不存在通知"),

        new("en-US", "ui.text.filelog.hint", "Process logs"),
        new("ja-JP", "ui.text.filelog.hint", "処理ログ"),
        new("zh-CN", "ui.text.filelog.hint", "处理日志"),
        new("zh-HK", "ui.text.filelog.hint", "處理日誌"),

        new("en-US", "ui.text.filelog.title", "Process logs"),
        new("ja-JP", "ui.text.filelog.title", "処理ログ"),
        new("zh-CN", "ui.text.filelog.title", "处理日志"),
        new("zh-HK", "ui.text.filelog.title", "處理日誌"),

        new("en-US", "ui.text.filelogs.label", "，Process logs "),
        new("ja-JP", "ui.text.filelogs.label", "，処理ログ "),
        new("zh-CN", "ui.text.filelogs.label", "，处理日志 "),
        new("zh-HK", "ui.text.filelogs.label", "，處理日誌 "),

        new("en-US", "ui.text.filenamenousertableavailable.message", "{fileName} No user table available."),
        new("ja-JP", "ui.text.filenamenousertableavailable.message", "{fileName} 使用可能なユーザー テーブルがありません。"),
        new("zh-CN", "ui.text.filenamenousertableavailable.message", "{fileName} 没有可用的用户表。"),
        new("zh-HK", "ui.text.filenamenousertableavailable.message", "{fileName} 沒有可用的用戶表。"),

        new("en-US", "ui.text.filenottobeuploadedfilenamecanhandleitemb3e2b9.message", "File not to be uploaded: {fileName}. Can handle item.accdb, ec.accdb, ec_sub.accdb, order.accdb, serial.accdb, st.accdb, model.accdb."),
        new("ja-JP", "ui.text.filenottobeuploadedfilenamecanhandleitemb3e2b9.message", "アップロードできないファイル: {fileName}。 item.accdb、ec.accdb、ec_sub.accdb、order.accdb、serial.accdb、st.accdb、model.accdb を処理できます。"),
        new("zh-CN", "ui.text.filenottobeuploadedfilenamecanhandleitemb3e2b9.message", "不上传的文件：{fileName}。可处理 item.accdb、ec.accdb、ec_sub.accdb、order.accdb、serial.accdb、st.accdb、model.accdb。"),
        new("zh-HK", "ui.text.filenottobeuploadedfilenamecanhandleitemb3e2b9.message", "不上傳的檔案：{fileName}。可處理 item.accdb、ec.accdb、ec_sub.accdb、order.accdb、serial.accdb、st.accdb、model.accdb。"),

        new("en-US", "ui.text.filesinvolved.fragment", "| Files involved =["),
        new("ja-JP", "ui.text.filesinvolved.fragment", "|関連するファイル =["),
        new("zh-CN", "ui.text.filesinvolved.fragment", " | 涉及文件=["),
        new("zh-HK", "ui.text.filesinvolved.fragment", " | 涉及檔案=["),

        new("en-US", "ui.text.filesystem.label", "File system"),
        new("ja-JP", "ui.text.filesystem.label", "ファイルシステム"),
        new("zh-CN", "ui.text.filesystem.label", "文件系统"),
        new("zh-HK", "ui.text.filesystem.label", "檔案系統"),

        new("en-US", "ui.text.filter.message", "Filter"),
        new("ja-JP", "ui.text.filter.message", "絞り込み"),
        new("zh-CN", "ui.text.filter.message", "筛选"),
        new("zh-HK", "ui.text.filter.message", "篩選"),

        new("en-US", "ui.text.firstpage.hint", "Home page"),
        new("ja-JP", "ui.text.firstpage.hint", "ホーム"),
        new("zh-CN", "ui.text.firstpage.hint", "首页"),
        new("zh-HK", "ui.text.firstpage.hint", "首頁"),

        new("en-US", "ui.text.five.message", "Five"),
        new("ja-JP", "ui.text.five.message", "金"),
        new("zh-CN", "ui.text.five.message", "五"),
        new("zh-HK", "ui.text.five.message", "五"),

        new("en-US", "ui.text.flightmanagement.message", "Flight management"),
        new("ja-JP", "ui.text.flightmanagement.message", "機番管理"),
        new("zh-CN", "ui.text.flightmanagement.message", "机番管理"),
        new("zh-HK", "ui.text.flightmanagement.message", "機番管理"),

        new("en-US", "ui.text.flightmanagementcontainsspecialchara.invalid", "Flight management contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.flightmanagementcontainsspecialchara.invalid", "機番管理に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.flightmanagementcontainsspecialchara.invalid", "机番管理包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.flightmanagementcontainsspecialchara.invalid", "機番管理包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.format.invalid", "Is not in the correct format."),
        new("ja-JP", "ui.text.format.invalid", "の形式が正しくありません。"),
        new("zh-CN", "ui.text.format.invalid", "格式不正确。"),
        new("zh-HK", "ui.text.format.invalid", "格式不正確。"),

        new("en-US", "ui.text.four.message", "Four"),
        new("ja-JP", "ui.text.four.message", "木"),
        new("zh-CN", "ui.text.four.message", "四"),
        new("zh-HK", "ui.text.four.message", "四"),

        new("en-US", "ui.text.freecapacity.label", "Free"),
        new("ja-JP", "ui.text.freecapacity.label", "空き"),
        new("zh-CN", "ui.text.freecapacity.label", "可用"),
        new("zh-HK", "ui.text.freecapacity.label", "可用"),

        new("en-US", "ui.text.friday.message", "Friday"),
        new("ja-JP", "ui.text.friday.message", "金曜日"),
        new("zh-CN", "ui.text.friday.message", "星期五"),
        new("zh-HK", "ui.text.friday.message", "星期五"),

        new("en-US", "ui.text.ftpconfigurationfilenotfoundpleaseputmes4cc799.message", "FTP configuration file not found. Please put MesAccdbFtpSetting.xml into the program directory."),
        new("ja-JP", "ui.text.ftpconfigurationfilenotfoundpleaseputmes4cc799.message", "FTP構成ファイルが見つかりません。MesAccdbFtpSetting.xmlをプログラムディレクトリに配置してください。"),
        new("zh-CN", "ui.text.ftpconfigurationfilenotfoundpleaseputmes4cc799.message", "未找到 FTP 配置文件。请把 MesAccdbFtpSetting.xml 放到程序目录。"),
        new("zh-HK", "ui.text.ftpconfigurationfilenotfoundpleaseputmes4cc799.message", "未找到 FTP 設定檔案。請把 MesAccdbFtpSetting.xml 放到程式目錄。"),

        new("en-US", "ui.text.ftpconnectionfailed.fragment", "FTP connection failed,"),
        new("ja-JP", "ui.text.ftpconnectionfailed.fragment", "FTP接続に失敗しました。"),
        new("zh-CN", "ui.text.ftpconnectionfailed.fragment", " FTP 连接失败,"),
        new("zh-HK", "ui.text.ftpconnectionfailed.fragment", " FTP 連線失敗,"),

        new("en-US", "ui.text.ftpconnectionfailed2.error", "FTP connection failed"),
        new("ja-JP", "ui.text.ftpconnectionfailed2.error", "FTP 接続失敗"),
        new("zh-CN", "ui.text.ftpconnectionfailed2.error", "FTP 连接失败"),
        new("zh-HK", "ui.text.ftpconnectionfailed2.error", "FTP 連線失敗"),

        new("en-US", "ui.text.ftpconnectionfailed3.error", "FTP connection failed:"),
        new("ja-JP", "ui.text.ftpconnectionfailed3.error", "FTP 接続失敗："),
        new("zh-CN", "ui.text.ftpconnectionfailed3.error", "FTP 连接失败："),
        new("zh-HK", "ui.text.ftpconnectionfailed3.error", "FTP 連線失敗："),

        new("en-US", "ui.text.ftpconnectionfailedexitthistime.error", "FTP connection failed, exit this time"),
        new("ja-JP", "ui.text.ftpconnectionfailedexitthistime.error", "FTP 接続失敗。今回は終了します"),
        new("zh-CN", "ui.text.ftpconnectionfailedexitthistime.error", "FTP 连接失败，本次退出"),
        new("zh-HK", "ui.text.ftpconnectionfailedexitthistime.error", "FTP 連線失敗，本次退出"),

        new("en-US", "ui.text.ftpconnectionfailedftptimeelapsedmsms.error", "FTP connection failed {Ftp} Time={ElapsedMs}ms"),
        new("ja-JP", "ui.text.ftpconnectionfailedftptimeelapsedmsms.error", "FTP 接続失敗 {Ftp} 所要={ElapsedMs}ms"),
        new("zh-CN", "ui.text.ftpconnectionfailedftptimeelapsedmsms.error", "FTP 连接失败 {Ftp} 用时={ElapsedMs}ms"),
        new("zh-HK", "ui.text.ftpconnectionfailedftptimeelapsedmsms.error", "FTP 連線失敗 {Ftp} 用時={ElapsedMs}ms"),

        new("en-US", "ui.text.ftpconnectionfailedtimetaken.error", "FTP connection failed, time taken"),
        new("ja-JP", "ui.text.ftpconnectionfailedtimetaken.error", "FTP 接続失敗、所要 "),
        new("zh-CN", "ui.text.ftpconnectionfailedtimetaken.error", "FTP 连接失败，用时 "),
        new("zh-HK", "ui.text.ftpconnectionfailedtimetaken.error", "FTP 連線失敗，用時 "),

        new("en-US", "ui.text.ftpconnectionfailurenotification.error", "FTP connection failure notification"),
        new("ja-JP", "ui.text.ftpconnectionfailurenotification.error", "FTP 接続失敗通知"),
        new("zh-CN", "ui.text.ftpconnectionfailurenotification.error", "FTP 连接失败通知"),
        new("zh-HK", "ui.text.ftpconnectionfailurenotification.error", "FTP 連線失敗通知"),

        new("en-US", "ui.text.ftpconnectionfailurenotificationemailski1d2b30.error", "FTP connection failure notification email skipped: /Root/Upload of MesAccdbMail.xml is not fully configured"),
        new("ja-JP", "ui.text.ftpconnectionfailurenotificationemailski1d2b30.error", "FTP 接続失敗通知メールをスキップ：MesAccdbMail.xml の /Root/Upload が未設定です"),
        new("zh-CN", "ui.text.ftpconnectionfailurenotificationemailski1d2b30.error", "FTP 连接失败通知邮件跳过：MesAccdbMail.xml 的 /Root/Upload 未配置完整"),
        new("zh-HK", "ui.text.ftpconnectionfailurenotificationemailski1d2b30.error", "FTP 連線失敗通知郵件跳過：MesAccdbMail.xml 的 /Root/Upload 未設定完整"),

        new("en-US", "ui.text.ftpconnectionsuccessful.success", "FTP connection successful"),
        new("ja-JP", "ui.text.ftpconnectionsuccessful.success", "FTP 接続成功"),
        new("zh-CN", "ui.text.ftpconnectionsuccessful.success", "FTP 连接成功"),
        new("zh-HK", "ui.text.ftpconnectionsuccessful.success", "FTP 連線成功"),

        new("en-US", "ui.text.ftpconnectionsuccessfuloptionshostoptione5750a.success", "FTP connection successful {options.Host}:{options.Port} /{rel} user {options.User} matched {options.FilePattern} total {names.Length} files"),
        new("ja-JP", "ui.text.ftpconnectionsuccessfuloptionshostoptione5750a.success", "FTP 接続成功  {options.Host}:{options.Port}  /{rel}  ユーザー {options.User}  一致 {options.FilePattern} 合計 {names.Length} ファイル"),
        new("zh-CN", "ui.text.ftpconnectionsuccessfuloptionshostoptione5750a.success", "FTP 连接成功  {options.Host}:{options.Port}  /{rel}  用户 {options.User}  匹配 {options.FilePattern} 共 {names.Length} 个文件"),
        new("zh-HK", "ui.text.ftpconnectionsuccessfuloptionshostoptione5750a.success", "FTP 連線成功  {options.Host}:{options.Port}  /{rel}  用戶 {options.User}  匹配 {options.FilePattern} 共 {names.Length} 個檔案"),

        new("en-US", "ui.text.ftpconnectionsuccessfulremotefile.success", "FTP connection successful, remote file"),
        new("ja-JP", "ui.text.ftpconnectionsuccessfulremotefile.success", "FTP 接続成功、リモートファイル "),
        new("zh-CN", "ui.text.ftpconnectionsuccessfulremotefile.success", "FTP 连接成功，远程文件 "),
        new("zh-HK", "ui.text.ftpconnectionsuccessfulremotefile.success", "FTP 連線成功，遠端檔案 "),

        new("en-US", "ui.text.ftpconnectiontoparalleldirectorycomplete78ddc3.success", "FTP connection to parallel directory completed. Time={ElapsedMs}ms {Ftp}"),
        new("ja-JP", "ui.text.ftpconnectiontoparalleldirectorycomplete78ddc3.success", "FTP 接続とディレクトリ一覧完了 所要={ElapsedMs}ms {Ftp}"),
        new("zh-CN", "ui.text.ftpconnectiontoparalleldirectorycomplete78ddc3.success", "FTP 连接并列目录完成 用时={ElapsedMs}ms {Ftp}"),
        new("zh-HK", "ui.text.ftpconnectiontoparalleldirectorycomplete78ddc3.success", "FTP 連線並列目錄完成 用時={ElapsedMs}ms {Ftp}"),

        new("en-US", "ui.text.ftpdeletedremotefileremotehosthost.message", "FTP deleted remote file {Remote} Host={Host}"),
        new("ja-JP", "ui.text.ftpdeletedremotefileremotehosthost.message", "FTP リモートファイルを削除しました {Remote} Host={Host}"),
        new("zh-CN", "ui.text.ftpdeletedremotefileremotehosthost.message", "FTP 已删除远程文件 {Remote} Host={Host}"),
        new("zh-HK", "ui.text.ftpdeletedremotefileremotehosthost.message", "FTP 已刪除遠端檔案 {Remote} Host={Host}"),

        new("en-US", "ui.text.ftpdownload.message", "FTP download"),
        new("ja-JP", "ui.text.ftpdownload.message", "FTPダウンロード"),
        new("zh-CN", "ui.text.ftpdownload.message", "FTP下载"),
        new("zh-HK", "ui.text.ftpdownload.message", "FTP下載"),

        new("en-US", "ui.text.ftpdownloadcompletedremoteremotelocalloc980227.success", "FTP download completed remote={Remote} local={Local} byte={Bytes}"),
        new("ja-JP", "ui.text.ftpdownloadcompletedremoteremotelocalloc980227.success", "FTP ダウンロード完了 リモート={Remote} ローカル={Local} バイト={Bytes}"),
        new("zh-CN", "ui.text.ftpdownloadcompletedremoteremotelocalloc980227.success", "FTP 下载完成 远程={Remote} 本地={Local} 字节={Bytes}"),
        new("zh-HK", "ui.text.ftpdownloadcompletedremoteremotelocalloc980227.success", "FTP 下載完成 遠端={Remote} 本地={Local} 位元組={Bytes}"),

        new("en-US", "ui.text.ftpdownloadfailedremote.error", "FTP download failed: {remote}"),
        new("ja-JP", "ui.text.ftpdownloadfailedremote.error", "FTP ダウンロード失敗：{remote}"),
        new("zh-CN", "ui.text.ftpdownloadfailedremote.error", "FTP 下载失败：{remote}"),
        new("zh-HK", "ui.text.ftpdownloadfailedremote.error", "FTP 下載失敗：{remote}"),

        new("en-US", "ui.text.ftphasbeendroppedintothedownloaddirectorypath.message", "FTP has been dropped into the download directory {Path}"),
        new("ja-JP", "ui.text.ftphasbeendroppedintothedownloaddirectorypath.message", "FTP をダウンロードディレクトリへ保存しました {Path}"),
        new("zh-CN", "ui.text.ftphasbeendroppedintothedownloaddirectorypath.message", "FTP 已落到下载目录 {Path}"),
        new("zh-HK", "ui.text.ftphasbeendroppedintothedownloaddirectorypath.message", "FTP 已落到下載目錄 {Path}"),

        new("en-US", "ui.text.ftphostcannotbeempty.required", "FTP host cannot be empty."),
        new("ja-JP", "ui.text.ftphostcannotbeempty.required", "FTP ホストは空にできません。"),
        new("zh-CN", "ui.text.ftphostcannotbeempty.required", "FTP 主机不能为空。"),
        new("zh-HK", "ui.text.ftphostcannotbeempty.required", "FTP 主機不能為空。"),

        new("en-US", "ui.text.ftphosttextftpremotedirtextuserftpusertext.message", "{FtpHostText} {FtpRemoteDirText} User {FtpUserText}"),
        new("ja-JP", "ui.text.ftphosttextftpremotedirtextuserftpusertext.message", "{FtpHostText} {FtpRemoteDirText} ユーザー {FtpUserText}"),
        new("zh-CN", "ui.text.ftphosttextftpremotedirtextuserftpusertext.message", "{FtpHostText}  {FtpRemoteDirText}  用户 {FtpUserText}"),
        new("zh-HK", "ui.text.ftphosttextftpremotedirtextuserftpusertext.message", "{FtpHostText}  {FtpRemoteDirText}  用戶 {FtpUserText}"),

        new("en-US", "ui.text.ftplisteddirectorysuccessfullyhosthostdid6c67d.success", "FTP listed directory successfully Host={Host} Dir={Dir} Number of files={Count} List=[{List}]"),
        new("ja-JP", "ui.text.ftplisteddirectorysuccessfullyhosthostdid6c67d.success", "FTP ディレクトリ一覧成功 Host={Host} Dir={Dir} ファイル数={Count} 一覧=[{List}]"),
        new("zh-CN", "ui.text.ftplisteddirectorysuccessfullyhosthostdid6c67d.success", "FTP 列目录成功 Host={Host} Dir={Dir} 文件数={Count} 清单=[{List}]"),
        new("zh-HK", "ui.text.ftplisteddirectorysuccessfullyhosthostdid6c67d.success", "FTP 列目錄成功 Host={Host} Dir={Dir} 檔案數={Count} 清單=[{List}]"),

        new("en-US", "ui.text.ftpoperationfailed.error", "FTP operation failed:"),
        new("ja-JP", "ui.text.ftpoperationfailed.error", "FTP 操作失敗："),
        new("zh-CN", "ui.text.ftpoperationfailed.error", "FTP 操作失败："),
        new("zh-HK", "ui.text.ftpoperationfailed.error", "FTP 操作失敗："),

        new("en-US", "ui.text.ftpoperationfailedattemptmaxtimes.error", "FTP operation failed {Attempt}/{Max} times"),
        new("ja-JP", "ui.text.ftpoperationfailedattemptmaxtimes.error", "FTP 操作失敗 {Attempt}/{Max} 回目"),
        new("zh-CN", "ui.text.ftpoperationfailedattemptmaxtimes.error", "FTP 操作失败 第 {Attempt}/{Max} 次"),
        new("zh-HK", "ui.text.ftpoperationfailedattemptmaxtimes.error", "FTP 操作失敗 第 {Attempt}/{Max} 次"),

        new("en-US", "ui.text.ftppassword.hint", "Enter the FTP password to re-encrypt with the current Windows user"),
        new("ja-JP", "ui.text.ftppassword.hint", "現在の Windows ユーザーで再暗号化する FTP パスワードを入力"),
        new("zh-CN", "ui.text.ftppassword.hint", "输入要用当前 Windows 用户重新加密的 FTP 密码"),
        new("zh-HK", "ui.text.ftppassword.hint", "輸入要用目前 Windows 用戶重新加密的 FTP 密碼"),

        new("en-US", "ui.text.ftppassword.label", "FTP password"),
        new("ja-JP", "ui.text.ftppassword.label", "FTP パスワード"),
        new("zh-CN", "ui.text.ftppassword.label", "FTP密码"),
        new("zh-HK", "ui.text.ftppassword.label", "FTP密碼"),

        new("en-US", "ui.text.ftppassword.placeholder", "Enter the FTP password"),
        new("ja-JP", "ui.text.ftppassword.placeholder", "FTP パスワードを入力"),
        new("zh-CN", "ui.text.ftppassword.placeholder", "请输入 FTP 密码"),
        new("zh-HK", "ui.text.ftppassword.placeholder", "請輸入 FTP 密碼"),

        new("en-US", "ui.text.ftppassword.required", "Enter the FTP password."),
        new("ja-JP", "ui.text.ftppassword.required", "FTP パスワードを入力してください。"),
        new("zh-CN", "ui.text.ftppassword.required", "请输入 FTP 密码。"),
        new("zh-HK", "ui.text.ftppassword.required", "請輸入 FTP 密碼。"),

        new("en-US", "ui.text.ftppasswordupdated.success", "FTP password updated."),
        new("ja-JP", "ui.text.ftppasswordupdated.success", "FTP パスワードを更新しました。"),
        new("zh-CN", "ui.text.ftppasswordupdated.success", "FTP 密码已更新。"),
        new("zh-HK", "ui.text.ftppasswordupdated.success", "FTP 密碼已更新。"),

        new("en-US", "ui.text.ftpremotedirectorydoesnotexistorisunavailablerel.message", "FTP remote directory does not exist or is unavailable: {rel}"),
        new("ja-JP", "ui.text.ftpremotedirectorydoesnotexistorisunavailablerel.message", "FTP リモートディレクトリが存在しないか利用できません：{rel}"),
        new("zh-CN", "ui.text.ftpremotedirectorydoesnotexistorisunavailablerel.message", "FTP 远程目录不存在或不可用：{rel}"),
        new("zh-HK", "ui.text.ftpremotedirectorydoesnotexistorisunavailablerel.message", "FTP 遠端目錄不存在或不可用：{rel}"),

        new("en-US", "ui.text.ftpremotedirectorystillunavailableaftercd23fa2.message", "FTP remote directory still unavailable after creation: {rel}"),
        new("ja-JP", "ui.text.ftpremotedirectorystillunavailableaftercd23fa2.message", "FTP リモートディレクトリ作成後も利用できません：{rel}"),
        new("zh-CN", "ui.text.ftpremotedirectorystillunavailableaftercd23fa2.message", "FTP 远程目录创建后仍不可用：{rel}"),
        new("zh-HK", "ui.text.ftpremotedirectorystillunavailableaftercd23fa2.message", "FTP 遠端目錄建立後仍不可用：{rel}"),

        new("en-US", "ui.text.ftpserver.hint", "FTP"),
        new("ja-JP", "ui.text.ftpserver.hint", "FTP サーバー"),
        new("zh-CN", "ui.text.ftpserver.hint", "FTP服务器"),
        new("zh-HK", "ui.text.ftpserver.hint", "FTP伺服器"),

        new("en-US", "ui.text.ftpserver.menu", "FTP"),
        new("ja-JP", "ui.text.ftpserver.menu", "FTP サーバー"),
        new("zh-CN", "ui.text.ftpserver.menu", "FTP服务器"),
        new("zh-HK", "ui.text.ftpserver.menu", "FTP伺服器"),

        new("en-US", "ui.text.generatefiles.message", "Generate files:"),
        new("ja-JP", "ui.text.generatefiles.message", "ファイルの生成："),
        new("zh-CN", "ui.text.generatefiles.message", "生成文件："),
        new("zh-HK", "ui.text.generatefiles.message", "生成檔案："),

        new("en-US", "ui.text.goodluck.message", "Good luck"),
        new("ja-JP", "ui.text.goodluck.message", "手順"),
        new("zh-CN", "ui.text.goodluck.message", "手顺"),
        new("zh-HK", "ui.text.goodluck.message", "手順"),

        new("en-US", "ui.text.goodluckcontainsspecialcharactersple.invalid", "Good luck contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.goodluckcontainsspecialcharactersple.invalid", "手順に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.goodluckcontainsspecialcharactersple.invalid", "手顺包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.goodluckcontainsspecialcharactersple.invalid", "手順包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.gotopage.label", "Go to"),
        new("ja-JP", "ui.text.gotopage.label", "移動"),
        new("zh-CN", "ui.text.gotopage.label", "前往"),
        new("zh-HK", "ui.text.gotopage.label", "前往"),

        new("en-US", "ui.text.gpuinfo.label", "Graphics information"),
        new("ja-JP", "ui.text.gpuinfo.label", "グラフィックス情報"),
        new("zh-CN", "ui.text.gpuinfo.label", "显卡信息"),
        new("zh-HK", "ui.text.gpuinfo.label", "顯卡資訊"),

        new("en-US", "ui.text.grantrecords.fragment", " role menu records."),
        new("ja-JP", "ui.text.grantrecords.fragment", " 件のロールメニュー。"),
        new("zh-CN", "ui.text.grantrecords.fragment", " 条角色菜单。"),
        new("zh-HK", "ui.text.grantrecords.fragment", " 條角色選單。"),

        new("en-US", "ui.text.grantrecordsirreversible.fragment", " role menu records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.grantrecordsirreversible.fragment", " 件のロールメニューを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.grantrecordsirreversible.fragment", " 条角色菜单？删除后不可恢复。"),
        new("zh-HK", "ui.text.grantrecordsirreversible.fragment", " 條角色選單？刪除後不可恢復。"),

        new("en-US", "ui.text.guestuser.message", "Guest user"),
        new("ja-JP", "ui.text.guestuser.message", "ゲストユーザー"),
        new("zh-CN", "ui.text.guestuser.message", "来宾用户"),
        new("zh-HK", "ui.text.guestuser.message", "來賓用戶"),

        new("en-US", "ui.text.guid.message", "Primary key GUID is invalid"),
        new("ja-JP", "ui.text.guid.message", "主キー GUID が無効です"),
        new("zh-CN", "ui.text.guid.message", "主键 GUID无效"),
        new("zh-HK", "ui.text.guid.message", "主鍵 GUID無效"),

        new("en-US", "ui.text.handlefailurenotification.error", "Handle failure notification"),
        new("ja-JP", "ui.text.handlefailurenotification.error", "失敗通知の処理"),
        new("zh-CN", "ui.text.handlefailurenotification.error", "处理失败通知"),
        new("zh-HK", "ui.text.handlefailurenotification.error", "處理失敗通知"),

        new("en-US", "ui.text.handmade.message", "Manual"),
        new("ja-JP", "ui.text.handmade.message", "手動"),
        new("zh-CN", "ui.text.handmade.message", "手工"),
        new("zh-HK", "ui.text.handmade.message", "手工"),

        new("en-US", "ui.text.hangfirecompressiontaskhasbeendelayeddelaydelay.message", "Hangfire compression task has been delayed Delay={Delay}"),
        new("ja-JP", "ui.text.hangfirecompressiontaskhasbeendelayeddelaydelay.message", "Hangfire 圧縮タスクを延期しました Delay={Delay}"),
        new("zh-CN", "ui.text.hangfirecompressiontaskhasbeendelayeddelaydelay.message", "Hangfire 压缩任务已延后 Delay={Delay}"),
        new("zh-HK", "ui.text.hangfirecompressiontaskhasbeendelayeddelaydelay.message", "Hangfire 壓縮任務已延後 Delay={Delay}"),

        new("en-US", "ui.text.hangfirecompressiontiminghasbeenstartedc94547a.message", "Hangfire compression timing has been started CompressCron={CompressCron} Time zone={Zone}"),
        new("ja-JP", "ui.text.hangfirecompressiontiminghasbeenstartedc94547a.message", "Hangfire 圧縮スケジュール開始 CompressCron={CompressCron} タイムゾーン={Zone}"),
        new("zh-CN", "ui.text.hangfirecompressiontiminghasbeenstartedc94547a.message", "Hangfire 压缩定时已启动 CompressCron={CompressCron} 时区={Zone}"),
        new("zh-HK", "ui.text.hangfirecompressiontiminghasbeenstartedc94547a.message", "Hangfire 壓縮定時已啟動 CompressCron={CompressCron} 時區={Zone}"),

        new("en-US", "ui.text.hangfiredownloadtaskhasbeendelayeddelaydelay.message", "Hangfire download task has been delayed Delay={Delay}"),
        new("ja-JP", "ui.text.hangfiredownloadtaskhasbeendelayeddelaydelay.message", "Hangfire ダウンロードタスクを延期しました Delay={Delay}"),
        new("zh-CN", "ui.text.hangfiredownloadtaskhasbeendelayeddelaydelay.message", "Hangfire 下载任务已延后 Delay={Delay}"),
        new("zh-HK", "ui.text.hangfiredownloadtaskhasbeendelayeddelaydelay.message", "Hangfire 下載任務已延後 Delay={Delay}"),

        new("en-US", "ui.text.hangfirefailedtostartmodemode.error", "Hangfire failed to start Mode={Mode}"),
        new("ja-JP", "ui.text.hangfirefailedtostartmodemode.error", "Hangfire 起動失敗 Mode={Mode}"),
        new("zh-CN", "ui.text.hangfirefailedtostartmodemode.error", "Hangfire 启动失败 Mode={Mode}"),
        new("zh-HK", "ui.text.hangfirefailedtostartmodemode.error", "Hangfire 啟動失敗 Mode={Mode}"),

        new("en-US", "ui.text.hangfiretiminghasbeenstartedmodemodecron6ed251.message", "Hangfire timing has been started Mode={Mode} Cron={Cron} Time zone={Zone}"),
        new("ja-JP", "ui.text.hangfiretiminghasbeenstartedmodemodecron6ed251.message", "Hangfire スケジュール開始 Mode={Mode} Cron={Cron} タイムゾーン={Zone}"),
        new("zh-CN", "ui.text.hangfiretiminghasbeenstartedmodemodecron6ed251.message", "Hangfire 定时已启动 Mode={Mode} Cron={Cron} 时区={Zone}"),
        new("zh-HK", "ui.text.hangfiretiminghasbeenstartedmodemodecron6ed251.message", "Hangfire 定時已啟動 Mode={Mode} Cron={Cron} 時區={Zone}"),

        new("en-US", "ui.text.hangfiretiminghasbeenstopped.message", "Hangfire timing has been stopped"),
        new("ja-JP", "ui.text.hangfiretiminghasbeenstopped.message", "Hangfire スケジュール停止"),
        new("zh-CN", "ui.text.hangfiretiminghasbeenstopped.message", "Hangfire 定时已停止"),
        new("zh-HK", "ui.text.hangfiretiminghasbeenstopped.message", "Hangfire 定時已停止"),

        new("en-US", "ui.text.help.hint", "View help"),
        new("ja-JP", "ui.text.help.hint", "ヘルプを表示"),
        new("zh-CN", "ui.text.help.hint", "查看系统帮助"),
        new("zh-HK", "ui.text.help.hint", "查看系統幫助"),

        new("en-US", "ui.text.help.menu", "Help"),
        new("ja-JP", "ui.text.help.menu", "ヘルプ"),
        new("zh-CN", "ui.text.help.menu", "系统帮助"),
        new("zh-HK", "ui.text.help.menu", "系統幫助"),

        new("en-US", "ui.text.help.title", "Help"),
        new("ja-JP", "ui.text.help.title", "ヘルプ"),
        new("zh-CN", "ui.text.help.title", "帮助"),
        new("zh-HK", "ui.text.help.title", "幫助"),

        new("en-US", "ui.text.helpfilenotfound.message", "Help file not found:"),
        new("ja-JP", "ui.text.helpfilenotfound.message", "ヘルプファイルが見つかりません："),
        new("zh-CN", "ui.text.helpfilenotfound.message", "未找到帮助文件："),
        new("zh-HK", "ui.text.helpfilenotfound.message", "未找到幫助檔案："),

        new("en-US", "ui.text.helptaktbrandproductname.message", "Help — {TaktBrand.ProductName}"),
        new("ja-JP", "ui.text.helptaktbrandproductname.message", "ヘルプ — {TaktBrand.ProductName}"),
        new("zh-CN", "ui.text.helptaktbrandproductname.message", "帮助 — {TaktBrand.ProductName}"),
        new("zh-HK", "ui.text.helptaktbrandproductname.message", "幫助 — {TaktBrand.ProductName}"),

        new("en-US", "ui.text.home.hint", "Open home"),
        new("ja-JP", "ui.text.home.hint", "ホームを開く"),
        new("zh-CN", "ui.text.home.hint", "打开主页"),
        new("zh-HK", "ui.text.home.hint", "開啟主頁"),

        new("en-US", "ui.text.home.menu", "Home"),
        new("ja-JP", "ui.text.home.menu", "ホーム"),
        new("zh-CN", "ui.text.home.menu", "主页"),
        new("zh-HK", "ui.text.home.menu", "主頁"),

        new("en-US", "ui.text.homeauth.message", "Manage system users, system roles, and system menus."),
        new("ja-JP", "ui.text.homeauth.message", "システムユーザー、システムロール、システムメニューを管理します。"),
        new("zh-CN", "ui.text.homeauth.message", "管理系统用户、系统角色与系统菜单"),
        new("zh-HK", "ui.text.homeauth.message", "管理系統用戶、系統角色與系統選單"),

        new("en-US", "ui.text.homelocalization.message", "Maintain languages and UI translations."),
        new("ja-JP", "ui.text.homelocalization.message", "言語と画面の翻訳を管理します。"),
        new("zh-CN", "ui.text.homelocalization.message", "维护语言与界面翻译"),
        new("zh-HK", "ui.text.homelocalization.message", "維護語言與界面翻譯"),

        new("en-US", "ui.text.homelog.message", "View sign-in and operation logs."),
        new("ja-JP", "ui.text.homelog.message", "ログインと操作のログを確認します。"),
        new("zh-CN", "ui.text.homelog.message", "查看登录与操作日志"),
        new("zh-HK", "ui.text.homelog.message", "查看登入與操作日誌"),

        new("en-US", "ui.text.homemadeproductiondays.message", "Homemade production days"),
        new("ja-JP", "ui.text.homemadeproductiondays.message", "自社生産日数"),
        new("zh-CN", "ui.text.homemadeproductiondays.message", "自制生产天数"),
        new("zh-HK", "ui.text.homemadeproductiondays.message", "自制生產天數"),

        new("en-US", "ui.text.homemanual.message", "Read the user manual."),
        new("ja-JP", "ui.text.homemanual.message", "ユーザーマニュアルを確認します。"),
        new("zh-CN", "ui.text.homemanual.message", "查看系统使用手册"),
        new("zh-HK", "ui.text.homemanual.message", "查看系統使用手冊"),

        new("en-US", "ui.text.homeschedule.message", "Set up and run scheduled tasks."),
        new("ja-JP", "ui.text.homeschedule.message", "定期タスクを設定して実行します。"),
        new("zh-CN", "ui.text.homeschedule.message", "设置并运行定时任务"),
        new("zh-HK", "ui.text.homeschedule.message", "設定並運行定時任務"),

        new("en-US", "ui.text.homesettings.message", "Configure database connections and system parameters."),
        new("ja-JP", "ui.text.homesettings.message", "データベース接続とシステムパラメーターを設定します。"),
        new("zh-CN", "ui.text.homesettings.message", "配置数据库连接与系统参数"),
        new("zh-HK", "ui.text.homesettings.message", "設定資料庫連線與系統參數"),

        new("en-US", "ui.text.host.label", "Host"),
        new("ja-JP", "ui.text.host.label", "ホスト"),
        new("zh-CN", "ui.text.host.label", "主机"),
        new("zh-HK", "ui.text.host.label", "主機"),

        new("en-US", "ui.text.hostaccount.label", "User accounts"),
        new("ja-JP", "ui.text.hostaccount.label", "ユーザーアカウント"),
        new("zh-CN", "ui.text.hostaccount.label", "用户账户"),
        new("zh-HK", "ui.text.hostaccount.label", "用戶賬戶"),

        new("en-US", "ui.text.hostaccountname.label", "Account"),
        new("ja-JP", "ui.text.hostaccountname.label", "アカウント"),
        new("zh-CN", "ui.text.hostaccountname.label", "账户"),
        new("zh-HK", "ui.text.hostaccountname.label", "賬戶"),

        new("en-US", "ui.text.hostactivated.label", "Activated"),
        new("ja-JP", "ui.text.hostactivated.label", "有効化済み"),
        new("zh-CN", "ui.text.hostactivated.label", "已激活"),
        new("zh-HK", "ui.text.hostactivated.label", "已激活"),

        new("en-US", "ui.text.hostaddresswidth.label", "Address width"),
        new("ja-JP", "ui.text.hostaddresswidth.label", "アドレス幅"),
        new("zh-CN", "ui.text.hostaddresswidth.label", "地址宽度"),
        new("zh-HK", "ui.text.hostaddresswidth.label", "地址寬度"),

        new("en-US", "ui.text.hostasset.label", "Asset tag"),
        new("ja-JP", "ui.text.hostasset.label", "資産タグ"),
        new("zh-CN", "ui.text.hostasset.label", "资产标签"),
        new("zh-HK", "ui.text.hostasset.label", "資產標簽"),

        new("en-US", "ui.text.hostbattery.label", "Battery"),
        new("ja-JP", "ui.text.hostbattery.label", "バッテリー"),
        new("zh-CN", "ui.text.hostbattery.label", "电池"),
        new("zh-HK", "ui.text.hostbattery.label", "電池"),

        new("en-US", "ui.text.hostbatterystatus.label", "Battery status"),
        new("ja-JP", "ui.text.hostbatterystatus.label", "バッテリー状態"),
        new("zh-CN", "ui.text.hostbatterystatus.label", "电池状态"),
        new("zh-HK", "ui.text.hostbatterystatus.label", "電池狀態"),

        new("en-US", "ui.text.hostbiosmanufacturer.label", "BIOS manufacturer"),
        new("ja-JP", "ui.text.hostbiosmanufacturer.label", "BIOS メーカー"),
        new("zh-CN", "ui.text.hostbiosmanufacturer.label", "BIOS 制造商"),
        new("zh-HK", "ui.text.hostbiosmanufacturer.label", "BIOS 製造商"),

        new("en-US", "ui.text.hostbiosserial.label", "BIOS serial number"),
        new("ja-JP", "ui.text.hostbiosserial.label", "BIOS シリアル番号"),
        new("zh-CN", "ui.text.hostbiosserial.label", "BIOS 序列号"),
        new("zh-HK", "ui.text.hostbiosserial.label", "BIOS 序列號"),

        new("en-US", "ui.text.hostbiosversion.label", "BIOS version"),
        new("ja-JP", "ui.text.hostbiosversion.label", "BIOS バージョン"),
        new("zh-CN", "ui.text.hostbiosversion.label", "BIOS 版本"),
        new("zh-HK", "ui.text.hostbiosversion.label", "BIOS 版本"),

        new("en-US", "ui.text.hostboard.label", "Motherboard"),
        new("ja-JP", "ui.text.hostboard.label", "マザーボード"),
        new("zh-CN", "ui.text.hostboard.label", "主板"),
        new("zh-HK", "ui.text.hostboard.label", "主板"),

        new("en-US", "ui.text.hostboardmanufacturer.label", "Motherboard manufacturer"),
        new("ja-JP", "ui.text.hostboardmanufacturer.label", "マザーボードメーカー"),
        new("zh-CN", "ui.text.hostboardmanufacturer.label", "主板制造商"),
        new("zh-HK", "ui.text.hostboardmanufacturer.label", "主板製造商"),

        new("en-US", "ui.text.hostboardmodel.label", "Motherboard model"),
        new("ja-JP", "ui.text.hostboardmodel.label", "マザーボードモデル"),
        new("zh-CN", "ui.text.hostboardmodel.label", "主板型号"),
        new("zh-HK", "ui.text.hostboardmodel.label", "主板型號"),

        new("en-US", "ui.text.hostboardnumber.label", "Motherboard number"),
        new("ja-JP", "ui.text.hostboardnumber.label", "マザーボード番号"),
        new("zh-CN", "ui.text.hostboardnumber.label", "主板编号"),
        new("zh-HK", "ui.text.hostboardnumber.label", "主板編號"),

        new("en-US", "ui.text.hostboardserial.label", "Board number"),
        new("ja-JP", "ui.text.hostboardserial.label", "ボード番号"),
        new("zh-CN", "ui.text.hostboardserial.label", "编号"),
        new("zh-HK", "ui.text.hostboardserial.label", "編號"),

        new("en-US", "ui.text.hostbootable.label", "Bootable"),
        new("ja-JP", "ui.text.hostbootable.label", "起動可能"),
        new("zh-CN", "ui.text.hostbootable.label", "可启动"),
        new("zh-HK", "ui.text.hostbootable.label", "可啟動"),

        new("en-US", "ui.text.hostbuild.label", "Build"),
        new("ja-JP", "ui.text.hostbuild.label", "ビルド"),
        new("zh-CN", "ui.text.hostbuild.label", "内部版本"),
        new("zh-HK", "ui.text.hostbuild.label", "內部版本"),

        new("en-US", "ui.text.hostbus.label", "Bus"),
        new("ja-JP", "ui.text.hostbus.label", "バス"),
        new("zh-CN", "ui.text.hostbus.label", "总线"),
        new("zh-HK", "ui.text.hostbus.label", "總線"),

        new("en-US", "ui.text.hostcache.label", "Cache"),
        new("ja-JP", "ui.text.hostcache.label", "キャッシュ"),
        new("zh-CN", "ui.text.hostcache.label", "缓存"),
        new("zh-HK", "ui.text.hostcache.label", "緩存"),

        new("en-US", "ui.text.hostcapacity.label", "Capacity"),
        new("ja-JP", "ui.text.hostcapacity.label", "容量"),
        new("zh-CN", "ui.text.hostcapacity.label", "容量"),
        new("zh-HK", "ui.text.hostcapacity.label", "容量"),

        new("en-US", "ui.text.hostcaption.label", "Description"),
        new("ja-JP", "ui.text.hostcaption.label", "説明"),
        new("zh-CN", "ui.text.hostcaption.label", "说明"),
        new("zh-HK", "ui.text.hostcaption.label", "說明"),

        new("en-US", "ui.text.hostcd.label", "CD-ROM"),
        new("ja-JP", "ui.text.hostcd.label", "光学ディスク"),
        new("zh-CN", "ui.text.hostcd.label", "光盘"),
        new("zh-HK", "ui.text.hostcd.label", "光盤"),

        new("en-US", "ui.text.hostcharge.label", "Charge"),
        new("ja-JP", "ui.text.hostcharge.label", "残量"),
        new("zh-CN", "ui.text.hostcharge.label", "电量"),
        new("zh-HK", "ui.text.hostcharge.label", "電量"),

        new("en-US", "ui.text.hostchassis.label", "Chassis"),
        new("ja-JP", "ui.text.hostchassis.label", "シャーシ"),
        new("zh-CN", "ui.text.hostchassis.label", "机箱"),
        new("zh-HK", "ui.text.hostchassis.label", "機箱"),

        new("en-US", "ui.text.hostchassislock.label", "Chassis lock"),
        new("ja-JP", "ui.text.hostchassislock.label", "シャーシロック"),
        new("zh-CN", "ui.text.hostchassislock.label", "机箱锁"),
        new("zh-HK", "ui.text.hostchassislock.label", "機箱鎖"),

        new("en-US", "ui.text.hostchassistype.label", "Chassis type"),
        new("ja-JP", "ui.text.hostchassistype.label", "シャーシタイプ"),
        new("zh-CN", "ui.text.hostchassistype.label", "机箱类型"),
        new("zh-HK", "ui.text.hostchassistype.label", "機箱類型"),

        new("en-US", "ui.text.hostcodec.label", "Codec"),
        new("ja-JP", "ui.text.hostcodec.label", "コーデック"),
        new("zh-CN", "ui.text.hostcodec.label", "编解码器"),
        new("zh-HK", "ui.text.hostcodec.label", "編解碼器"),

        new("en-US", "ui.text.hostcomputer.label", "Computer"),
        new("ja-JP", "ui.text.hostcomputer.label", "コンピューター"),
        new("zh-CN", "ui.text.hostcomputer.label", "计算机"),
        new("zh-HK", "ui.text.hostcomputer.label", "計算機"),

        new("en-US", "ui.text.hostconfiguredclock.label", "Configured clock"),
        new("ja-JP", "ui.text.hostconfiguredclock.label", "設定クロック"),
        new("zh-CN", "ui.text.hostconfiguredclock.label", "配置频率"),
        new("zh-HK", "ui.text.hostconfiguredclock.label", "設定頻率"),

        new("en-US", "ui.text.hostcontroller.label", "Controller"),
        new("ja-JP", "ui.text.hostcontroller.label", "コントローラー"),
        new("zh-CN", "ui.text.hostcontroller.label", "控制器"),
        new("zh-HK", "ui.text.hostcontroller.label", "控制器"),

        new("en-US", "ui.text.hostcores.label", "Cores"),
        new("ja-JP", "ui.text.hostcores.label", "コア数"),
        new("zh-CN", "ui.text.hostcores.label", "核心数"),
        new("zh-HK", "ui.text.hostcores.label", "核心數"),

        new("en-US", "ui.text.hostphysicalcores.label", "Physical cores"),
        new("ja-JP", "ui.text.hostphysicalcores.label", "物理コア"),
        new("zh-CN", "ui.text.hostphysicalcores.label", "物理核心"),
        new("zh-HK", "ui.text.hostphysicalcores.label", "實體核心"),

        new("en-US", "ui.text.hostperformancecores.label", "Performance cores"),
        new("ja-JP", "ui.text.hostperformancecores.label", "高性能コア"),
        new("zh-CN", "ui.text.hostperformancecores.label", "性能核心"),
        new("zh-HK", "ui.text.hostperformancecores.label", "性能核心"),

        new("en-US", "ui.text.hostefficiencycores.label", "Efficiency cores"),
        new("ja-JP", "ui.text.hostefficiencycores.label", "高効率コア"),
        new("zh-CN", "ui.text.hostefficiencycores.label", "能效核心"),
        new("zh-HK", "ui.text.hostefficiencycores.label", "能效核心"),

        new("en-US", "ui.text.hostthreadspercore.label", "Threads per core"),
        new("ja-JP", "ui.text.hostthreadspercore.label", "コアあたりスレッド"),
        new("zh-CN", "ui.text.hostthreadspercore.label", "每核线程"),
        new("zh-HK", "ui.text.hostthreadspercore.label", "每核線程"),

        new("en-US", "ui.text.hostpackages.label", "CPU packages"),
        new("ja-JP", "ui.text.hostpackages.label", "CPU ソケット数"),
        new("zh-CN", "ui.text.hostpackages.label", "CPU 颗数"),
        new("zh-HK", "ui.text.hostpackages.label", "CPU 顆數"),

        new("en-US", "ui.text.hostcpucache.label", "Processor cache"),
        new("ja-JP", "ui.text.hostcpucache.label", "プロセッサキャッシュ"),
        new("zh-CN", "ui.text.hostcpucache.label", "处理器缓存"),
        new("zh-HK", "ui.text.hostcpucache.label", "處理器緩存"),

        new("en-US", "ui.text.hostcpumanufacturer.label", "CPU manufacturer"),
        new("ja-JP", "ui.text.hostcpumanufacturer.label", "CPU メーカー"),
        new("zh-CN", "ui.text.hostcpumanufacturer.label", "CPU 制造商"),
        new("zh-HK", "ui.text.hostcpumanufacturer.label", "CPU 製造商"),

        new("en-US", "ui.text.hostcpuserial.label", "CPU serial number"),
        new("ja-JP", "ui.text.hostcpuserial.label", "CPU シリアル番号"),
        new("zh-CN", "ui.text.hostcpuserial.label", "CPU 序列号"),
        new("zh-HK", "ui.text.hostcpuserial.label", "CPU 序列號"),

        new("en-US", "ui.text.hostcurrentclock.label", "Current clock"),
        new("ja-JP", "ui.text.hostcurrentclock.label", "現在のクロック"),
        new("zh-CN", "ui.text.hostcurrentclock.label", "当前频率"),
        new("zh-HK", "ui.text.hostcurrentclock.label", "目前頻率"),

        new("en-US", "ui.text.hostcurrentlanguage.label", "Current language"),
        new("ja-JP", "ui.text.hostcurrentlanguage.label", "現在の言語"),
        new("zh-CN", "ui.text.hostcurrentlanguage.label", "当前语言"),
        new("zh-HK", "ui.text.hostcurrentlanguage.label", "目前語言"),

        new("en-US", "ui.text.hostdesignvoltage.label", "Design voltage"),
        new("ja-JP", "ui.text.hostdesignvoltage.label", "設計電圧"),
        new("zh-CN", "ui.text.hostdesignvoltage.label", "设计电压"),
        new("zh-HK", "ui.text.hostdesignvoltage.label", "設計電壓"),

        new("en-US", "ui.text.hostdesktop.label", "Desktop"),
        new("ja-JP", "ui.text.hostdesktop.label", "デスクトップ"),
        new("zh-CN", "ui.text.hostdesktop.label", "台式机"),
        new("zh-HK", "ui.text.hostdesktop.label", "臺式機"),

        new("en-US", "ui.text.hostdevice.label", "Device"),
        new("ja-JP", "ui.text.hostdevice.label", "デバイス"),
        new("zh-CN", "ui.text.hostdevice.label", "设备"),
        new("zh-HK", "ui.text.hostdevice.label", "設備"),

        new("en-US", "ui.text.hostdeviceid.label", "Device ID"),
        new("ja-JP", "ui.text.hostdeviceid.label", "デバイス ID"),
        new("zh-CN", "ui.text.hostdeviceid.label", "设备 ID"),
        new("zh-HK", "ui.text.hostdeviceid.label", "設備 ID"),

        new("en-US", "ui.text.hostdisk.label", "Disk"),
        new("ja-JP", "ui.text.hostdisk.label", "ディスク"),
        new("zh-CN", "ui.text.hostdisk.label", "硬盘"),
        new("zh-HK", "ui.text.hostdisk.label", "硬盤"),

        new("en-US", "ui.text.hostdiskcount.label", "Disk count"),
        new("ja-JP", "ui.text.hostdiskcount.label", "ディスク数"),
        new("zh-CN", "ui.text.hostdiskcount.label", "硬盘数量"),
        new("zh-HK", "ui.text.hostdiskcount.label", "硬盤數量"),

        new("en-US", "ui.text.hostdiskname.label", "Disk name"),
        new("ja-JP", "ui.text.hostdiskname.label", "ディスク名"),
        new("zh-CN", "ui.text.hostdiskname.label", "硬盘名称"),
        new("zh-HK", "ui.text.hostdiskname.label", "硬盤名稱"),

        new("en-US", "ui.text.hostdiskserial.label", "Disk serial number"),
        new("ja-JP", "ui.text.hostdiskserial.label", "ディスクシリアル番号"),
        new("zh-CN", "ui.text.hostdiskserial.label", "硬盘序列号"),
        new("zh-HK", "ui.text.hostdiskserial.label", "硬盤序列號"),

        new("en-US", "ui.text.hostdomain.label", "Domain"),
        new("ja-JP", "ui.text.hostdomain.label", "ドメイン"),
        new("zh-CN", "ui.text.hostdomain.label", "域"),
        new("zh-HK", "ui.text.hostdomain.label", "域"),

        new("en-US", "ui.text.hostdriveletter.label", "Drive"),
        new("ja-JP", "ui.text.hostdriveletter.label", "ドライブ"),
        new("zh-CN", "ui.text.hostdriveletter.label", "盘符"),
        new("zh-HK", "ui.text.hostdriveletter.label", "盤符"),

        new("en-US", "ui.text.hostdriverdate.label", "Driver date"),
        new("ja-JP", "ui.text.hostdriverdate.label", "ドライバー日付"),
        new("zh-CN", "ui.text.hostdriverdate.label", "驱动日期"),
        new("zh-HK", "ui.text.hostdriverdate.label", "驅動日期"),

        new("en-US", "ui.text.hostdriverversion.label", "Driver version"),
        new("ja-JP", "ui.text.hostdriverversion.label", "ドライバーバージョン"),
        new("zh-CN", "ui.text.hostdriverversion.label", "驱动版本"),
        new("zh-HK", "ui.text.hostdriverversion.label", "驅動版本"),

        new("en-US", "ui.text.hostdrivetype.label", "Drive type"),
        new("ja-JP", "ui.text.hostdrivetype.label", "ドライブ種類"),
        new("zh-CN", "ui.text.hostdrivetype.label", "驱动器类型"),
        new("zh-HK", "ui.text.hostdrivetype.label", "驅動器類型"),

        new("en-US", "ui.text.hostenabled.label", "Enabled"),
        new("ja-JP", "ui.text.hostenabled.label", "有効"),
        new("zh-CN", "ui.text.hostenabled.label", "已启用"),
        new("zh-HK", "ui.text.hostenabled.label", "已啟用"),

        new("en-US", "ui.text.hostenv.label", "Environment variables"),
        new("ja-JP", "ui.text.hostenv.label", "環境変数"),
        new("zh-CN", "ui.text.hostenv.label", "环境变量"),
        new("zh-HK", "ui.text.hostenv.label", "環境變量"),

        new("en-US", "ui.text.hostenvprocessors.label", "Environment processors"),
        new("ja-JP", "ui.text.hostenvprocessors.label", "環境プロセッサ数"),
        new("zh-CN", "ui.text.hostenvprocessors.label", "环境处理器数"),
        new("zh-HK", "ui.text.hostenvprocessors.label", "環境處理器數"),

        new("en-US", "ui.text.hostfan.label", "Fan"),
        new("ja-JP", "ui.text.hostfan.label", "ファン"),
        new("zh-CN", "ui.text.hostfan.label", "风扇"),
        new("zh-HK", "ui.text.hostfan.label", "風扇"),

        new("en-US", "ui.text.hostfilesystem.label", "File system"),
        new("ja-JP", "ui.text.hostfilesystem.label", "ファイルシステム"),
        new("zh-CN", "ui.text.hostfilesystem.label", "文件系统"),
        new("zh-HK", "ui.text.hostfilesystem.label", "檔案系統"),

        new("en-US", "ui.text.hostfirmware.label", "Firmware"),
        new("ja-JP", "ui.text.hostfirmware.label", "ファームウェア"),
        new("zh-CN", "ui.text.hostfirmware.label", "固件"),
        new("zh-HK", "ui.text.hostfirmware.label", "固件"),

        new("en-US", "ui.text.hostformfactor.label", "Form factor"),
        new("ja-JP", "ui.text.hostformfactor.label", "フォームファクター"),
        new("zh-CN", "ui.text.hostformfactor.label", "形态"),
        new("zh-HK", "ui.text.hostformfactor.label", "形態"),

        new("en-US", "ui.text.hostfreememory.label", "Available physical memory"),
        new("ja-JP", "ui.text.hostfreememory.label", "空き物理メモリ"),
        new("zh-CN", "ui.text.hostfreememory.label", "可用物理内存"),
        new("zh-HK", "ui.text.hostfreememory.label", "可用物理記憶體"),

        new("en-US", "ui.text.hostfreespace.label", "Free space"),
        new("ja-JP", "ui.text.hostfreespace.label", "空き容量"),
        new("zh-CN", "ui.text.hostfreespace.label", "可用空间"),
        new("zh-HK", "ui.text.hostfreespace.label", "可用空間"),

        new("en-US", "ui.text.hostgateway.label", "Gateway"),
        new("ja-JP", "ui.text.hostgateway.label", "ゲートウェイ"),
        new("zh-CN", "ui.text.hostgateway.label", "网关"),
        new("zh-HK", "ui.text.hostgateway.label", "網關"),

        new("en-US", "ui.text.hostgpu.label", "Graphics card"),
        new("ja-JP", "ui.text.hostgpu.label", "グラフィックカード"),
        new("zh-CN", "ui.text.hostgpu.label", "显卡"),
        new("zh-HK", "ui.text.hostgpu.label", "顯卡"),

        new("en-US", "ui.text.hostgpucount.label", "GPU count"),
        new("ja-JP", "ui.text.hostgpucount.label", "GPU 数"),
        new("zh-CN", "ui.text.hostgpucount.label", "GPU 数量"),
        new("zh-HK", "ui.text.hostgpucount.label", "GPU 數量"),

        new("en-US", "ui.text.hostgpumodel.label", "GPU model"),
        new("ja-JP", "ui.text.hostgpumodel.label", "GPU モデル"),
        new("zh-CN", "ui.text.hostgpumodel.label", "GPU 型号"),
        new("zh-HK", "ui.text.hostgpumodel.label", "GPU 型號"),

        new("en-US", "ui.text.hosthealth.label", "Health"),
        new("ja-JP", "ui.text.hosthealth.label", "正常性"),
        new("zh-CN", "ui.text.hosthealth.label", "健康状态"),
        new("zh-HK", "ui.text.hosthealth.label", "健康狀態"),

        new("en-US", "ui.text.hosthealthy.label", "Healthy"),
        new("ja-JP", "ui.text.hosthealthy.label", "正常"),
        new("zh-CN", "ui.text.hosthealthy.label", "正常"),
        new("zh-HK", "ui.text.hosthealthy.label", "正常"),

        new("en-US", "ui.text.hosthotfix.label", "System updates"),
        new("ja-JP", "ui.text.hosthotfix.label", "システム更新"),
        new("zh-CN", "ui.text.hosthotfix.label", "系统补丁"),
        new("zh-HK", "ui.text.hosthotfix.label", "系統補丁"),

        new("en-US", "ui.text.hosthotfixcount.label", "Update count"),
        new("ja-JP", "ui.text.hosthotfixcount.label", "更新数"),
        new("zh-CN", "ui.text.hosthotfixcount.label", "补丁数量"),
        new("zh-HK", "ui.text.hosthotfixcount.label", "補丁數量"),

        new("en-US", "ui.text.hosthub.label", "Hub"),
        new("ja-JP", "ui.text.hosthub.label", "ハブ"),
        new("zh-CN", "ui.text.hosthub.label", "集线器"),
        new("zh-HK", "ui.text.hosthub.label", "集線器"),

        new("en-US", "ui.text.hosthypervisor.label", "Hypervisor"),
        new("ja-JP", "ui.text.hosthypervisor.label", "ハイパーバイザー"),
        new("zh-CN", "ui.text.hosthypervisor.label", "虚拟机监控程序"),
        new("zh-HK", "ui.text.hosthypervisor.label", "虛擬機監控程式"),

        new("en-US", "ui.text.hostinfo.label", "Host"),
        new("ja-JP", "ui.text.hostinfo.label", "ホスト"),
        new("zh-CN", "ui.text.hostinfo.label", "主机信息"),
        new("zh-HK", "ui.text.hostinfo.label", "主機資訊"),

        new("en-US", "ui.text.hostinput.label", "Input devices"),
        new("ja-JP", "ui.text.hostinput.label", "入力デバイス"),
        new("zh-CN", "ui.text.hostinput.label", "输入设备"),
        new("zh-HK", "ui.text.hostinput.label", "輸入設備"),

        new("en-US", "ui.text.hostinstalldate.label", "Install date"),
        new("ja-JP", "ui.text.hostinstalldate.label", "インストール日時"),
        new("zh-CN", "ui.text.hostinstalldate.label", "安装时间"),
        new("zh-HK", "ui.text.hostinstalldate.label", "安裝時間"),

        new("en-US", "ui.text.hostinterface.label", "Interface"),
        new("ja-JP", "ui.text.hostinterface.label", "インターフェース"),
        new("zh-CN", "ui.text.hostinterface.label", "接口"),
        new("zh-HK", "ui.text.hostinterface.label", "接口"),

        new("en-US", "ui.text.hostkeyboard.label", "Keyboard"),
        new("ja-JP", "ui.text.hostkeyboard.label", "キーボード"),
        new("zh-CN", "ui.text.hostkeyboard.label", "键盘"),
        new("zh-HK", "ui.text.hostkeyboard.label", "鍵盤"),

        new("en-US", "ui.text.hostl2.label", "L2 cache"),
        new("ja-JP", "ui.text.hostl2.label", "L2 キャッシュ"),
        new("zh-CN", "ui.text.hostl2.label", "二级缓存"),
        new("zh-HK", "ui.text.hostl2.label", "二級緩存"),

        new("en-US", "ui.text.hostl3.label", "L3 cache"),
        new("ja-JP", "ui.text.hostl3.label", "L3 キャッシュ"),
        new("zh-CN", "ui.text.hostl3.label", "三级缓存"),
        new("zh-HK", "ui.text.hostl3.label", "三級緩存"),

        new("en-US", "ui.text.hostlaptop.label", "Notebook"),
        new("ja-JP", "ui.text.hostlaptop.label", "ノートブック"),
        new("zh-CN", "ui.text.hostlaptop.label", "笔记本"),
        new("zh-HK", "ui.text.hostlaptop.label", "筆記本"),

        new("en-US", "ui.text.hostlastboot.label", "Last boot"),
        new("ja-JP", "ui.text.hostlastboot.label", "前回起動"),
        new("zh-CN", "ui.text.hostlastboot.label", "上次启动"),
        new("zh-HK", "ui.text.hostlastboot.label", "上次啟動"),

        new("en-US", "ui.text.hostlevel.label", "Level"),
        new("ja-JP", "ui.text.hostlevel.label", "レベル"),
        new("zh-CN", "ui.text.hostlevel.label", "级别"),
        new("zh-HK", "ui.text.hostlevel.label", "級別"),

        new("en-US", "ui.text.hostlinkstatus.label", "Connection status"),
        new("ja-JP", "ui.text.hostlinkstatus.label", "接続状態"),
        new("zh-CN", "ui.text.hostlinkstatus.label", "连接状态"),
        new("zh-HK", "ui.text.hostlinkstatus.label", "連線狀態"),

        new("en-US", "ui.text.hostlocaldisk.label", "Local disk"),
        new("ja-JP", "ui.text.hostlocaldisk.label", "ローカルディスク"),
        new("zh-CN", "ui.text.hostlocaldisk.label", "本地磁盘"),
        new("zh-HK", "ui.text.hostlocaldisk.label", "本機磁碟"),

        new("en-US", "ui.text.hostlogicaldisk.label", "Logical disk"),
        new("ja-JP", "ui.text.hostlogicaldisk.label", "論理ディスク"),
        new("zh-CN", "ui.text.hostlogicaldisk.label", "逻辑磁盘"),
        new("zh-HK", "ui.text.hostlogicaldisk.label", "邏輯磁碟"),

        new("en-US", "ui.text.hostlogicalprocessorcount.label", "Logical processor count"),
        new("ja-JP", "ui.text.hostlogicalprocessorcount.label", "論理プロセッサ数"),
        new("zh-CN", "ui.text.hostlogicalprocessorcount.label", "逻辑处理器数量"),
        new("zh-HK", "ui.text.hostlogicalprocessorcount.label", "邏輯處理器數量"),

        new("en-US", "ui.text.hostlogicalprocessors.label", "Logical processors"),
        new("ja-JP", "ui.text.hostlogicalprocessors.label", "論理プロセッサ"),
        new("zh-CN", "ui.text.hostlogicalprocessors.label", "逻辑处理器"),
        new("zh-HK", "ui.text.hostlogicalprocessors.label", "邏輯處理器"),

        new("en-US", "ui.text.hostmanufacturer.label", "Manufacturer"),
        new("ja-JP", "ui.text.hostmanufacturer.label", "メーカー"),
        new("zh-CN", "ui.text.hostmanufacturer.label", "制造商"),
        new("zh-HK", "ui.text.hostmanufacturer.label", "製造商"),

        new("en-US", "ui.text.hostmanufacturerversion.label", "Manufacturer version"),
        new("ja-JP", "ui.text.hostmanufacturerversion.label", "メーカーバージョン"),
        new("zh-CN", "ui.text.hostmanufacturerversion.label", "制造商版本"),
        new("zh-HK", "ui.text.hostmanufacturerversion.label", "製造商版本"),

        new("en-US", "ui.text.hostmaxcapacity.label", "Max capacity"),
        new("ja-JP", "ui.text.hostmaxcapacity.label", "最大容量"),
        new("zh-CN", "ui.text.hostmaxcapacity.label", "最大容量"),
        new("zh-HK", "ui.text.hostmaxcapacity.label", "最大容量"),

        new("en-US", "ui.text.hostmaxclock.label", "Max clock"),
        new("ja-JP", "ui.text.hostmaxclock.label", "最大クロック"),
        new("zh-CN", "ui.text.hostmaxclock.label", "最大频率"),
        new("zh-HK", "ui.text.hostmaxclock.label", "最大頻率"),

        new("en-US", "ui.text.hostmedia.label", "Media"),
        new("ja-JP", "ui.text.hostmedia.label", "メディア"),
        new("zh-CN", "ui.text.hostmedia.label", "介质"),
        new("zh-HK", "ui.text.hostmedia.label", "介質"),

        new("en-US", "ui.text.hostmedialoaded.label", "Media loaded"),
        new("ja-JP", "ui.text.hostmedialoaded.label", "メディア装着"),
        new("zh-CN", "ui.text.hostmedialoaded.label", "已装载介质"),
        new("zh-HK", "ui.text.hostmedialoaded.label", "已裝載介質"),

        new("en-US", "ui.text.hostmemory.label", "Memory"),
        new("ja-JP", "ui.text.hostmemory.label", "メモリ"),
        new("zh-CN", "ui.text.hostmemory.label", "内存"),
        new("zh-HK", "ui.text.hostmemory.label", "記憶體"),

        new("en-US", "ui.text.hostmemorycount.label", "Memory module count"),
        new("ja-JP", "ui.text.hostmemorycount.label", "メモリ枚数"),
        new("zh-CN", "ui.text.hostmemorycount.label", "内存条数量"),
        new("zh-HK", "ui.text.hostmemorycount.label", "記憶體條數量"),

        new("en-US", "ui.text.hostmemorymodule.label", "Memory module"),
        new("ja-JP", "ui.text.hostmemorymodule.label", "メモリモジュール"),
        new("zh-CN", "ui.text.hostmemorymodule.label", "内存条"),
        new("zh-HK", "ui.text.hostmemorymodule.label", "記憶體條"),

        new("en-US", "ui.text.hostmemoryslots.label", "Memory slots"),
        new("ja-JP", "ui.text.hostmemoryslots.label", "メモリスロット数"),
        new("zh-CN", "ui.text.hostmemoryslots.label", "内存插槽数"),
        new("zh-HK", "ui.text.hostmemoryslots.label", "記憶體插槽數"),

        new("en-US", "ui.text.hostmodel.label", "Model"),
        new("ja-JP", "ui.text.hostmodel.label", "モデル"),
        new("zh-CN", "ui.text.hostmodel.label", "型号"),
        new("zh-HK", "ui.text.hostmodel.label", "型號"),

        new("en-US", "ui.text.hostmonitor.label", "Monitor"),
        new("ja-JP", "ui.text.hostmonitor.label", "モニター"),
        new("zh-CN", "ui.text.hostmonitor.label", "显示器"),
        new("zh-HK", "ui.text.hostmonitor.label", "顯示器"),

        new("en-US", "ui.text.hostmonitormanufacturer.label", "Monitor manufacturer"),
        new("ja-JP", "ui.text.hostmonitormanufacturer.label", "モニターメーカー"),
        new("zh-CN", "ui.text.hostmonitormanufacturer.label", "显示器制造商"),
        new("zh-HK", "ui.text.hostmonitormanufacturer.label", "顯示器製造商"),

        new("en-US", "ui.text.hostmonitorname.label", "Monitor name"),
        new("ja-JP", "ui.text.hostmonitorname.label", "モニター名"),
        new("zh-CN", "ui.text.hostmonitorname.label", "显示器名称"),
        new("zh-HK", "ui.text.hostmonitorname.label", "顯示器名稱"),

        new("en-US", "ui.text.hostmonitorserial.label", "Monitor serial"),
        new("ja-JP", "ui.text.hostmonitorserial.label", "モニターシリアル"),
        new("zh-CN", "ui.text.hostmonitorserial.label", "显示器序列号"),
        new("zh-HK", "ui.text.hostmonitorserial.label", "顯示器序列號"),

        new("en-US", "ui.text.hostmouse.label", "Mouse"),
        new("ja-JP", "ui.text.hostmouse.label", "マウス"),
        new("zh-CN", "ui.text.hostmouse.label", "鼠标"),
        new("zh-HK", "ui.text.hostmouse.label", "滑鼠"),

        new("en-US", "ui.text.hostname.label", "Hostname"),
        new("ja-JP", "ui.text.hostname.label", "ホスト名"),
        new("zh-CN", "ui.text.hostname.label", "主机名"),
        new("zh-HK", "ui.text.hostname.label", "主機名"),

        new("en-US", "ui.text.hostnamefield.label", "Name"),
        new("ja-JP", "ui.text.hostnamefield.label", "名前"),
        new("zh-CN", "ui.text.hostnamefield.label", "名称"),
        new("zh-HK", "ui.text.hostnamefield.label", "名稱"),

        new("en-US", "ui.text.hostnetwork.label", "Network"),
        new("ja-JP", "ui.text.hostnetwork.label", "ネットワーク"),
        new("zh-CN", "ui.text.hostnetwork.label", "网络"),
        new("zh-HK", "ui.text.hostnetwork.label", "網絡"),

        new("en-US", "ui.text.hostnic.label", "Network adapter"),
        new("ja-JP", "ui.text.hostnic.label", "ネットワークアダプター"),
        new("zh-CN", "ui.text.hostnic.label", "网卡"),
        new("zh-HK", "ui.text.hostnic.label", "網卡"),

        new("en-US", "ui.text.hostoptical.label", "Optical drive"),
        new("ja-JP", "ui.text.hostoptical.label", "光学ドライブ"),
        new("zh-CN", "ui.text.hostoptical.label", "光驱"),
        new("zh-HK", "ui.text.hostoptical.label", "光驅"),

        new("en-US", "ui.text.hostorganization.label", "Organization"),
        new("ja-JP", "ui.text.hostorganization.label", "組織"),
        new("zh-CN", "ui.text.hostorganization.label", "组织"),
        new("zh-HK", "ui.text.hostorganization.label", "組織"),

        new("en-US", "ui.text.hostos.label", "Operating system"),
        new("ja-JP", "ui.text.hostos.label", "オペレーティングシステム"),
        new("zh-CN", "ui.text.hostos.label", "操作系统"),
        new("zh-HK", "ui.text.hostos.label", "操作系統"),

        new("en-US", "ui.text.hostowner.label", "Owner"),
        new("ja-JP", "ui.text.hostowner.label", "所有者"),
        new("zh-CN", "ui.text.hostowner.label", "所有者"),
        new("zh-HK", "ui.text.hostowner.label", "所有者"),

        new("en-US", "ui.text.hostpagefile.label", "Page file"),
        new("ja-JP", "ui.text.hostpagefile.label", "ページファイル"),
        new("zh-CN", "ui.text.hostpagefile.label", "页面文件"),
        new("zh-HK", "ui.text.hostpagefile.label", "頁面檔案"),

        new("en-US", "ui.text.hostpagefilepeak.label", "Page file peak"),
        new("ja-JP", "ui.text.hostpagefilepeak.label", "ページファイル最大"),
        new("zh-CN", "ui.text.hostpagefilepeak.label", "页面文件峰值"),
        new("zh-HK", "ui.text.hostpagefilepeak.label", "頁面檔案峰值"),

        new("en-US", "ui.text.hostpagefilesize.label", "Page file size"),
        new("ja-JP", "ui.text.hostpagefilesize.label", "ページファイルサイズ"),
        new("zh-CN", "ui.text.hostpagefilesize.label", "页面文件大小"),
        new("zh-HK", "ui.text.hostpagefilesize.label", "頁面檔案大小"),

        new("en-US", "ui.text.hostpagefileused.label", "Page file in use"),
        new("ja-JP", "ui.text.hostpagefileused.label", "ページファイル使用量"),
        new("zh-CN", "ui.text.hostpagefileused.label", "页面文件当前使用"),
        new("zh-HK", "ui.text.hostpagefileused.label", "頁面檔案目前使用"),

        new("en-US", "ui.text.hostparallelport.label", "Parallel port"),
        new("ja-JP", "ui.text.hostparallelport.label", "パラレルポート"),
        new("zh-CN", "ui.text.hostparallelport.label", "并口"),
        new("zh-HK", "ui.text.hostparallelport.label", "並口"),

        new("en-US", "ui.text.hostpartition.label", "Disk partition"),
        new("ja-JP", "ui.text.hostpartition.label", "ディスクパーティション"),
        new("zh-CN", "ui.text.hostpartition.label", "磁盘分区"),
        new("zh-HK", "ui.text.hostpartition.label", "磁碟分割區"),

        new("en-US", "ui.text.hostpartitioncount.label", "Partition count"),
        new("ja-JP", "ui.text.hostpartitioncount.label", "パーティション数"),
        new("zh-CN", "ui.text.hostpartitioncount.label", "分区数"),
        new("zh-HK", "ui.text.hostpartitioncount.label", "分區數"),

        new("en-US", "ui.text.hostpartnumber.label", "Part number"),
        new("ja-JP", "ui.text.hostpartnumber.label", "部品番号"),
        new("zh-CN", "ui.text.hostpartnumber.label", "料号"),
        new("zh-HK", "ui.text.hostpartnumber.label", "料號"),

        new("en-US", "ui.text.hostpartofdomain.label", "Domain joined"),
        new("ja-JP", "ui.text.hostpartofdomain.label", "ドメイン参加"),
        new("zh-CN", "ui.text.hostpartofdomain.label", "已加入域"),
        new("zh-HK", "ui.text.hostpartofdomain.label", "已加入域"),

        new("en-US", "ui.text.hostphysicaldisk.label", "Physical disk"),
        new("ja-JP", "ui.text.hostphysicaldisk.label", "物理ディスク"),
        new("zh-CN", "ui.text.hostphysicaldisk.label", "物理磁盘"),
        new("zh-HK", "ui.text.hostphysicaldisk.label", "物理磁碟"),

        new("en-US", "ui.text.hostphysicalmemory.label", "Physical memory"),
        new("ja-JP", "ui.text.hostphysicalmemory.label", "物理メモリ"),
        new("zh-CN", "ui.text.hostphysicalmemory.label", "物理内存"),
        new("zh-HK", "ui.text.hostphysicalmemory.label", "物理記憶體"),

        new("en-US", "ui.text.hostphysicalnic.label", "Physical adapter"),
        new("ja-JP", "ui.text.hostphysicalnic.label", "物理アダプター"),
        new("zh-CN", "ui.text.hostphysicalnic.label", "物理网卡"),
        new("zh-HK", "ui.text.hostphysicalnic.label", "物理網卡"),

        new("en-US", "ui.text.hostpnp.label", "Plug and play devices"),
        new("ja-JP", "ui.text.hostpnp.label", "プラグアンドプレイデバイス"),
        new("zh-CN", "ui.text.hostpnp.label", "即插即用设备"),
        new("zh-HK", "ui.text.hostpnp.label", "即插即用設備"),

        new("en-US", "ui.text.hostport.label", "Port"),
        new("ja-JP", "ui.text.hostport.label", "ポート"),
        new("zh-CN", "ui.text.hostport.label", "端口"),
        new("zh-HK", "ui.text.hostport.label", "端口"),

        new("en-US", "ui.text.hostportable.label", "Portable"),
        new("ja-JP", "ui.text.hostportable.label", "ポータブル"),
        new("zh-CN", "ui.text.hostportable.label", "便携机"),
        new("zh-HK", "ui.text.hostportable.label", "便攜機"),

        new("en-US", "ui.text.hostports.label", "Ports and slots"),
        new("ja-JP", "ui.text.hostports.label", "ポートとスロット"),
        new("zh-CN", "ui.text.hostports.label", "端口与插槽"),
        new("zh-HK", "ui.text.hostports.label", "端口與插槽"),

        new("en-US", "ui.text.hostprimarypartition.label", "Primary partition"),
        new("ja-JP", "ui.text.hostprimarypartition.label", "プライマリパーティション"),
        new("zh-CN", "ui.text.hostprimarypartition.label", "主分区"),
        new("zh-HK", "ui.text.hostprimarypartition.label", "主分區"),

        new("en-US", "ui.text.hostprocess.label", "Processes"),
        new("ja-JP", "ui.text.hostprocess.label", "プロセス"),
        new("zh-CN", "ui.text.hostprocess.label", "进程"),
        new("zh-HK", "ui.text.hostprocess.label", "進程"),

        new("en-US", "ui.text.hostprocesscount.label", "Process count"),
        new("ja-JP", "ui.text.hostprocesscount.label", "プロセス数"),
        new("zh-CN", "ui.text.hostprocesscount.label", "进程数量"),
        new("zh-HK", "ui.text.hostprocesscount.label", "進程數量"),

        new("en-US", "ui.text.hostprocessor.label", "Processor"),
        new("ja-JP", "ui.text.hostprocessor.label", "プロセッサ"),
        new("zh-CN", "ui.text.hostprocessor.label", "处理器"),
        new("zh-HK", "ui.text.hostprocessor.label", "處理器"),

        new("en-US", "ui.text.hostprocessorcount.label", "Processor count"),
        new("ja-JP", "ui.text.hostprocessorcount.label", "プロセッサ数"),
        new("zh-CN", "ui.text.hostprocessorcount.label", "处理器数量"),
        new("zh-HK", "ui.text.hostprocessorcount.label", "處理器數量"),

        new("en-US", "ui.text.hostprocessorid.label", "Processor ID"),
        new("ja-JP", "ui.text.hostprocessorid.label", "プロセッサ ID"),
        new("zh-CN", "ui.text.hostprocessorid.label", "处理器 ID"),
        new("zh-HK", "ui.text.hostprocessorid.label", "處理器 ID"),

        new("en-US", "ui.text.hostprogram.label", "Program"),
        new("ja-JP", "ui.text.hostprogram.label", "プログラム"),
        new("zh-CN", "ui.text.hostprogram.label", "程序"),
        new("zh-HK", "ui.text.hostprogram.label", "程式"),

        new("en-US", "ui.text.hostprogramcount.label", "Program count"),
        new("ja-JP", "ui.text.hostprogramcount.label", "プログラム数"),
        new("zh-CN", "ui.text.hostprogramcount.label", "程序数量"),
        new("zh-HK", "ui.text.hostprogramcount.label", "程式數量"),

        new("en-US", "ui.text.hostprograms.label", "Installed programs"),
        new("ja-JP", "ui.text.hostprograms.label", "インストール済みプログラム"),
        new("zh-CN", "ui.text.hostprograms.label", "已安装程序"),
        new("zh-HK", "ui.text.hostprograms.label", "已安裝程式"),

        new("en-US", "ui.text.hostprovider.label", "Provider"),
        new("ja-JP", "ui.text.hostprovider.label", "プロバイダー"),
        new("zh-CN", "ui.text.hostprovider.label", "提供程序"),
        new("zh-HK", "ui.text.hostprovider.label", "提供者"),

        new("en-US", "ui.text.hostpurpose.label", "Purpose"),
        new("ja-JP", "ui.text.hostpurpose.label", "用途"),
        new("zh-CN", "ui.text.hostpurpose.label", "用途"),
        new("zh-HK", "ui.text.hostpurpose.label", "用途"),

        new("en-US", "ui.text.hostramdisk.label", "RAM disk"),
        new("ja-JP", "ui.text.hostramdisk.label", "RAM ディスク"),
        new("zh-CN", "ui.text.hostramdisk.label", "内存盘"),
        new("zh-HK", "ui.text.hostramdisk.label", "記憶體盤"),

        new("en-US", "ui.text.hostrate.label", "Rate"),
        new("ja-JP", "ui.text.hostrate.label", "速度"),
        new("zh-CN", "ui.text.hostrate.label", "速率"),
        new("zh-HK", "ui.text.hostrate.label", "速率"),

        new("en-US", "ui.text.hostrefresh.label", "Refresh rate"),
        new("ja-JP", "ui.text.hostrefresh.label", "リフレッシュレート"),
        new("zh-CN", "ui.text.hostrefresh.label", "刷新率"),
        new("zh-HK", "ui.text.hostrefresh.label", "刷新率"),

        new("en-US", "ui.text.hostregistereduser.label", "Registered user"),
        new("ja-JP", "ui.text.hostregistereduser.label", "登録ユーザー"),
        new("zh-CN", "ui.text.hostregistereduser.label", "注册用户"),
        new("zh-HK", "ui.text.hostregistereduser.label", "註冊用戶"),

        new("en-US", "ui.text.hostreleasedate.label", "Release date"),
        new("ja-JP", "ui.text.hostreleasedate.label", "リリース日"),
        new("zh-CN", "ui.text.hostreleasedate.label", "发布日期"),
        new("zh-HK", "ui.text.hostreleasedate.label", "發布日期"),

        new("en-US", "ui.text.hostremovable.label", "Removable"),
        new("ja-JP", "ui.text.hostremovable.label", "リムーバブル"),
        new("zh-CN", "ui.text.hostremovable.label", "可移动"),
        new("zh-HK", "ui.text.hostremovable.label", "可移動"),

        new("en-US", "ui.text.hostresolution.label", "Resolution"),
        new("ja-JP", "ui.text.hostresolution.label", "解像度"),
        new("zh-CN", "ui.text.hostresolution.label", "分辨率"),
        new("zh-HK", "ui.text.hostresolution.label", "分辨率"),

        new("en-US", "ui.text.hostsensor.label", "Sensors"),
        new("ja-JP", "ui.text.hostsensor.label", "センサー"),
        new("zh-CN", "ui.text.hostsensor.label", "传感器"),
        new("zh-HK", "ui.text.hostsensor.label", "傳感器"),

        new("en-US", "ui.text.hostserial.label", "Serial Number"),
        new("ja-JP", "ui.text.hostserial.label", "シリアル番号"),
        new("zh-CN", "ui.text.hostserial.label", "序列号"),
        new("zh-HK", "ui.text.hostserial.label", "序列號"),

        new("en-US", "ui.text.hostserialport.label", "Serial port"),
        new("ja-JP", "ui.text.hostserialport.label", "シリアルポート"),
        new("zh-CN", "ui.text.hostserialport.label", "串口"),
        new("zh-HK", "ui.text.hostserialport.label", "串口"),

        new("en-US", "ui.text.hostservices.label", "System services"),
        new("ja-JP", "ui.text.hostservices.label", "システムサービス"),
        new("zh-CN", "ui.text.hostservices.label", "系统服务"),
        new("zh-HK", "ui.text.hostservices.label", "系統服務"),

        new("en-US", "ui.text.hostshare.label", "Shares"),
        new("ja-JP", "ui.text.hostshare.label", "共有"),
        new("zh-CN", "ui.text.hostshare.label", "共享"),
        new("zh-HK", "ui.text.hostshare.label", "共享"),

        new("en-US", "ui.text.hostsmbios.label", "SMBIOS version"),
        new("ja-JP", "ui.text.hostsmbios.label", "SMBIOS バージョン"),
        new("zh-CN", "ui.text.hostsmbios.label", "SMBIOS 版本"),
        new("zh-HK", "ui.text.hostsmbios.label", "SMBIOS 版本"),

        new("en-US", "ui.text.hostsmbiosmajor.label", "SMBIOS major version"),
        new("ja-JP", "ui.text.hostsmbiosmajor.label", "SMBIOS メジャー"),
        new("zh-CN", "ui.text.hostsmbiosmajor.label", "SMBIOS 主版本"),
        new("zh-HK", "ui.text.hostsmbiosmajor.label", "SMBIOS 主版本"),

        new("en-US", "ui.text.hostsmbiosminor.label", "SMBIOS minor version"),
        new("ja-JP", "ui.text.hostsmbiosminor.label", "SMBIOS マイナー"),
        new("zh-CN", "ui.text.hostsmbiosminor.label", "SMBIOS 次版本"),
        new("zh-HK", "ui.text.hostsmbiosminor.label", "SMBIOS 次版本"),

        new("en-US", "ui.text.hostsocket.label", "Socket"),
        new("ja-JP", "ui.text.hostsocket.label", "ソケット"),
        new("zh-CN", "ui.text.hostsocket.label", "插槽"),
        new("zh-HK", "ui.text.hostsocket.label", "插槽"),

        new("en-US", "ui.text.hostsound.label", "Sound card"),
        new("ja-JP", "ui.text.hostsound.label", "サウンドカード"),
        new("zh-CN", "ui.text.hostsound.label", "声卡"),
        new("zh-HK", "ui.text.hostsound.label", "聲卡"),

        new("en-US", "ui.text.hostspec.label", "Specification"),
        new("ja-JP", "ui.text.hostspec.label", "仕様"),
        new("zh-CN", "ui.text.hostspec.label", "规格"),
        new("zh-HK", "ui.text.hostspec.label", "規格"),

        new("en-US", "ui.text.hostspeed.label", "Speed"),
        new("ja-JP", "ui.text.hostspeed.label", "速度"),
        new("zh-CN", "ui.text.hostspeed.label", "速度"),
        new("zh-HK", "ui.text.hostspeed.label", "速度"),

        new("en-US", "ui.text.hoststartup.label", "Startup items"),
        new("ja-JP", "ui.text.hoststartup.label", "スタートアップ"),
        new("zh-CN", "ui.text.hoststartup.label", "启动项"),
        new("zh-HK", "ui.text.hoststartup.label", "啟動項"),

        new("en-US", "ui.text.hoststatus.label", "Status"),
        new("ja-JP", "ui.text.hoststatus.label", "状態"),
        new("zh-CN", "ui.text.hoststatus.label", "状态"),
        new("zh-HK", "ui.text.hoststatus.label", "狀態"),

        new("en-US", "ui.text.hoststorage.label", "Storage media"),
        new("ja-JP", "ui.text.hoststorage.label", "ストレージメディア"),
        new("zh-CN", "ui.text.hoststorage.label", "存储介质"),
        new("zh-HK", "ui.text.hoststorage.label", "存儲介質"),

        new("en-US", "ui.text.hostsystemdir.label", "System directory"),
        new("ja-JP", "ui.text.hostsystemdir.label", "システムディレクトリ"),
        new("zh-CN", "ui.text.hostsystemdir.label", "系统目录"),
        new("zh-HK", "ui.text.hostsystemdir.label", "系統目錄"),

        new("en-US", "ui.text.hostsystemfamily.label", "System family"),
        new("ja-JP", "ui.text.hostsystemfamily.label", "システムファミリ"),
        new("zh-CN", "ui.text.hostsystemfamily.label", "系统系列"),
        new("zh-HK", "ui.text.hostsystemfamily.label", "系統系列"),

        new("en-US", "ui.text.hostsystemid.label", "System identifier"),
        new("ja-JP", "ui.text.hostsystemid.label", "システム識別番号"),
        new("zh-CN", "ui.text.hostsystemid.label", "系统识别号"),
        new("zh-HK", "ui.text.hostsystemid.label", "系統識別號"),

        new("en-US", "ui.text.hostsystemname.label", "System name"),
        new("ja-JP", "ui.text.hostsystemname.label", "システム名"),
        new("zh-CN", "ui.text.hostsystemname.label", "系统名称"),
        new("zh-HK", "ui.text.hostsystemname.label", "系統名稱"),

        new("en-US", "ui.text.hostsystemtype.label", "System type"),
        new("ja-JP", "ui.text.hostsystemtype.label", "システムタイプ"),
        new("zh-CN", "ui.text.hostsystemtype.label", "系统类型"),
        new("zh-HK", "ui.text.hostsystemtype.label", "系統類型"),

        new("en-US", "ui.text.hostsystemvendor.label", "System vendor"),
        new("ja-JP", "ui.text.hostsystemvendor.label", "システムベンダー"),
        new("zh-CN", "ui.text.hostsystemvendor.label", "系统厂商"),
        new("zh-HK", "ui.text.hostsystemvendor.label", "系統廠商"),

        new("en-US", "ui.text.hostsystemversion.label", "System version"),
        new("ja-JP", "ui.text.hostsystemversion.label", "システムバージョン"),
        new("zh-CN", "ui.text.hostsystemversion.label", "系统版本"),
        new("zh-HK", "ui.text.hostsystemversion.label", "系統版本"),

        new("en-US", "ui.text.hosttag.label", "Tag"),
        new("ja-JP", "ui.text.hosttag.label", "タグ"),
        new("zh-CN", "ui.text.hosttag.label", "标记"),
        new("zh-HK", "ui.text.hosttag.label", "標記"),

        new("en-US", "ui.text.hosttemperature.label", "Temperature"),
        new("ja-JP", "ui.text.hosttemperature.label", "温度"),
        new("zh-CN", "ui.text.hosttemperature.label", "温度"),
        new("zh-HK", "ui.text.hosttemperature.label", "溫度"),

        new("en-US", "ui.text.hosttempprobe.label", "Temperature probe"),
        new("ja-JP", "ui.text.hosttempprobe.label", "温度プローブ"),
        new("zh-CN", "ui.text.hosttempprobe.label", "温度探头"),
        new("zh-HK", "ui.text.hosttempprobe.label", "溫度探頭"),

        new("en-US", "ui.text.hosttimezone.label", "Time zone"),
        new("ja-JP", "ui.text.hosttimezone.label", "タイムゾーン"),
        new("zh-CN", "ui.text.hosttimezone.label", "时区"),
        new("zh-HK", "ui.text.hosttimezone.label", "時區"),

        new("en-US", "ui.text.hosttimezoneid.label", "Time zone ID"),
        new("ja-JP", "ui.text.hosttimezoneid.label", "タイムゾーン ID"),
        new("zh-CN", "ui.text.hosttimezoneid.label", "时区 ID"),
        new("zh-HK", "ui.text.hosttimezoneid.label", "時區 ID"),

        new("en-US", "ui.text.hosttype.label", "Type"),
        new("ja-JP", "ui.text.hosttype.label", "タイプ"),
        new("zh-CN", "ui.text.hosttype.label", "类型"),
        new("zh-HK", "ui.text.hosttype.label", "類型"),

        new("en-US", "ui.text.hostuilanguage.label", "UI language"),
        new("ja-JP", "ui.text.hostuilanguage.label", "UI 言語"),
        new("zh-CN", "ui.text.hostuilanguage.label", "界面语言"),
        new("zh-HK", "ui.text.hostuilanguage.label", "界面語言"),

        new("en-US", "ui.text.hostunhealthy.label", "Unhealthy"),
        new("ja-JP", "ui.text.hostunhealthy.label", "異常"),
        new("zh-CN", "ui.text.hostunhealthy.label", "不健康"),
        new("zh-HK", "ui.text.hostunhealthy.label", "不健康"),

        new("en-US", "ui.text.hostuptime.label", "Uptime"),
        new("ja-JP", "ui.text.hostuptime.label", "稼働時間"),
        new("zh-CN", "ui.text.hostuptime.label", "运行时间"),
        new("zh-HK", "ui.text.hostuptime.label", "運行時間"),

        new("en-US", "ui.text.hostusercount.label", "User count"),
        new("ja-JP", "ui.text.hostusercount.label", "ユーザー数"),
        new("zh-CN", "ui.text.hostusercount.label", "用户数"),
        new("zh-HK", "ui.text.hostusercount.label", "用戶數"),

        new("en-US", "ui.text.hostuuid.label", "System UUID"),
        new("ja-JP", "ui.text.hostuuid.label", "システム UUID"),
        new("zh-CN", "ui.text.hostuuid.label", "系统 UUID"),
        new("zh-HK", "ui.text.hostuuid.label", "系統 UUID"),

        new("en-US", "ui.text.hostversion.label", "Version"),
        new("ja-JP", "ui.text.hostversion.label", "バージョン"),
        new("zh-CN", "ui.text.hostversion.label", "版本"),
        new("zh-HK", "ui.text.hostversion.label", "版本"),

        new("en-US", "ui.text.hostvirtualfree.label", "Available virtual memory"),
        new("ja-JP", "ui.text.hostvirtualfree.label", "空き仮想メモリ"),
        new("zh-CN", "ui.text.hostvirtualfree.label", "可用虚拟内存"),
        new("zh-HK", "ui.text.hostvirtualfree.label", "可用虛擬記憶體"),

        new("en-US", "ui.text.hostvirtualization.label", "Virtualization firmware"),
        new("ja-JP", "ui.text.hostvirtualization.label", "仮想化ファームウェア"),
        new("zh-CN", "ui.text.hostvirtualization.label", "虚拟化固件"),
        new("zh-HK", "ui.text.hostvirtualization.label", "虛擬化固件"),

        new("en-US", "ui.text.hostvirtualtotal.label", "Total virtual memory"),
        new("ja-JP", "ui.text.hostvirtualtotal.label", "仮想メモリ合計"),
        new("zh-CN", "ui.text.hostvirtualtotal.label", "虚拟内存总量"),
        new("zh-HK", "ui.text.hostvirtualtotal.label", "虛擬記憶體總量"),

        new("en-US", "ui.text.hostvoltageprobe.label", "Voltage probe"),
        new("ja-JP", "ui.text.hostvoltageprobe.label", "電圧プローブ"),
        new("zh-CN", "ui.text.hostvoltageprobe.label", "电压探头"),
        new("zh-HK", "ui.text.hostvoltageprobe.label", "電壓探頭"),

        new("en-US", "ui.text.hostvolume.label", "Volume label"),
        new("ja-JP", "ui.text.hostvolume.label", "ボリュームラベル"),
        new("zh-CN", "ui.text.hostvolume.label", "卷标"),
        new("zh-HK", "ui.text.hostvolume.label", "卷標"),

        new("en-US", "ui.text.hostvolumeserial.label", "Volume serial"),
        new("ja-JP", "ui.text.hostvolumeserial.label", "ボリュームシリアル"),
        new("zh-CN", "ui.text.hostvolumeserial.label", "卷序列号"),
        new("zh-HK", "ui.text.hostvolumeserial.label", "卷序列號"),

        new("en-US", "ui.text.hostvram.label", "Video memory"),
        new("ja-JP", "ui.text.hostvram.label", "ビデオメモリ"),
        new("zh-CN", "ui.text.hostvram.label", "显存"),
        new("zh-HK", "ui.text.hostvram.label", "顯存"),

        new("en-US", "ui.text.hostwarning.label", "Warning"),
        new("ja-JP", "ui.text.hostwarning.label", "警告"),
        new("zh-CN", "ui.text.hostwarning.label", "警告"),
        new("zh-HK", "ui.text.hostwarning.label", "警告"),

        new("en-US", "ui.text.hostwindowsdir.label", "Windows directory"),
        new("ja-JP", "ui.text.hostwindowsdir.label", "Windows ディレクトリ"),
        new("zh-CN", "ui.text.hostwindowsdir.label", "Windows 目录"),
        new("zh-HK", "ui.text.hostwindowsdir.label", "Windows 目錄"),

        new("en-US", "ui.text.hostworkgroup.label", "Workgroup"),
        new("ja-JP", "ui.text.hostworkgroup.label", "ワークグループ"),
        new("zh-CN", "ui.text.hostworkgroup.label", "工作组"),
        new("zh-HK", "ui.text.hostworkgroup.label", "工作組"),

        new("en-US", "ui.text.hostyear.label", "Year of manufacture"),
        new("ja-JP", "ui.text.hostyear.label", "製造年"),
        new("zh-CN", "ui.text.hostyear.label", "制造年份"),
        new("zh-HK", "ui.text.hostyear.label", "製造年份"),

        new("en-US", "ui.text.hours.label", " hours "),
        new("ja-JP", "ui.text.hours.label", " 時間 "),
        new("zh-CN", "ui.text.hours.label", " 小时 "),
        new("zh-HK", "ui.text.hours.label", " 小時 "),

        new("en-US", "ui.text.hours.message", "Hours"),
        new("ja-JP", "ui.text.hours.message", "時間"),
        new("zh-CN", "ui.text.hours.message", "小时"),
        new("zh-HK", "ui.text.hours.message", "小時"),

        new("en-US", "ui.text.howtooperate.message", "How to operate"),
        new("ja-JP", "ui.text.howtooperate.message", "操作方法"),
        new("zh-CN", "ui.text.howtooperate.message", "操作方法"),
        new("zh-HK", "ui.text.howtooperate.message", "操作方法"),

        new("en-US", "ui.text.howtooperatecontainsspecialcharacter.invalid", "How to operate contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.howtooperatecontainsspecialcharacter.invalid", "操作方法に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.howtooperatecontainsspecialcharacter.invalid", "操作方法包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.howtooperatecontainsspecialcharacter.invalid", "操作方法包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.id.label", "Primary key Id is invalid"),
        new("ja-JP", "ui.text.id.label", "主キー Id が無効です"),
        new("zh-CN", "ui.text.id.label", "主键 Id无效"),
        new("zh-HK", "ui.text.id.label", "主鍵 Id無效"),

        new("en-US", "ui.text.ifyouhavenewdesignchangespleasedealwitht74389e.fragment", "You have a new engineering change. Please handle it promptly."),
        new("ja-JP", "ui.text.ifyouhavenewdesignchangespleasedealwitht74389e.fragment", "新たな設計変更が発生した場合は、速やかに対応してください。"),
        new("zh-CN", "ui.text.ifyouhavenewdesignchangespleasedealwitht74389e.fragment", " 您有新的设变请及时处理"),
        new("zh-HK", "ui.text.ifyouhavenewdesignchangespleasedealwitht74389e.fragment", " 您有新的設變請及時處理"),

        new("en-US", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "Ignore when closing window: target may be closed"),
        new("ja-JP", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "ウィンドウを閉じるときに無視します: ターゲットが閉じられている可能性があります"),
        new("zh-CN", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "关闭窗口时忽略：目标可能已关闭"),
        new("zh-HK", "ui.text.ignorewhenclosingwindowtargetmaybeclosed.message", "關閉視窗時忽略：目標可能已關閉"),

        new("en-US", "ui.text.implement.message", "Implementation"),
        new("ja-JP", "ui.text.implement.message", "実施"),
        new("zh-CN", "ui.text.implement.message", "实施"),
        new("zh-HK", "ui.text.implement.message", "實施"),

        new("en-US", "ui.text.implementcontainsspecialcharacterspl.invalid", "Implementation contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.implementcontainsspecialcharacterspl.invalid", "実施に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.implementcontainsspecialcharacterspl.invalid", "实施包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.implementcontainsspecialcharacterspl.invalid", "實施包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.import.hint", "Import"),
        new("ja-JP", "ui.text.import.hint", "インポート"),
        new("zh-CN", "ui.text.import.hint", "导入"),
        new("zh-HK", "ui.text.import.hint", "匯入"),

        new("en-US", "ui.text.import.label", "Import"),
        new("ja-JP", "ui.text.import.label", "インポート"),
        new("zh-CN", "ui.text.import.label", "导入"),
        new("zh-HK", "ui.text.import.label", "匯入"),

        new("en-US", "ui.text.importcanceled.message", "Import canceled"),
        new("ja-JP", "ui.text.importcanceled.message", "インポートがキャンセルされました"),
        new("zh-CN", "ui.text.importcanceled.message", "已取消导入"),
        new("zh-HK", "ui.text.importcanceled.message", "已取消匯入"),

        new("en-US", "ui.text.importcanceledlanguage.success", "Import canceledLanguage。"),
        new("ja-JP", "ui.text.importcanceledlanguage.success", "言語のインポートをキャンセルしました。"),
        new("zh-CN", "ui.text.importcanceledlanguage.success", "已取消导入语言。"),
        new("zh-HK", "ui.text.importcanceledlanguage.success", "已取消匯入語言。"),

        new("en-US", "ui.text.importcanceledtranslation.success", "Import canceledTranslation。"),
        new("ja-JP", "ui.text.importcanceledtranslation.success", "翻訳のインポートをキャンセルしました。"),
        new("zh-CN", "ui.text.importcanceledtranslation.success", "已取消导入翻译。"),
        new("zh-HK", "ui.text.importcanceledtranslation.success", "已取消匯入翻譯。"),

        new("en-US", "ui.text.importdialogshowsfailedtitle.error", "Import dialog shows failed: {Title}"),
        new("ja-JP", "ui.text.importdialogshowsfailedtitle.error", "インポートダイアログに失敗したと表示される: {Title}"),
        new("zh-CN", "ui.text.importdialogshowsfailedtitle.error", "导入对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.importdialogshowsfailedtitle.error", "匯入對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.imported.message", "Imported"),
        new("ja-JP", "ui.text.imported.message", "インポート済み"),
        new("zh-CN", "ui.text.imported.message", "已导入"),
        new("zh-HK", "ui.text.imported.message", "已匯入"),

        new("en-US", "ui.text.importlanguage.label", "ImportLanguage"),
        new("ja-JP", "ui.text.importlanguage.label", "言語をインポート"),
        new("zh-CN", "ui.text.importlanguage.label", "导入语言"),
        new("zh-HK", "ui.text.importlanguage.label", "匯入語言"),

        new("en-US", "ui.text.importlanguagefailed.error", "ImportLanguagefailed"),
        new("ja-JP", "ui.text.importlanguagefailed.error", "言語のインポートに失敗しました"),
        new("zh-CN", "ui.text.importlanguagefailed.error", "导入语言失败"),
        new("zh-HK", "ui.text.importlanguagefailed.error", "匯入語言失敗"),

        new("en-US", "ui.text.importrecord.message", "Records"),
        new("ja-JP", "ui.text.importrecord.message", "件"),
        new("zh-CN", "ui.text.importrecord.message", "记录"),
        new("zh-HK", "ui.text.importrecord.message", "記錄"),

        new("en-US", "ui.text.importresults.message", "Import results"),
        new("ja-JP", "ui.text.importresults.message", "インポート結果"),
        new("zh-CN", "ui.text.importresults.message", "导入结果"),
        new("zh-HK", "ui.text.importresults.message", "匯入結果"),

        new("en-US", "ui.text.importtableheader.message", "Import table header"),
        new("ja-JP", "ui.text.importtableheader.message", "インポートテーブルヘッダー"),
        new("zh-CN", "ui.text.importtableheader.message", "导入表头第 "),
        new("zh-HK", "ui.text.importtableheader.message", "匯入表頭第 "),

        new("en-US", "ui.text.importtemplate.message", "Import template"),
        new("ja-JP", "ui.text.importtemplate.message", "テンプレートをインポートする"),
        new("zh-CN", "ui.text.importtemplate.message", "导入模板"),
        new("zh-HK", "ui.text.importtemplate.message", "匯入模板"),

        new("en-US", "ui.text.importtranslation.label", "ImportTranslation"),
        new("ja-JP", "ui.text.importtranslation.label", "翻訳をインポート"),
        new("zh-CN", "ui.text.importtranslation.label", "导入翻译"),
        new("zh-HK", "ui.text.importtranslation.label", "匯入翻譯"),

        new("en-US", "ui.text.importtranslationfailed.error", "ImportTranslationfailed"),
        new("ja-JP", "ui.text.importtranslationfailed.error", "翻訳のインポートに失敗しました"),
        new("zh-CN", "ui.text.importtranslationfailed.error", "导入翻译失败"),
        new("zh-HK", "ui.text.importtranslationfailed.error", "匯入翻譯失敗"),

        new("en-US", "ui.text.industryareas.message", "Industry areas"),
        new("ja-JP", "ui.text.industryareas.message", "産業分野"),
        new("zh-CN", "ui.text.industryareas.message", "行业领域"),
        new("zh-HK", "ui.text.industryareas.message", "行業領域"),

        new("en-US", "ui.text.industryareascontainsspecialcharacte.invalid", "Industry areas contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.industryareascontainsspecialcharacte.invalid", "産業分野に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.industryareascontainsspecialcharacte.invalid", "行业领域包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.industryareascontainsspecialcharacte.invalid", "行業領域包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.informationrelease.message", "Information release"),
        new("ja-JP", "ui.text.informationrelease.message", "情報発行"),
        new("zh-CN", "ui.text.informationrelease.message", "情报发行"),
        new("zh-HK", "ui.text.informationrelease.message", "情報發行"),

        new("en-US", "ui.text.informationreleasecontainsspecialcha.invalid", "Information release contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.informationreleasecontainsspecialcha.invalid", "情報発行に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.informationreleasecontainsspecialcha.invalid", "情报发行包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.informationreleasecontainsspecialcha.invalid", "情報發行包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.inftpserver.message", "In FTP server"),
        new("ja-JP", "ui.text.inftpserver.message", "FTPサーバー内"),
        new("zh-CN", "ui.text.inftpserver.message", "FTP服务器中"),
        new("zh-HK", "ui.text.inftpserver.message", "FTP伺服器中"),

        new("en-US", "ui.text.inheritthesaveddatarootdirectoryrootroot149d13.message", "Inherit the saved data root directory Root={Root} Download={Download} Backup={Backup}"),
        new("ja-JP", "ui.text.inheritthesaveddatarootdirectoryrootroot149d13.message", "保存されたデータのルートディレクトリを引き続き使用する Root={Root} Download={Download} Backup={Backup}"),
        new("zh-CN", "ui.text.inheritthesaveddatarootdirectoryrootroot149d13.message", "沿用已保存数据根目录 Root={Root} Download={Download} Backup={Backup}"),
        new("zh-HK", "ui.text.inheritthesaveddatarootdirectoryrootroot149d13.message", "沿用已儲存資料根目錄 Root={Root} Download={Download} Backup={Backup}"),

        new("en-US", "ui.text.initdbcodefirstonlyallowstaktwpfmesaccdb2e30af.message", "InitDb/CodeFirst only allows Takt_Wpf_MesAccdb_OperLog, Takt_Wpf_MesAccdb_FileLog, Takt_Wpf_MesAccdb_Menu, Takt_Wpf_MesAccdb_User, Takt_Wpf_MesAccdb_Role, Takt_Wpf_MesAccdb_UserRole, Takt_Wpf_MesAccdb_RoleMenu, Takt_Wpf_MesAccdb_Language with Takt_Wpf_MesAccdb_Translation."),
        new("ja-JP", "ui.text.initdbcodefirstonlyallowstaktwpfmesaccdb2e30af.message", "InitDb / CodeFirst は Takt_Wpf_MesAccdb_OperLog、Takt_Wpf_MesAccdb_FileLog、Takt_Wpf_MesAccdb_Menu、Takt_Wpf_MesAccdb_User、Takt_Wpf_MesAccdb_Role、Takt_Wpf_MesAccdb_UserRole、Takt_Wpf_MesAccdb_RoleMenu、Takt_Wpf_MesAccdb_Language と Takt_Wpf_MesAccdb_Translation のみ許可します。"),
        new("zh-CN", "ui.text.initdbcodefirstonlyallowstaktwpfmesaccdb2e30af.message", "InitDb / CodeFirst 只允许 Takt_Wpf_MesAccdb_OperLog、Takt_Wpf_MesAccdb_FileLog、Takt_Wpf_MesAccdb_Menu、Takt_Wpf_MesAccdb_User、Takt_Wpf_MesAccdb_Role、Takt_Wpf_MesAccdb_UserRole、Takt_Wpf_MesAccdb_RoleMenu、Takt_Wpf_MesAccdb_Language 与 Takt_Wpf_MesAccdb_Translation。"),
        new("zh-HK", "ui.text.initdbcodefirstonlyallowstaktwpfmesaccdb2e30af.message", "InitDb / CodeFirst 只允許 Takt_Wpf_MesAccdb_OperLog、Takt_Wpf_MesAccdb_FileLog、Takt_Wpf_MesAccdb_Menu、Takt_Wpf_MesAccdb_User、Takt_Wpf_MesAccdb_Role、Takt_Wpf_MesAccdb_UserRole、Takt_Wpf_MesAccdb_RoleMenu、Takt_Wpf_MesAccdb_Language 與 Takt_Wpf_MesAccdb_Translation。"),

        new("en-US", "ui.text.initialization.message", "Initialization"),
        new("ja-JP", "ui.text.initialization.message", "初期化"),
        new("zh-CN", "ui.text.initialization.message", "初始化"),
        new("zh-HK", "ui.text.initialization.message", "初始化"),

        new("en-US", "ui.text.initializedatabase.hint", "Choose whether to initialize the database on startup"),
        new("ja-JP", "ui.text.initializedatabase.hint", "起動時にデータベースを初期化するかを選択"),
        new("zh-CN", "ui.text.initializedatabase.hint", "选择启动时是否初始化数据库"),
        new("zh-HK", "ui.text.initializedatabase.hint", "選擇啟動時是否初始化資料庫"),

        new("en-US", "ui.text.initializedatabase.label", "Initialize database"),
        new("ja-JP", "ui.text.initializedatabase.label", "データベースを初期化"),
        new("zh-CN", "ui.text.initializedatabase.label", "初始化数据库"),
        new("zh-HK", "ui.text.initializedatabase.label", "初始化資料庫"),

        new("en-US", "ui.text.inspectiontostock.message", "Inspection to stock"),
        new("ja-JP", "ui.text.inspectiontostock.message", "検査後在庫"),
        new("zh-CN", "ui.text.inspectiontostock.message", "检验到库存"),
        new("zh-HK", "ui.text.inspectiontostock.message", "檢驗到庫存"),

        new("en-US", "ui.text.inspectiontostockcontainsspecialchar.invalid", "Inspection to stock contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.inspectiontostockcontainsspecialchar.invalid", "検査後在庫に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.inspectiontostockcontainsspecialchar.invalid", "检验到库存包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.inspectiontostockcontainsspecialchar.invalid", "檢驗到庫存包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.installlocation.message", "Install location"),
        new("ja-JP", "ui.text.installlocation.message", "インストール場所"),
        new("zh-CN", "ui.text.installlocation.message", "安装位置"),
        new("zh-HK", "ui.text.installlocation.message", "安裝位置"),

        new("en-US", "ui.text.instructions.message", "Instructions"),
        new("ja-JP", "ui.text.instructions.message", "指示"),
        new("zh-CN", "ui.text.instructions.message", "指示"),
        new("zh-HK", "ui.text.instructions.message", "指示"),

        new("en-US", "ui.text.instructionscontainsspecialcharacter.invalid", "Instructions contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.instructionscontainsspecialcharacter.invalid", "指示に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.instructionscontainsspecialcharacter.invalid", "指示包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.instructionscontainsspecialcharacter.invalid", "指示包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.insufficientmemoryavailablepreflightrequ2f6e9a.message", "Insufficient memory available (preflight requires ~{megabytes} MiB), aborted to prevent memory overflow."),
        new("ja-JP", "ui.text.insufficientmemoryavailablepreflightrequ2f6e9a.message", "使用可能なメモリが不足しています（プレチェックには約{megabytes} MiBが必要です）。メモリオーバーフローを防ぐために中止されました。"),
        new("zh-CN", "ui.text.insufficientmemoryavailablepreflightrequ2f6e9a.message", "可用内存不足（预检需要约 {megabytes} MiB），已中止以防内存溢出。"),
        new("zh-HK", "ui.text.insufficientmemoryavailablepreflightrequ2f6e9a.message", "可用記憶體不足（預檢需要約 {megabytes} MiB），已中止以防記憶體溢出。"),

        new("en-US", "ui.text.insufficientmemoryoperationabortedpleaseb663a5.message", "Insufficient memory, operation aborted. Please close other programs and try again, or reduce the amount of accdb data before operating again."),
        new("ja-JP", "ui.text.insufficientmemoryoperationabortedpleaseb663a5.message", "メモリ不足のため、操作が中止されました。他のプログラムを閉じてからやり直すか、accdbのデータ量を減らしてから操作してください。"),
        new("zh-CN", "ui.text.insufficientmemoryoperationabortedpleaseb663a5.message", "内存不足，操作已中止。请关闭其他程序后重试，或减少 accdb 数据量后再操作。"),
        new("zh-HK", "ui.text.insufficientmemoryoperationabortedpleaseb663a5.message", "記憶體不足，操作已中止。請關閉其他程式後重試，或減少 accdb 資料量後再操作。"),

        new("en-US", "ui.text.insufficientnumberofrowsandcolumns.fragment", "Insufficient number of rows and columns."),
        new("ja-JP", "ui.text.insufficientnumberofrowsandcolumns.fragment", "行と列の数が不十分です。"),
        new("zh-CN", "ui.text.insufficientnumberofrowsandcolumns.fragment", " 行列数不足。"),
        new("zh-HK", "ui.text.insufficientnumberofrowsandcolumns.fragment", " 行列數不足。"),

        new("en-US", "ui.text.insufficientpermissions.message", "Insufficient permissions"),
        new("ja-JP", "ui.text.insufficientpermissions.message", "権限が不足しています"),
        new("zh-CN", "ui.text.insufficientpermissions.message", "权限不足"),
        new("zh-HK", "ui.text.insufficientpermissions.message", "權限不足"),

        new("en-US", "ui.text.interchangeability.message", "Interchangeability"),
        new("ja-JP", "ui.text.interchangeability.message", "互換性"),
        new("zh-CN", "ui.text.interchangeability.message", "互换性"),
        new("zh-HK", "ui.text.interchangeability.message", "互換性"),

        new("en-US", "ui.text.interchangeabilitycontainsspecialcha.invalid", "Interchangeability contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.interchangeabilitycontainsspecialcha.invalid", "互換性に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.interchangeabilitycontainsspecialcha.invalid", "互换性包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.interchangeabilitycontainsspecialcha.invalid", "互換性包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.interfacenotcaptured.message", "Interface not captured"),
        new("ja-JP", "ui.text.interfacenotcaptured.message", "画面がキャプチャされていません"),
        new("zh-CN", "ui.text.interfacenotcaptured.message", "界面未捕获"),
        new("zh-HK", "ui.text.interfacenotcaptured.message", "界面未捕獲"),

        new("en-US", "ui.text.internalproductionandwarehousing.message", "Internal production and warehousing"),
        new("ja-JP", "ui.text.internalproductionandwarehousing.message", "内製保管場所"),
        new("zh-CN", "ui.text.internalproductionandwarehousing.message", "内部生产仓储"),
        new("zh-HK", "ui.text.internalproductionandwarehousing.message", "內部生產倉儲"),

        new("en-US", "ui.text.internalproductionandwarehousingcont.invalid", "Internal production and warehousing contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.internalproductionandwarehousingcont.invalid", "内製保管場所に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.internalproductionandwarehousingcont.invalid", "内部生产仓储包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.internalproductionandwarehousingcont.invalid", "內部生產倉儲包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.intotal.message", "Total"),
        new("ja-JP", "ui.text.intotal.message", "合計"),
        new("zh-CN", "ui.text.intotal.message", "共有"),
        new("zh-HK", "ui.text.intotal.message", "共有"),

        new("en-US", "ui.text.invaliddatarootdirectoryerror.invalid", "Invalid data root directory: {Error}"),
        new("ja-JP", "ui.text.invaliddatarootdirectoryerror.invalid", "データルートディレクトリが無効です：{Error}"),
        new("zh-CN", "ui.text.invaliddatarootdirectoryerror.invalid", "数据根目录无效：{Error}"),
        new("zh-HK", "ui.text.invaliddatarootdirectoryerror.invalid", "資料根目錄無效：{Error}"),

        new("en-US", "ui.text.invaliddirectory.invalid", "Invalid directory:"),
        new("ja-JP", "ui.text.invaliddirectory.invalid", "ディレクトリが無効です："),
        new("zh-CN", "ui.text.invaliddirectory.invalid", "目录无效："),
        new("zh-HK", "ui.text.invaliddirectory.invalid", "目錄無效："),

        new("en-US", "ui.text.inventory.message", "Inventory"),
        new("ja-JP", "ui.text.inventory.message", "在庫"),
        new("zh-CN", "ui.text.inventory.message", "库存"),
        new("zh-HK", "ui.text.inventory.message", "庫存"),

        new("en-US", "ui.text.inventoryposition.message", "Inventory position"),
        new("ja-JP", "ui.text.inventoryposition.message", "保管場所"),
        new("zh-CN", "ui.text.inventoryposition.message", "库存仓位"),
        new("zh-HK", "ui.text.inventoryposition.message", "庫存倉位"),

        new("en-US", "ui.text.inventorypositioncontainsspecialchar.invalid", "Inventory position contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.inventorypositioncontainsspecialchar.invalid", "保管場所に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.inventorypositioncontainsspecialchar.invalid", "库存仓位包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.inventorypositioncontainsspecialchar.invalid", "庫存倉位包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.ip.invalid", "Created IP contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ip.invalid", "作成 IPに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ip.invalid", "创建 IP包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ip.invalid", "建立 IP包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.ip200.invalid", "Created IP cannot exceed 200 characters"),
        new("ja-JP", "ui.text.ip200.invalid", "作成 IPは200文字を超えることはできません"),
        new("zh-CN", "ui.text.ip200.invalid", "创建 IP长度不能超过200个字符"),
        new("zh-HK", "ui.text.ip200.invalid", "建立 IP長度不能超過200個字元"),

        new("en-US", "ui.text.isemptytherearenofilestoprocess.message", "Is empty, there are no files to process."),
        new("ja-JP", "ui.text.isemptytherearenofilestoprocess.message", "空です。処理する必要のあるファイルはありません。"),
        new("zh-CN", "ui.text.isemptytherearenofilestoprocess.message", "为空，没有文件需要处理。"),
        new("zh-HK", "ui.text.isemptytherearenofilestoprocess.message", "為空，沒有檔案需要處理。"),

        new("en-US", "ui.text.japanese.message", "Japanese"),
        new("ja-JP", "ui.text.japanese.message", "日本語"),
        new("zh-CN", "ui.text.japanese.message", "日语"),
        new("zh-HK", "ui.text.japanese.message", "日語"),

        new("en-US", "ui.text.jump.message", "Jump"),
        new("ja-JP", "ui.text.jump.message", "ジャンプ"),
        new("zh-CN", "ui.text.jump.message", "跳转"),
        new("zh-HK", "ui.text.jump.message", "跳轉"),

        new("en-US", "ui.text.jumptospecifiedpage.message", "Jump to specified page"),
        new("ja-JP", "ui.text.jumptospecifiedpage.message", "指定されたページにジャンプする"),
        new("zh-CN", "ui.text.jumptospecifiedpage.message", "跳转到指定页"),
        new("zh-HK", "ui.text.jumptospecifiedpage.message", "跳轉到指定頁"),

        new("en-US", "ui.text.keywords.message", "Keywords"),
        new("ja-JP", "ui.text.keywords.message", "キーワード"),
        new("zh-CN", "ui.text.keywords.message", "关键字"),
        new("zh-HK", "ui.text.keywords.message", "關鍵字"),

        new("en-US", "ui.text.labelreadpasswordfilefilenodenodepasswor4016cd.message", "{Label} Read password File={File} Node={Node} PasswordLoad={Status} Ciphertext length={CipherLen} Plaintext length={PlainLen}"),
        new("ja-JP", "ui.text.labelreadpasswordfilefilenodenodepasswor4016cd.message", "{Label} 読み取りパスワード ファイル={File} ノード={Node} PasswordLoad={Status} 暗号文長={CipherLen} 平文長={PlainLen}"),
        new("zh-CN", "ui.text.labelreadpasswordfilefilenodenodepasswor4016cd.message", "{Label} 读取密码 File={File} Node={Node} PasswordLoad={Status} 密文长度={CipherLen} 明文长度={PlainLen}"),
        new("zh-HK", "ui.text.labelreadpasswordfilefilenodenodepasswor4016cd.message", "{Label} 讀取密碼 File={File} Node={Node} PasswordLoad={Status} 密文長度={CipherLen} 明文長度={PlainLen}"),

        new("en-US", "ui.text.labelskipnotfoundfile.message", "{Label}Skip: Not found {File}"),
        new("ja-JP", "ui.text.labelskipnotfoundfile.message", "{Label}スキップ: 見つかりません {File}"),
        new("zh-CN", "ui.text.labelskipnotfoundfile.message", "{Label}跳过：未找到 {File}"),
        new("zh-HK", "ui.text.labelskipnotfoundfile.message", "{Label}跳過：未找到 {File}"),

        new("en-US", "ui.text.language.hint", "Localization language"),
        new("ja-JP", "ui.text.language.hint", "ローカライズ言語"),
        new("zh-CN", "ui.text.language.hint", "本地化语言"),
        new("zh-HK", "ui.text.language.hint", "本地化語言"),

        new("en-US", "ui.text.language.label", "Language"),
        new("ja-JP", "ui.text.language.label", "言語"),
        new("zh-CN", "ui.text.language.label", "语言"),
        new("zh-HK", "ui.text.language.label", "語言"),

        new("en-US", "ui.text.language.title", "Localization language"),
        new("ja-JP", "ui.text.language.title", "ローカライズ言語"),
        new("zh-CN", "ui.text.language.title", "本地化语言"),
        new("zh-HK", "ui.text.language.title", "本地化語言"),

        new("en-US", "ui.text.language2.message", "Language:"),
        new("ja-JP", "ui.text.language2.message", "言語："),
        new("zh-CN", "ui.text.language2.message", "语言："),
        new("zh-HK", "ui.text.language2.message", "語言："),

        new("en-US", "ui.text.languageandtranslation.hint", "Localization"),
        new("ja-JP", "ui.text.languageandtranslation.hint", "ローカライズ"),
        new("zh-CN", "ui.text.languageandtranslation.hint", "本地化"),
        new("zh-HK", "ui.text.languageandtranslation.hint", "本地化"),

        new("en-US", "ui.text.languageandtranslation.menu", "Localization"),
        new("ja-JP", "ui.text.languageandtranslation.menu", "ローカライズ"),
        new("zh-CN", "ui.text.languageandtranslation.menu", "本地化"),
        new("zh-HK", "ui.text.languageandtranslation.menu", "本地化"),

        new("en-US", "ui.text.languagecode.invalid", "Language code format is invalid."),
        new("ja-JP", "ui.text.languagecode.invalid", "言語コードの形式が正しくありません。"),
        new("zh-CN", "ui.text.languagecode.invalid", "语言代码格式不正确。"),
        new("zh-HK", "ui.text.languagecode.invalid", "語言代碼格式不正確。"),

        new("en-US", "ui.text.languagecode.label", "Language Code"),
        new("ja-JP", "ui.text.languagecode.label", "言語コード"),
        new("zh-CN", "ui.text.languagecode.label", "语言代码"),
        new("zh-HK", "ui.text.languagecode.label", "語言代碼"),

        new("en-US", "ui.text.languagecode.placeholder", "Language code"),
        new("ja-JP", "ui.text.languagecode.placeholder", "言語コード"),
        new("zh-CN", "ui.text.languagecode.placeholder", "语言代码"),
        new("zh-HK", "ui.text.languagecode.placeholder", "語言代碼"),

        new("en-US", "ui.text.languagecodeandnamecannotbeempty.required", "Language code and name cannot be empty."),
        new("ja-JP", "ui.text.languagecodeandnamecannotbeempty.required", "言語コードと名称は空にできません。"),
        new("zh-CN", "ui.text.languagecodeandnamecannotbeempty.required", "语言代码和名称不能为空。"),
        new("zh-HK", "ui.text.languagecodeandnamecannotbeempty.required", "語言代碼和名稱不能為空。"),

        new("en-US", "ui.text.languagecodeandtranslationkeycannotbeempty.required", "Language code and translation key cannot be empty."),
        new("ja-JP", "ui.text.languagecodeandtranslationkeycannotbeempty.required", "言語コードと翻訳キーは空にできません。"),
        new("zh-CN", "ui.text.languagecodeandtranslationkeycannotbeempty.required", "语言代码和翻译键不能为空。"),
        new("zh-HK", "ui.text.languagecodeandtranslationkeycannotbeempty.required", "語言代碼和翻譯鍵不能為空。"),

        new("en-US", "ui.text.languagecodecontainsspecialcharacter.invalid", "Language code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.languagecodecontainsspecialcharacter.invalid", "言語コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.languagecodecontainsspecialcharacter.invalid", "语言代码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.languagecodecontainsspecialcharacter.invalid", "語言代碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.languageicon.label", "Language Icon"),
        new("ja-JP", "ui.text.languageicon.label", "言語アイコン"),
        new("zh-CN", "ui.text.languageicon.label", "语言图标"),
        new("zh-HK", "ui.text.languageicon.label", "語言圖示"),

        new("en-US", "ui.text.languageiconcontainsspecialcharacter.invalid", "Language icon contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.languageiconcontainsspecialcharacter.invalid", "言語アイコンに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.languageiconcontainsspecialcharacter.invalid", "语言图标包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.languageiconcontainsspecialcharacter.invalid", "語言圖示包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.languageinformationtable.message", "Language information table"),
        new("ja-JP", "ui.text.languageinformationtable.message", "言語情報表"),
        new("zh-CN", "ui.text.languageinformationtable.message", "语言信息表"),
        new("zh-HK", "ui.text.languageinformationtable.message", "語言資訊表"),

        new("en-US", "ui.text.languagename.invalid", "Language name format is invalid."),
        new("ja-JP", "ui.text.languagename.invalid", "言語名の形式が正しくありません。"),
        new("zh-CN", "ui.text.languagename.invalid", "语言名称格式不正确。"),
        new("zh-HK", "ui.text.languagename.invalid", "語言名稱格式不正確。"),

        new("en-US", "ui.text.languagename.label", "Language name"),
        new("ja-JP", "ui.text.languagename.label", "言語名"),
        new("zh-CN", "ui.text.languagename.label", "语言名称"),
        new("zh-HK", "ui.text.languagename.label", "語言名稱"),

        new("en-US", "ui.text.languagenamecontainsspecialcharacter.invalid", "Language name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.languagenamecontainsspecialcharacter.invalid", "言語名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.languagenamecontainsspecialcharacter.invalid", "语言名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.languagenamecontainsspecialcharacter.invalid", "語言名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.languagenotavailable.message", "Language not available:"),
        new("ja-JP", "ui.text.languagenotavailable.message", "利用できない言語："),
        new("zh-CN", "ui.text.languagenotavailable.message", "语言不可用："),
        new("zh-HK", "ui.text.languagenotavailable.message", "語言不可用："),

        new("en-US", "ui.text.languagerecords.fragment", " language records."),
        new("ja-JP", "ui.text.languagerecords.fragment", " 件の言語。"),
        new("zh-CN", "ui.text.languagerecords.fragment", " 条语言。"),
        new("zh-HK", "ui.text.languagerecords.fragment", " 條語言。"),

        new("en-US", "ui.text.languagerecordsirreversible.fragment", " language records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.languagerecordsirreversible.fragment", " 件の言語を削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.languagerecordsirreversible.fragment", " 条语言？删除后不可恢复。"),
        new("zh-HK", "ui.text.languagerecordsirreversible.fragment", " 條語言？刪除後不可恢復。"),

        new("en-US", "ui.text.languagesloaded.success", "Languages loaded"),
        new("ja-JP", "ui.text.languagesloaded.success", "言語の読み込みが完了しました"),
        new("zh-CN", "ui.text.languagesloaded.success", "语言加载完成"),
        new("zh-HK", "ui.text.languagesloaded.success", "語言載入完成"),

        new("en-US", "ui.text.languagetableloadingfailedthissessionrem42c32c.error", "Language table loading failed, this session remains the default language en-US"),
        new("ja-JP", "ui.text.languagetableloadingfailedthissessionrem42c32c.error", "言語リストの読み込みに失敗しました。このセッションでは既定言語のen-USが維持されます。"),
        new("zh-CN", "ui.text.languagetableloadingfailedthissessionrem42c32c.error", "语言表加载失败，本次会话保持默认语言 en-US"),
        new("zh-HK", "ui.text.languagetableloadingfailedthissessionrem42c32c.error", "語言表載入失敗，本次會話保持預設語言 en-US"),

        new("en-US", "ui.text.languagetemplate.message", "Language template"),
        new("ja-JP", "ui.text.languagetemplate.message", "言語テンプレート"),
        new("zh-CN", "ui.text.languagetemplate.message", "语言模板"),
        new("zh-HK", "ui.text.languagetemplate.message", "語言模板"),

        new("en-US", "ui.text.lastpage.hint", "Last page"),
        new("ja-JP", "ui.text.lastpage.hint", "最終ページ"),
        new("zh-CN", "ui.text.lastpage.hint", "末页"),
        new("zh-HK", "ui.text.lastpage.hint", "末頁"),

        new("en-US", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "Keep the production line on the customer's takt."),
        new("ja-JP", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "生産ラインを顧客のタクトに合わせる。"),
        new("zh-CN", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "让产线，踩准客户的节拍。"),
        new("zh-HK", "ui.text.lettheproductionlinefollowthecustomersrhythm.label", "讓產線，踩準客戶的節拍。"),

        new("en-US", "ui.text.licensestatus.hint", "License status"),
        new("ja-JP", "ui.text.licensestatus.hint", "ライセンス状態"),
        new("zh-CN", "ui.text.licensestatus.hint", "许可状态"),
        new("zh-HK", "ui.text.licensestatus.hint", "許可狀態"),

        new("en-US", "ui.text.licensestatus.message", "License status"),
        new("ja-JP", "ui.text.licensestatus.message", "ライセンス状態"),
        new("zh-CN", "ui.text.licensestatus.message", "许可状态"),
        new("zh-HK", "ui.text.licensestatus.message", "許可狀態"),

        new("en-US", "ui.text.licensestatusauthorizedforlocalinstallatef139d.message", "License status: Authorized (for local installation and use)"),
        new("ja-JP", "ui.text.licensestatusauthorizedforlocalinstallatef139d.message", "ライセンス状態：ライセンス供与済み（本機にインストールして使用）"),
        new("zh-CN", "ui.text.licensestatusauthorizedforlocalinstallatef139d.message", "许可状态：已授权（本机安装使用）"),
        new("zh-HK", "ui.text.licensestatusauthorizedforlocalinstallatef139d.message", "許可狀態：已授權（本機安裝使用）"),

        new("en-US", "ui.text.licensetypeproprietarylicense.message", "License Type: Proprietary License"),
        new("ja-JP", "ui.text.licensetypeproprietarylicense.message", "ライセンスの種類：独占的ライセンス"),
        new("zh-CN", "ui.text.licensetypeproprietarylicense.message", "许可类型：专有许可"),
        new("zh-HK", "ui.text.licensetypeproprietarylicense.message", "許可類型：專有許可"),

        new("en-US", "ui.text.light.message", "Light"),
        new("ja-JP", "ui.text.light.message", "ライト"),
        new("zh-CN", "ui.text.light.message", "明亮"),
        new("zh-HK", "ui.text.light.message", "明亮"),

        new("en-US", "ui.text.linenumber.message", "Line #"),
        new("ja-JP", "ui.text.linenumber.message", "行番号"),
        new("zh-CN", "ui.text.linenumber.message", "行号"),
        new("zh-HK", "ui.text.linenumber.message", "行號"),

        new("en-US", "ui.text.loadedrolepermissions.message", "Loaded role menus:"),
        new("ja-JP", "ui.text.loadedrolepermissions.message", "ロールメニューが読み込まれました："),
        new("zh-CN", "ui.text.loadedrolepermissions.message", "已载入角色菜单："),
        new("zh-HK", "ui.text.loadedrolepermissions.message", "已載入角色選單："),

        new("en-US", "ui.text.loaddatabaseconfigfailed.error", "Failed to load database settings"),
        new("ja-JP", "ui.text.loaddatabaseconfigfailed.error", "データベース設定の読み込みに失敗しました"),
        new("zh-CN", "ui.text.loaddatabaseconfigfailed.error", "读取数据库配置失败"),
        new("zh-HK", "ui.text.loaddatabaseconfigfailed.error", "讀取資料庫設定失敗"),

        new("en-US", "ui.text.loading.status", "Loading"),
        new("ja-JP", "ui.text.loading.status", "読み込み中"),
        new("zh-CN", "ui.text.loading.status", "正在加载"),
        new("zh-HK", "ui.text.loading.status", "正在載入"),

        new("en-US", "ui.text.localname.label", "Local name"),
        new("ja-JP", "ui.text.localname.label", "ローカル名"),
        new("zh-CN", "ui.text.localname.label", "本地名称"),
        new("zh-HK", "ui.text.localname.label", "本地名稱"),

        new("en-US", "ui.text.localnamecontainsspecialcharacterspl.invalid", "Local name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.localnamecontainsspecialcharacterspl.invalid", "ローカル名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.localnamecontainsspecialcharacterspl.invalid", "本地名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.localnamecontainsspecialcharacterspl.invalid", "本地名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.localpassworderrormesaccdbmailxmldoesnot0458f6.error", "Local password error: MesAccdbMail.xml does not have PasswordEncrypted configured."),
        new("ja-JP", "ui.text.localpassworderrormesaccdbmailxmldoesnot0458f6.error", "ローカル パスワード エラー: MesAccdbMail.xml に PasswordEncrypted が構成されていません。"),
        new("zh-CN", "ui.text.localpassworderrormesaccdbmailxmldoesnot0458f6.error", "本地密码错误：MesAccdbMail.xml 未配置 PasswordEncrypted。"),
        new("zh-HK", "ui.text.localpassworderrormesaccdbmailxmldoesnot0458f6.error", "本地密碼錯誤：MesAccdbMail.xml 未設定 PasswordEncrypted。"),

        new("en-US", "ui.text.localpassworderrorpasswordencryptedisnot3effe8.error", "Local password error: PasswordEncrypted is not a valid DPAPI Base64."),
        new("ja-JP", "ui.text.localpassworderrorpasswordencryptedisnot3effe8.error", "ローカル パスワード エラー: PasswordEncrypted は有効な DPAPI Base64 ではありません。"),
        new("zh-CN", "ui.text.localpassworderrorpasswordencryptedisnot3effe8.error", "本地密码错误：PasswordEncrypted 不是合法 DPAPI Base64。"),
        new("zh-HK", "ui.text.localpassworderrorpasswordencryptedisnot3effe8.error", "本地密碼錯誤：PasswordEncrypted 不是合法 DPAPI Base64。"),

        new("en-US", "ui.text.log.label", "Log"),
        new("ja-JP", "ui.text.log.label", "ログ"),
        new("zh-CN", "ui.text.log.label", "日志"),
        new("zh-HK", "ui.text.log.label", "日誌"),

        new("en-US", "ui.text.logcontent.label", "Log content"),
        new("ja-JP", "ui.text.logcontent.label", "ログ内容"),
        new("zh-CN", "ui.text.logcontent.label", "日志内容"),
        new("zh-HK", "ui.text.logcontent.label", "日誌內容"),

        new("en-US", "ui.text.logfile.label", "Log file"),
        new("ja-JP", "ui.text.logfile.label", "ログファイル"),
        new("zh-CN", "ui.text.logfile.label", "日志文件"),
        new("zh-HK", "ui.text.logfile.label", "日誌檔案"),

        new("en-US", "ui.text.loginpagecanceled.message", "Login page canceled"),
        new("ja-JP", "ui.text.loginpagecanceled.message", "ログインページがキャンセルされました"),
        new("zh-CN", "ui.text.loginpagecanceled.message", "登录页取消"),
        new("zh-HK", "ui.text.loginpagecanceled.message", "登入頁取消"),

        new("en-US", "ui.text.loginpagelogin.message", "Login page login"),
        new("ja-JP", "ui.text.loginpagelogin.message", "ログインページへのログイン"),
        new("zh-CN", "ui.text.loginpagelogin.message", "登录页登录"),
        new("zh-HK", "ui.text.loginpagelogin.message", "登入頁登入"),

        new("en-US", "ui.text.loginpagesystemuser.message", "Login page system user"),
        new("ja-JP", "ui.text.loginpagesystemuser.message", "ログインページのシステムユーザー"),
        new("zh-CN", "ui.text.loginpagesystemuser.message", "登录页系统用户"),
        new("zh-HK", "ui.text.loginpagesystemuser.message", "登入頁系統用戶"),

        new("en-US", "ui.text.loginpageusername.message", "Login page user code"),
        new("ja-JP", "ui.text.loginpageusername.message", "ログインページのユーザーコード"),
        new("zh-CN", "ui.text.loginpageusername.message", "登录页用户编码"),
        new("zh-HK", "ui.text.loginpageusername.message", "登入頁用戶編碼"),

        new("en-US", "ui.text.loginpageusernameplaceholder.message", "Login page user code placeholder"),
        new("ja-JP", "ui.text.loginpageusernameplaceholder.message", "ログインページのユーザーコードのプレースホルダー"),
        new("zh-CN", "ui.text.loginpageusernameplaceholder.message", "登录页用户编码占位"),
        new("zh-HK", "ui.text.loginpageusernameplaceholder.message", "登入頁用戶編碼佔位"),

        new("en-US", "ui.text.loginpagewelcome.message", "Login page welcome"),
        new("ja-JP", "ui.text.loginpagewelcome.message", "ログインページへようこそ"),
        new("zh-CN", "ui.text.loginpagewelcome.message", "登录页欢迎"),
        new("zh-HK", "ui.text.loginpagewelcome.message", "登入頁歡迎"),

        new("en-US", "ui.text.logintaktbrandproductname.message", "Login — {TaktBrand.ProductName}"),
        new("ja-JP", "ui.text.logintaktbrandproductname.message", "ログイン — {TaktBrand.ProductName}"),
        new("zh-CN", "ui.text.logintaktbrandproductname.message", "登录 — {TaktBrand.ProductName}"),
        new("zh-HK", "ui.text.logintaktbrandproductname.message", "登入 — {TaktBrand.ProductName}"),

        new("en-US", "ui.text.loginwindowtitle.message", "Login window title"),
        new("ja-JP", "ui.text.loginwindowtitle.message", "ログインウィンドウのタイトル"),
        new("zh-CN", "ui.text.loginwindowtitle.message", "登录窗标题"),
        new("zh-HK", "ui.text.loginwindowtitle.message", "登入窗標題"),

        new("en-US", "ui.text.logkeyword.placeholder", "Log keyword"),
        new("ja-JP", "ui.text.logkeyword.placeholder", "ログキーワード"),
        new("zh-CN", "ui.text.logkeyword.placeholder", "日志关键字"),
        new("zh-HK", "ui.text.logkeyword.placeholder", "日誌關鍵字"),

        new("en-US", "ui.text.loglevel.label", "Log level"),
        new("ja-JP", "ui.text.loglevel.label", "ログレベル"),
        new("zh-CN", "ui.text.loglevel.label", "日志级别"),
        new("zh-HK", "ui.text.loglevel.label", "日誌級別"),

        new("en-US", "ui.text.loglevelcontainsspecialcharactersple.invalid", "Log level contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.loglevelcontainsspecialcharactersple.invalid", "ログレベルに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.loglevelcontainsspecialcharactersple.invalid", "日志级别包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.loglevelcontainsspecialcharactersple.invalid", "日誌級別包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.logsquerycompletedfilelogs.status", "System log query completed: file log "),
        new("ja-JP", "ui.text.logsquerycompletedfilelogs.status", "システムログ検索完了：ファイルログ "),
        new("zh-CN", "ui.text.logsquerycompletedfilelogs.status", "系统日志查询完成：文件日志 "),
        new("zh-HK", "ui.text.logsquerycompletedfilelogs.status", "系統日誌查詢完成：檔案日誌 "),

        new("en-US", "ui.text.logsquerycompletedoperationlogs.status", "Logs query completed：Operation logs "),
        new("ja-JP", "ui.text.logsquerycompletedoperationlogs.status", "システムログ検索完了：操作ログ"),
        new("zh-CN", "ui.text.logsquerycompletedoperationlogs.status", "系统日志查询完成：操作日志 "),
        new("zh-HK", "ui.text.logsquerycompletedoperationlogs.status", "系統日誌查詢完成：操作日誌 "),

        new("en-US", "ui.text.logsquerycompletedruntimelogs.status", "System log query completed: runtime log "),
        new("ja-JP", "ui.text.logsquerycompletedruntimelogs.status", "システムログ検索完了：実行ログ "),
        new("zh-CN", "ui.text.logsquerycompletedruntimelogs.status", "系统日志查询完成：运行日志 "),
        new("zh-HK", "ui.text.logsquerycompletedruntimelogs.status", "系統日誌查詢完成：運行日誌 "),

        new("en-US", "ui.text.logsqueryfailed.error", "Logs query failed："),
        new("ja-JP", "ui.text.logsqueryfailed.error", "システムログの検索に失敗しました："),
        new("zh-CN", "ui.text.logsqueryfailed.error", "系统日志查询失败："),
        new("zh-HK", "ui.text.logsqueryfailed.error", "系統日誌查詢失敗："),

        new("en-US", "ui.text.machinemodeldirection.message", "Machine model direction"),
        new("ja-JP", "ui.text.machinemodeldirection.message", "機械モデルの方向"),
        new("zh-CN", "ui.text.machinemodeldirection.message", "机种仕向"),
        new("zh-HK", "ui.text.machinemodeldirection.message", "機種仕向"),

        new("en-US", "ui.text.machinename.message", "Machine name"),
        new("ja-JP", "ui.text.machinename.message", "マシン名"),
        new("zh-CN", "ui.text.machinename.message", "机器名"),
        new("zh-HK", "ui.text.machinename.message", "機器名"),

        new("en-US", "ui.text.machinenamecontainsspecialcharacters.invalid", "Machine name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.machinenamecontainsspecialcharacters.invalid", "マシン名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.machinenamecontainsspecialcharacters.invalid", "机器名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.machinenamecontainsspecialcharacters.invalid", "機器名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.mainequipmentchange.message", "Primary engineering change"),
        new("ja-JP", "ui.text.mainequipmentchange.message", "主設計変更"),
        new("zh-CN", "ui.text.mainequipmentchange.message", "主设变"),
        new("zh-HK", "ui.text.mainequipmentchange.message", "主設變"),

        new("en-US", "ui.text.mainmaterial.message", "Main material"),
        new("ja-JP", "ui.text.mainmaterial.message", "主品目"),
        new("zh-CN", "ui.text.mainmaterial.message", "主物料"),
        new("zh-HK", "ui.text.mainmaterial.message", "主物料"),

        new("en-US", "ui.text.mainmaterialcontainsspecialcharacter.invalid", "Main material contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.mainmaterialcontainsspecialcharacter.invalid", "主品目に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.mainmaterialcontainsspecialcharacter.invalid", "主物料包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.mainmaterialcontainsspecialcharacter.invalid", "主物料包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.mainreasonforchange.message", "Main reason for change"),
        new("ja-JP", "ui.text.mainreasonforchange.message", "主変更理由"),
        new("zh-CN", "ui.text.mainreasonforchange.message", "主变更理由"),
        new("zh-HK", "ui.text.mainreasonforchange.message", "主變更理由"),

        new("en-US", "ui.text.mainreasonforchangecontainsspecialch.invalid", "Main reason for change contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.mainreasonforchangecontainsspecialch.invalid", "主変更理由に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.mainreasonforchangecontainsspecialch.invalid", "主变更理由包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.mainreasonforchangecontainsspecialch.invalid", "主變更理由包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.manual.title", "Guide"),
        new("ja-JP", "ui.text.manual.title", "マニュアル"),
        new("zh-CN", "ui.text.manual.title", "手册"),
        new("zh-HK", "ui.text.manual.title", "手冊"),

        new("en-US", "ui.text.manualcompression.message", "Manual compression"),
        new("ja-JP", "ui.text.manualcompression.message", "手動圧縮"),
        new("zh-CN", "ui.text.manualcompression.message", "手工压缩"),
        new("zh-HK", "ui.text.manualcompression.message", "手工壓縮"),

        new("en-US", "ui.text.manualcompressionbeginsmonth.message", "Manual compression begins. month"),
        new("ja-JP", "ui.text.manualcompressionbeginsmonth.message", "手動圧縮を開始します。月"),
        new("zh-CN", "ui.text.manualcompressionbeginsmonth.message", "手工压缩开始。月份 "),
        new("zh-HK", "ui.text.manualcompressionbeginsmonth.message", "手工壓縮開始。月份 "),

        new("en-US", "ui.text.manualcompressioncompletednoloosefilesthismonth.success", "Manual compression completed: no loose files this month."),
        new("ja-JP", "ui.text.manualcompressioncompletednoloosefilesthismonth.success", "手動圧縮完了：今月は散在ファイルがありません。"),
        new("zh-CN", "ui.text.manualcompressioncompletednoloosefilesthismonth.success", "手工压缩完成：该月无散文件。"),
        new("zh-HK", "ui.text.manualcompressioncompletednoloosefilesthismonth.success", "手工壓縮完成：該月無散檔案。"),

        new("en-US", "ui.text.manualcompressioninprogress.message", "Manual compression in progress…"),
        new("ja-JP", "ui.text.manualcompressioninprogress.message", "手動圧縮中…"),
        new("zh-CN", "ui.text.manualcompressioninprogress.message", "手工压缩中…"),
        new("zh-HK", "ui.text.manualcompressioninprogress.message", "手工壓縮中…"),

        new("en-US", "ui.text.manualcompressionofmonthsisinvalid.invalid", "Manual compression of months is invalid:"),
        new("ja-JP", "ui.text.manualcompressionofmonthsisinvalid.invalid", "手動圧縮の月が無効です："),
        new("zh-CN", "ui.text.manualcompressionofmonthsisinvalid.invalid", "手工压缩月份无效："),
        new("zh-HK", "ui.text.manualcompressionofmonthsisinvalid.invalid", "手工壓縮月份無效："),

        new("en-US", "ui.text.manualcompressionstartsmonth.message", "Manual compression starts: month"),
        new("ja-JP", "ui.text.manualcompressionstartsmonth.message", "手動圧縮開始：月"),
        new("zh-CN", "ui.text.manualcompressionstartsmonth.message", "手工压缩开始：月份 "),
        new("zh-HK", "ui.text.manualcompressionstartsmonth.message", "手工壓縮開始：月份 "),

        new("en-US", "ui.text.manualdownloadandupload.message", "Manual download and upload..."),
        new("ja-JP", "ui.text.manualdownloadandupload.message", "手動ダウンロードのアップロード中…"),
        new("zh-CN", "ui.text.manualdownloadandupload.message", "手工下载上传中…"),
        new("zh-HK", "ui.text.manualdownloadandupload.message", "手工下載上傳中…"),

        new("en-US", "ui.text.manualexecution.message", "Manual execution"),
        new("ja-JP", "ui.text.manualexecution.message", "手動実行"),
        new("zh-CN", "ui.text.manualexecution.message", "手工执行"),
        new("zh-HK", "ui.text.manualexecution.message", "手工執行"),

        new("en-US", "ui.text.manualexecutionbegins.message", "Manual execution begins."),
        new("ja-JP", "ui.text.manualexecutionbegins.message", "手動実行を開始します。"),
        new("zh-CN", "ui.text.manualexecutionbegins.message", "手工执行开始。"),
        new("zh-HK", "ui.text.manualexecutionbegins.message", "手工執行開始。"),

        new("en-US", "ui.text.manuallycompressonce.hint", "Manually compress once"),
        new("ja-JP", "ui.text.manuallycompressonce.hint", "手動圧縮を1回実行"),
        new("zh-CN", "ui.text.manuallycompressonce.hint", "手工压缩一次"),
        new("zh-HK", "ui.text.manuallycompressonce.hint", "手工壓縮一次"),

        new("en-US", "ui.text.manufacturer.message", "Manufacturer"),
        new("ja-JP", "ui.text.manufacturer.message", "メーカー"),
        new("zh-CN", "ui.text.manufacturer.message", "制造商"),
        new("zh-HK", "ui.text.manufacturer.message", "製造商"),

        new("en-US", "ui.text.manufacturercontainsspecialcharacter.invalid", "Manufacturer contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.manufacturercontainsspecialcharacter.invalid", "メーカーに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.manufacturercontainsspecialcharacter.invalid", "制造商包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.manufacturercontainsspecialcharacter.invalid", "製造商包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.manufacturermaterial.message", "Manufacturer Material"),
        new("ja-JP", "ui.text.manufacturermaterial.message", "メーカー品目"),
        new("zh-CN", "ui.text.manufacturermaterial.message", "制造商物料"),
        new("zh-HK", "ui.text.manufacturermaterial.message", "製造商物料"),

        new("en-US", "ui.text.manufacturermaterialcontainsspecialc.invalid", "Manufacturer Material contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.manufacturermaterialcontainsspecialc.invalid", "メーカー品目に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.manufacturermaterialcontainsspecialc.invalid", "制造商物料包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.manufacturermaterialcontainsspecialc.invalid", "製造商物料包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.mastertable.label", "Main table"),
        new("ja-JP", "ui.text.mastertable.label", "メインテーブル"),
        new("zh-CN", "ui.text.mastertable.label", "主表"),
        new("zh-HK", "ui.text.mastertable.label", "主表"),

        new("en-US", "ui.text.match.message", "Match"),
        new("ja-JP", "ui.text.match.message", "一致"),
        new("zh-CN", "ui.text.match.message", "匹配"),
        new("zh-HK", "ui.text.match.message", "匹配"),

        new("en-US", "ui.text.matchaceprocessbitsbitaceprovider.message", "Match {ace.ProcessBits} bit {ace.Provider}"),
        new("ja-JP", "ui.text.matchaceprocessbitsbitaceprovider.message", "{ace.ProcessBits}ビットの{ace.Provider}に一致"),
        new("zh-CN", "ui.text.matchaceprocessbitsbitaceprovider.message", "匹配  {ace.ProcessBits} 位  {ace.Provider}"),
        new("zh-HK", "ui.text.matchaceprocessbitsbitaceprovider.message", "匹配  {ace.ProcessBits} 位  {ace.Provider}"),

        new("en-US", "ui.text.material.message", "Material"),
        new("ja-JP", "ui.text.material.message", "品目"),
        new("zh-CN", "ui.text.material.message", "物料"),
        new("zh-HK", "ui.text.material.message", "物料"),

        new("en-US", "ui.text.materialcode.message", "Material code"),
        new("ja-JP", "ui.text.materialcode.message", "品目コード"),
        new("zh-CN", "ui.text.materialcode.message", "物料编码"),
        new("zh-HK", "ui.text.materialcode.message", "物料編碼"),

        new("en-US", "ui.text.materialcodecontainsspecialcharacter.invalid", "Material code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.materialcodecontainsspecialcharacter.invalid", "品目コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.materialcodecontainsspecialcharacter.invalid", "物料编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.materialcodecontainsspecialcharacter.invalid", "物料編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.materialcontainsspecialcharactersple.invalid", "Material contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.materialcontainsspecialcharactersple.invalid", "品目に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.materialcontainsspecialcharactersple.invalid", "物料包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.materialcontainsspecialcharactersple.invalid", "物料包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.materialdescription.message", "Material description"),
        new("ja-JP", "ui.text.materialdescription.message", "品目テキスト"),
        new("zh-CN", "ui.text.materialdescription.message", "物料描述"),
        new("zh-HK", "ui.text.materialdescription.message", "物料描述"),

        new("en-US", "ui.text.materialdescriptioncontainsspecialch.invalid", "Material description contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.materialdescriptioncontainsspecialch.invalid", "品目テキストに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.materialdescriptioncontainsspecialch.invalid", "物料描述包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.materialdescriptioncontainsspecialch.invalid", "物料描述包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.materialgroup.message", "Material group"),
        new("ja-JP", "ui.text.materialgroup.message", "品目グループ"),
        new("zh-CN", "ui.text.materialgroup.message", "物料组"),
        new("zh-HK", "ui.text.materialgroup.message", "物料組"),

        new("en-US", "ui.text.materialgroupcontainsspecialcharacte.invalid", "Material group contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.materialgroupcontainsspecialcharacte.invalid", "品目グループに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.materialgroupcontainsspecialcharacte.invalid", "物料组包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.materialgroupcontainsspecialcharacte.invalid", "物料組包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.materialtype.message", "Material type"),
        new("ja-JP", "ui.text.materialtype.message", "品目タイプ"),
        new("zh-CN", "ui.text.materialtype.message", "物料类型"),
        new("zh-HK", "ui.text.materialtype.message", "物料類型"),

        new("en-US", "ui.text.materialtypecontainsspecialcharacter.invalid", "Material type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.materialtypecontainsspecialcharacter.invalid", "品目タイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.materialtypecontainsspecialcharacter.invalid", "物料类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.materialtypecontainsspecialcharacter.invalid", "物料類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.memorymodule.label", "Memory module "),
        new("ja-JP", "ui.text.memorymodule.label", "メモリモジュール "),
        new("zh-CN", "ui.text.memorymodule.label", "内存条 "),
        new("zh-HK", "ui.text.memorymodule.label", "記憶體條 "),

        new("en-US", "ui.text.memoryusage.label", "Memory usage"),
        new("ja-JP", "ui.text.memoryusage.label", "メモリ使用率"),
        new("zh-CN", "ui.text.memoryusage.label", "内存使用率"),
        new("zh-HK", "ui.text.memoryusage.label", "記憶體使用率"),

        new("en-US", "ui.text.menu.message", "Menu"),
        new("ja-JP", "ui.text.menu.message", "メニュー"),
        new("zh-CN", "ui.text.menu.message", "菜单"),
        new("zh-HK", "ui.text.menu.message", "選單"),

        new("en-US", "ui.text.menuftpserver.message", "Menu-FTP Server"),
        new("ja-JP", "ui.text.menuftpserver.message", "メニュー-FTPサーバー"),
        new("zh-CN", "ui.text.menuftpserver.message", "菜单-FTP服务器"),
        new("zh-HK", "ui.text.menuftpserver.message", "選單-FTP伺服器"),

        new("en-US", "ui.text.menupermissionmanagement.message", "Menu-Identity"),
        new("ja-JP", "ui.text.menupermissionmanagement.message", "メニュー-ユーザー認証"),
        new("zh-CN", "ui.text.menupermissionmanagement.message", "菜单-身份认证"),
        new("zh-HK", "ui.text.menupermissionmanagement.message", "選單-身份認證"),

        new("en-US", "ui.text.menuscheduledtasks.message", "Menu - Schedule"),
        new("ja-JP", "ui.text.menuscheduledtasks.message", "メニュー - スケジュールされたタスク"),
        new("zh-CN", "ui.text.menuscheduledtasks.message", "菜单-定时任务"),
        new("zh-HK", "ui.text.menuscheduledtasks.message", "選單-定時任務"),

        new("en-US", "ui.text.menusystemhelp.message", "Menu-Help"),
        new("ja-JP", "ui.text.menusystemhelp.message", "メニュー-ヘルプ"),
        new("zh-CN", "ui.text.menusystemhelp.message", "菜单-系统帮助"),
        new("zh-HK", "ui.text.menusystemhelp.message", "選單-系統幫助"),

        new("en-US", "ui.text.menusysteminformation.message", "Menu-System Information"),
        new("ja-JP", "ui.text.menusysteminformation.message", "システム情報"),
        new("zh-CN", "ui.text.menusysteminformation.message", "菜单-系统信息"),
        new("zh-HK", "ui.text.menusysteminformation.message", "選單-系統資訊"),

        new("en-US", "ui.text.menusystemlog.message", "Menu-Logs"),
        new("ja-JP", "ui.text.menusystemlog.message", "メニュー-ログ"),
        new("zh-CN", "ui.text.menusystemlog.message", "菜单-系统日志"),
        new("zh-HK", "ui.text.menusystemlog.message", "選單-系統日誌"),

        new("en-US", "ui.text.menusystemparameters.message", "Menu-System parameters"),
        new("ja-JP", "ui.text.menusystemparameters.message", "システムパラメータ"),
        new("zh-CN", "ui.text.menusystemparameters.message", "菜单-系统参数"),
        new("zh-HK", "ui.text.menusystemparameters.message", "選單-系統參數"),

        new("en-US", "ui.text.menusystemsettings.message", "Menu-Settings"),
        new("ja-JP", "ui.text.menusystemsettings.message", "メニュー-設定"),
        new("zh-CN", "ui.text.menusystemsettings.message", "菜单-系统设置"),
        new("zh-HK", "ui.text.menusystemsettings.message", "選單-系統設定"),

        new("en-US", "ui.text.menuworkingdirectory.message", "Menu-Working Directory"),
        new("ja-JP", "ui.text.menuworkingdirectory.message", "メニュー-作業ディレクトリ"),
        new("zh-CN", "ui.text.menuworkingdirectory.message", "菜单-工作目录"),
        new("zh-HK", "ui.text.menuworkingdirectory.message", "選單-工作目錄"),

        new("en-US", "ui.text.message.fragment", "Message ="),
        new("ja-JP", "ui.text.message.fragment", "メッセージ ="),
        new("zh-CN", "ui.text.message.fragment", " 消息="),
        new("zh-HK", "ui.text.message.fragment", " 消息="),

        new("en-US", "ui.text.messagedialogshowsfailuretitle.error", "Message dialog shows failure: {Title}"),
        new("ja-JP", "ui.text.messagedialogshowsfailuretitle.error", "メッセージダイアログの表示に失敗しました：{Title}"),
        new("zh-CN", "ui.text.messagedialogshowsfailuretitle.error", "消息对话框显示失败：{Title}"),
        new("zh-HK", "ui.text.messagedialogshowsfailuretitle.error", "消息對話框顯示失敗：{Title}"),

        new("en-US", "ui.text.messagelistlist.message", "{Message} list=[{List}]"),
        new("ja-JP", "ui.text.messagelistlist.message", "{Message} リスト=[{List}]"),
        new("zh-CN", "ui.text.messagelistlist.message", "{Message} 清单=[{List}]"),
        new("zh-HK", "ui.text.messagelistlist.message", "{Message} 清單=[{List}]"),

        new("en-US", "ui.text.microsoftaceoledbisnotinstalledonthismac057b1d.message", "Microsoft.ACE.OLEDB.16.0/15.0/12.0 is not installed on this machine and accdb cannot be opened. Please install Access or Access Database Engine that matches the program's number of bits."),
        new("ja-JP", "ui.text.microsoftaceoledbisnotinstalledonthismac057b1d.message", "このマシンには Microsoft.ACE.OLEDB.16.0/15.0/12.0 がインストールされていないため、accdb を開くことができません。プログラムのビット数に一致する Access または Access データベース エンジンをインストールしてください。"),
        new("zh-CN", "ui.text.microsoftaceoledbisnotinstalledonthismac057b1d.message", "本机未安装 Microsoft.ACE.OLEDB.16.0 / 15.0 / 12.0，无法打开 accdb。请安装与程序位数一致的 Access 或 Access Database Engine。"),
        new("zh-HK", "ui.text.microsoftaceoledbisnotinstalledonthismac057b1d.message", "本機未安裝 Microsoft.ACE.OLEDB.16.0 / 15.0 / 12.0，無法開啟 accdb。請安裝與程式位數一致的 Access 或 Access Database Engine。"),

        new("en-US", "ui.text.microsoftaceoledbmatchingstatusprogrampr708271.message", "Microsoft.ACE.OLEDB match: process {processBits}-bit; ACE 64-bit={ace64}; ACE 32-bit={ace32}; result={result}; Provider={provider}. Runtime probes 16.0 / 15.0 / 12.0."),
        new("ja-JP", "ui.text.microsoftaceoledbmatchingstatusprogrampr708271.message", "Microsoft.ACE.OLEDB 照合状況：プロセス {processBits} ビット、ACE 64 ビット={ace64}、ACE 32 ビット={ace32}、結果={result}、Provider={provider}。実行時は 16.0 / 15.0 / 12.0 を検出します。"),
        new("zh-CN", "ui.text.microsoftaceoledbmatchingstatusprogrampr708271.message", "Microsoft.ACE.OLEDB 匹配状况：程序 {processBits} 位；ACE 64 位={ace64}；ACE 32 位={ace32}；结果={result}；Provider={provider}。运行时按 16.0 / 15.0 / 12.0 探测。"),
        new("zh-HK", "ui.text.microsoftaceoledbmatchingstatusprogrampr708271.message", "Microsoft.ACE.OLEDB 匹配狀況：程式 {processBits} 位；ACE 64 位={ace64}；ACE 32 位={ace32}；結果={result}；Provider={provider}。運行時按 16.0 / 15.0 / 12.0 探測。"),

        new("en-US", "ui.text.milliseconds.fragment", "Milliseconds."),
        new("ja-JP", "ui.text.milliseconds.fragment", "ミリ秒。"),
        new("zh-CN", "ui.text.milliseconds.fragment", " 毫秒。"),
        new("zh-HK", "ui.text.milliseconds.fragment", " 毫秒。"),

        new("en-US", "ui.text.millisecondstaken.message", "Elapsed milliseconds"),
        new("ja-JP", "ui.text.millisecondstaken.message", "所要時間（ミリ秒）"),
        new("zh-CN", "ui.text.millisecondstaken.message", "耗时毫秒"),
        new("zh-HK", "ui.text.millisecondstaken.message", "耗時毫秒"),

        new("en-US", "ui.text.minutestotryagain.fragment", "Minutes to try again."),
        new("ja-JP", "ui.text.minutestotryagain.fragment", "再試行するには数分かかります。"),
        new("zh-CN", "ui.text.minutestotryagain.fragment", " 分钟重试。"),
        new("zh-HK", "ui.text.minutestotryagain.fragment", " 分鐘重試。"),

        new("en-US", "ui.text.mismatchprogramaceprocessbitsbitacebitaceace64.message", "Mismatch  process {processBits}-bit  ACE 64-bit {ace64}  ACE 32-bit {ace32}"),
        new("ja-JP", "ui.text.mismatchprogramaceprocessbitsbitacebitaceace64.message", "不一致  プロセス {processBits} ビット  ACE 64 ビット {ace64}  ACE 32 ビット {ace32}"),
        new("zh-CN", "ui.text.mismatchprogramaceprocessbitsbitacebitaceace64.message", "不匹配  程序 {processBits} 位  ACE 64 位 {ace64}  ACE 32 位 {ace32}"),
        new("zh-HK", "ui.text.mismatchprogramaceprocessbitsbitacebitaceace64.message", "不匹配  程式 {processBits} 位  ACE 64 位 {ace64}  ACE 32 位 {ace32}"),

        new("en-US", "ui.text.missingconnectionstringconfigurationconn1b62b0.message", "Missing connection string configuration ConnectionStrings:"),
        new("ja-JP", "ui.text.missingconnectionstringconfigurationconn1b62b0.message", "接続文字列の設定ConnectionStringsがありません："),
        new("zh-CN", "ui.text.missingconnectionstringconfigurationconn1b62b0.message", "缺少连接串配置 ConnectionStrings:"),
        new("zh-HK", "ui.text.missingconnectionstringconfigurationconn1b62b0.message", "缺少連線串設定 ConnectionStrings:"),

        new("en-US", "ui.text.missingfilenotificationemailsareskippedr8ccc01.message", "Missing file notification emails are skipped: /Root/Upload of MesAccdbMail.xml is not fully configured"),
        new("ja-JP", "ui.text.missingfilenotificationemailsareskippedr8ccc01.message", "ファイル不足通知メールをスキップ：MesAccdbMail.xmlの/Root/Uploadが完全に構成されていません"),
        new("zh-CN", "ui.text.missingfilenotificationemailsareskippedr8ccc01.message", "缺文件通知邮件跳过：MesAccdbMail.xml 的 /Root/Upload 未配置完整"),
        new("zh-HK", "ui.text.missingfilenotificationemailsareskippedr8ccc01.message", "缺檔案通知郵件跳過：MesAccdbMail.xml 的 /Root/Upload 未設定完整"),

        new("en-US", "ui.text.model.message", "Model"),
        new("ja-JP", "ui.text.model.message", "機種"),
        new("zh-CN", "ui.text.model.message", "机种"),
        new("zh-HK", "ui.text.model.message", "機種"),

        new("en-US", "ui.text.modelcontainsspecialcharactersplease.invalid", "Model contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.modelcontainsspecialcharactersplease.invalid", "機種に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.modelcontainsspecialcharactersplease.invalid", "机种包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.modelcontainsspecialcharactersplease.invalid", "機種包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.modificationdate.message", "Modification date"),
        new("ja-JP", "ui.text.modificationdate.message", "変更日"),
        new("zh-CN", "ui.text.modificationdate.message", "修改日期"),
        new("zh-HK", "ui.text.modificationdate.message", "修改日期"),

        new("en-US", "ui.text.modify.message", "Modify"),
        new("ja-JP", "ui.text.modify.message", "変更"),
        new("zh-CN", "ui.text.modify.message", "修改"),
        new("zh-HK", "ui.text.modify.message", "修改"),

        new("en-US", "ui.text.module.label", "Module"),
        new("ja-JP", "ui.text.module.label", "モジュール"),
        new("zh-CN", "ui.text.module.label", "模块"),
        new("zh-HK", "ui.text.module.label", "模組"),

        new("en-US", "ui.text.modulecontainsspecialcharacterspleas.invalid", "Module contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.modulecontainsspecialcharacterspleas.invalid", "モジュールに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.modulecontainsspecialcharacterspleas.invalid", "模块包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.modulecontainsspecialcharacterspleas.invalid", "模組包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.moldmodificationcost.message", "Mold modification cost"),
        new("ja-JP", "ui.text.moldmodificationcost.message", "金型改修費用"),
        new("zh-CN", "ui.text.moldmodificationcost.message", "模具改修费用"),
        new("zh-HK", "ui.text.moldmodificationcost.message", "模具改修費用"),

        new("en-US", "ui.text.moldmodificationcostcontainsspecialc.invalid", "Mold modification cost contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.moldmodificationcostcontainsspecialc.invalid", "金型改修費用に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.moldmodificationcostcontainsspecialc.invalid", "模具改修费用包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.moldmodificationcostcontainsspecialc.invalid", "模具改修費用包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.monday.message", "Monday"),
        new("ja-JP", "ui.text.monday.message", "月曜日"),
        new("zh-CN", "ui.text.monday.message", "星期一"),
        new("zh-HK", "ui.text.monday.message", "星期一"),

        new("en-US", "ui.text.monitor.label", "Monitor "),
        new("ja-JP", "ui.text.monitor.label", "モニター "),
        new("zh-CN", "ui.text.monitor.label", "显示器 "),
        new("zh-HK", "ui.text.monitor.label", "顯示器 "),

        new("en-US", "ui.text.month.message", "Month"),
        new("ja-JP", "ui.text.month.message", "月"),
        new("zh-CN", "ui.text.month.message", "月"),
        new("zh-HK", "ui.text.month.message", "月"),

        new("en-US", "ui.text.monthly.message", "Monthly"),
        new("ja-JP", "ui.text.monthly.message", "毎月"),
        new("zh-CN", "ui.text.monthly.message", "每月"),
        new("zh-HK", "ui.text.monthly.message", "每月"),

        new("en-US", "ui.text.monthlytaskdatesmustbefromto.message", "Monthly task dates must be from 1 to 31."),
        new("ja-JP", "ui.text.monthlytaskdatesmustbefromto.message", "毎月のタスクの日付は1から31でなければなりません。"),
        new("zh-CN", "ui.text.monthlytaskdatesmustbefromto.message", "每月任务的日期必须是 1 到 31。"),
        new("zh-HK", "ui.text.monthlytaskdatesmustbefromto.message", "每月任務的日期必須是 1 到 31。"),

        new("en-US", "ui.text.moq.message", "MOQ"),
        new("ja-JP", "ui.text.moq.message", "最小注文数量"),
        new("zh-CN", "ui.text.moq.message", "最小起订量"),
        new("zh-HK", "ui.text.moq.message", "最小起訂量"),

        new("en-US", "ui.text.movedtobackupdirectory.fragment", "Moved to backup directory."),
        new("ja-JP", "ui.text.movedtobackupdirectory.fragment", "バックアップディレクトリに移動しました。"),
        new("zh-CN", "ui.text.movedtobackupdirectory.fragment", " 已移到备份目录。"),
        new("zh-HK", "ui.text.movedtobackupdirectory.fragment", " 已移到備份目錄。"),

        new("en-US", "ui.text.movingprice.message", "Moving price"),
        new("ja-JP", "ui.text.movingprice.message", "移動平均価格"),
        new("zh-CN", "ui.text.movingprice.message", "移动价格"),
        new("zh-HK", "ui.text.movingprice.message", "移動價格"),

        new("en-US", "ui.text.n0.message", "Sort order cannot be less than 0"),
        new("ja-JP", "ui.text.n0.message", "並び順は 0 未満にできません"),
        new("zh-CN", "ui.text.n0.message", "排序号不能小于 0"),
        new("zh-HK", "ui.text.n0.message", "排序號不能小於 0"),

        new("en-US", "ui.text.n01.invalid", "Operation status must be 0 or 1"),
        new("ja-JP", "ui.text.n01.invalid", "操作状態は 0 または 1 のみです"),
        new("zh-CN", "ui.text.n01.invalid", "操作状态只能是 0 或 1"),
        new("zh-HK", "ui.text.n01.invalid", "操作狀態只能是 0 或 1"),

        new("en-US", "ui.text.n012.invalid", "Is default must be 0 or 1"),
        new("ja-JP", "ui.text.n012.invalid", "既定かどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n012.invalid", "是否默认只能是 0 或 1"),
        new("zh-HK", "ui.text.n012.invalid", "是否預設只能是 0 或 1"),

        new("en-US", "ui.text.n013.invalid", "Is built-in must be 0 or 1"),
        new("ja-JP", "ui.text.n013.invalid", "組み込みかどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n013.invalid", "是否内置只能是 0 或 1"),
        new("zh-HK", "ui.text.n013.invalid", "是否內置只能是 0 或 1"),

        new("en-US", "ui.text.n014.invalid", "Is enabled must be 0 or 1"),
        new("ja-JP", "ui.text.n014.invalid", "有効かどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n014.invalid", "是否启用只能是 0 或 1"),
        new("zh-HK", "ui.text.n014.invalid", "是否啟用只能是 0 或 1"),

        new("en-US", "ui.text.n015.invalid", "Is granted must be 0 or 1"),
        new("ja-JP", "ui.text.n015.invalid", "付与済みかどうかは 0 または 1 のみです"),
        new("zh-CN", "ui.text.n015.invalid", "是否授予只能是 0 或 1"),
        new("zh-HK", "ui.text.n015.invalid", "是否授予只能是 0 或 1"),

        new("en-US", "ui.text.n1.invalid", "Procurement type cannot exceed 1 character"),
        new("ja-JP", "ui.text.n1.invalid", "購買タイプは1文字を超えることはできません"),
        new("zh-CN", "ui.text.n1.invalid", "采购类型长度不能超过1个字符"),
        new("zh-HK", "ui.text.n1.invalid", "採購類型長度不能超過1個字元"),

        new("en-US", "ui.text.n10.invalid", "Variance code cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n10.invalid", "差異コードは10文字を超えることはできません"),
        new("zh-CN", "ui.text.n10.invalid", "差异码长度不能超过10个字符"),
        new("zh-HK", "ui.text.n10.invalid", "差異碼長度不能超過10個字元"),

        new("en-US", "ui.text.n100.invalid", "Machine name cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n100.invalid", "マシン名は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n100.invalid", "机器名长度不能超过100个字符"),
        new("zh-HK", "ui.text.n100.invalid", "機器名長度不能超過100個字元"),

        new("en-US", "ui.text.n1002.invalid", "Batch cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1002.invalid", "ロットは100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1002.invalid", "批次长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1002.invalid", "批次長度不能超過100個字元"),

        new("en-US", "ui.text.n1003.invalid", "Menu name cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1003.invalid", "メニュー名は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1003.invalid", "菜单名称长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1003.invalid", "選單名稱長度不能超過100個字元"),

        new("en-US", "ui.text.n1004.invalid", "Display name cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1004.invalid", "表示名は100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1004.invalid", "显示名称长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1004.invalid", "顯示名稱長度不能超過100個字元"),

        new("en-US", "ui.text.n1005.invalid", "User code cannot exceed 100 characters"),
        new("ja-JP", "ui.text.n1005.invalid", "ユーザーコードは100文字を超えることはできません"),
        new("zh-CN", "ui.text.n1005.invalid", "用户编码长度不能超过100个字符"),
        new("zh-HK", "ui.text.n1005.invalid", "用戶編碼長度不能超過100個字元"),

        new("en-US", "ui.text.n102.invalid", "Work order cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n102.invalid", "作業指図は10文字を超えることはできません"),
        new("zh-CN", "ui.text.n102.invalid", "工单长度不能超过10个字符"),
        new("zh-HK", "ui.text.n102.invalid", "工單長度不能超過10個字元"),

        new("en-US", "ui.text.n103.invalid", "Work center cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n103.invalid", "作業区は10文字を超えることはできません"),
        new("zh-CN", "ui.text.n103.invalid", "工作中心长度不能超过10个字符"),
        new("zh-HK", "ui.text.n103.invalid", "工作中心長度不能超過10個字元"),

        new("en-US", "ui.text.n104.invalid", "Technical notice cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n104.invalid", "技連書は10文字を超えることはできません"),
        new("zh-CN", "ui.text.n104.invalid", "技联书长度不能超过10个字符"),
        new("zh-HK", "ui.text.n104.invalid", "技聯書長度不能超過10個字元"),

        new("en-US", "ui.text.n105.invalid", "Log level cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n105.invalid", "ログレベルは10文字を超えることはできません"),
        new("zh-CN", "ui.text.n105.invalid", "日志级别长度不能超过10个字符"),
        new("zh-HK", "ui.text.n105.invalid", "日誌級別長度不能超過10個字元"),

        new("en-US", "ui.text.n106.invalid", "Procedure cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n106.invalid", "手順は10文字を超えることはできません"),
        new("zh-CN", "ui.text.n106.invalid", "手顺长度不能超过10个字符"),
        new("zh-HK", "ui.text.n106.invalid", "手順長度不能超過10個字元"),

        new("en-US", "ui.text.n107.invalid", "Material group cannot exceed 10 characters"),
        new("ja-JP", "ui.text.n107.invalid", "品目グループは10文字を超えることはできません"),
        new("zh-CN", "ui.text.n107.invalid", "物料组长度不能超过10个字符"),
        new("zh-HK", "ui.text.n107.invalid", "物料組長度不能超過10個字元"),

        new("en-US", "ui.text.n12.invalid", "Price control cannot exceed 1 character"),
        new("ja-JP", "ui.text.n12.invalid", "価格管理は1文字を超えることはできません"),
        new("zh-CN", "ui.text.n12.invalid", "价格控制长度不能超过1个字符"),
        new("zh-HK", "ui.text.n12.invalid", "價格控制長度不能超過1個字元"),

        new("en-US", "ui.text.n120.invalid", "Old location cannot exceed 120 characters"),
        new("ja-JP", "ui.text.n120.invalid", "旧位置は120文字を超えることはできません"),
        new("zh-CN", "ui.text.n120.invalid", "旧位置长度不能超过120个字符"),
        new("zh-HK", "ui.text.n120.invalid", "舊位置長度不能超過120個字元"),

        new("en-US", "ui.text.n1202.invalid", "New location cannot exceed 120 characters"),
        new("ja-JP", "ui.text.n1202.invalid", "新位置は120文字を超えることはできません"),
        new("zh-CN", "ui.text.n1202.invalid", "新位置长度不能超过120个字符"),
        new("zh-HK", "ui.text.n1202.invalid", "新位置長度不能超過120個字元"),

        new("en-US", "ui.text.n13.invalid", "Inspect to stock cannot exceed 1 character"),
        new("ja-JP", "ui.text.n13.invalid", "検査後在庫は1文字を超えることはできません"),
        new("zh-CN", "ui.text.n13.invalid", "检验到库存长度不能超过1个字符"),
        new("zh-HK", "ui.text.n13.invalid", "檢驗到庫存長度不能超過1個字元"),

        new("en-US", "ui.text.n132.invalid", "Mold repair cost cannot exceed 13 characters"),
        new("ja-JP", "ui.text.n132.invalid", "金型改修費用は13文字を超えることはできません"),
        new("zh-CN", "ui.text.n132.invalid", "模具改修费用长度不能超过13个字符"),
        new("zh-HK", "ui.text.n132.invalid", "模具改修費用長度不能超過13個字元"),

        new("en-US", "ui.text.n14.invalid", "Batch management cannot exceed 1 character"),
        new("ja-JP", "ui.text.n14.invalid", "ロット管理は1文字を超えることはできません"),
        new("zh-CN", "ui.text.n14.invalid", "批次管理长度不能超过1个字符"),
        new("zh-HK", "ui.text.n14.invalid", "批次管理長度不能超過1個字元"),

        new("en-US", "ui.text.n15.invalid", "Bulk material cannot exceed 1 character"),
        new("ja-JP", "ui.text.n15.invalid", "ばら積み品目は1文字を超えることはできません"),
        new("zh-CN", "ui.text.n15.invalid", "散装物料长度不能超过1个字符"),
        new("zh-HK", "ui.text.n15.invalid", "散裝物料長度不能超過1個字元"),

        new("en-US", "ui.text.n16.invalid", "Industry sector cannot exceed 1 character"),
        new("ja-JP", "ui.text.n16.invalid", "産業分野は1文字を超えることはできません"),
        new("zh-CN", "ui.text.n16.invalid", "行业领域长度不能超过1个字符"),
        new("zh-HK", "ui.text.n16.invalid", "行業領域長度不能超過1個字元"),

        new("en-US", "ui.text.n2.invalid", "Cross-plant material status cannot exceed 2 characters"),
        new("ja-JP", "ui.text.n2.invalid", "プラント間品目ステータスは2文字を超えることはできません"),
        new("zh-CN", "ui.text.n2.invalid", "跨工厂物料状态长度不能超过2个字符"),
        new("zh-HK", "ui.text.n2.invalid", "跨工廠物料狀態長度不能超過2個字元"),

        new("en-US", "ui.text.n20.invalid", "Role code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n20.invalid", "ロールコードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n20.invalid", "角色编码长度不能超过20个字符"),
        new("zh-HK", "ui.text.n20.invalid", "角色編碼長度不能超過20個字元"),

        new("en-US", "ui.text.n200.invalid", "Operation method cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n200.invalid", "操作方法は200文字を超えることはできません"),
        new("zh-CN", "ui.text.n200.invalid", "操作方法长度不能超过200个字符"),
        new("zh-HK", "ui.text.n200.invalid", "操作方法長度不能超過200個字元"),

        new("en-US", "ui.text.n2000.invalid", "Translation value cannot exceed 2000 characters"),
        new("ja-JP", "ui.text.n2000.invalid", "翻訳値は2000文字を超えることはできません"),
        new("zh-CN", "ui.text.n2000.invalid", "翻译值长度不能超过2000个字符"),
        new("zh-HK", "ui.text.n2000.invalid", "翻譯值長度不能超過2000個字元"),

        new("en-US", "ui.text.n2002.invalid", "Created by cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n2002.invalid", "作成者は200文字を超えることはできません"),
        new("zh-CN", "ui.text.n2002.invalid", "创建人长度不能超过200个字符"),
        new("zh-HK", "ui.text.n2002.invalid", "建立人長度不能超過200個字元"),

        new("en-US", "ui.text.n2003.invalid", "Password hash cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n2003.invalid", "パスワードハッシュは200文字を超えることはできません"),
        new("zh-CN", "ui.text.n2003.invalid", "密码哈希长度不能超过200个字符"),
        new("zh-HK", "ui.text.n2003.invalid", "密碼雜湊長度不能超過200個字元"),

        new("en-US", "ui.text.n2004.invalid", "System information cannot exceed 200 characters"),
        new("ja-JP", "ui.text.n2004.invalid", "システム情報は200文字を超えることはできません"),
        new("zh-CN", "ui.text.n2004.invalid", "系统信息长度不能超过200个字符"),
        new("zh-HK", "ui.text.n2004.invalid", "系統資訊長度不能超過200個字元"),

        new("en-US", "ui.text.n2010.invalid", "Language code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2010.invalid", "言語コードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2010.invalid", "语言代码长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2010.invalid", "語言代碼長度不能超過20個字元"),

        new("en-US", "ui.text.n2011.invalid", "Language icon cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2011.invalid", "言語アイコンは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2011.invalid", "语言图标长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2011.invalid", "語言圖示長度不能超過20個字元"),

        new("en-US", "ui.text.n2012.invalid", "Main material cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n2012.invalid", "主品目は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n2012.invalid", "主物料长度不能超过20个字符"),
        new("zh-HK", "ui.text.n2012.invalid", "主物料長度不能超過20個字元"),

        new("en-US", "ui.text.n202.invalid", "Old material cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n202.invalid", "旧品目は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n202.invalid", "旧物料长度不能超过20个字符"),
        new("zh-HK", "ui.text.n202.invalid", "舊物料長度不能超過20個字元"),

        new("en-US", "ui.text.n203.invalid", "Menu type cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n203.invalid", "メニュータイプは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n203.invalid", "菜单类型长度不能超过20个字符"),
        new("zh-HK", "ui.text.n203.invalid", "選單類型長度不能超過20個字元"),

        new("en-US", "ui.text.n204.invalid", "Parent cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n204.invalid", "上位は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n204.invalid", "上阶长度不能超过20个字符"),
        new("zh-HK", "ui.text.n204.invalid", "上階長度不能超過20個字元"),

        new("en-US", "ui.text.n205.invalid", "ECN meeting cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n205.invalid", "設変会議は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n205.invalid", "设变会议长度不能超过20个字符"),
        new("zh-HK", "ui.text.n205.invalid", "設變會議長度不能超過20個字元"),

        new("en-US", "ui.text.n206.invalid", "Material code cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n206.invalid", "品目コードは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n206.invalid", "物料编码长度不能超过20个字符"),
        new("zh-HK", "ui.text.n206.invalid", "物料編碼長度不能超過20個字元"),

        new("en-US", "ui.text.n207.invalid", "Material cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n207.invalid", "品目は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n207.invalid", "物料长度不能超过20个字符"),
        new("zh-HK", "ui.text.n207.invalid", "物料長度不能超過20個字元"),

        new("en-US", "ui.text.n208.invalid", "New material cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n208.invalid", "新品目は20文字を超えることはできません"),
        new("zh-CN", "ui.text.n208.invalid", "新物料长度不能超过20个字符"),
        new("zh-HK", "ui.text.n208.invalid", "新物料長度不能超過20個字元"),

        new("en-US", "ui.text.n209.invalid", "User type cannot exceed 20 characters"),
        new("ja-JP", "ui.text.n209.invalid", "ユーザータイプは20文字を超えることはできません"),
        new("zh-CN", "ui.text.n209.invalid", "用户类型长度不能超过20个字符"),
        new("zh-HK", "ui.text.n209.invalid", "用戶類型長度不能超過20個字元"),

        new("en-US", "ui.text.n210.invalid", "Related drawing cannot exceed 210 characters"),
        new("ja-JP", "ui.text.n210.invalid", "関連図面は210文字を超えることはできません"),
        new("zh-CN", "ui.text.n210.invalid", "相关图纸长度不能超过210个字符"),
        new("zh-HK", "ui.text.n210.invalid", "相關圖紙長度不能超過210個字元"),

        new("en-US", "ui.text.n22.invalid", "Special procurement cannot exceed 2 characters"),
        new("ja-JP", "ui.text.n22.invalid", "特殊調達は2文字を超えることはできません"),
        new("zh-CN", "ui.text.n22.invalid", "特殊采购长度不能超过2个字符"),
        new("zh-HK", "ui.text.n22.invalid", "特殊採購長度不能超過2個字元"),

        new("en-US", "ui.text.n260.invalid", "Backup file name cannot exceed 260 characters"),
        new("ja-JP", "ui.text.n260.invalid", "バックアップファイル名は260文字を超えることはできません"),
        new("zh-CN", "ui.text.n260.invalid", "备份文件名长度不能超过260个字符"),
        new("zh-HK", "ui.text.n260.invalid", "備份檔案名長度不能超過260個字元"),

        new("en-US", "ui.text.n2602.invalid", "Remote file name cannot exceed 260 characters"),
        new("ja-JP", "ui.text.n2602.invalid", "リモートファイル名は260文字を超えることはできません"),
        new("zh-CN", "ui.text.n2602.invalid", "远程文件名长度不能超过260个字符"),
        new("zh-HK", "ui.text.n2602.invalid", "遠端檔案名長度不能超過260個字元"),

        new("en-US", "ui.text.n4.invalid", "Currency cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n4.invalid", "通貨は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n4.invalid", "币种长度不能超过4个字符"),
        new("zh-HK", "ui.text.n4.invalid", "幣種長度不能超過4個字元"),

        new("en-US", "ui.text.n40.invalid", "Safety standard cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n40.invalid", "安全規格は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n40.invalid", "安规长度不能超过40个字符"),
        new("zh-HK", "ui.text.n40.invalid", "安規長度不能超過40個字元"),

        new("en-US", "ui.text.n4000.invalid", "Log content cannot exceed 4000 characters"),
        new("ja-JP", "ui.text.n4000.invalid", "ログ内容は4000文字を超えることはできません"),
        new("zh-CN", "ui.text.n4000.invalid", "日志内容长度不能超过4000个字符"),
        new("zh-HK", "ui.text.n4000.invalid", "日誌內容長度不能超過4000個字元"),

        new("en-US", "ui.text.n40002.invalid", "ECN content cannot exceed 4000 characters"),
        new("ja-JP", "ui.text.n40002.invalid", "設変内容は4000文字を超えることはできません"),
        new("zh-CN", "ui.text.n40002.invalid", "设变内容长度不能超过4000个字符"),
        new("zh-HK", "ui.text.n40002.invalid", "設變內容長度不能超過4000個字元"),

        new("en-US", "ui.text.n4010.invalid", "Model cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4010.invalid", "機種は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4010.invalid", "机种长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4010.invalid", "機種長度不能超過40個字元"),

        new("en-US", "ui.text.n4011.invalid", "Level cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4011.invalid", "階層は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4011.invalid", "阶层长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4011.invalid", "階層長度不能超過40個字元"),

        new("en-US", "ui.text.n4012.invalid", "Progress status cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4012.invalid", "進行状況は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4012.invalid", "进行状况长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4012.invalid", "進行狀況長度不能超過40個字元"),

        new("en-US", "ui.text.n4013.invalid", "Old description cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4013.invalid", "旧説明は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4013.invalid", "旧描述长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4013.invalid", "舊描述長度不能超過40個字元"),

        new("en-US", "ui.text.n4014.invalid", "Customer approval cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4014.invalid", "顧客承認は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4014.invalid", "客户承认长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4014.invalid", "客戶承認長度不能超過40個字元"),

        new("en-US", "ui.text.n4015.invalid", "Storage bin cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4015.invalid", "保管場所は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4015.invalid", "库存仓位长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4015.invalid", "庫存倉位長度不能超過40個字元"),

        new("en-US", "ui.text.n4016.invalid", "Information release cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4016.invalid", "情報発行は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4016.invalid", "情报发行长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4016.invalid", "情報發行長度不能超過40個字元"),

        new("en-US", "ui.text.n4017.invalid", "Implementation cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4017.invalid", "実施は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4017.invalid", "实施长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4017.invalid", "實施長度不能超過40個字元"),

        new("en-US", "ui.text.n4018.invalid", "Destination cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4018.invalid", "仕向は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4018.invalid", "仕向长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4018.invalid", "仕向長度不能超過40個字元"),

        new("en-US", "ui.text.n4019.invalid", "Material description cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4019.invalid", "品目テキストは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4019.invalid", "物料描述长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4019.invalid", "物料描述長度不能超過40個字元"),

        new("en-US", "ui.text.n402.invalid", "Title cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n402.invalid", "タイトルは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n402.invalid", "标题长度不能超过40个字符"),
        new("zh-HK", "ui.text.n402.invalid", "標題長度不能超過40個字元"),

        new("en-US", "ui.text.n4020.invalid", "New description cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4020.invalid", "新説明は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4020.invalid", "新描述长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4020.invalid", "新描述長度不能超過40個字元"),

        new("en-US", "ui.text.n4021.invalid", "Serial number cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4021.invalid", "シリアル番号は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4021.invalid", "序列号长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4021.invalid", "序列號長度不能超過40個字元"),

        new("en-US", "ui.text.n4022.invalid", "Brochure revision cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4022.invalid", "パンフレット訂正は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4022.invalid", "宣传手册订正长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4022.invalid", "宣傳手冊訂正長度不能超過40個字元"),

        new("en-US", "ui.text.n4023.invalid", "User manual revision cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4023.invalid", "ユーザーマニュアル訂正は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4023.invalid", "用户手册订正长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4023.invalid", "用戶手冊訂正長度不能超過40個字元"),

        new("en-US", "ui.text.n4024.invalid", "Manufacturer material cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4024.invalid", "メーカー品目は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4024.invalid", "制造商物料长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4024.invalid", "製造商物料長度不能超過40個字元"),

        new("en-US", "ui.text.n4025.invalid", "Manufacturer cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4025.invalid", "メーカーは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4025.invalid", "制造商长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4025.invalid", "製造商長度不能超過40個字元"),

        new("en-US", "ui.text.n4026.invalid", "Center text cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4026.invalid", "センターテキストは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4026.invalid", "中心文本长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4026.invalid", "中心文本長度不能超過40個字元"),

        new("en-US", "ui.text.n4027.invalid", "Primary change reason cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4027.invalid", "主変更理由は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4027.invalid", "主变更理由长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4027.invalid", "主變更理由長度不能超過40個字元"),

        new("en-US", "ui.text.n4028.invalid", "Status cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n4028.invalid", "状態は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n4028.invalid", "状态长度不能超过40个字符"),
        new("zh-HK", "ui.text.n4028.invalid", "狀態長度不能超過40個字元"),

        new("en-US", "ui.text.n403.invalid", "Standard document revision cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n403.invalid", "標準書訂正は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n403.invalid", "标准书订正长度不能超过40个字符"),
        new("zh-HK", "ui.text.n403.invalid", "標準書訂正長度不能超過40個字元"),

        new("en-US", "ui.text.n404.invalid", "Operation type cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n404.invalid", "操作タイプは40文字を超えることはできません"),
        new("zh-CN", "ui.text.n404.invalid", "操作类型长度不能超过40个字符"),
        new("zh-HK", "ui.text.n404.invalid", "操作類型長度不能超過40個字元"),

        new("en-US", "ui.text.n405.invalid", "Cost change cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n405.invalid", "原価変動は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n405.invalid", "成本变动长度不能超过40个字符"),
        new("zh-HK", "ui.text.n405.invalid", "成本變動長度不能超過40個字元"),

        new("en-US", "ui.text.n406.invalid", "Cost unit cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n406.invalid", "原価単位は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n406.invalid", "成本单位长度不能超过40个字符"),
        new("zh-HK", "ui.text.n406.invalid", "成本單位長度不能超過40個字元"),

        new("en-US", "ui.text.n407.invalid", "Secondary change reason cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n407.invalid", "二次変更理由は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n407.invalid", "次变更理由长度不能超过40个字符"),
        new("zh-HK", "ui.text.n407.invalid", "次變更理由長度不能超過40個字元"),

        new("en-US", "ui.text.n408.invalid", "Service manual revision cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n408.invalid", "サービスマニュアル訂正は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n408.invalid", "服务手册订正长度不能超过40个字符"),
        new("zh-HK", "ui.text.n408.invalid", "服務手冊訂正長度不能超過40個字元"),

        new("en-US", "ui.text.n409.invalid", "Serial management cannot exceed 40 characters"),
        new("ja-JP", "ui.text.n409.invalid", "機番管理は40文字を超えることはできません"),
        new("zh-CN", "ui.text.n409.invalid", "机番管理长度不能超过40个字符"),
        new("zh-HK", "ui.text.n409.invalid", "機番管理長度不能超過40個字元"),

        new("en-US", "ui.text.n410.invalid", "Classification cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n410.invalid", "区分は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n410.invalid", "区分长度不能超过4个字符"),
        new("zh-HK", "ui.text.n410.invalid", "區分長度不能超過4個字元"),

        new("en-US", "ui.text.n411.invalid", "External procurement storage cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n411.invalid", "外部調達保管場所は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n411.invalid", "外部采购仓储长度不能超过4个字符"),
        new("zh-HK", "ui.text.n411.invalid", "外部採購倉儲長度不能超過4個字元"),

        new("en-US", "ui.text.n412.invalid", "Material type cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n412.invalid", "品目タイプは4文字を超えることはできません"),
        new("zh-CN", "ui.text.n412.invalid", "物料类型长度不能超过4个字符"),
        new("zh-HK", "ui.text.n412.invalid", "物料類型長度不能超過4個字元"),

        new("en-US", "ui.text.n413.invalid", "Instruction cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n413.invalid", "指示は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n413.invalid", "指示长度不能超过4个字符"),
        new("zh-HK", "ui.text.n413.invalid", "指示長度不能超過4個字元"),

        new("en-US", "ui.text.n42.invalid", "Purchasing group cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n42.invalid", "購買グループは4文字を超えることはできません"),
        new("zh-CN", "ui.text.n42.invalid", "采购组长度不能超过4个字符"),
        new("zh-HK", "ui.text.n42.invalid", "採購組長度不能超過4個字元"),

        new("en-US", "ui.text.n43.invalid", "Plant cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n43.invalid", "工場は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n43.invalid", "工厂长度不能超过4个字符"),
        new("zh-HK", "ui.text.n43.invalid", "工廠長度不能超過4個字元"),

        new("en-US", "ui.text.n44.invalid", "Interchangeability cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n44.invalid", "互換性は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n44.invalid", "互换性长度不能超过4个字符"),
        new("zh-HK", "ui.text.n44.invalid", "互換性長度不能超過4個字元"),

        new("en-US", "ui.text.n45.invalid", "Base unit cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n45.invalid", "基本単位は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n45.invalid", "基本单位长度不能超过4个字符"),
        new("zh-HK", "ui.text.n45.invalid", "基本單位長度不能超過4個字元"),

        new("en-US", "ui.text.n46.invalid", "Price unit cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n46.invalid", "価格単位は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n46.invalid", "价格单位长度不能超过4个字符"),
        new("zh-HK", "ui.text.n46.invalid", "價格單位長度不能超過4個字元"),

        new("en-US", "ui.text.n47.invalid", "Old part handling cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n47.invalid", "旧部品処理は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n47.invalid", "旧部品处理长度不能超过4个字符"),
        new("zh-HK", "ui.text.n47.invalid", "舊部品處理長度不能超過4個字元"),

        new("en-US", "ui.text.n48.invalid", "In-house production storage cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n48.invalid", "内製保管場所は4文字を超えることはできません"),
        new("zh-CN", "ui.text.n48.invalid", "内部生产仓储长度不能超过4个字符"),
        new("zh-HK", "ui.text.n48.invalid", "內部生產倉儲長度不能超過4個字元"),

        new("en-US", "ui.text.n49.invalid", "Valuation class cannot exceed 4 characters"),
        new("ja-JP", "ui.text.n49.invalid", "評価クラスは4文字を超えることはできません"),
        new("zh-CN", "ui.text.n49.invalid", "评估类长度不能超过4个字符"),
        new("zh-HK", "ui.text.n49.invalid", "評估類長度不能超過4個字元"),

        new("en-US", "ui.text.n5.invalid", "Category cannot exceed 5 characters"),
        new("ja-JP", "ui.text.n5.invalid", "区分は5文字を超えることはできません"),
        new("zh-CN", "ui.text.n5.invalid", "类别长度不能超过5个字符"),
        new("zh-HK", "ui.text.n5.invalid", "類別長度不能超過5個字元"),

        new("en-US", "ui.text.n50.invalid", "Local name cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n50.invalid", "ローカル名は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n50.invalid", "本地名称长度不能超过50个字符"),
        new("zh-HK", "ui.text.n50.invalid", "本地名稱長度不能超過50個字元"),

        new("en-US", "ui.text.n500.invalid", "Backup path cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n500.invalid", "バックアップパスは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n500.invalid", "备份路径长度不能超过500个字符"),
        new("zh-HK", "ui.text.n500.invalid", "備份路徑長度不能超過500個字元"),

        new("en-US", "ui.text.n5002.invalid", "Remark description cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5002.invalid", "備考説明は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5002.invalid", "备注说明长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5002.invalid", "備註說明長度不能超過500個字元"),

        new("en-US", "ui.text.n5003.invalid", "Remark cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5003.invalid", "備考は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5003.invalid", "备注长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5003.invalid", "備註長度不能超過500個字元"),

        new("en-US", "ui.text.n5004.invalid", "Translation key cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5004.invalid", "翻訳キーは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5004.invalid", "翻译键长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5004.invalid", "翻譯鍵長度不能超過500個字元"),

        new("en-US", "ui.text.n5005.invalid", "Description cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5005.invalid", "説明は500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5005.invalid", "说明长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5005.invalid", "說明長度不能超過500個字元"),

        new("en-US", "ui.text.n5006.invalid", "Avatar cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5006.invalid", "アバターは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5006.invalid", "头像长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5006.invalid", "頭像長度不能超過500個字元"),

        new("en-US", "ui.text.n5007.invalid", "Source log path cannot exceed 500 characters"),
        new("ja-JP", "ui.text.n5007.invalid", "ソースログパスは500文字を超えることはできません"),
        new("zh-CN", "ui.text.n5007.invalid", "源日志路径长度不能超过500个字符"),
        new("zh-HK", "ui.text.n5007.invalid", "源日誌路徑長度不能超過500個字元"),

        new("en-US", "ui.text.n502.invalid", "Role name cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n502.invalid", "ロール名は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n502.invalid", "角色名称长度不能超过50个字符"),
        new("zh-HK", "ui.text.n502.invalid", "角色名稱長度不能超過50個字元"),

        new("en-US", "ui.text.n503.invalid", "Module cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n503.invalid", "モジュールは50文字を超えることはできません"),
        new("zh-CN", "ui.text.n503.invalid", "模块长度不能超过50个字符"),
        new("zh-HK", "ui.text.n503.invalid", "模組長度不能超過50個字元"),

        new("en-US", "ui.text.n504.invalid", "Created by cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n504.invalid", "作成者は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n504.invalid", "新建人长度不能超过50个字符"),
        new("zh-HK", "ui.text.n504.invalid", "新建人長度不能超過50個字元"),

        new("en-US", "ui.text.n505.invalid", "Language name cannot exceed 50 characters"),
        new("ja-JP", "ui.text.n505.invalid", "言語名は50文字を超えることはできません"),
        new("zh-CN", "ui.text.n505.invalid", "语言名称长度不能超过50个字符"),
        new("zh-HK", "ui.text.n505.invalid", "語言名稱長度不能超過50個字元"),

        new("en-US", "ui.text.n52.invalid", "Profit center cannot exceed 5 characters"),
        new("ja-JP", "ui.text.n52.invalid", "利益センターは5文字を超えることはできません"),
        new("zh-CN", "ui.text.n52.invalid", "利润中心长度不能超过5个字符"),
        new("zh-HK", "ui.text.n52.invalid", "利潤中心長度不能超過5個字元"),

        new("en-US", "ui.text.n6.invalid", "ECN number cannot exceed 6 characters"),
        new("ja-JP", "ui.text.n6.invalid", "設変番号は6文字を超えることはできません"),
        new("zh-CN", "ui.text.n6.invalid", "设变号码长度不能超过6个字符"),
        new("zh-HK", "ui.text.n6.invalid", "設變號碼長度不能超過6個字元"),

        new("en-US", "ui.text.n8.invalid", "Planned delivery days cannot exceed 8 characters"),
        new("ja-JP", "ui.text.n8.invalid", "計画納入日数は8文字を超えることはできません"),
        new("zh-CN", "ui.text.n8.invalid", "计划交货天数长度不能超过8个字符"),
        new("zh-HK", "ui.text.n8.invalid", "計劃交貨天數長度不能超過8個字元"),

        new("en-US", "ui.text.n80.invalid", "Parent menu code cannot exceed 80 characters"),
        new("ja-JP", "ui.text.n80.invalid", "親メニューコードは80文字を超えることはできません"),
        new("zh-CN", "ui.text.n80.invalid", "父菜单编码长度不能超过80个字符"),
        new("zh-HK", "ui.text.n80.invalid", "父選單編碼長度不能超過80個字元"),

        new("en-US", "ui.text.n802.invalid", "Target table cannot exceed 80 characters"),
        new("ja-JP", "ui.text.n802.invalid", "対象テーブルは80文字を超えることはできません"),
        new("zh-CN", "ui.text.n802.invalid", "目标表长度不能超过80个字符"),
        new("zh-HK", "ui.text.n802.invalid", "目標表長度不能超過80個字元"),

        new("en-US", "ui.text.n803.invalid", "Permission code cannot exceed 80 characters"),
        new("ja-JP", "ui.text.n803.invalid", "権限コードは80文字を超えることはできません"),
        new("zh-CN", "ui.text.n803.invalid", "权限编码长度不能超过80个字符"),
        new("zh-HK", "ui.text.n803.invalid", "權限編碼長度不能超過80個字元"),

        new("en-US", "ui.text.n82.invalid", "Date cannot exceed 8 characters"),
        new("ja-JP", "ui.text.n82.invalid", "日付は8文字を超えることはできません"),
        new("zh-CN", "ui.text.n82.invalid", "日期长度不能超过8个字符"),
        new("zh-HK", "ui.text.n82.invalid", "日期長度不能超過8個字元"),

        new("en-US", "ui.text.name.label", "Name"),
        new("ja-JP", "ui.text.name.label", "名前"),
        new("zh-CN", "ui.text.name.label", "名称"),
        new("zh-HK", "ui.text.name.label", "名稱"),

        new("en-US", "ui.text.nativemicrosoftaceoledbmatchesprogrambit2071b7.message", "Native Microsoft.ACE.OLEDB matches: Program 64-bit, ACE 64-bit, Provider={ace64}."),
        new("ja-JP", "ui.text.nativemicrosoftaceoledbmatchesprogrambit2071b7.message", "ネイティブ Microsoft.ACE.OLEDB は次と一致します: プログラム 64 ビット、ACE 64 ビット、プロバイダ={ace64}。"),
        new("zh-CN", "ui.text.nativemicrosoftaceoledbmatchesprogrambit2071b7.message", "本机 Microsoft.ACE.OLEDB 匹配：程序 64 位，ACE 64 位，Provider={ace64}。"),
        new("zh-HK", "ui.text.nativemicrosoftaceoledbmatchesprogrambit2071b7.message", "本機 Microsoft.ACE.OLEDB 匹配：程式 64 位，ACE 64 位，Provider={ace64}。"),

        new("en-US", "ui.text.nativemicrosoftaceoledbmatchesprogrambitc1765e.message", "Native Microsoft.ACE.OLEDB matches: Program 32-bit, ACE 32-bit, Provider={ace32}."),
        new("ja-JP", "ui.text.nativemicrosoftaceoledbmatchesprogrambitc1765e.message", "ネイティブ Microsoft.ACE.OLEDB は、プログラム 32 ビット、ACE 32 ビット、プロバイダ={ace32} と一致します。"),
        new("zh-CN", "ui.text.nativemicrosoftaceoledbmatchesprogrambitc1765e.message", "本机 Microsoft.ACE.OLEDB 匹配：程序 32 位，ACE 32 位，Provider={ace32}。"),
        new("zh-HK", "ui.text.nativemicrosoftaceoledbmatchesprogrambitc1765e.message", "本機 Microsoft.ACE.OLEDB 匹配：程式 32 位，ACE 32 位，Provider={ace32}。"),

        new("en-US", "ui.text.networkadapter.label", "Network adapter "),
        new("ja-JP", "ui.text.networkadapter.label", "ネットワークアダプター "),
        new("zh-CN", "ui.text.networkadapter.label", "网卡 "),
        new("zh-HK", "ui.text.networkadapter.label", "網卡 "),

        new("en-US", "ui.text.new.hint", "New"),
        new("ja-JP", "ui.text.new.hint", "新規作成"),
        new("zh-CN", "ui.text.new.hint", "新建"),
        new("zh-HK", "ui.text.new.hint", "新建"),

        new("en-US", "ui.text.new.label", "New"),
        new("ja-JP", "ui.text.new.label", "新規作成"),
        new("zh-CN", "ui.text.new.label", "新建"),
        new("zh-HK", "ui.text.new.label", "新建"),

        new("en-US", "ui.text.new2.hint", "New"),
        new("ja-JP", "ui.text.new2.hint", "追加"),
        new("zh-CN", "ui.text.new2.hint", "新增"),
        new("zh-HK", "ui.text.new2.hint", "新增"),

        new("en-US", "ui.text.new2.label", "New"),
        new("ja-JP", "ui.text.new2.label", "追加"),
        new("zh-CN", "ui.text.new2.label", "新增"),
        new("zh-HK", "ui.text.new2.label", "新增"),

        new("en-US", "ui.text.new3.message", "New:"),
        new("ja-JP", "ui.text.new3.message", "新規追加："),
        new("zh-CN", "ui.text.new3.message", "新增 ："),
        new("zh-HK", "ui.text.new3.message", "新增 ："),

        new("en-US", "ui.text.newdate.message", "New date"),
        new("ja-JP", "ui.text.newdate.message", "作成日"),
        new("zh-CN", "ui.text.newdate.message", "新建日期"),
        new("zh-HK", "ui.text.newdate.message", "新建日期"),

        new("en-US", "ui.text.newdescription.message", "New description"),
        new("ja-JP", "ui.text.newdescription.message", "新説明"),
        new("zh-CN", "ui.text.newdescription.message", "新描述"),
        new("zh-HK", "ui.text.newdescription.message", "新描述"),

        new("en-US", "ui.text.newdescriptioncontainsspecialcharact.invalid", "New description contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.newdescriptioncontainsspecialcharact.invalid", "新説明に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.newdescriptioncontainsspecialcharact.invalid", "新描述包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.newdescriptioncontainsspecialcharact.invalid", "新描述包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.newlanguage.label", "NewLanguage"),
        new("ja-JP", "ui.text.newlanguage.label", "言語を追加"),
        new("zh-CN", "ui.text.newlanguage.label", "新增语言"),
        new("zh-HK", "ui.text.newlanguage.label", "新增語言"),

        new("en-US", "ui.text.newlocation.message", "New location"),
        new("ja-JP", "ui.text.newlocation.message", "新位置"),
        new("zh-CN", "ui.text.newlocation.message", "新位置"),
        new("zh-HK", "ui.text.newlocation.message", "新位置"),

        new("en-US", "ui.text.newlocationcontainsspecialcharacters.invalid", "New location contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.newlocationcontainsspecialcharacters.invalid", "新位置に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.newlocationcontainsspecialcharacters.invalid", "新位置包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.newlocationcontainsspecialcharacters.invalid", "新位置包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.newmaterial.message", "New material"),
        new("ja-JP", "ui.text.newmaterial.message", "新品目"),
        new("zh-CN", "ui.text.newmaterial.message", "新物料"),
        new("zh-HK", "ui.text.newmaterial.message", "新物料"),

        new("en-US", "ui.text.newmaterialcontainsspecialcharacters.invalid", "New material contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.newmaterialcontainsspecialcharacters.invalid", "新品目に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.newmaterialcontainsspecialcharacters.invalid", "新物料包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.newmaterialcontainsspecialcharacters.invalid", "新物料包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.newnotificationforsettingchanges.message", "New engineering change notification"),
        new("ja-JP", "ui.text.newnotificationforsettingchanges.message", "設計変更の新規通知"),
        new("zh-CN", "ui.text.newnotificationforsettingchanges.message", "设变新增通知"),
        new("zh-HK", "ui.text.newnotificationforsettingchanges.message", "設變新增通知"),

        new("en-US", "ui.text.newquantity.message", "New quantity"),
        new("ja-JP", "ui.text.newquantity.message", "新数量"),
        new("zh-CN", "ui.text.newquantity.message", "新数量"),
        new("zh-HK", "ui.text.newquantity.message", "新數量"),

        new("en-US", "ui.text.newrolepermissionshavebeenadded.message", "New role menus have been added:"),
        new("ja-JP", "ui.text.newrolepermissionshavebeenadded.message", "ロールメニューが追加されました："),
        new("zh-CN", "ui.text.newrolepermissionshavebeenadded.message", "已新增角色菜单："),
        new("zh-HK", "ui.text.newrolepermissionshavebeenadded.message", "已新增角色選單："),

        new("en-US", "ui.text.newroleshavebeenadded.message", "New roles have been added:"),
        new("ja-JP", "ui.text.newroleshavebeenadded.message", "追加されたロール："),
        new("zh-CN", "ui.text.newroleshavebeenadded.message", "已新增角色："),
        new("zh-HK", "ui.text.newroleshavebeenadded.message", "已新增角色："),

        new("en-US", "ui.text.newtranslation.label", "NewTranslation"),
        new("ja-JP", "ui.text.newtranslation.label", "翻訳を追加"),
        new("zh-CN", "ui.text.newtranslation.label", "新增翻译"),
        new("zh-HK", "ui.text.newtranslation.label", "新增翻譯"),

        new("en-US", "ui.text.newuserroleshavebeenadded.message", "New user roles have been added:"),
        new("ja-JP", "ui.text.newuserroleshavebeenadded.message", "ユーザーの役割が追加されました："),
        new("zh-CN", "ui.text.newuserroleshavebeenadded.message", "已新增角色用户："),
        new("zh-HK", "ui.text.newuserroleshavebeenadded.message", "已新增角色用戶："),

        new("en-US", "ui.text.newusershavebeenadded.message", "New users have been added:"),
        new("ja-JP", "ui.text.newusershavebeenadded.message", "ユーザーが追加されました："),
        new("zh-CN", "ui.text.newusershavebeenadded.message", "已新增用户："),
        new("zh-HK", "ui.text.newusershavebeenadded.message", "已新增用戶："),

        new("en-US", "ui.text.nextpage.hint", "Next page"),
        new("ja-JP", "ui.text.nextpage.hint", "次のページ"),
        new("zh-CN", "ui.text.nextpage.hint", "下一页"),
        new("zh-HK", "ui.text.nextpage.hint", "下一頁"),

        new("en-US", "ui.text.no.label", "No"),
        new("ja-JP", "ui.text.no.label", "いいえ"),
        new("zh-CN", "ui.text.no.label", "否"),
        new("zh-HK", "ui.text.no.label", "否"),

        new("en-US", "ui.text.no.message", "No."),
        new("ja-JP", "ui.text.no.message", "いいえ。"),
        new("zh-CN", "ui.text.no.message", "第 "),
        new("zh-HK", "ui.text.no.message", "第 "),

        new("en-US", "ui.text.no2.message", "No"),
        new("ja-JP", "ui.text.no2.message", "いいえ"),
        new("zh-CN", "ui.text.no2.message", "否"),
        new("zh-HK", "ui.text.no2.message", "否"),

        new("en-US", "ui.text.nodata.empty", "No data"),
        new("ja-JP", "ui.text.nodata.empty", "データなし"),
        new("zh-CN", "ui.text.nodata.empty", "无数据"),
        new("zh-HK", "ui.text.nodata.empty", "無資料"),

        new("en-US", "ui.text.nodataroothasbeenselectedyet.message", "No data root has been selected yet."),
        new("ja-JP", "ui.text.nodataroothasbeenselectedyet.message", "データルートディレクトリが選択されていません。"),
        new("zh-CN", "ui.text.nodataroothasbeenselectedyet.message", "尚未选择数据根目录。"),
        new("zh-HK", "ui.text.nodataroothasbeenselectedyet.message", "尚未選擇資料根目錄。"),

        new("en-US", "ui.text.nodiskdetected.label", "No disk detected"),
        new("ja-JP", "ui.text.nodiskdetected.label", "ディスクが検出されません"),
        new("zh-CN", "ui.text.nodiskdetected.label", "未检测到硬盘"),
        new("zh-HK", "ui.text.nodiskdetected.label", "未檢測到硬盤"),

        new("en-US", "ui.text.nogpudetected.label", "No graphics adapter detected"),
        new("ja-JP", "ui.text.nogpudetected.label", "グラフィックスが検出されません"),
        new("zh-CN", "ui.text.nogpudetected.label", "未检测到显卡"),
        new("zh-HK", "ui.text.nogpudetected.label", "未檢測到顯卡"),

        new("en-US", "ui.text.nomatch.message", "No match"),
        new("ja-JP", "ui.text.nomatch.message", "一致しません"),
        new("zh-CN", "ui.text.nomatch.message", "不匹配"),
        new("zh-HK", "ui.text.nomatch.message", "不匹配"),

        new("en-US", "ui.text.none.message", "(none)"),
        new("ja-JP", "ui.text.none.message", "(なし)"),
        new("zh-CN", "ui.text.none.message", "（无）"),
        new("zh-HK", "ui.text.none.message", "（無）"),

        new("en-US", "ui.text.none2.message", "None"),
        new("ja-JP", "ui.text.none2.message", "なし"),
        new("zh-CN", "ui.text.none2.message", "无"),
        new("zh-HK", "ui.text.none2.message", "無"),

        new("en-US", "ui.text.nonewzipgeneratednobulkfilespendinginthisrange.message", "(No new zip generated, no bulk files pending in this range)"),
        new("ja-JP", "ui.text.nonewzipgeneratednobulkfilespendinginthisrange.message", "(この範囲には新しい zip は生成されず、保留中のバルク ファイルもありません)"),
        new("zh-CN", "ui.text.nonewzipgeneratednobulkfilespendinginthisrange.message", "（无新生成 zip，该范围无待处理散文件）"),
        new("zh-HK", "ui.text.nonewzipgeneratednobulkfilespendinginthisrange.message", "（無新生成 zip，該范圍無待處理散檔案）"),

        new("en-US", "ui.text.noprinterdetected.label", "No printer detected"),
        new("ja-JP", "ui.text.noprinterdetected.label", "プリンターが検出されません"),
        new("zh-CN", "ui.text.noprinterdetected.label", "未检测到打印机"),
        new("zh-HK", "ui.text.noprinterdetected.label", "未檢測到印表機"),

        new("en-US", "ui.text.notinitialized.message", "Not initialized"),
        new("ja-JP", "ui.text.notinitialized.message", "初期化されていません"),
        new("zh-CN", "ui.text.notinitialized.message", "不初始化"),
        new("zh-HK", "ui.text.notinitialized.message", "不初始化"),

        new("en-US", "ui.text.notread.message", "Not read"),
        new("ja-JP", "ui.text.notread.message", "未読"),
        new("zh-CN", "ui.text.notread.message", "未读取"),
        new("zh-HK", "ui.text.notread.message", "未讀取"),

        new("en-US", "ui.text.notset.message", "Not set"),
        new("ja-JP", "ui.text.notset.message", "未設定"),
        new("zh-CN", "ui.text.notset.message", "未设置"),
        new("zh-HK", "ui.text.notset.message", "未設定"),

        new("en-US", "ui.text.notstarted.message", "Not started"),
        new("ja-JP", "ui.text.notstarted.message", "起動していません"),
        new("zh-CN", "ui.text.notstarted.message", "未启动"),
        new("zh-HK", "ui.text.notstarted.message", "未啟動"),

        new("en-US", "ui.text.nounassignedusers.empty", "There are no users without assigned roles."),
        new("ja-JP", "ui.text.nounassignedusers.empty", "ロールが未割り当てのユーザーはいません。"),
        new("zh-CN", "ui.text.nounassignedusers.empty", "没有未分配角色的用户。"),
        new("zh-HK", "ui.text.nounassignedusers.empty", "沒有未分配角色的用戶。"),

        new("en-US", "ui.text.nounauthorizedcopyingmodificationdistrib344da9.message", "2. No unauthorized copying, modification, distribution, reverse engineering or other use is allowed."),
        new("ja-JP", "ui.text.nounauthorizedcopyingmodificationdistrib344da9.message", "2. 許可なく複製、改変、配布、リバースエンジニアリング、その他の使用を行うことはできません。"),
        new("zh-CN", "ui.text.nounauthorizedcopyingmodificationdistrib344da9.message", "2. 未经授权不得复制、修改、分发、反向工程或用于其他用途。"),
        new("zh-HK", "ui.text.nounauthorizedcopyingmodificationdistrib344da9.message", "2. 未經授權不得複製、修改、分發、反向工程或用於其他用途。"),

        new("en-US", "ui.text.numberoflines.message", "Number of lines"),
        new("ja-JP", "ui.text.numberoflines.message", "行数"),
        new("zh-CN", "ui.text.numberoflines.message", "行数"),
        new("zh-HK", "ui.text.numberoflines.message", "行數"),

        new("en-US", "ui.text.numberofnewrows.message", "Number of new rows"),
        new("ja-JP", "ui.text.numberofnewrows.message", "行数を追加"),
        new("zh-CN", "ui.text.numberofnewrows.message", "新增行数"),
        new("zh-HK", "ui.text.numberofnewrows.message", "新增行數"),

        new("en-US", "ui.text.officialcareer.message", "Shipping destination"),
        new("ja-JP", "ui.text.officialcareer.message", "仕向"),
        new("zh-CN", "ui.text.officialcareer.message", "仕向"),
        new("zh-HK", "ui.text.officialcareer.message", "仕向"),

        new("en-US", "ui.text.officialcareercontainsspecialcharact.invalid", "Shipping destination contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.officialcareercontainsspecialcharact.invalid", "仕向に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.officialcareercontainsspecialcharact.invalid", "仕向包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.officialcareercontainsspecialcharact.invalid", "仕向包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.offline.message", "Offline"),
        new("ja-JP", "ui.text.offline.message", "オフライン"),
        new("zh-CN", "ui.text.offline.message", "离线"),
        new("zh-HK", "ui.text.offline.message", "離線"),

        new("en-US", "ui.text.ok.fragment", "OK."),
        new("ja-JP", "ui.text.ok.fragment", "わかりました。"),
        new("zh-CN", "ui.text.ok.fragment", " 行。"),
        new("zh-HK", "ui.text.ok.fragment", " 行。"),

        new("en-US", "ui.text.ok.hint", "OK"),
        new("ja-JP", "ui.text.ok.hint", "確定"),
        new("zh-CN", "ui.text.ok.hint", "确定"),
        new("zh-HK", "ui.text.ok.hint", "確定"),

        new("en-US", "ui.text.ok.message", "OK"),
        new("ja-JP", "ui.text.ok.message", "確定"),
        new("zh-CN", "ui.text.ok.message", "确定"),
        new("zh-HK", "ui.text.ok.message", "確定"),

        new("en-US", "ui.text.ok2.message", "OK."),
        new("ja-JP", "ui.text.ok2.message", "わかりました。"),
        new("zh-CN", "ui.text.ok2.message", " 行。"),
        new("zh-HK", "ui.text.ok2.message", " 行。"),

        new("en-US", "ui.text.olddescription.message", "Old description"),
        new("ja-JP", "ui.text.olddescription.message", "旧説明"),
        new("zh-CN", "ui.text.olddescription.message", "旧描述"),
        new("zh-HK", "ui.text.olddescription.message", "舊描述"),

        new("en-US", "ui.text.olddescriptioncontainsspecialcharact.invalid", "Old description contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.olddescriptioncontainsspecialcharact.invalid", "旧説明に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.olddescriptioncontainsspecialcharact.invalid", "旧描述包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.olddescriptioncontainsspecialcharact.invalid", "舊描述包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.oldlocation.message", "Old location"),
        new("ja-JP", "ui.text.oldlocation.message", "旧位置"),
        new("zh-CN", "ui.text.oldlocation.message", "旧位置"),
        new("zh-HK", "ui.text.oldlocation.message", "舊位置"),

        new("en-US", "ui.text.oldlocationcontainsspecialcharacters.invalid", "Old location contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.oldlocationcontainsspecialcharacters.invalid", "旧位置に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.oldlocationcontainsspecialcharacters.invalid", "旧位置包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.oldlocationcontainsspecialcharacters.invalid", "舊位置包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.oldmaterials.message", "Old materials"),
        new("ja-JP", "ui.text.oldmaterials.message", "旧品目"),
        new("zh-CN", "ui.text.oldmaterials.message", "旧物料"),
        new("zh-HK", "ui.text.oldmaterials.message", "舊物料"),

        new("en-US", "ui.text.oldmaterialscontainsspecialcharacter.invalid", "Old materials contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.oldmaterialscontainsspecialcharacter.invalid", "旧品目に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.oldmaterialscontainsspecialcharacter.invalid", "旧物料包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.oldmaterialscontainsspecialcharacter.invalid", "舊物料包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.oldquantity.message", "Old quantity"),
        new("ja-JP", "ui.text.oldquantity.message", "旧数量"),
        new("zh-CN", "ui.text.oldquantity.message", "旧数量"),
        new("zh-HK", "ui.text.oldquantity.message", "舊數量"),

        new("en-US", "ui.text.once.message", "Once"),
        new("ja-JP", "ui.text.once.message", "1回"),
        new("zh-CN", "ui.text.once.message", "一次"),
        new("zh-HK", "ui.text.once.message", "一次"),

        new("en-US", "ui.text.oncedateyyyymmddclock.message", "Once {Date:yyyy-MM-dd} {clock}"),
        new("ja-JP", "ui.text.oncedateyyyymmddclock.message", "1回  {Date:yyyy-MM-dd} {clock}"),
        new("zh-CN", "ui.text.oncedateyyyymmddclock.message", "一次  {Date:yyyy-MM-dd} {clock}"),
        new("zh-HK", "ui.text.oncedateyyyymmddclock.message", "一次  {Date:yyyy-MM-dd} {clock}"),

        new("en-US", "ui.text.oncethetaskhasbeenexecutedthetiminghasbe20350c.fragment", "Once the task has been executed, the timing has been stopped."),
        new("ja-JP", "ui.text.oncethetaskhasbeenexecutedthetiminghasbe20350c.fragment", "タスクが実行されると、計時は停止されます。"),
        new("zh-CN", "ui.text.oncethetaskhasbeenexecutedthetiminghasbe20350c.fragment", " 一次任务已执行，定时已停止。"),
        new("zh-HK", "ui.text.oncethetaskhasbeenexecutedthetiminghasbe20350c.fragment", " 一次任務已執行，定時已停止。"),

        new("en-US", "ui.text.oncethetaskhasbeenexecutedthetiminghasbef15570.message", "Once the task has been executed, the timing has been stopped; you can use manual execution or test FTP."),
        new("ja-JP", "ui.text.oncethetaskhasbeenexecutedthetiminghasbef15570.message", "ワンタイムタスクが実行され、タイマーが停止しました。手動実行またはFTPテストを使用できます。"),
        new("zh-CN", "ui.text.oncethetaskhasbeenexecutedthetiminghasbef15570.message", "一次任务已执行，定时已停止；可使用手工执行或测试 FTP。"),
        new("zh-HK", "ui.text.oncethetaskhasbeenexecutedthetiminghasbef15570.message", "一次任務已執行，定時已停止；可使用手工執行或測試 FTP。"),

        new("en-US", "ui.text.one.message", "One"),
        new("ja-JP", "ui.text.one.message", "月"),
        new("zh-CN", "ui.text.one.message", "一"),
        new("zh-HK", "ui.text.one.message", "一"),

        new("en-US", "ui.text.onetime.fragment", " records, elapsed "),
        new("ja-JP", "ui.text.onetime.fragment", " 件、所要時間 "),
        new("zh-CN", "ui.text.onetime.fragment", " 个，用时 "),
        new("zh-HK", "ui.text.onetime.fragment", " 個，用時 "),

        new("en-US", "ui.text.onlycompresstheselectedmonthandgenerateybdbe1b.message", "Only compress the selected month and generate yyyyMM_manual.zip; if it already exists, add the serial number and not overwrite it."),
        new("ja-JP", "ui.text.onlycompresstheselectedmonthandgenerateybdbe1b.message", "選択した月のみを圧縮してyyyyMM_manual.zipを生成します。すでに存在する場合は番号を付けて、上書きしません。"),
        new("zh-CN", "ui.text.onlycompresstheselectedmonthandgenerateybdbe1b.message", "只压缩所选月份，生成 yyyyMM_manual.zip；已存在则加序号，不覆盖。"),
        new("zh-HK", "ui.text.onlycompresstheselectedmonthandgenerateybdbe1b.message", "只壓縮所選月份，生成 yyyyMM_manual.zip；已存在則加序號，不覆蓋。"),

        new("en-US", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "Only connectivity is tested, InitDb is not executed"),
        new("ja-JP", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "接続性のみをテストし、InitDbは実行されませんでした"),
        new("zh-CN", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "仅测试连通性，未执行 InitDb"),
        new("zh-HK", "ui.text.onlyconnectivityistestedinitdbisnotexecuted.message", "僅測試連通性，未執行 InitDb"),

        new("en-US", "ui.text.onlyforbusinessandenvironmentusewithinth9040c2.message", "3. Only for business and environment use within the authorized scope."),
        new("ja-JP", "ui.text.onlyforbusinessandenvironmentusewithinth9040c2.message", "3. 許可された範囲内でのビジネスおよび環境での使用のみ。"),
        new("zh-CN", "ui.text.onlyforbusinessandenvironmentusewithinth9040c2.message", "3. 仅限授权范围内的业务与环境使用。"),
        new("zh-HK", "ui.text.onlyforbusinessandenvironmentusewithinth9040c2.message", "3. 僅限授權范圍內的業務與環境使用。"),

        new("en-US", "ui.text.onlyorcanbeentered.message", "Only 1 or 0 can be entered."),
        new("ja-JP", "ui.text.onlyorcanbeentered.message", "1または0のみ入力できます。"),
        new("zh-CN", "ui.text.onlyorcanbeentered.message", "只能填写 1 或 0。"),
        new("zh-HK", "ui.text.onlyorcanbeentered.message", "只能填寫 1 或 0。"),

        new("en-US", "ui.text.openandclosenavigation.hint", "Open and close navigation"),
        new("ja-JP", "ui.text.openandclosenavigation.hint", "ナビゲーションを開閉する"),
        new("zh-CN", "ui.text.openandclosenavigation.hint", "开合导航"),
        new("zh-HK", "ui.text.openandclosenavigation.hint", "開合導航"),

        new("en-US", "ui.text.openusermanual.hint", "Open the guide."),
        new("ja-JP", "ui.text.openusermanual.hint", "使用マニュアルを開きます。"),
        new("zh-CN", "ui.text.openusermanual.hint", "打开使用手册。"),
        new("zh-HK", "ui.text.openusermanual.hint", "開啟使用手冊。"),

        new("en-US", "ui.text.operatingstatus.message", "Operating status"),
        new("ja-JP", "ui.text.operatingstatus.message", "操作状態"),
        new("zh-CN", "ui.text.operatingstatus.message", "操作状态"),
        new("zh-HK", "ui.text.operatingstatus.message", "操作狀態"),

        new("en-US", "ui.text.operation.message", "Operation"),
        new("ja-JP", "ui.text.operation.message", "操作"),
        new("zh-CN", "ui.text.operation.message", "操作"),
        new("zh-HK", "ui.text.operation.message", "操作"),

        new("en-US", "ui.text.operationfailed.error", "Operation failed"),
        new("ja-JP", "ui.text.operationfailed.error", "操作が失敗しました"),
        new("zh-CN", "ui.text.operationfailed.error", "操作失败"),
        new("zh-HK", "ui.text.operationfailed.error", "操作失敗"),

        new("en-US", "ui.text.operationlog.hint", "Operation logs"),
        new("ja-JP", "ui.text.operationlog.hint", "操作ログ"),
        new("zh-CN", "ui.text.operationlog.hint", "操作日志"),
        new("zh-HK", "ui.text.operationlog.hint", "操作日誌"),

        new("en-US", "ui.text.operationlog.title", "Operation logs"),
        new("ja-JP", "ui.text.operationlog.title", "操作ログ"),
        new("zh-CN", "ui.text.operationlog.title", "操作日志"),
        new("zh-HK", "ui.text.operationlog.title", "操作日誌"),

        new("en-US", "ui.text.operationlogtable.message", "Operation log table"),
        new("ja-JP", "ui.text.operationlogtable.message", "操作ログテーブル"),
        new("zh-CN", "ui.text.operationlogtable.message", "操作日志表"),
        new("zh-HK", "ui.text.operationlogtable.message", "操作日誌表"),

        new("en-US", "ui.text.operationtype.message", "Operation type"),
        new("ja-JP", "ui.text.operationtype.message", "操作タイプ"),
        new("zh-CN", "ui.text.operationtype.message", "操作类型"),
        new("zh-HK", "ui.text.operationtype.message", "操作類型"),

        new("en-US", "ui.text.operationtypecontainsspecialcharacte.invalid", "Operation type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.operationtypecontainsspecialcharacte.invalid", "操作タイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.operationtypecontainsspecialcharacte.invalid", "操作类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.operationtypecontainsspecialcharacte.invalid", "操作類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.operlogandfileloghavebeenwritten.message", "(OperLog and FileLog have been written)"),
        new("ja-JP", "ui.text.operlogandfileloghavebeenwritten.message", "(OperLogとFileLogは書き込まれています)"),
        new("zh-CN", "ui.text.operlogandfileloghavebeenwritten.message", "（已写 OperLog、FileLog）"),
        new("zh-HK", "ui.text.operlogandfileloghavebeenwritten.message", "（已寫 OperLog、FileLog）"),

        new("en-US", "ui.text.operlogandfileloghavebeenwrittenseetheloe9b07a.error", "(OperLog and FileLog have been written; see the log and database tables for failure details)"),
        new("ja-JP", "ui.text.operlogandfileloghavebeenwrittenseetheloe9b07a.error", "（OperLog と FileLog を書き込みました。失敗の詳細はログとデータベース表を参照してください）"),
        new("zh-CN", "ui.text.operlogandfileloghavebeenwrittenseetheloe9b07a.error", "（已写 OperLog、FileLog；失败详情见日志与数据库表）"),
        new("zh-HK", "ui.text.operlogandfileloghavebeenwrittenseetheloe9b07a.error", "（已寫 OperLog、FileLog；失敗詳情見日誌與資料庫表）"),

        new("en-US", "ui.text.operloghasbeenwritten.message", "(OperLog has been written)"),
        new("ja-JP", "ui.text.operloghasbeenwritten.message", "(OperLogが書き込まれています)"),
        new("zh-CN", "ui.text.operloghasbeenwritten.message", "（已写 OperLog）"),
        new("zh-HK", "ui.text.operloghasbeenwritten.message", "（已寫 OperLog）"),

        new("en-US", "ui.text.operloghasbeenwrittencompleteexceptionscbfec7b.message", "(OperLog has been written; complete exceptions can be found in the local log)"),
        new("ja-JP", "ui.text.operloghasbeenwrittencompleteexceptionscbfec7b.message", "(OperLog が書き込まれています。完全な例外はローカル ログで見つかります)"),
        new("zh-CN", "ui.text.operloghasbeenwrittencompleteexceptionscbfec7b.message", "（已写 OperLog；完整异常见本地日志）"),
        new("zh-HK", "ui.text.operloghasbeenwrittencompleteexceptionscbfec7b.message", "（已寫 OperLog；完整異常見本地日誌）"),

        new("en-US", "ui.text.opertypeopermethodfailedelapsedmsmserror.error", "{OperType} {OperMethod} failed {ElapsedMs}ms {Error}"),
        new("ja-JP", "ui.text.opertypeopermethodfailedelapsedmsmserror.error", "{OperType} {OperMethod} が失敗しました {ElapsedMs}ms {Error}"),
        new("zh-CN", "ui.text.opertypeopermethodfailedelapsedmsmserror.error", "{OperType} {OperMethod} 失败 {ElapsedMs}ms {Error}"),
        new("zh-HK", "ui.text.opertypeopermethodfailedelapsedmsmserror.error", "{OperType} {OperMethod} 失敗 {ElapsedMs}ms {Error}"),

        new("en-US", "ui.text.opticaldrive.label", "Optical drive "),
        new("ja-JP", "ui.text.opticaldrive.label", "光学ドライブ "),
        new("zh-CN", "ui.text.opticaldrive.label", "光驱 "),
        new("zh-HK", "ui.text.opticaldrive.label", "光驅 "),

        new("en-US", "ui.text.ormesaccdbmenuschedulelistorbtnmesaccdbschedule.placeholder", "MENU_MESACCDB_SCHEDULE"),
        new("ja-JP", "ui.text.ormesaccdbmenuschedulelistorbtnmesaccdbschedule.placeholder", "MENU_MESACCDB_SCHEDULE"),
        new("zh-CN", "ui.text.ormesaccdbmenuschedulelistorbtnmesaccdbschedule.placeholder", "MENU_MESACCDB_SCHEDULE"),
        new("zh-HK", "ui.text.ormesaccdbmenuschedulelistorbtnmesaccdbschedule.placeholder", "MENU_MESACCDB_SCHEDULE"),

        new("en-US", "ui.text.outofmemory.message", "Out of memory"),
        new("ja-JP", "ui.text.outofmemory.message", "メモリ不足"),
        new("zh-CN", "ui.text.outofmemory.message", "内存不足"),
        new("zh-HK", "ui.text.outofmemory.message", "記憶體不足"),

        new("en-US", "ui.text.pagenumber.hint", "Page number"),
        new("ja-JP", "ui.text.pagenumber.hint", "ページ番号"),
        new("zh-CN", "ui.text.pagenumber.hint", "页码"),
        new("zh-HK", "ui.text.pagenumber.hint", "頁碼"),

        new("en-US", "ui.text.pagepageindexpagecount.message", "Page {PageIndex} / {PageCount}"),
        new("ja-JP", "ui.text.pagepageindexpagecount.message", "ページ {PageIndex} / {PageCount}"),
        new("zh-CN", "ui.text.pagepageindexpagecount.message", "第 {PageIndex} / {PageCount} 页"),
        new("zh-HK", "ui.text.pagepageindexpagecount.message", "第 {PageIndex} / {PageCount} 頁"),

        new("en-US", "ui.text.pagerprefix.fragment", "Page"),
        new("ja-JP", "ui.text.pagerprefix.fragment", "ページ"),
        new("zh-CN", "ui.text.pagerprefix.fragment", "第"),
        new("zh-HK", "ui.text.pagerprefix.fragment", "第"),

        new("en-US", "ui.text.pagersuffix.fragment", "of {PageCount}"),
        new("ja-JP", "ui.text.pagersuffix.fragment", "/ {PageCount}"),
        new("zh-CN", "ui.text.pagersuffix.fragment", "页，共 {PageCount} 页"),
        new("zh-HK", "ui.text.pagersuffix.fragment", "頁，共 {PageCount} 頁"),

        new("en-US", "ui.text.pagesize.hint", "Rows per page"),
        new("ja-JP", "ui.text.pagesize.hint", "1ページの件数"),
        new("zh-CN", "ui.text.pagesize.hint", "每页条数"),
        new("zh-HK", "ui.text.pagesize.hint", "每頁條數"),

        new("en-US", "ui.text.pagesizepagesizeitemspage.message", "{PageSize} / page"),
        new("ja-JP", "ui.text.pagesizepagesizeitemspage.message", "{PageSize} 件/ページ"),
        new("zh-CN", "ui.text.pagesizepagesizeitemspage.message", "{PageSize}条/页"),
        new("zh-HK", "ui.text.pagesizepagesizeitemspage.message", "{PageSize}條/頁"),

        new("en-US", "ui.text.pageunit.label", "Page"),
        new("ja-JP", "ui.text.pageunit.label", "ページ"),
        new("zh-CN", "ui.text.pageunit.label", "页"),
        new("zh-HK", "ui.text.pageunit.label", "頁"),

        new("en-US", "ui.text.parentid.label", "Parent Id"),
        new("ja-JP", "ui.text.parentid.label", "親 Id"),
        new("zh-CN", "ui.text.parentid.label", "父 Id"),
        new("zh-HK", "ui.text.parentid.label", "父 Id"),

        new("en-US", "ui.text.parentid.invalid", "Parent menu Id is invalid."),
        new("ja-JP", "ui.text.parentid.invalid", "親メニュー Id が正しくありません。"),
        new("zh-CN", "ui.text.parentid.invalid", "父菜单 Id 不正确。"),
        new("zh-HK", "ui.text.parentid.invalid", "父選單 Id 不正確。"),

        new("en-US", "ui.text.parentpermissioncode.message", "Parent menu code"),
        new("ja-JP", "ui.text.parentpermissioncode.message", "親メニューコード"),
        new("zh-CN", "ui.text.parentpermissioncode.message", "父菜单编码"),
        new("zh-HK", "ui.text.parentpermissioncode.message", "父選單編碼"),

        new("en-US", "ui.text.parentpermissioncodecontainsspecialc.invalid", "Parent menu code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.parentpermissioncodecontainsspecialc.invalid", "親メニューコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.parentpermissioncodecontainsspecialc.invalid", "父菜单编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.parentpermissioncodecontainsspecialc.invalid", "父選單編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.passwordhash.message", "Password hash"),
        new("ja-JP", "ui.text.passwordhash.message", "パスワードハッシュ"),
        new("zh-CN", "ui.text.passwordhash.message", "密码哈希"),
        new("zh-HK", "ui.text.passwordhash.message", "密碼雜湊"),

        new("en-US", "ui.text.passwordmanagement.hint", "Update database, FTP, upload mail, and engineering-change mail passwords"),
        new("ja-JP", "ui.text.passwordmanagement.hint", "データベース、FTP、アップロードメール、設変メールのパスワードを更新"),
        new("zh-CN", "ui.text.passwordmanagement.hint", "更新数据库、FTP、上传邮件与设变邮件密码"),
        new("zh-HK", "ui.text.passwordmanagement.hint", "更新資料庫、FTP、上傳郵件與設變郵件密碼"),

        new("en-US", "ui.text.passwordmanagement.menu", "Password management"),
        new("ja-JP", "ui.text.passwordmanagement.menu", "パスワード管理"),
        new("zh-CN", "ui.text.passwordmanagement.menu", "密码管理"),
        new("zh-HK", "ui.text.passwordmanagement.menu", "密碼管理"),

        new("en-US", "ui.text.paused.message", "Paused"),
        new("ja-JP", "ui.text.paused.message", "一時停止"),
        new("zh-CN", "ui.text.paused.message", "暂停"),
        new("zh-HK", "ui.text.paused.message", "暫停"),

        new("en-US", "ui.text.permission.hint", "System menu"),
        new("ja-JP", "ui.text.permission.hint", "システムメニュー"),
        new("zh-CN", "ui.text.permission.hint", "系统菜单"),
        new("zh-HK", "ui.text.permission.hint", "系統選單"),

        new("en-US", "ui.text.permission.title", "System menu"),
        new("ja-JP", "ui.text.permission.title", "システムメニュー"),
        new("zh-CN", "ui.text.permission.title", "系统菜单"),
        new("zh-HK", "ui.text.permission.title", "系統選單"),

        new("en-US", "ui.text.permission2.message", "License"),
        new("ja-JP", "ui.text.permission2.message", "ライセンス"),
        new("zh-CN", "ui.text.permission2.message", "许可"),
        new("zh-HK", "ui.text.permission2.message", "許可"),

        new("en-US", "ui.text.permissionalreadyexists.message", "System menu already exists:"),
        new("ja-JP", "ui.text.permissionalreadyexists.message", "システムメニューは既に存在します："),
        new("zh-CN", "ui.text.permissionalreadyexists.message", "系统菜单已存在："),
        new("zh-HK", "ui.text.permissionalreadyexists.message", "系統選單已存在："),

        new("en-US", "ui.text.menucode.label", "Menu code"),
        new("ja-JP", "ui.text.menucode.label", "メニューコード"),
        new("zh-CN", "ui.text.menucode.label", "菜单编码"),
        new("zh-HK", "ui.text.menucode.label", "選單編碼"),

        new("en-US", "ui.text.menucode.hint", "Menu code"),
        new("ja-JP", "ui.text.menucode.hint", "メニューコード"),
        new("zh-CN", "ui.text.menucode.hint", "菜单编码"),
        new("zh-HK", "ui.text.menucode.hint", "選單編碼"),

        new("en-US", "ui.text.menucode.invalid", "Menu code format is invalid."),
        new("ja-JP", "ui.text.menucode.invalid", "メニューコードの形式が正しくありません。"),
        new("zh-CN", "ui.text.menucode.invalid", "菜单编码格式不正确。"),
        new("zh-HK", "ui.text.menucode.invalid", "選單編碼格式不正確。"),

        new("en-US", "ui.text.menuname.label", "Menu name"),
        new("ja-JP", "ui.text.menuname.label", "メニュー名"),
        new("zh-CN", "ui.text.menuname.label", "菜单名称"),
        new("zh-HK", "ui.text.menuname.label", "選單名稱"),

        new("en-US", "ui.text.menutype.label", "Menu type"),
        new("ja-JP", "ui.text.menutype.label", "メニュータイプ"),
        new("zh-CN", "ui.text.menutype.label", "菜单类型"),
        new("zh-HK", "ui.text.menutype.label", "選單類型"),

        new("en-US", "ui.text.permissionencoding.label", "Permission code"),
        new("ja-JP", "ui.text.permissionencoding.label", "権限コード"),
        new("zh-CN", "ui.text.permissionencoding.label", "权限编码"),
        new("zh-HK", "ui.text.permissionencoding.label", "權限編碼"),

        new("en-US", "ui.text.permissioncode.label", "Permission code"),
        new("ja-JP", "ui.text.permissioncode.label", "権限コード"),
        new("zh-CN", "ui.text.permissioncode.label", "权限编码"),
        new("zh-HK", "ui.text.permissioncode.label", "權限編碼"),

        new("en-US", "ui.text.permissioncodecontainsspecialcharact.invalid", "Permission code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.permissioncodecontainsspecialcharact.invalid", "権限コードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.permissioncodecontainsspecialcharact.invalid", "权限编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.permissioncodecontainsspecialcharact.invalid", "權限編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.permissioncodenameandtypecannotbeempty.required", "Permission code, name and type cannot be empty."),
        new("ja-JP", "ui.text.permissioncodenameandtypecannotbeempty.required", "権限コード、名称、タイプは空にできません。"),
        new("zh-CN", "ui.text.permissioncodenameandtypecannotbeempty.required", "权限编码、名称和类型不能为空。"),
        new("zh-HK", "ui.text.permissioncodenameandtypecannotbeempty.required", "權限編碼、名稱和類型不能為空。"),

        new("en-US", "ui.text.permissioncodenametype.placeholder", "Menu code / name / type / permission code"),
        new("ja-JP", "ui.text.permissioncodenametype.placeholder", "メニューコード / 名前 / タイプ / 権限コード"),
        new("zh-CN", "ui.text.permissioncodenametype.placeholder", "菜单编码 / 名称 / 类型 / 权限编码"),
        new("zh-HK", "ui.text.permissioncodenametype.placeholder", "選單編碼 / 名稱 / 類型 / 權限編碼"),

        new("en-US", "ui.text.permissioncodeselected.message", "Permission code selected:"),
        new("ja-JP", "ui.text.permissioncodeselected.message", "選択済みの権限コード："),
        new("zh-CN", "ui.text.permissioncodeselected.message", "已选用权限编码："),
        new("zh-HK", "ui.text.permissioncodeselected.message", "已選用權限編碼："),

        new("en-US", "ui.text.permissiondoesnotexist.message", "System menu does not exist."),
        new("ja-JP", "ui.text.permissiondoesnotexist.message", "システムメニューが存在しません。"),
        new("zh-CN", "ui.text.permissiondoesnotexist.message", "系统菜单不存在。"),
        new("zh-HK", "ui.text.permissiondoesnotexist.message", "系統選單不存在。"),

        new("en-US", "ui.text.permissioninformationtable.message", "System menu table"),
        new("ja-JP", "ui.text.permissioninformationtable.message", "システムメニュー表"),
        new("zh-CN", "ui.text.permissioninformationtable.message", "系统菜单表"),
        new("zh-HK", "ui.text.permissioninformationtable.message", "系統選單表"),

        new("en-US", "ui.text.permissionmanagement.hint", "Identity"),
        new("ja-JP", "ui.text.permissionmanagement.hint", "ユーザー認証"),
        new("zh-CN", "ui.text.permissionmanagement.hint", "身份认证"),
        new("zh-HK", "ui.text.permissionmanagement.hint", "身份認證"),

        new("en-US", "ui.text.permissionmanagement.menu", "Identity"),
        new("ja-JP", "ui.text.permissionmanagement.menu", "ユーザー認証"),
        new("zh-CN", "ui.text.permissionmanagement.menu", "身份认证"),
        new("zh-HK", "ui.text.permissionmanagement.menu", "身份認證"),

        new("en-US", "ui.text.permissionname.message", "Menu name"),
        new("ja-JP", "ui.text.permissionname.message", "メニュー名"),
        new("zh-CN", "ui.text.permissionname.message", "菜单名称"),
        new("zh-HK", "ui.text.permissionname.message", "選單名稱"),

        new("en-US", "ui.text.permissionnameandtypecannotbeempty.required", "Menu name and type cannot be empty."),
        new("ja-JP", "ui.text.permissionnameandtypecannotbeempty.required", "メニュー名とタイプは空にできません。"),
        new("zh-CN", "ui.text.permissionnameandtypecannotbeempty.required", "菜单名称和类型不能为空。"),
        new("zh-HK", "ui.text.permissionnameandtypecannotbeempty.required", "選單名稱和類型不能為空。"),

        new("en-US", "ui.text.permissionnamecontainsspecialcharact.invalid", "Menu name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.permissionnamecontainsspecialcharact.invalid", "メニュー名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.permissionnamecontainsspecialcharact.invalid", "菜单名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.permissionnamecontainsspecialcharact.invalid", "選單名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.permissionquery.message", "Query system menus"),
        new("ja-JP", "ui.text.permissionquery.message", "システムメニューの照会"),
        new("zh-CN", "ui.text.permissionquery.message", "系统菜单查询"),
        new("zh-HK", "ui.text.permissionquery.message", "系統選單查詢"),

        new("en-US", "ui.text.permissionshavebeenadded.message", "System menus have been added:"),
        new("ja-JP", "ui.text.permissionshavebeenadded.message", "システムメニューが追加されました："),
        new("zh-CN", "ui.text.permissionshavebeenadded.message", "已新增系统菜单："),
        new("zh-HK", "ui.text.permissionshavebeenadded.message", "已新增系統選單："),

        new("en-US", "ui.text.permissionshavebeenrefreshed.message", "System menus have been refreshed"),
        new("ja-JP", "ui.text.permissionshavebeenrefreshed.message", "システムメニューが更新されました"),
        new("zh-CN", "ui.text.permissionshavebeenrefreshed.message", "系统菜单已刷新"),
        new("zh-HK", "ui.text.permissionshavebeenrefreshed.message", "系統選單已重新整理"),

        new("en-US", "ui.text.permissionsloaded.success", "System menus loaded"),
        new("ja-JP", "ui.text.permissionsloaded.success", "システムメニューの読み込みが完了しました"),
        new("zh-CN", "ui.text.permissionsloaded.success", "系统菜单加载完成"),
        new("zh-HK", "ui.text.permissionsloaded.success", "系統選單載入完成"),

        new("en-US", "ui.text.permissionsrefresh.message", "Refresh system menus"),
        new("ja-JP", "ui.text.permissionsrefresh.message", "システムメニューの更新"),
        new("zh-CN", "ui.text.permissionsrefresh.message", "系统菜单刷新"),
        new("zh-HK", "ui.text.permissionsrefresh.message", "系統選單重新整理"),

        new("en-US", "ui.text.permissionsremoved.message", "System menus removed:"),
        new("ja-JP", "ui.text.permissionsremoved.message", "システムメニューが削除されました："),
        new("zh-CN", "ui.text.permissionsremoved.message", "已删除系统菜单："),
        new("zh-HK", "ui.text.permissionsremoved.message", "已刪除系統選單："),

        new("en-US", "ui.text.permissiontype.message", "Menu type"),
        new("ja-JP", "ui.text.permissiontype.message", "メニュータイプ"),
        new("zh-CN", "ui.text.permissiontype.message", "菜单类型"),
        new("zh-HK", "ui.text.permissiontype.message", "選單類型"),

        new("en-US", "ui.text.permissiontypecontainsspecialcharact.invalid", "Menu type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.permissiontypecontainsspecialcharact.invalid", "メニュータイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.permissiontypecontainsspecialcharact.invalid", "菜单类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.permissiontypecontainsspecialcharact.invalid", "選單類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.permissiontypemustbeallmenuorbutton.message", "Menu type must be All, Menu, or Button."),
        new("ja-JP", "ui.text.permissiontypemustbeallmenuorbutton.message", "メニュータイプは、すべて、メニュー、またはボタンのいずれかでなければなりません。"),
        new("zh-CN", "ui.text.permissiontypemustbeallmenuorbutton.message", "菜单类型必须是全部、菜单或按钮。"),
        new("zh-HK", "ui.text.permissiontypemustbeallmenuorbutton.message", "選單類型必須是全部、選單或按鈕。"),

        new("en-US", "ui.text.permname.invalid", "Menu name format is invalid."),
        new("ja-JP", "ui.text.permname.invalid", "メニュー名の形式が正しくありません。"),
        new("zh-CN", "ui.text.permname.invalid", "菜单名称格式不正确。"),
        new("zh-HK", "ui.text.permname.invalid", "選單名稱格式不正確。"),

        new("en-US", "ui.text.permrecords.fragment", " system menu records."),
        new("ja-JP", "ui.text.permrecords.fragment", " 件のシステムメニュー。"),
        new("zh-CN", "ui.text.permrecords.fragment", " 条系统菜单。"),
        new("zh-HK", "ui.text.permrecords.fragment", " 條系統選單。"),

        new("en-US", "ui.text.permrecordsirreversible.fragment", " system menu records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.permrecordsirreversible.fragment", " 件のシステムメニューを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.permrecordsirreversible.fragment", " 条系统菜单？删除后不可恢复。"),
        new("zh-HK", "ui.text.permrecordsirreversible.fragment", " 條系統選單？刪除後不可恢復。"),

        new("en-US", "ui.text.perpage.message", "Per page"),
        new("ja-JP", "ui.text.perpage.message", "1ページあたり"),
        new("zh-CN", "ui.text.perpage.message", "每页"),
        new("zh-HK", "ui.text.perpage.message", "每頁"),

        new("en-US", "ui.text.physicaldisk.label", "Physical disk "),
        new("ja-JP", "ui.text.physicaldisk.label", "物理ディスク "),
        new("zh-CN", "ui.text.physicaldisk.label", "物理磁盘 "),
        new("zh-HK", "ui.text.physicaldisk.label", "物理磁碟 "),

        new("en-US", "ui.text.planneddeliverydays.message", "Planned delivery days"),
        new("ja-JP", "ui.text.planneddeliverydays.message", "計画納入日数"),
        new("zh-CN", "ui.text.planneddeliverydays.message", "计划交货天数"),
        new("zh-HK", "ui.text.planneddeliverydays.message", "計劃交貨天數"),

        new("en-US", "ui.text.planneddeliverydayscontainsspecialch.invalid", "Planned delivery days contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.planneddeliverydayscontainsspecialch.invalid", "計画納入日数に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.planneddeliverydayscontainsspecialch.invalid", "计划交货天数包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.planneddeliverydayscontainsspecialch.invalid", "計劃交貨天數包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.pleasedownloadthecorrectaceprocessbitsbiaf5cb7.success", "Please download the correct {ace.ProcessBits} bit driver and reopen this program after the installation is complete."),
        new("ja-JP", "ui.text.pleasedownloadthecorrectaceprocessbitsbiaf5cb7.success", "正しい{ace.ProcessBits}ビットのドライバーをダウンロードし、インストールが完了したらこのプログラムを再度開いてください。"),
        new("zh-CN", "ui.text.pleasedownloadthecorrectaceprocessbitsbiaf5cb7.success", "请下载正确的 {ace.ProcessBits} 位驱动，安装完成后重新打开本程序。"),
        new("zh-HK", "ui.text.pleasedownloadthecorrectaceprocessbitsbiaf5cb7.success", "請下載正確的 {ace.ProcessBits} 位驅動，安裝完成後重新開啟本程式。"),

        new("en-US", "ui.text.pleasedownloadthecorrectprocessbitsbitdra824dd.success", "Please download the correct {processBits} bit driver and reopen this program after the installation is complete."),
        new("ja-JP", "ui.text.pleasedownloadthecorrectprocessbitsbitdra824dd.success", "正しい{processBits}ビットのドライバーをダウンロードし、インストールが完了したらこのプログラムを再度開いてください。"),
        new("zh-CN", "ui.text.pleasedownloadthecorrectprocessbitsbitdra824dd.success", "请下载正确的 {processBits} 位驱动，安装完成后重新打开本程序。"),
        new("zh-HK", "ui.text.pleasedownloadthecorrectprocessbitsbitdra824dd.success", "請下載正確的 {processBits} 位驅動，安裝完成後重新開啟本程式。"),

        new("en-US", "ui.text.pleasedownloadthetemplatefirstfillin.status", "Please download the template first, fill in the headers and then upload it to Excel."),
        new("ja-JP", "ui.text.pleasedownloadthetemplatefirstfillin.status", "まずテンプレートをダウンロードし、ヘッダーに従って入力してからExcelをアップロードしてください。"),
        new("zh-CN", "ui.text.pleasedownloadthetemplatefirstfillin.status", "请先下载模板，按表头填写后再上传 Excel。"),
        new("zh-HK", "ui.text.pleasedownloadthetemplatefirstfillin.status", "請先下載模板，按表頭填寫後再上傳 Excel。"),

        new("en-US", "ui.text.pleasedownloadthetemplatefirstfillintheh24791b.message", "Please download the template first, fill in the headers and then upload the CSV."),
        new("ja-JP", "ui.text.pleasedownloadthetemplatefirstfillintheh24791b.message", "まずテンプレートをダウンロードし、ヘッダーに従って入力してからCSVをアップロードしてください。"),
        new("zh-CN", "ui.text.pleasedownloadthetemplatefirstfillintheh24791b.message", "请先下载模板，按表头填写后再上传 CSV。"),
        new("zh-HK", "ui.text.pleasedownloadthetemplatefirstfillintheh24791b.message", "請先下載模板，按表頭填寫後再上傳 CSV。"),

        new("en-US", "ui.text.pleaseenter.placeholder", "Enter {Name}"),
        new("ja-JP", "ui.text.pleaseenter.placeholder", "{Name}を入力してください"),
        new("zh-CN", "ui.text.pleaseenter.placeholder", "请输入{Name}"),
        new("zh-HK", "ui.text.pleaseenter.placeholder", "請輸入{Name}"),

        new("en-US", "ui.text.pleaseenterausername.required", "Please enter a user code."),
        new("ja-JP", "ui.text.pleaseenterausername.required", "ユーザーコードを入力してください。"),
        new("zh-CN", "ui.text.pleaseenterausername.required", "请输入用户编码。"),
        new("zh-HK", "ui.text.pleaseenterausername.required", "請輸入用戶編碼。"),

        new("en-US", "ui.text.pleaseenterkeywordquery.message", "Please enter a keyword to query"),
        new("ja-JP", "ui.text.pleaseenterkeywordquery.message", "キーワードを入力して検索してください"),
        new("zh-CN", "ui.text.pleaseenterkeywordquery.message", "请输入关键字查询"),
        new("zh-HK", "ui.text.pleaseenterkeywordquery.message", "請輸入關鍵字查詢"),

        new("en-US", "ui.text.pleaseenterthekeyword.message", "Please enter the keyword ("),
        new("ja-JP", "ui.text.pleaseenterthekeyword.message", "キーワードを入力してください（"),
        new("zh-CN", "ui.text.pleaseenterthekeyword.message", "请输入关键字（"),
        new("zh-HK", "ui.text.pleaseenterthekeyword.message", "請輸入關鍵字（"),

        new("en-US", "ui.text.pleaseenterthevalidtimeintheformathhmmss.required", "Please enter the valid time in the format HH:mm:ss."),
        new("ja-JP", "ui.text.pleaseenterthevalidtimeintheformathhmmss.required", "有効な時刻をHH:mm:ssの形式で入力してください。"),
        new("zh-CN", "ui.text.pleaseenterthevalidtimeintheformathhmmss.required", "请输入有效时间，格式 HH:mm:ss。"),
        new("zh-HK", "ui.text.pleaseenterthevalidtimeintheformathhmmss.required", "請輸入有效時間，格式 HH:mm:ss。"),

        new("en-US", "ui.text.pleaseenteruser.placeholder", "Please enter a user code"),
        new("ja-JP", "ui.text.pleaseenteruser.placeholder", "ユーザーコードを入力してください"),
        new("zh-CN", "ui.text.pleaseenteruser.placeholder", "请输入用户编码"),
        new("zh-HK", "ui.text.pleaseenteruser.placeholder", "請輸入用戶編碼"),

        new("en-US", "ui.text.pleasefillinthedatabase.required", "Please fill in the database."),
        new("ja-JP", "ui.text.pleasefillinthedatabase.required", "データベースを入力してください。"),
        new("zh-CN", "ui.text.pleasefillinthedatabase.required", "请填写数据库。"),
        new("zh-HK", "ui.text.pleasefillinthedatabase.required", "請填寫資料庫。"),

        new("en-US", "ui.text.pleasefillintheserver.required", "Please fill in the server."),
        new("ja-JP", "ui.text.pleasefillintheserver.required", "サーバーを入力してください。"),
        new("zh-CN", "ui.text.pleasefillintheserver.required", "请填写服务器。"),
        new("zh-HK", "ui.text.pleasefillintheserver.required", "請填寫伺服器。"),

        new("en-US", "ui.text.pleasefillintheuser.required", "Please fill in the database user."),
        new("ja-JP", "ui.text.pleasefillintheuser.required", "データベースユーザーを入力してください。"),
        new("zh-CN", "ui.text.pleasefillintheuser.required", "请填写数据库用户。"),
        new("zh-HK", "ui.text.pleasefillintheuser.required", "請填寫資料庫用戶。"),

        new("en-US", "ui.text.pleasequerythedatafirstandthenexportit.message", "Please query the data first and then export it."),
        new("ja-JP", "ui.text.pleasequerythedatafirstandthenexportit.message", "データをエクスポートする前に、まずデータを検索してください。"),
        new("zh-CN", "ui.text.pleasequerythedatafirstandthenexportit.message", "请先查询出数据再导出。"),
        new("zh-HK", "ui.text.pleasequerythedatafirstandthenexportit.message", "請先查詢出資料再匯出。"),

        new("en-US", "ui.text.pleaseselect.placeholder", "Select {Name}"),
        new("ja-JP", "ui.text.pleaseselect.placeholder", "{Name}を選択してください"),
        new("zh-CN", "ui.text.pleaseselect.placeholder", "请选择{Name}"),
        new("zh-HK", "ui.text.pleaseselect.placeholder", "請選擇{Name}"),

        new("en-US", "ui.text.pleaseselectadatarootdirectory.required", "Please select a data root directory."),
        new("ja-JP", "ui.text.pleaseselectadatarootdirectory.required", "データルートディレクトリを選択してください。"),
        new("zh-CN", "ui.text.pleaseselectadatarootdirectory.required", "请选择数据根目录。"),
        new("zh-HK", "ui.text.pleaseselectadatarootdirectory.required", "請選擇資料根目錄。"),

        new("en-US", "ui.text.pleaseselectastartdate.required", "Please select a start date."),
        new("ja-JP", "ui.text.pleaseselectastartdate.required", "開始日を選択してください。"),
        new("zh-CN", "ui.text.pleaseselectastartdate.required", "请选择开始日期。"),
        new("zh-HK", "ui.text.pleaseselectastartdate.required", "請選擇開始日期。"),

        new("en-US", "ui.text.pleaseselectatleastoneweekforweeklytasks.message", "Please select at least one week for weekly tasks."),
        new("ja-JP", "ui.text.pleaseselectatleastoneweekforweeklytasks.message", "毎週のタスクには、少なくとも1週間を選択してください。"),
        new("zh-CN", "ui.text.pleaseselectatleastoneweekforweeklytasks.message", "每周任务请至少选择一个星期。"),
        new("zh-HK", "ui.text.pleaseselectatleastoneweekforweeklytasks.message", "每周任務請至少選擇一個星期。"),

        new("en-US", "ui.text.pleaseselectavalidtime.required", "Please select a valid time."),
        new("ja-JP", "ui.text.pleaseselectavalidtime.required", "有効な時間を選択してください。"),
        new("zh-CN", "ui.text.pleaseselectavalidtime.required", "请选择有效时间。"),
        new("zh-HK", "ui.text.pleaseselectavalidtime.required", "請選擇有效時間。"),

        new("en-US", "ui.text.pleaseselectayearandmonth.required", "Please select a year and month."),
        new("ja-JP", "ui.text.pleaseselectayearandmonth.required", "年月を選択してください。"),
        new("zh-CN", "ui.text.pleaseselectayearandmonth.required", "请选择年月。"),
        new("zh-HK", "ui.text.pleaseselectayearandmonth.required", "請選擇年月。"),

        new("en-US", "ui.text.pleaseselectoncedailyweeklyormonthly.required", "Please select once, daily, weekly or monthly."),
        new("ja-JP", "ui.text.pleaseselectoncedailyweeklyormonthly.required", "1回、毎日、毎週、または毎月から選択してください。"),
        new("zh-CN", "ui.text.pleaseselectoncedailyweeklyormonthly.required", "请选择一次、每天、每周或每月。"),
        new("zh-HK", "ui.text.pleaseselectoncedailyweeklyormonthly.required", "請選擇一次、每天、每周或每月。"),

        new("en-US", "ui.text.pleaseselecttheexportscope.required", "Please select the export scope."),
        new("ja-JP", "ui.text.pleaseselecttheexportscope.required", "エクスポート範囲を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheexportscope.required", "请选择导出范围。"),
        new("zh-HK", "ui.text.pleaseselecttheexportscope.required", "請選擇匯出范圍。"),

        new("en-US", "ui.text.pleaseselectthepermissionsyouwanttodeletefirst.message", "Please select the system menus you want to delete first."),
        new("ja-JP", "ui.text.pleaseselectthepermissionsyouwanttodeletefirst.message", "まず、削除するシステムメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthepermissionsyouwanttodeletefirst.message", "请先选择要删除的系统菜单。"),
        new("zh-HK", "ui.text.pleaseselectthepermissionsyouwanttodeletefirst.message", "請先選擇要刪除的系統選單。"),

        new("en-US", "ui.text.pleaseselectthepermissionsyouwanttoeditfirst.message", "Please select the system menus you want to edit first."),
        new("ja-JP", "ui.text.pleaseselectthepermissionsyouwanttoeditfirst.message", "まず、編集するシステムメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselectthepermissionsyouwanttoeditfirst.message", "请先选择要编辑的系统菜单。"),
        new("zh-HK", "ui.text.pleaseselectthepermissionsyouwanttoeditfirst.message", "請先選擇要編輯的系統選單。"),

        new("en-US", "ui.text.pleaseselecttherolepermissionsyouwanttodae9fde.message", "Please select the role menus you want to delete first."),
        new("ja-JP", "ui.text.pleaseselecttherolepermissionsyouwanttodae9fde.message", "まず、削除するロールメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttherolepermissionsyouwanttodae9fde.message", "请先选择要删除的角色菜单。"),
        new("zh-HK", "ui.text.pleaseselecttherolepermissionsyouwanttodae9fde.message", "請先選擇要刪除的角色選單。"),

        new("en-US", "ui.text.pleaseselecttherolepermissionsyouwanttoeditfirst.message", "Please select the role menus you want to edit first."),
        new("ja-JP", "ui.text.pleaseselecttherolepermissionsyouwanttoeditfirst.message", "まず、編集するロールメニューを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttherolepermissionsyouwanttoeditfirst.message", "请先选择要编辑的角色菜单。"),
        new("zh-HK", "ui.text.pleaseselecttherolepermissionsyouwanttoeditfirst.message", "請先選擇要編輯的角色選單。"),

        new("en-US", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "Please select the role you want to delete first."),
        new("ja-JP", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "まず、削除するロールを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "请先选择要删除的角色。"),
        new("zh-HK", "ui.text.pleaseselecttheroleyouwanttodeletefirst.message", "請先選擇要刪除的角色。"),

        new("en-US", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "Please select the role you want to edit first."),
        new("ja-JP", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "まず、編集するロールを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "请先选择要编辑的角色。"),
        new("zh-HK", "ui.text.pleaseselecttheroleyouwanttoeditfirst.message", "請先選擇要編輯的角色。"),

        new("en-US", "ui.text.pleaseselecttheuserroletodeletefirst.message", "Please select the user role to delete first."),
        new("ja-JP", "ui.text.pleaseselecttheuserroletodeletefirst.message", "まず、削除するユーザーの役割を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheuserroletodeletefirst.message", "请先选择要删除的角色用户。"),
        new("zh-HK", "ui.text.pleaseselecttheuserroletodeletefirst.message", "請先選擇要刪除的角色用戶。"),

        new("en-US", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "Please select the user role you want to edit first."),
        new("ja-JP", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "まず、編集するユーザーの役割を選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "请先选择要编辑的角色用户。"),
        new("zh-HK", "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message", "請先選擇要編輯的角色用戶。"),

        new("en-US", "ui.text.pleaseselecttheusertodeletefirst.message", "Please select the user to delete first."),
        new("ja-JP", "ui.text.pleaseselecttheusertodeletefirst.message", "まず、削除するユーザーを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheusertodeletefirst.message", "请先选择要删除的用户。"),
        new("zh-HK", "ui.text.pleaseselecttheusertodeletefirst.message", "請先選擇要刪除的用戶。"),

        new("en-US", "ui.text.pleaseselecttheusertoeditfirst.message", "Please select the user to edit first."),
        new("ja-JP", "ui.text.pleaseselecttheusertoeditfirst.message", "まず、編集するユーザーを選択してください。"),
        new("zh-CN", "ui.text.pleaseselecttheusertoeditfirst.message", "请先选择要编辑的用户。"),
        new("zh-HK", "ui.text.pleaseselecttheusertoeditfirst.message", "請先選擇要編輯的用戶。"),

        new("en-US", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "Please select what you want to delete firstTranslation。"),
        new("ja-JP", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "削除する翻訳を先に選択してください。"),
        new("zh-CN", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "请先选择要删除的翻译。"),
        new("zh-HK", "ui.text.pleaseselectwhatyouwanttodeletefirst.status", "請先選擇要刪除的翻譯。"),

        new("en-US", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "Please select what you want to delete firstLanguage。"),
        new("ja-JP", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "削除する言語を先に選択してください。"),
        new("zh-CN", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "请先选择要删除的语言。"),
        new("zh-HK", "ui.text.pleaseselectwhatyouwanttodeletefirst2.status", "請先選擇要刪除的語言。"),

        new("en-US", "ui.text.points.message", "Points"),
        new("ja-JP", "ui.text.points.message", "ポイント"),
        new("zh-CN", "ui.text.points.message", "分"),
        new("zh-HK", "ui.text.points.message", "分"),

        new("en-US", "ui.text.port.label", "Port"),
        new("ja-JP", "ui.text.port.label", "ポート"),
        new("zh-CN", "ui.text.port.label", "端口"),
        new("zh-HK", "ui.text.port.label", "端口"),

        new("en-US", "ui.text.postpone.fragment", ", postpone"),
        new("ja-JP", "ui.text.postpone.fragment", "、延期"),
        new("zh-CN", "ui.text.postpone.fragment", "，延后 "),
        new("zh-HK", "ui.text.postpone.fragment", "，延後 "),

        new("en-US", "ui.text.pp10.invalid", "PP number cannot exceed 10 characters"),
        new("ja-JP", "ui.text.pp10.invalid", "PP番号は10文字を超えることはできません"),
        new("zh-CN", "ui.text.pp10.invalid", "PP番号长度不能超过10个字符"),
        new("zh-HK", "ui.text.pp10.invalid", "PP番號長度不能超過10個字元"),

        new("en-US", "ui.text.ppnumber.message", "PP number"),
        new("ja-JP", "ui.text.ppnumber.message", "PP番号"),
        new("zh-CN", "ui.text.ppnumber.message", "PP番号"),
        new("zh-HK", "ui.text.ppnumber.message", "PP番號"),

        new("en-US", "ui.text.ppnumbercontainsspecialcharactersple.invalid", "PP number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.ppnumbercontainsspecialcharactersple.invalid", "PP番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.ppnumbercontainsspecialcharactersple.invalid", "PP番号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.ppnumbercontainsspecialcharactersple.invalid", "PP番號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.previouspage.hint", "Previous page"),
        new("ja-JP", "ui.text.previouspage.hint", "前ページ"),
        new("zh-CN", "ui.text.previouspage.hint", "上一页"),
        new("zh-HK", "ui.text.previouspage.hint", "上一頁"),

        new("en-US", "ui.text.pricecontrol.message", "Price control"),
        new("ja-JP", "ui.text.pricecontrol.message", "価格管理"),
        new("zh-CN", "ui.text.pricecontrol.message", "价格控制"),
        new("zh-HK", "ui.text.pricecontrol.message", "價格控制"),

        new("en-US", "ui.text.pricecontrolcontainsspecialcharacter.invalid", "Price control contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.pricecontrolcontainsspecialcharacter.invalid", "価格管理に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.pricecontrolcontainsspecialcharacter.invalid", "价格控制包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.pricecontrolcontainsspecialcharacter.invalid", "價格控制包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.priceunit.message", "Price unit"),
        new("ja-JP", "ui.text.priceunit.message", "価格単位"),
        new("zh-CN", "ui.text.priceunit.message", "价格单位"),
        new("zh-HK", "ui.text.priceunit.message", "價格單位"),

        new("en-US", "ui.text.priceunitcontainsspecialcharacterspl.invalid", "Price unit contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.priceunitcontainsspecialcharacterspl.invalid", "価格単位に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.priceunitcontainsspecialcharacterspl.invalid", "价格单位包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.priceunitcontainsspecialcharacterspl.invalid", "價格單位包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.primarykeyguid.message", "Primary key GUID"),
        new("ja-JP", "ui.text.primarykeyguid.message", "主キーGUID"),
        new("zh-CN", "ui.text.primarykeyguid.message", "主键 GUID"),
        new("zh-HK", "ui.text.primarykeyguid.message", "主鍵 GUID"),

        new("en-US", "ui.text.primarykeyid.message", "Primary key ID"),
        new("ja-JP", "ui.text.primarykeyid.message", "主キーID"),
        new("zh-CN", "ui.text.primarykeyid.message", "主键 Id"),
        new("zh-HK", "ui.text.primarykeyid.message", "主鍵 Id"),

        new("en-US", "ui.text.printerinfo.label", "Printer information"),
        new("ja-JP", "ui.text.printerinfo.label", "プリンター情報"),
        new("zh-CN", "ui.text.printerinfo.label", "打印机信息"),
        new("zh-HK", "ui.text.printerinfo.label", "印表機資訊"),

        new("en-US", "ui.text.printing.status", "Printing"),
        new("ja-JP", "ui.text.printing.status", "印刷中"),
        new("zh-CN", "ui.text.printing.status", "正在打印"),
        new("zh-HK", "ui.text.printing.status", "正在列印"),

        new("en-US", "ui.text.process.message", "Process"),
        new("ja-JP", "ui.text.process.message", "プロセス"),
        new("zh-CN", "ui.text.process.message", "处理"),
        new("zh-HK", "ui.text.process.message", "處理"),

        new("en-US", "ui.text.processing.status", "Processing"),
        new("ja-JP", "ui.text.processing.status", "処理中"),
        new("zh-CN", "ui.text.processing.status", "正在处理"),
        new("zh-HK", "ui.text.processing.status", "正在處理"),

        new("en-US", "ui.text.processingcompleted.success", "Processing completed"),
        new("ja-JP", "ui.text.processingcompleted.success", "処理が完了しました"),
        new("zh-CN", "ui.text.processingcompleted.success", "处理完成"),
        new("zh-HK", "ui.text.processingcompleted.success", "處理完成"),

        new("en-US", "ui.text.processingcompletionnotification.success", "Processing completion notification"),
        new("ja-JP", "ui.text.processingcompletionnotification.success", "処理完了通知"),
        new("zh-CN", "ui.text.processingcompletionnotification.success", "处理完成通知"),
        new("zh-HK", "ui.text.processingcompletionnotification.success", "處理完成通知"),

        new("en-US", "ui.text.processingfailed.error", "Processing failed"),
        new("ja-JP", "ui.text.processingfailed.error", "処理に失敗しました"),
        new("zh-CN", "ui.text.processingfailed.error", "处理失败"),
        new("zh-HK", "ui.text.processingfailed.error", "處理失敗"),

        new("en-US", "ui.text.processingfailed2.error", "Processing failed,"),
        new("ja-JP", "ui.text.processingfailed2.error", "処理に失敗しました、"),
        new("zh-CN", "ui.text.processingfailed2.error", "处理失败,"),
        new("zh-HK", "ui.text.processingfailed2.error", "處理失敗,"),

        new("en-US", "ui.text.processingskipped.message", "Processing skipped"),
        new("ja-JP", "ui.text.processingskipped.message", "処理がスキップされました"),
        new("zh-CN", "ui.text.processingskipped.message", "处理已跳过"),
        new("zh-HK", "ui.text.processingskipped.message", "處理已跳過"),

        new("en-US", "ui.text.processmessages.message", "Process messages"),
        new("ja-JP", "ui.text.processmessages.message", "プロセスメッセージ"),
        new("zh-CN", "ui.text.processmessages.message", "处理消息"),
        new("zh-HK", "ui.text.processmessages.message", "處理消息"),

        new("en-US", "ui.text.processunhandledexceptionisterminatingis45e2ea.message", "Process unhandled exception IsTerminating={IsTerminating} Object={Object}"),
        new("ja-JP", "ui.text.processunhandledexceptionisterminatingis45e2ea.message", "プロセスが例外を処理しませんでした IsTerminating={IsTerminating} Object={Object}"),
        new("zh-CN", "ui.text.processunhandledexceptionisterminatingis45e2ea.message", "进程未处理异常 IsTerminating={IsTerminating} Object={Object}"),
        new("zh-HK", "ui.text.processunhandledexceptionisterminatingis45e2ea.message", "進程未處理異常 IsTerminating={IsTerminating} Object={Object}"),

        new("en-US", "ui.text.procurementtype.message", "Procurement type"),
        new("ja-JP", "ui.text.procurementtype.message", "購買タイプ"),
        new("zh-CN", "ui.text.procurementtype.message", "采购类型"),
        new("zh-HK", "ui.text.procurementtype.message", "採購類型"),

        new("en-US", "ui.text.procurementtypecontainsspecialcharac.invalid", "Procurement type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.procurementtypecontainsspecialcharac.invalid", "購買タイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.procurementtypecontainsspecialcharac.invalid", "采购类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.procurementtypecontainsspecialcharac.invalid", "採購類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.produce.message", "Production"),
        new("ja-JP", "ui.text.produce.message", "生産"),
        new("zh-CN", "ui.text.produce.message", "生产"),
        new("zh-HK", "ui.text.produce.message", "生產"),

        new("en-US", "ui.text.product.message", "Product"),
        new("ja-JP", "ui.text.product.message", "製品"),
        new("zh-CN", "ui.text.product.message", "产品"),
        new("zh-HK", "ui.text.product.message", "產品"),

        new("en-US", "ui.text.productiondata.label", "Mes Data"),
        new("ja-JP", "ui.text.productiondata.label", "Mesデータ"),
        new("zh-CN", "ui.text.productiondata.label", "生产数据"),
        new("zh-HK", "ui.text.productiondata.label", "生產資料"),

        new("en-US", "ui.text.productiondatasinglefilefailedfile.error", "Production data single file failed {File}"),
        new("ja-JP", "ui.text.productiondatasinglefilefailedfile.error", "生産データ単一ファイルの作成に失敗しました {File}"),
        new("zh-CN", "ui.text.productiondatasinglefilefailedfile.error", "生产数据单文件失败 {File}"),
        new("zh-HK", "ui.text.productiondatasinglefilefailedfile.error", "生產資料單檔案失敗 {File}"),

        new("en-US", "ui.text.productiondatastartsexpectationfilesftp.message", "Production data starts Expectation=[{Files}] {Ftp}"),
        new("ja-JP", "ui.text.productiondatastartsexpectationfilesftp.message", "生産データの開始　期待値=[{Files}] {Ftp}"),
        new("zh-CN", "ui.text.productiondatastartsexpectationfilesftp.message", "生产数据开始 期望=[{Files}] {Ftp}"),
        new("zh-HK", "ui.text.productiondatastartsexpectationfilesftp.message", "生產資料開始 期望=[{Files}] {Ftp}"),

        new("en-US", "ui.text.products.message", "Products:"),
        new("ja-JP", "ui.text.products.message", "製品:"),
        new("zh-CN", "ui.text.products.message", "产品："),
        new("zh-HK", "ui.text.products.message", "產品："),

        new("en-US", "ui.text.profitcenter.message", "Profit center"),
        new("ja-JP", "ui.text.profitcenter.message", "利益センター"),
        new("zh-CN", "ui.text.profitcenter.message", "利润中心"),
        new("zh-HK", "ui.text.profitcenter.message", "利潤中心"),

        new("en-US", "ui.text.profitcentercontainsspecialcharacter.invalid", "Profit center contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.profitcentercontainsspecialcharacter.invalid", "利益センターに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.profitcentercontainsspecialcharacter.invalid", "利润中心包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.profitcentercontainsspecialcharacter.invalid", "利潤中心包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.programpath.message", "Program path"),
        new("ja-JP", "ui.text.programpath.message", "プログラムパス"),
        new("zh-CN", "ui.text.programpath.message", "程序路径"),
        new("zh-HK", "ui.text.programpath.message", "程式路徑"),

        new("en-US", "ui.text.progressstatus.message", "Progress status"),
        new("ja-JP", "ui.text.progressstatus.message", "進行状況"),
        new("zh-CN", "ui.text.progressstatus.message", "进行状况"),
        new("zh-HK", "ui.text.progressstatus.message", "進行狀況"),

        new("en-US", "ui.text.progressstatuscontainsspecialcharact.invalid", "Progress status contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.progressstatuscontainsspecialcharact.invalid", "進行状況に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.progressstatuscontainsspecialcharact.invalid", "进行状况包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.progressstatuscontainsspecialcharact.invalid", "進行狀況包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.proprietarysoftwareunauthorizedcopyingmo049f3b.message", "Proprietary software. Unauthorized copying, modification, distribution or other use is prohibited."),
        new("ja-JP", "ui.text.proprietarysoftwareunauthorizedcopyingmo049f3b.message", "専用ソフトウェア。許可なく複製、改変、配布、またはその他の目的で使用することはできません。"),
        new("zh-CN", "ui.text.proprietarysoftwareunauthorizedcopyingmo049f3b.message", "专有软件。未经授权不得复制、修改、分发或用于其他用途。"),
        new("zh-HK", "ui.text.proprietarysoftwareunauthorizedcopyingmo049f3b.message", "專有軟件。未經授權不得複製、修改、分發或用於其他用途。"),

        new("en-US", "ui.text.purchasinggroup.message", "Purchasing group"),
        new("ja-JP", "ui.text.purchasinggroup.message", "購買グループ"),
        new("zh-CN", "ui.text.purchasinggroup.message", "采购组"),
        new("zh-HK", "ui.text.purchasinggroup.message", "採購組"),

        new("en-US", "ui.text.purchasinggroupcontainsspecialcharac.invalid", "Purchasing group contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.purchasinggroupcontainsspecialcharac.invalid", "購買グループに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.purchasinggroupcontainsspecialcharac.invalid", "采购组包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.purchasinggroupcontainsspecialcharac.invalid", "採購組包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.quantity.message", "Quantity"),
        new("ja-JP", "ui.text.quantity.message", "数量"),
        new("zh-CN", "ui.text.quantity.message", "数量"),
        new("zh-HK", "ui.text.quantity.message", "數量"),

        new("en-US", "ui.text.query.fragment", ") to query"),
        new("ja-JP", "ui.text.query.fragment", "）で検索"),
        new("zh-CN", "ui.text.query.fragment", "）查询"),
        new("zh-HK", "ui.text.query.fragment", "）查詢"),

        new("en-US", "ui.text.query2.hint", "Query"),
        new("ja-JP", "ui.text.query2.hint", "検索"),
        new("zh-CN", "ui.text.query2.hint", "查询"),
        new("zh-HK", "ui.text.query2.hint", "查詢"),

        new("en-US", "ui.text.query2.label", "Query"),
        new("ja-JP", "ui.text.query2.label", "検索"),
        new("zh-CN", "ui.text.query2.label", "查询"),
        new("zh-HK", "ui.text.query2.label", "查詢"),

        new("en-US", "ui.text.queryexecutionlog.message", "Query execution log"),
        new("ja-JP", "ui.text.queryexecutionlog.message", "クエリ実行ログ"),
        new("zh-CN", "ui.text.queryexecutionlog.message", "查询执行日志"),
        new("zh-HK", "ui.text.queryexecutionlog.message", "查詢執行日誌"),

        new("en-US", "ui.text.querying.status", "Querying"),
        new("ja-JP", "ui.text.querying.status", "照会中"),
        new("zh-CN", "ui.text.querying.status", "正在查询"),
        new("zh-HK", "ui.text.querying.status", "正在查詢"),

        new("en-US", "ui.text.queryingfilelogs.status", "QueryingFile logs。"),
        new("ja-JP", "ui.text.queryingfilelogs.status", "ファイルログを検索しています。"),
        new("zh-CN", "ui.text.queryingfilelogs.status", "正在查询文件日志。"),
        new("zh-HK", "ui.text.queryingfilelogs.status", "正在查詢檔案日誌。"),

        new("en-US", "ui.text.queryinglogs.status", "Querying logs。"),
        new("ja-JP", "ui.text.queryinglogs.status", "システムログを検索しています。"),
        new("zh-CN", "ui.text.queryinglogs.status", "正在查询系统日志。"),
        new("zh-HK", "ui.text.queryinglogs.status", "正在查詢系統日誌。"),

        new("en-US", "ui.text.queryingoperationlogs.status", "QueryingOperation logs。"),
        new("ja-JP", "ui.text.queryingoperationlogs.status", "操作ログを検索しています。"),
        new("zh-CN", "ui.text.queryingoperationlogs.status", "正在查询操作日志。"),
        new("zh-HK", "ui.text.queryingoperationlogs.status", "正在查詢操作日誌。"),

        new("en-US", "ui.text.queryingruntimelogs.status", "QueryingRuntime logs。"),
        new("ja-JP", "ui.text.queryingruntimelogs.status", "実行ログを検索しています。"),
        new("zh-CN", "ui.text.queryingruntimelogs.status", "正在查询运行日志。"),
        new("zh-HK", "ui.text.queryingruntimelogs.status", "正在查詢運行日誌。"),

        new("en-US", "ui.text.queryingsystemlog.status", "Querying logs"),
        new("ja-JP", "ui.text.queryingsystemlog.status", "システムログを照会中"),
        new("zh-CN", "ui.text.queryingsystemlog.status", "正在查询系统日志"),
        new("zh-HK", "ui.text.queryingsystemlog.status", "正在查詢系統日誌"),

        new("en-US", "ui.text.querysystemlog.message", "Query logs"),
        new("ja-JP", "ui.text.querysystemlog.message", "ログを照会"),
        new("zh-CN", "ui.text.querysystemlog.message", "查询系统日志"),
        new("zh-HK", "ui.text.querysystemlog.message", "查詢系統日誌"),

        new("en-US", "ui.text.readinganduploading.status", "Reading and uploading"),
        new("ja-JP", "ui.text.readinganduploading.status", "読み取りとアップロード中"),
        new("zh-CN", "ui.text.readinganduploading.status", "正在读取并上传 "),
        new("zh-HK", "ui.text.readinganduploading.status", "正在讀取並上傳 "),

        new("en-US", "ui.text.readonly.message", "Read only"),
        new("ja-JP", "ui.text.readonly.message", "読み取り専用"),
        new("zh-CN", "ui.text.readonly.message", "只读"),
        new("zh-HK", "ui.text.readonly.message", "只讀"),

        new("en-US", "ui.text.ready.message", "Ready"),
        new("ja-JP", "ui.text.ready.message", "準備完了"),
        new("zh-CN", "ui.text.ready.message", "就绪"),
        new("zh-HK", "ui.text.ready.message", "就緒"),

        new("en-US", "ui.text.reasonforchange.message", "Reason for change"),
        new("ja-JP", "ui.text.reasonforchange.message", "二次変更理由"),
        new("zh-CN", "ui.text.reasonforchange.message", "次变更理由"),
        new("zh-HK", "ui.text.reasonforchange.message", "次變更理由"),

        new("en-US", "ui.text.reasonforchangecontainsspecialcharac.invalid", "Reason for change contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.reasonforchangecontainsspecialcharac.invalid", "二次変更理由に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.reasonforchangecontainsspecialcharac.invalid", "次变更理由包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.reasonforchangecontainsspecialcharac.invalid", "次變更理由包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.recipient.message", "Recipient"),
        new("ja-JP", "ui.text.recipient.message", "受信者"),
        new("zh-CN", "ui.text.recipient.message", "收件人"),
        new("zh-HK", "ui.text.recipient.message", "收件人"),

        new("en-US", "ui.text.records.fragment", " records → "),
        new("ja-JP", "ui.text.records.fragment", " 件 → "),
        new("zh-CN", "ui.text.records.fragment", " 笔 → "),
        new("zh-HK", "ui.text.records.fragment", " 筆 → "),

        new("en-US", "ui.text.refresh.hint", "Refresh"),
        new("ja-JP", "ui.text.refresh.hint", "更新"),
        new("zh-CN", "ui.text.refresh.hint", "刷新"),
        new("zh-HK", "ui.text.refresh.hint", "重新整理"),

        new("en-US", "ui.text.refresh.label", "Refresh"),
        new("ja-JP", "ui.text.refresh.label", "更新"),
        new("zh-CN", "ui.text.refresh.label", "刷新"),
        new("zh-HK", "ui.text.refresh.label", "重新整理"),

        new("en-US", "ui.text.reject.message", "Reject"),
        new("ja-JP", "ui.text.reject.message", "拒否"),
        new("zh-CN", "ui.text.reject.message", "拒绝"),
        new("zh-HK", "ui.text.reject.message", "拒絕"),

        new("en-US", "ui.text.relateddrawings.message", "Related drawings"),
        new("ja-JP", "ui.text.relateddrawings.message", "関連図面"),
        new("zh-CN", "ui.text.relateddrawings.message", "相关图纸"),
        new("zh-HK", "ui.text.relateddrawings.message", "相關圖紙"),

        new("en-US", "ui.text.relateddrawingscontainsspecialcharac.invalid", "Related drawings contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.relateddrawingscontainsspecialcharac.invalid", "関連図面に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.relateddrawingscontainsspecialcharac.invalid", "相关图纸包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.relateddrawingscontainsspecialcharac.invalid", "相關圖紙包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.releasedate.message", "Release date"),
        new("ja-JP", "ui.text.releasedate.message", "発売日"),
        new("zh-CN", "ui.text.releasedate.message", "发行日期"),
        new("zh-HK", "ui.text.releasedate.message", "發行日期"),

        new("en-US", "ui.text.releasedateyyyymmddcontainsspecialch.invalid", "Release date（yyyyMMdd） contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.releasedateyyyymmddcontainsspecialch.invalid", "発行日（yyyyMMdd）に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.releasedateyyyymmddcontainsspecialch.invalid", "发行日期（yyyyMMdd）包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.releasedateyyyymmddcontainsspecialch.invalid", "發行日期（yyyyMMdd）包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.remarks.message", "Remarks"),
        new("ja-JP", "ui.text.remarks.message", "備考説明"),
        new("zh-CN", "ui.text.remarks.message", "备注说明"),
        new("zh-HK", "ui.text.remarks.message", "備註說明"),

        new("en-US", "ui.text.remarkscontainsspecialcharactersplea.invalid", "Remarks contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.remarkscontainsspecialcharactersplea.invalid", "備考説明に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.remarkscontainsspecialcharactersplea.invalid", "备注说明包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.remarkscontainsspecialcharactersplea.invalid", "備註說明包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.rememberloginuser.hint", "Remember Login ID"),
        new("ja-JP", "ui.text.rememberloginuser.hint", "ログインIDを保存する"),
        new("zh-CN", "ui.text.rememberloginuser.hint", "记住登录账号"),
        new("zh-HK", "ui.text.rememberloginuser.hint", "記住登入帳號"),

        new("en-US", "ui.text.rememberloginuser.label", "Remember Login ID"),
        new("ja-JP", "ui.text.rememberloginuser.label", "ログインIDを保存する"),
        new("zh-CN", "ui.text.rememberloginuser.label", "记住登录账号"),
        new("zh-HK", "ui.text.rememberloginuser.label", "記住登入帳號"),

        new("en-US", "ui.text.remotedirectory.label", "Remote Directory"),
        new("ja-JP", "ui.text.remotedirectory.label", "リモートディレクトリ"),
        new("zh-CN", "ui.text.remotedirectory.label", "远程目录"),
        new("zh-HK", "ui.text.remotedirectory.label", "遠端目錄"),

        new("en-US", "ui.text.remotefilename.message", "Remote file name"),
        new("ja-JP", "ui.text.remotefilename.message", "リモートファイル名"),
        new("zh-CN", "ui.text.remotefilename.message", "远程文件名"),
        new("zh-HK", "ui.text.remotefilename.message", "遠端檔案名"),

        new("en-US", "ui.text.remotefilenamecontainsspecialcharact.invalid", "Remote file name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.remotefilenamecontainsspecialcharact.invalid", "リモートファイル名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.remotefilenamecontainsspecialcharact.invalid", "远程文件名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.remotefilenamecontainsspecialcharact.invalid", "遠端檔案名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.remotemanifestcannotbeobtained.message", "Remote manifest = cannot be obtained"),
        new("ja-JP", "ui.text.remotemanifestcannotbeobtained.message", "リモートリスト=取得できません"),
        new("zh-CN", "ui.text.remotemanifestcannotbeobtained.message", "远程清单=无法获取"),
        new("zh-HK", "ui.text.remotemanifestcannotbeobtained.message", "遠端清單=無法獲取"),

        new("en-US", "ui.text.removalofhangfiretaskfailed.error", "Removal of Hangfire task failed"),
        new("ja-JP", "ui.text.removalofhangfiretaskfailed.error", "Hangfireタスクの削除に失敗しました"),
        new("zh-CN", "ui.text.removalofhangfiretaskfailed.error", "移除 Hangfire 任务失败"),
        new("zh-HK", "ui.text.removalofhangfiretaskfailed.error", "移除 Hangfire 任務失敗"),

        new("en-US", "ui.text.remove.message", "Remove"),
        new("ja-JP", "ui.text.remove.message", "解除"),
        new("zh-CN", "ui.text.remove.message", "移出"),
        new("zh-HK", "ui.text.remove.message", "移出"),

        new("en-US", "ui.text.removerolepermissions.message", "Remove role menus"),
        new("ja-JP", "ui.text.removerolepermissions.message", "ロールメニューを削除する"),
        new("zh-CN", "ui.text.removerolepermissions.message", "删除角色菜单"),
        new("zh-HK", "ui.text.removerolepermissions.message", "刪除角色選單"),

        new("en-US", "ui.text.requestparameters.message", "Request parameters"),
        new("ja-JP", "ui.text.requestparameters.message", "リクエストパラメータ"),
        new("zh-CN", "ui.text.requestparameters.message", "请求参数"),
        new("zh-HK", "ui.text.requestparameters.message", "請求參數"),

        new("en-US", "ui.text.reopenafterlocalpasswords.message", "Reopen the program."),
        new("ja-JP", "ui.text.reopenafterlocalpasswords.message", "プログラムを再度開いてください。"),
        new("zh-CN", "ui.text.reopenafterlocalpasswords.message", "请重新打开程序。"),
        new("zh-HK", "ui.text.reopenafterlocalpasswords.message", "請重新開啟程式。"),

        new("en-US", "ui.text.reselectdownloadandbackupdirectories.hint", "Re-select download and backup directories"),
        new("ja-JP", "ui.text.reselectdownloadandbackupdirectories.hint", "ダウンロードおよびバックアップディレクトリを再選択する"),
        new("zh-CN", "ui.text.reselectdownloadandbackupdirectories.hint", "重选下载与备份目录"),
        new("zh-HK", "ui.text.reselectdownloadandbackupdirectories.hint", "重選下載與備份目錄"),

        new("en-US", "ui.text.reset.hint", "Reset"),
        new("ja-JP", "ui.text.reset.hint", "リセット"),
        new("zh-CN", "ui.text.reset.hint", "重置"),
        new("zh-HK", "ui.text.reset.hint", "重設"),

        new("en-US", "ui.text.reset.label", "Reset"),
        new("ja-JP", "ui.text.reset.label", "リセット"),
        new("zh-CN", "ui.text.reset.label", "重置"),
        new("zh-HK", "ui.text.reset.label", "重設"),

        new("en-US", "ui.text.restartafterdatabaseconfig.message", "Restart the application for the new database settings to take effect."),
        new("ja-JP", "ui.text.restartafterdatabaseconfig.message", "新しいデータベース設定を有効にするには、アプリケーションを再起動してください。"),
        new("zh-CN", "ui.text.restartafterdatabaseconfig.message", "请重新启动程序后，新的数据库配置才会生效。"),
        new("zh-HK", "ui.text.restartafterdatabaseconfig.message", "請重新啟動程式後，新的資料庫設定才會生效。"),

        new("en-US", "ui.text.resolution.label", "Resolution"),
        new("ja-JP", "ui.text.resolution.label", "解像度"),
        new("zh-CN", "ui.text.resolution.label", "分辨率"),
        new("zh-HK", "ui.text.resolution.label", "分辨率"),

        new("en-US", "ui.text.resultmatched.fragment", "}; result={(matched ?"),
        new("ja-JP", "ui.text.resultmatched.fragment", "};結果={(一致しましたか?"),
        new("zh-CN", "ui.text.resultmatched.fragment", "}；结果={(matched ? "),
        new("zh-HK", "ui.text.resultmatched.fragment", "}；結果={(matched ? "),

        new("en-US", "ui.text.returnresults.message", "Return results"),
        new("ja-JP", "ui.text.returnresults.message", "結果を返す"),
        new("zh-CN", "ui.text.returnresults.message", "返回结果"),
        new("zh-HK", "ui.text.returnresults.message", "返回結果"),

        new("en-US", "ui.text.revisionofbrochure.message", "Revision of brochure"),
        new("ja-JP", "ui.text.revisionofbrochure.message", "パンフレット訂正"),
        new("zh-CN", "ui.text.revisionofbrochure.message", "宣传手册订正"),
        new("zh-HK", "ui.text.revisionofbrochure.message", "宣傳手冊訂正"),

        new("en-US", "ui.text.revisionofbrochurecontainsspecialcha.invalid", "Revision of brochure contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.revisionofbrochurecontainsspecialcha.invalid", "パンフレット訂正に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.revisionofbrochurecontainsspecialcha.invalid", "宣传手册订正包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.revisionofbrochurecontainsspecialcha.invalid", "宣傳手冊訂正包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.role.hint", "System role"),
        new("ja-JP", "ui.text.role.hint", "システムロール"),
        new("zh-CN", "ui.text.role.hint", "系统角色"),
        new("zh-HK", "ui.text.role.hint", "系統角色"),

        new("en-US", "ui.text.role.label", "Role"),
        new("ja-JP", "ui.text.role.label", "ロール"),
        new("zh-CN", "ui.text.role.label", "角色"),
        new("zh-HK", "ui.text.role.label", "角色"),

        new("en-US", "ui.text.role.title", "System role"),
        new("ja-JP", "ui.text.role.title", "システムロール"),
        new("zh-CN", "ui.text.role.title", "系统角色"),
        new("zh-HK", "ui.text.role.title", "系統角色"),

        new("en-US", "ui.text.rolealreadyexists.message", "Role already exists:"),
        new("ja-JP", "ui.text.rolealreadyexists.message", "ロールは既に存在します："),
        new("zh-CN", "ui.text.rolealreadyexists.message", "角色已存在："),
        new("zh-HK", "ui.text.rolealreadyexists.message", "角色已存在："),

        new("en-US", "ui.text.rolecode.invalid", "Role code format is invalid."),
        new("ja-JP", "ui.text.rolecode.invalid", "ロールコードの形式が正しくありません。"),
        new("zh-CN", "ui.text.rolecode.invalid", "角色编码格式不正确。"),
        new("zh-HK", "ui.text.rolecode.invalid", "角色編碼格式不正確。"),

        new("en-US", "ui.text.rolecode.label", "Role Code"),
        new("ja-JP", "ui.text.rolecode.label", "ロールコード"),
        new("zh-CN", "ui.text.rolecode.label", "角色编码"),
        new("zh-HK", "ui.text.rolecode.label", "角色編碼"),

        new("en-US", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "Role code and menu code cannot be empty."),
        new("ja-JP", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "ロールコードとメニューコードは空にできません。"),
        new("zh-CN", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "角色编码和菜单编码不能为空。"),
        new("zh-HK", "ui.text.rolecodeandpermissioncodecannotbeempty.required", "角色編碼和選單編碼不能為空。"),

        new("en-US", "ui.text.rolecodecannotbeempty.required", "Role code cannot be empty."),
        new("ja-JP", "ui.text.rolecodecannotbeempty.required", "ロールコードは空にできません。"),
        new("zh-CN", "ui.text.rolecodecannotbeempty.required", "角色编码不能为空。"),
        new("zh-HK", "ui.text.rolecodecannotbeempty.required", "角色編碼不能為空。"),

        new("en-US", "ui.text.rolecodecontainsspecialcharactersple.invalid", "Role code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.rolecodecontainsspecialcharactersple.invalid", "ロールコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.rolecodecontainsspecialcharactersple.invalid", "角色编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.rolecodecontainsspecialcharactersple.invalid", "角色編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.rolecodename.placeholder", "Role code/name"),
        new("ja-JP", "ui.text.rolecodename.placeholder", "ロールコード/名前"),
        new("zh-CN", "ui.text.rolecodename.placeholder", "角色编码 / 名称"),
        new("zh-HK", "ui.text.rolecodename.placeholder", "角色編碼 / 名稱"),

        new("en-US", "ui.text.roledoesnotexist.message", "Role does not exist:"),
        new("ja-JP", "ui.text.roledoesnotexist.message", "ロールが存在しません："),
        new("zh-CN", "ui.text.roledoesnotexist.message", "角色不存在："),
        new("zh-HK", "ui.text.roledoesnotexist.message", "角色不存在："),

        new("en-US", "ui.text.rolehasbeendeactivated.message", "Role has been deactivated:"),
        new("ja-JP", "ui.text.rolehasbeendeactivated.message", "ロールが無効化されています："),
        new("zh-CN", "ui.text.rolehasbeendeactivated.message", "角色已停用："),
        new("zh-HK", "ui.text.rolehasbeendeactivated.message", "角色已停用："),

        new("en-US", "ui.text.roleinformationtable.message", "Role information table"),
        new("ja-JP", "ui.text.roleinformationtable.message", "ロール情報テーブル"),
        new("zh-CN", "ui.text.roleinformationtable.message", "系统角色表"),
        new("zh-HK", "ui.text.roleinformationtable.message", "系統角色表"),

        new("en-US", "ui.text.rolename.invalid", "Role name format is invalid."),
        new("ja-JP", "ui.text.rolename.invalid", "ロール名の形式が正しくありません。"),
        new("zh-CN", "ui.text.rolename.invalid", "角色名称格式不正确。"),
        new("zh-HK", "ui.text.rolename.invalid", "角色名稱格式不正確。"),

        new("en-US", "ui.text.rolenamecannotbeempty.required", "Role name cannot be empty."),
        new("ja-JP", "ui.text.rolenamecannotbeempty.required", "ロール名は空にできません。"),
        new("zh-CN", "ui.text.rolenamecannotbeempty.required", "角色名称不能为空。"),
        new("zh-HK", "ui.text.rolenamecannotbeempty.required", "角色名稱不能為空。"),

        new("en-US", "ui.text.rolenamecontainsspecialcharactersple.invalid", "Role name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.rolenamecontainsspecialcharactersple.invalid", "ロール名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.rolenamecontainsspecialcharactersple.invalid", "角色名称包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.rolenamecontainsspecialcharactersple.invalid", "角色名稱包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.rolepermissions.hint", "Role menu"),
        new("ja-JP", "ui.text.rolepermissions.hint", "ロールメニュー"),
        new("zh-CN", "ui.text.rolepermissions.hint", "角色菜单"),
        new("zh-HK", "ui.text.rolepermissions.hint", "角色選單"),

        new("en-US", "ui.text.rolepermissions.title", "Role menu"),
        new("ja-JP", "ui.text.rolepermissions.title", "ロールメニュー"),
        new("zh-CN", "ui.text.rolepermissions.title", "角色菜单"),
        new("zh-HK", "ui.text.rolepermissions.title", "角色選單"),

        new("en-US", "ui.text.rolepermissionsdonotexist.message", "Role menus do not exist."),
        new("ja-JP", "ui.text.rolepermissionsdonotexist.message", "ロールメニューが存在しません。"),
        new("zh-CN", "ui.text.rolepermissionsdonotexist.message", "角色菜单不存在。"),
        new("zh-HK", "ui.text.rolepermissionsdonotexist.message", "角色選單不存在。"),

        new("en-US", "ui.text.rolepermissionsremoved.message", "Role menus removed:"),
        new("ja-JP", "ui.text.rolepermissionsremoved.message", "ロールメニューが削除されました："),
        new("zh-CN", "ui.text.rolepermissionsremoved.message", "已删除角色菜单："),
        new("zh-HK", "ui.text.rolepermissionsremoved.message", "已刪除角色選單："),

        new("en-US", "ui.text.rolepermissiontable.message", "Role menu table"),
        new("ja-JP", "ui.text.rolepermissiontable.message", "ロールメニュー表"),
        new("zh-CN", "ui.text.rolepermissiontable.message", "角色菜单表"),
        new("zh-HK", "ui.text.rolepermissiontable.message", "角色選單表"),

        new("en-US", "ui.text.rolerecords.fragment", " role records."),
        new("ja-JP", "ui.text.rolerecords.fragment", " 件のロール。"),
        new("zh-CN", "ui.text.rolerecords.fragment", " 条角色。"),
        new("zh-HK", "ui.text.rolerecords.fragment", " 條角色。"),

        new("en-US", "ui.text.rolerecordsirreversible.fragment", " role records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.rolerecordsirreversible.fragment", " 件のロールを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.rolerecordsirreversible.fragment", " 条角色？删除后不可恢复。"),
        new("zh-HK", "ui.text.rolerecordsirreversible.fragment", " 條角色？刪除後不可恢復。"),

        new("en-US", "ui.text.rolesloaded.success", "Roles loaded"),
        new("ja-JP", "ui.text.rolesloaded.success", "ロールの読み込みが完了しました"),
        new("zh-CN", "ui.text.rolesloaded.success", "角色加载完成"),
        new("zh-HK", "ui.text.rolesloaded.success", "角色載入完成"),

        new("en-US", "ui.text.roundingvalue.message", "Rounding value"),
        new("ja-JP", "ui.text.roundingvalue.message", "四捨五入値"),
        new("zh-CN", "ui.text.roundingvalue.message", "舍入值"),
        new("zh-HK", "ui.text.roundingvalue.message", "舍入值"),

        new("en-US", "ui.text.runtime.label", "Runtime"),
        new("ja-JP", "ui.text.runtime.label", "ランタイム"),
        new("zh-CN", "ui.text.runtime.label", "运行时"),
        new("zh-HK", "ui.text.runtime.label", "運行時"),

        new("en-US", "ui.text.runtimelog.hint", "Runtime logs"),
        new("ja-JP", "ui.text.runtimelog.hint", "実行ログ"),
        new("zh-CN", "ui.text.runtimelog.hint", "运行日志"),
        new("zh-HK", "ui.text.runtimelog.hint", "運行日誌"),

        new("en-US", "ui.text.runtimelog.title", "Runtime logs"),
        new("ja-JP", "ui.text.runtimelog.title", "実行ログ"),
        new("zh-CN", "ui.text.runtimelog.title", "运行日志"),
        new("zh-HK", "ui.text.runtimelog.title", "運行日誌"),

        new("en-US", "ui.text.runtimelogs.label", "，Runtime logs "),
        new("ja-JP", "ui.text.runtimelogs.label", "、実行ログ "),
        new("zh-CN", "ui.text.runtimelogs.label", "，运行日志 "),
        new("zh-HK", "ui.text.runtimelogs.label", "，運行日誌 "),

        new("en-US", "ui.text.safetyregulations.message", "Safety regulations"),
        new("ja-JP", "ui.text.safetyregulations.message", "安全規格"),
        new("zh-CN", "ui.text.safetyregulations.message", "安规"),
        new("zh-HK", "ui.text.safetyregulations.message", "安規"),

        new("en-US", "ui.text.safetyregulationscontainsspecialchar.invalid", "Safety regulations contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.safetyregulationscontainsspecialchar.invalid", "安全規格に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.safetyregulationscontainsspecialchar.invalid", "安规包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.safetyregulationscontainsspecialchar.invalid", "安規包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.sapfactorymaterialtable.message", "SAP factory material table"),
        new("ja-JP", "ui.text.sapfactorymaterialtable.message", "SAP工場品目表"),
        new("zh-CN", "ui.text.sapfactorymaterialtable.message", "SAP工厂物料表"),
        new("zh-HK", "ui.text.sapfactorymaterialtable.message", "SAP工廠物料表"),

        new("en-US", "ui.text.sapmachinemodelspecificationlist.message", "SAP machine model specification list"),
        new("ja-JP", "ui.text.sapmachinemodelspecificationlist.message", "SAP機種仕向表"),
        new("zh-CN", "ui.text.sapmachinemodelspecificationlist.message", "SAP机种仕向表"),
        new("zh-HK", "ui.text.sapmachinemodelspecificationlist.message", "SAP機種仕向表"),

        new("en-US", "ui.text.sapmasterchangetable.message", "SAP master engineering change table"),
        new("ja-JP", "ui.text.sapmasterchangetable.message", "SAP主設計変更表"),
        new("zh-CN", "ui.text.sapmasterchangetable.message", "SAP主设变表"),
        new("zh-HK", "ui.text.sapmasterchangetable.message", "SAP主設變表"),

        new("en-US", "ui.text.sapsecondaryconfigurationtable.message", "SAP secondary engineering change table"),
        new("ja-JP", "ui.text.sapsecondaryconfigurationtable.message", "SAP二次設計変更表"),
        new("zh-CN", "ui.text.sapsecondaryconfigurationtable.message", "SAP次设变表"),
        new("zh-HK", "ui.text.sapsecondaryconfigurationtable.message", "SAP次設變表"),

        new("en-US", "ui.text.sapstandardtimesheet.message", "SAP standard timesheet"),
        new("ja-JP", "ui.text.sapstandardtimesheet.message", "SAP標準工数表"),
        new("zh-CN", "ui.text.sapstandardtimesheet.message", "SAP标准工时表"),
        new("zh-HK", "ui.text.sapstandardtimesheet.message", "SAP標準工時表"),

        new("en-US", "ui.text.sapworkorderform.message", "SAP work order form"),
        new("ja-JP", "ui.text.sapworkorderform.message", "SAP指図表"),
        new("zh-CN", "ui.text.sapworkorderform.message", "SAP工单表"),
        new("zh-HK", "ui.text.sapworkorderform.message", "SAP工單表"),

        new("en-US", "ui.text.sapworkorderserialnumbertable.message", "SAP work order serial number table"),
        new("ja-JP", "ui.text.sapworkorderserialnumbertable.message", "SAP指図シリアル番号表"),
        new("zh-CN", "ui.text.sapworkorderserialnumbertable.message", "SAP工单序列号表"),
        new("zh-HK", "ui.text.sapworkorderserialnumbertable.message", "SAP工單序列號表"),

        new("en-US", "ui.text.saturday.message", "Saturday"),
        new("ja-JP", "ui.text.saturday.message", "土曜日"),
        new("zh-CN", "ui.text.saturday.message", "星期六"),
        new("zh-HK", "ui.text.saturday.message", "星期六"),

        new("en-US", "ui.text.save.hint", "Save"),
        new("ja-JP", "ui.text.save.hint", "保存"),
        new("zh-CN", "ui.text.save.hint", "保存"),
        new("zh-HK", "ui.text.save.hint", "儲存"),

        new("en-US", "ui.text.save.label", "Save"),
        new("ja-JP", "ui.text.save.label", "保存"),
        new("zh-CN", "ui.text.save.label", "保存"),
        new("zh-HK", "ui.text.save.label", "儲存"),

        new("en-US", "ui.text.save.message", "Save"),
        new("ja-JP", "ui.text.save.message", "保存"),
        new("zh-CN", "ui.text.save.message", "保存"),
        new("zh-HK", "ui.text.save.message", "儲存"),

        new("en-US", "ui.text.savedcharacters.message", "Saved characters:"),
        new("ja-JP", "ui.text.savedcharacters.message", "保存されたロール："),
        new("zh-CN", "ui.text.savedcharacters.message", "已保存角色："),
        new("zh-HK", "ui.text.savedcharacters.message", "已儲存角色："),

        new("en-US", "ui.text.savedpermissions.message", "Saved system menus:"),
        new("ja-JP", "ui.text.savedpermissions.message", "保存済みのシステムメニュー："),
        new("zh-CN", "ui.text.savedpermissions.message", "已保存系统菜单："),
        new("zh-HK", "ui.text.savedpermissions.message", "已儲存系統選單："),

        new("en-US", "ui.text.savedrolepermissions.message", "Saved role menus:"),
        new("ja-JP", "ui.text.savedrolepermissions.message", "保存済みのロールメニュー："),
        new("zh-CN", "ui.text.savedrolepermissions.message", "已保存角色菜单："),
        new("zh-HK", "ui.text.savedrolepermissions.message", "已儲存角色選單："),

        new("en-US", "ui.text.saveduserrole.message", "Saved user role:"),
        new("ja-JP", "ui.text.saveduserrole.message", "保存済みのユーザーロール："),
        new("zh-CN", "ui.text.saveduserrole.message", "已保存角色用户："),
        new("zh-HK", "ui.text.saveduserrole.message", "已儲存角色用戶："),

        new("en-US", "ui.text.savedusers.message", "Saved users:"),
        new("ja-JP", "ui.text.savedusers.message", "保存済みのユーザー："),
        new("zh-CN", "ui.text.savedusers.message", "已保存用户："),
        new("zh-HK", "ui.text.savedusers.message", "已儲存用戶："),

        new("en-US", "ui.text.savedatabaseconfigfailed.error", "Failed to save database settings"),
        new("ja-JP", "ui.text.savedatabaseconfigfailed.error", "データベース設定の保存に失敗しました"),
        new("zh-CN", "ui.text.savedatabaseconfigfailed.error", "保存数据库配置失败"),
        new("zh-HK", "ui.text.savedatabaseconfigfailed.error", "儲存資料庫設定失敗"),

        new("en-US", "ui.text.savelanguagefailed.error", "SaveLanguagefailed"),
        new("ja-JP", "ui.text.savelanguagefailed.error", "言語の保存に失敗しました"),
        new("zh-CN", "ui.text.savelanguagefailed.error", "保存语言失败"),
        new("zh-HK", "ui.text.savelanguagefailed.error", "儲存語言失敗"),

        new("en-US", "ui.text.savepermissiongranted.message", "Save system menu grant"),
        new("ja-JP", "ui.text.savepermissiongranted.message", "システムメニューの付与を保存"),
        new("zh-CN", "ui.text.savepermissiongranted.message", "保存系统菜单授予"),
        new("zh-HK", "ui.text.savepermissiongranted.message", "儲存系統選單授予"),

        new("en-US", "ui.text.savetranslationfailed.error", "SaveTranslationfailed"),
        new("ja-JP", "ui.text.savetranslationfailed.error", "翻訳の保存に失敗しました"),
        new("zh-CN", "ui.text.savetranslationfailed.error", "保存翻译失败"),
        new("zh-HK", "ui.text.savetranslationfailed.error", "儲存翻譯失敗"),

        new("en-US", "ui.text.scheduledbackupcompressionfailed.error", "Scheduled backup compression failed"),
        new("ja-JP", "ui.text.scheduledbackupcompressionfailed.error", "スケジュールされたバックアップの圧縮に失敗しました"),
        new("zh-CN", "ui.text.scheduledbackupcompressionfailed.error", "定时备份压缩失败"),
        new("zh-HK", "ui.text.scheduledbackupcompressionfailed.error", "定時備份壓縮失敗"),

        new("en-US", "ui.text.scheduledbackupcompressionstarts.message", "Scheduled backup compression starts."),
        new("ja-JP", "ui.text.scheduledbackupcompressionstarts.message", "スケジュールされたバックアップの圧縮が開始されます。"),
        new("zh-CN", "ui.text.scheduledbackupcompressionstarts.message", "定时备份压缩开始。"),
        new("zh-HK", "ui.text.scheduledbackupcompressionstarts.message", "定時備份壓縮開始。"),

        new("en-US", "ui.text.scheduledcompressioncompletednobulkfilescee620.success", "Scheduled compression completed: no bulk files to be processed."),
        new("ja-JP", "ui.text.scheduledcompressioncompletednobulkfilescee620.success", "スケジュールされた圧縮が完了しました。処理するバルク ファイルはありません。"),
        new("zh-CN", "ui.text.scheduledcompressioncompletednobulkfilescee620.success", "定时压缩完成：无待处理散文件。"),
        new("zh-HK", "ui.text.scheduledcompressioncompletednobulkfilescee620.success", "定時壓縮完成：無待處理散檔案。"),

        new("en-US", "ui.text.scheduledcompressionstartscompactingbulk04b6df.message", "Scheduled compression starts: Compacting bulk backups earlier than the current month."),
        new("ja-JP", "ui.text.scheduledcompressionstartscompactingbulk04b6df.message", "スケジュールされた圧縮の開始: 当月よりも前に一括バックアップを圧縮します。"),
        new("zh-CN", "ui.text.scheduledcompressionstartscompactingbulk04b6df.message", "定时压缩开始：压缩早于当月的散备份。"),
        new("zh-HK", "ui.text.scheduledcompressionstartscompactingbulk04b6df.message", "定時壓縮開始：壓縮早於當月的散備份。"),

        new("en-US", "ui.text.scheduleddownloadandupload.message", "Scheduled download and upload..."),
        new("ja-JP", "ui.text.scheduleddownloadandupload.message", "スケジュールされたダウンロードとアップロード..."),
        new("zh-CN", "ui.text.scheduleddownloadandupload.message", "定时下载上传中…"),
        new("zh-HK", "ui.text.scheduleddownloadandupload.message", "定時下載上傳中…"),

        new("en-US", "ui.text.scheduleddownloadanduploadfailed.error", "Scheduled download and upload failed"),
        new("ja-JP", "ui.text.scheduleddownloadanduploadfailed.error", "スケジュールされたダウンロードとアップロードに失敗しました"),
        new("zh-CN", "ui.text.scheduleddownloadanduploadfailed.error", "定时下载上传失败"),
        new("zh-HK", "ui.text.scheduleddownloadanduploadfailed.error", "定時下載上傳失敗"),

        new("en-US", "ui.text.scheduleddownloadanduploadstarts.message", "Scheduled download and upload starts."),
        new("ja-JP", "ui.text.scheduleddownloadanduploadstarts.message", "スケジュールされたダウンロードとアップロードが開始されます。"),
        new("zh-CN", "ui.text.scheduleddownloadanduploadstarts.message", "定时下载上传开始。"),
        new("zh-HK", "ui.text.scheduleddownloadanduploadstarts.message", "定時下載上傳開始。"),

        new("en-US", "ui.text.scheduledstartfailed.error", "Scheduled start failed"),
        new("ja-JP", "ui.text.scheduledstartfailed.error", "スケジュールされた開始に失敗しました"),
        new("zh-CN", "ui.text.scheduledstartfailed.error", "定时启动失败"),
        new("zh-HK", "ui.text.scheduledstartfailed.error", "定時啟動失敗"),

        new("en-US", "ui.text.scheduledstartfailed2.error", "Scheduled start failed."),
        new("ja-JP", "ui.text.scheduledstartfailed2.error", "スケジュールされた開始に失敗しました。"),
        new("zh-CN", "ui.text.scheduledstartfailed2.error", "定时启动失败。"),
        new("zh-HK", "ui.text.scheduledstartfailed2.error", "定時啟動失敗。"),

        new("en-US", "ui.text.scheduledstartfailed3.error", "Scheduled start failed:"),
        new("ja-JP", "ui.text.scheduledstartfailed3.error", "スケジュールされた開始に失敗しました:"),
        new("zh-CN", "ui.text.scheduledstartfailed3.error", "定时启动失败："),
        new("zh-HK", "ui.text.scheduledstartfailed3.error", "定時啟動失敗："),

        new("en-US", "ui.text.scheduledtasks.hint", "Schedule"),
        new("ja-JP", "ui.text.scheduledtasks.hint", "スケジュール"),
        new("zh-CN", "ui.text.scheduledtasks.hint", "定时任务"),
        new("zh-HK", "ui.text.scheduledtasks.hint", "定時任務"),

        new("en-US", "ui.text.scheduledtasks.menu", "Schedule"),
        new("ja-JP", "ui.text.scheduledtasks.menu", "スケジュール"),
        new("zh-CN", "ui.text.scheduledtasks.menu", "定时任务"),
        new("zh-HK", "ui.text.scheduledtasks.menu", "定時任務"),

        new("en-US", "ui.text.secondarydesignchange.message", "Secondary engineering change"),
        new("ja-JP", "ui.text.secondarydesignchange.message", "二次設計変更"),
        new("zh-CN", "ui.text.secondarydesignchange.message", "次设变"),
        new("zh-HK", "ui.text.secondarydesignchange.message", "次設變"),

        new("en-US", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "Second failure when catching exception Source={Source}"),
        new("ja-JP", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "例外をキャッチするときの 2 番目の失敗 Source={Source}"),
        new("zh-CN", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "捕获异常时二次失败 Source={Source}"),
        new("zh-HK", "ui.text.secondfailurewhencatchingexceptionsourcesource.error", "捕獲異常時二次失敗 Source={Source}"),

        new("en-US", "ui.text.seconds.message", "Seconds"),
        new("ja-JP", "ui.text.seconds.message", "秒"),
        new("zh-CN", "ui.text.seconds.message", "秒"),
        new("zh-HK", "ui.text.seconds.message", "秒"),

        new("en-US", "ui.text.seeddata.hint", "Choose whether to write seed data"),
        new("ja-JP", "ui.text.seeddata.hint", "シードデータを書き込むかを選択"),
        new("zh-CN", "ui.text.seeddata.hint", "选择是否写入种子数据"),
        new("zh-HK", "ui.text.seeddata.hint", "選擇是否寫入種子資料"),

        new("en-US", "ui.text.seeddata.label", "Seed data"),
        new("ja-JP", "ui.text.seeddata.label", "シードデータ"),
        new("zh-CN", "ui.text.seeddata.label", "种子数据"),
        new("zh-HK", "ui.text.seeddata.label", "種子資料"),

        new("en-US", "ui.text.select.hint", "Select"),
        new("ja-JP", "ui.text.select.hint", "選択"),
        new("zh-CN", "ui.text.select.hint", "选用"),
        new("zh-HK", "ui.text.select.hint", "選用"),

        new("en-US", "ui.text.selectallinvertselection.message", "Select all/invert selection"),
        new("ja-JP", "ui.text.selectallinvertselection.message", "すべて選択/選択解除"),
        new("zh-CN", "ui.text.selectallinvertselection.message", "全选/反选"),
        new("zh-HK", "ui.text.selectallinvertselection.message", "全選/反選"),

        new("en-US", "ui.text.selectatleastonerole.message", "Select at least one role."),
        new("ja-JP", "ui.text.selectatleastonerole.message", "ロールを少なくとも1つ選択してください。"),
        new("zh-CN", "ui.text.selectatleastonerole.message", "至少选择一个角色。"),
        new("zh-HK", "ui.text.selectatleastonerole.message", "至少選擇一個角色。"),

        new("en-US", "ui.text.selectatleastoneuser.message", "Select at least one user."),
        new("ja-JP", "ui.text.selectatleastoneuser.message", "ユーザーを少なくとも1人選択してください。"),
        new("zh-CN", "ui.text.selectatleastoneuser.message", "请至少选择一个用户。"),
        new("zh-HK", "ui.text.selectatleastoneuser.message", "請至少選擇一個用戶。"),

        new("en-US", "ui.text.selectdatarootdirectory.message", "Select data root directory"),
        new("ja-JP", "ui.text.selectdatarootdirectory.message", "データルートディレクトリを選択する"),
        new("zh-CN", "ui.text.selectdatarootdirectory.message", "选择数据根目录"),
        new("zh-HK", "ui.text.selectdatarootdirectory.message", "選擇資料根目錄"),

        new("en-US", "ui.text.selectdate.message", "Select date"),
        new("ja-JP", "ui.text.selectdate.message", "日付を選択"),
        new("zh-CN", "ui.text.selectdate.message", "选择日期"),
        new("zh-HK", "ui.text.selectdate.message", "選擇日期"),

        new("en-US", "ui.text.selected.message", "Selected"),
        new("ja-JP", "ui.text.selected.message", "選択済み"),
        new("zh-CN", "ui.text.selected.message", "已选中"),
        new("zh-HK", "ui.text.selected.message", "已選中"),

        new("en-US", "ui.text.selectedrole.message", "Selected role:"),
        new("ja-JP", "ui.text.selectedrole.message", "選択済みのロール："),
        new("zh-CN", "ui.text.selectedrole.message", "已选用角色："),
        new("zh-HK", "ui.text.selectedrole.message", "已選用角色："),

        new("en-US", "ui.text.selectedusers.message", "Selected users:"),
        new("ja-JP", "ui.text.selectedusers.message", "選択済みのユーザー："),
        new("zh-CN", "ui.text.selectedusers.message", "已选用用户："),
        new("zh-HK", "ui.text.selectedusers.message", "已選用用戶："),

        new("en-US", "ui.text.selectthedatarootdirectoryforthefirsttim5e105c.message", "Select the data root directory for the first time Root={Root} Download={Download} Backup={Backup}"),
        new("ja-JP", "ui.text.selectthedatarootdirectoryforthefirsttim5e105c.message", "最初に選択されたデータルートディレクトリ Root={Root} Download={Download} Backup={Backup}"),
        new("zh-CN", "ui.text.selectthedatarootdirectoryforthefirsttim5e105c.message", "首次选定数据根目录 Root={Root} Download={Download} Backup={Backup}"),
        new("zh-HK", "ui.text.selectthedatarootdirectoryforthefirsttim5e105c.message", "首次選定資料根目錄 Root={Root} Download={Download} Backup={Backup}"),

        new("en-US", "ui.text.sendnotificationemail.message", "Send notification email"),
        new("ja-JP", "ui.text.sendnotificationemail.message", "通知メールを送信する"),
        new("zh-CN", "ui.text.sendnotificationemail.message", "发送通知邮件"),
        new("zh-HK", "ui.text.sendnotificationemail.message", "發送通知郵件"),

        new("en-US", "ui.text.sequencenumber.label", "Sort order"),
        new("ja-JP", "ui.text.sequencenumber.label", "並び順"),
        new("zh-CN", "ui.text.sequencenumber.label", "排序号"),
        new("zh-HK", "ui.text.sequencenumber.label", "排序號"),

        new("en-US", "ui.text.serialnumber.message", "Serial number"),
        new("ja-JP", "ui.text.serialnumber.message", "シリアル番号"),
        new("zh-CN", "ui.text.serialnumber.message", "序列号"),
        new("zh-HK", "ui.text.serialnumber.message", "序列號"),

        new("en-US", "ui.text.serialnumbercontainsspecialcharacter.invalid", "Serial number contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.serialnumbercontainsspecialcharacter.invalid", "シリアル番号に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.serialnumbercontainsspecialcharacter.invalid", "序列号包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.serialnumbercontainsspecialcharacter.invalid", "序列號包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog started | Machine={Machine} | User={User}"),
        new("ja-JP", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog 起動 | Machine={Machine} | User={User}"),
        new("zh-CN", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog 已启动 | Machine={Machine} | User={User}"),
        new("zh-HK", "ui.text.serilogstartedmachinemachineuseruser.message", "Serilog 已啟動 | Machine={Machine} | User={User}"),

        new("en-US", "ui.text.server.message", "Server"),
        new("ja-JP", "ui.text.server.message", "サーバー"),
        new("zh-CN", "ui.text.server.message", "服务器"),
        new("zh-HK", "ui.text.server.message", "伺服器"),

        new("en-US", "ui.text.serverdatabaseuser.message", "Server *** Database *** User ***"),
        new("ja-JP", "ui.text.serverdatabaseuser.message", "サーバー *** データベース *** ユーザー ***"),
        new("zh-CN", "ui.text.serverdatabaseuser.message", "服务器 ***  数据库 ***  用户 ***"),
        new("zh-HK", "ui.text.serverdatabaseuser.message", "伺服器 ***  資料庫 ***  用戶 ***"),

        new("en-US", "ui.text.serverreturns.fragment", "Server returns ="),
        new("ja-JP", "ui.text.serverreturns.fragment", "サーバーは = を返します"),
        new("zh-CN", "ui.text.serverreturns.fragment", " 服务器返回="),
        new("zh-HK", "ui.text.serverreturns.fragment", " 伺服器返回="),

        new("en-US", "ui.text.serverserver.message", "Server: {server}"),
        new("ja-JP", "ui.text.serverserver.message", "サーバー: {server}"),
        new("zh-CN", "ui.text.serverserver.message", "服务器：{server}"),
        new("zh-HK", "ui.text.serverserver.message", "伺服器：{server}"),

        new("en-US", "ui.text.serverserverdatabasedatabaseuseruser.message", "Server {server} Database {database} User {user}"),
        new("ja-JP", "ui.text.serverserverdatabasedatabaseuseruser.message", "サーバー {server} データベース {database} ユーザー {user}"),
        new("zh-CN", "ui.text.serverserverdatabasedatabaseuseruser.message", "服务器 {server}  数据库 {database}  用户 {user}"),
        new("zh-HK", "ui.text.serverserverdatabasedatabaseuseruser.message", "伺服器 {server}  資料庫 {database}  用戶 {user}"),

        new("en-US", "ui.text.servicemanualrevision.message", "Service Manual Revision"),
        new("ja-JP", "ui.text.servicemanualrevision.message", "サービスマニュアル訂正"),
        new("zh-CN", "ui.text.servicemanualrevision.message", "服务手册订正"),
        new("zh-HK", "ui.text.servicemanualrevision.message", "服務手冊訂正"),

        new("en-US", "ui.text.servicemanualrevisioncontainsspecial.invalid", "Service Manual Revision contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.servicemanualrevisioncontainsspecial.invalid", "サービスマニュアル訂正に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.servicemanualrevisioncontainsspecial.invalid", "服务手册订正包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.servicemanualrevisioncontainsspecial.invalid", "服務手冊訂正包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.setchangenotificationemail.message", "Engineering change notification email"),
        new("ja-JP", "ui.text.setchangenotificationemail.message", "設計変更の新規通知メール"),
        new("zh-CN", "ui.text.setchangenotificationemail.message", "设变新增通知邮件"),
        new("zh-HK", "ui.text.setchangenotificationemail.message", "設變新增通知郵件"),

        new("en-US", "ui.text.setchangetoskipnewnotificationemailsroot0bb238.message", "Skip engineering change notification email: /Root/ecn of MesAccdbMail.xml is not fully configured"),
        new("ja-JP", "ui.text.setchangetoskipnewnotificationemailsroot0bb238.message", "設計変更の新規追加通知メールをスキップ：MesAccdbMail.xmlの/Root/ecnが完全に設定されていません"),
        new("zh-CN", "ui.text.setchangetoskipnewnotificationemailsroot0bb238.message", "设变新增通知邮件跳过：MesAccdbMail.xml 的 /Root/ecn 未配置完整"),
        new("zh-HK", "ui.text.setchangetoskipnewnotificationemailsroot0bb238.message", "設變新增通知郵件跳過：MesAccdbMail.xml 的 /Root/ecn 未設定完整"),

        new("en-US", "ui.text.settings.message", "Settings"),
        new("ja-JP", "ui.text.settings.message", "設定"),
        new("zh-CN", "ui.text.settings.message", "设置"),
        new("zh-HK", "ui.text.settings.message", "設定"),

        new("en-US", "ui.text.signin.hint", "Sign in"),
        new("ja-JP", "ui.text.signin.hint", "ログイン"),
        new("zh-CN", "ui.text.signin.hint", "登录"),
        new("zh-HK", "ui.text.signin.hint", "登入"),

        new("en-US", "ui.text.signin.label", "Sign in"),
        new("ja-JP", "ui.text.signin.label", "ログイン"),
        new("zh-CN", "ui.text.signin.label", "登录"),
        new("zh-HK", "ui.text.signin.label", "登入"),

        new("en-US", "ui.text.signin.title", "Sign in"),
        new("ja-JP", "ui.text.signin.title", "ログイン"),
        new("zh-CN", "ui.text.signin.title", "登录"),
        new("zh-HK", "ui.text.signin.title", "登入"),

        new("en-US", "ui.text.signing.status", "Signing in"),
        new("ja-JP", "ui.text.signing.status", "ログイン中"),
        new("zh-CN", "ui.text.signing.status", "正在登录"),
        new("zh-HK", "ui.text.signing.status", "正在登入"),

        new("en-US", "ui.text.simplifiedchinese.message", "Simplified Chinese"),
        new("ja-JP", "ui.text.simplifiedchinese.message", "簡体字中国語"),
        new("zh-CN", "ui.text.simplifiedchinese.message", "简体中文"),
        new("zh-HK", "ui.text.simplifiedchinese.message", "簡體中文"),

        new("en-US", "ui.text.singlefiledownloadanduploadfailedfile.error", "Single file download and upload failed File="),
        new("ja-JP", "ui.text.singlefiledownloadanduploadfailedfile.error", "単一ファイルのダウンロードとアップロードに失敗しました File="),
        new("zh-CN", "ui.text.singlefiledownloadanduploadfailedfile.error", "单文件下载上传失败 File="),
        new("zh-HK", "ui.text.singlefiledownloadanduploadfailedfile.error", "單檔案下載上傳失敗 File="),

        new("en-US", "ui.text.six.message", "Six"),
        new("ja-JP", "ui.text.six.message", "土"),
        new("zh-CN", "ui.text.six.message", "六"),
        new("zh-HK", "ui.text.six.message", "六"),

        new("en-US", "ui.text.skip.message", "Skip"),
        new("ja-JP", "ui.text.skip.message", "スキップ"),
        new("zh-CN", "ui.text.skip.message", "跳过"),
        new("zh-HK", "ui.text.skip.message", "跳過"),

        new("en-US", "ui.text.specialpurchase.message", "Special purchase"),
        new("ja-JP", "ui.text.specialpurchase.message", "特殊調達"),
        new("zh-CN", "ui.text.specialpurchase.message", "特殊采购"),
        new("zh-HK", "ui.text.specialpurchase.message", "特殊採購"),

        new("en-US", "ui.text.specialpurchasecontainsspecialcharac.invalid", "Special purchase contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.specialpurchasecontainsspecialcharac.invalid", "特殊調達に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.specialpurchasecontainsspecialcharac.invalid", "特殊采购包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.specialpurchasecontainsspecialcharac.invalid", "特殊採購包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.sqlsugaraccessreadcompletedfilefiletable080022.success", "SqlSugar Access read completed file={File} table={Table} row={Rows} column={Cols}"),
        new("ja-JP", "ui.text.sqlsugaraccessreadcompletedfilefiletable080022.success", "SqlSugar Access 読込完了 ファイル={File} 表={Table} 行={Rows} 列={Cols}"),
        new("zh-CN", "ui.text.sqlsugaraccessreadcompletedfilefiletable080022.success", "SqlSugar Access 读取完成 文件={File} 表={Table} 行={Rows} 列={Cols}"),
        new("zh-HK", "ui.text.sqlsugaraccessreadcompletedfilefiletable080022.success", "SqlSugar Access 讀取完成 檔案={File} 表={Table} 行={Rows} 列={Cols}"),

        new("en-US", "ui.text.stackexhausted.message", "Stack exhausted"),
        new("ja-JP", "ui.text.stackexhausted.message", "スタックが枯渇した"),
        new("zh-CN", "ui.text.stackexhausted.message", "堆栈耗尽"),
        new("zh-HK", "ui.text.stackexhausted.message", "堆棧耗盡"),

        new("en-US", "ui.text.stage.fragment", "Stage="),
        new("ja-JP", "ui.text.stage.fragment", "ステージ="),
        new("zh-CN", "ui.text.stage.fragment", " 阶段="),
        new("zh-HK", "ui.text.stage.fragment", " 階段="),

        new("en-US", "ui.text.standardbookrevision.message", "Standard book revision"),
        new("ja-JP", "ui.text.standardbookrevision.message", "標準書訂正"),
        new("zh-CN", "ui.text.standardbookrevision.message", "标准书订正"),
        new("zh-HK", "ui.text.standardbookrevision.message", "標準書訂正"),

        new("en-US", "ui.text.standardbookrevisioncontainsspecialc.invalid", "Standard book revision contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.standardbookrevisioncontainsspecialc.invalid", "標準書訂正に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.standardbookrevisioncontainsspecialc.invalid", "标准书订正包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.standardbookrevisioncontainsspecialc.invalid", "標準書訂正包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.standardvaluea.message", "Standard valueA"),
        new("ja-JP", "ui.text.standardvaluea.message", "基準値A"),
        new("zh-CN", "ui.text.standardvaluea.message", "标准值A"),
        new("zh-HK", "ui.text.standardvaluea.message", "標準值A"),

        new("en-US", "ui.text.standardvalueb.message", "Standard value B"),
        new("ja-JP", "ui.text.standardvalueb.message", "基準値B"),
        new("zh-CN", "ui.text.standardvalueb.message", "标准值B"),
        new("zh-HK", "ui.text.standardvalueb.message", "標準值B"),

        new("en-US", "ui.text.standardworkinghours.message", "Standard working hours"),
        new("ja-JP", "ui.text.standardworkinghours.message", "標準労働時間"),
        new("zh-CN", "ui.text.standardworkinghours.message", "标准工时"),
        new("zh-HK", "ui.text.standardworkinghours.message", "標準工時"),

        new("en-US", "ui.text.start.message", "Start"),
        new("ja-JP", "ui.text.start.message", "開始"),
        new("zh-CN", "ui.text.start.message", "开始"),
        new("zh-HK", "ui.text.start.message", "開始"),

        new("en-US", "ui.text.startascheduledtask.message", "Start a scheduled task"),
        new("ja-JP", "ui.text.startascheduledtask.message", "スケジュールされたタスクを開始する"),
        new("zh-CN", "ui.text.startascheduledtask.message", "启动定时任务"),
        new("zh-HK", "ui.text.startascheduledtask.message", "啟動定時任務"),

        new("en-US", "ui.text.startdate.placeholder", "Start date"),
        new("ja-JP", "ui.text.startdate.placeholder", "開始日"),
        new("zh-CN", "ui.text.startdate.placeholder", "开始日期"),
        new("zh-HK", "ui.text.startdate.placeholder", "開始日期"),

        new("en-US", "ui.text.startdownloadinganduploadingexpectedfiles.message", "Start downloading and uploading, expected files:"),
        new("ja-JP", "ui.text.startdownloadinganduploadingexpectedfiles.message", "ダウンロードとアップロードを開始します。必要なファイル："),
        new("zh-CN", "ui.text.startdownloadinganduploadingexpectedfiles.message", "开始下载上传，期望文件："),
        new("zh-HK", "ui.text.startdownloadinganduploadingexpectedfiles.message", "開始下載上傳，期望檔案："),

        new("en-US", "ui.text.started.message", "Started"),
        new("ja-JP", "ui.text.started.message", "起動済み"),
        new("zh-CN", "ui.text.started.message", "已启动"),
        new("zh-HK", "ui.text.started.message", "已啟動"),

        new("en-US", "ui.text.startorstoptiming.message", "Start or stop timing"),
        new("ja-JP", "ui.text.startorstoptiming.message", "タイマーを開始または停止する"),
        new("zh-CN", "ui.text.startorstoptiming.message", "启动或停止定时"),
        new("zh-HK", "ui.text.startorstoptiming.message", "啟動或停止定時"),

        new("en-US", "ui.text.startprocessing.message", "Start processing"),
        new("ja-JP", "ui.text.startprocessing.message", "処理を開始する"),
        new("zh-CN", "ui.text.startprocessing.message", "开始处理"),
        new("zh-HK", "ui.text.startprocessing.message", "開始處理"),

        new("en-US", "ui.text.startprocessing2.message", "Start processing"),
        new("ja-JP", "ui.text.startprocessing2.message", "処理を開始する"),
        new("zh-CN", "ui.text.startprocessing2.message", "开始处理 "),
        new("zh-HK", "ui.text.startprocessing2.message", "開始處理 "),

        new("en-US", "ui.text.starttestingtheftpconnection.message", "Start testing the FTP connection."),
        new("ja-JP", "ui.text.starttestingtheftpconnection.message", "FTP接続のテストを開始します。"),
        new("zh-CN", "ui.text.starttestingtheftpconnection.message", "开始测试 FTP 连接。"),
        new("zh-HK", "ui.text.starttestingtheftpconnection.message", "開始測試 FTP 連線。"),

        new("en-US", "ui.text.starttime.placeholder", "Start time"),
        new("ja-JP", "ui.text.starttime.placeholder", "開始時刻"),
        new("zh-CN", "ui.text.starttime.placeholder", "开始时间"),
        new("zh-HK", "ui.text.starttime.placeholder", "開始時間"),

        new("en-US", "ui.text.status.label", "Status"),
        new("ja-JP", "ui.text.status.label", "状態"),
        new("zh-CN", "ui.text.status.label", "状态"),
        new("zh-HK", "ui.text.status.label", "狀態"),

        new("en-US", "ui.text.statuscode.fragment", "Status code ="),
        new("ja-JP", "ui.text.statuscode.fragment", "ステータスコード ="),
        new("zh-CN", "ui.text.statuscode.fragment", " 状态码="),
        new("zh-HK", "ui.text.statuscode.fragment", " 狀態碼="),

        new("en-US", "ui.text.statuscontainsspecialcharacterspleas.invalid", "Status contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.statuscontainsspecialcharacterspleas.invalid", "状態に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.statuscontainsspecialcharacterspleas.invalid", "状态包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.statuscontainsspecialcharacterspleas.invalid", "狀態包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.statusfilenamerowrowcountnewinsertedupdadbe106.message", "{Status} {FileName} Row {RowCount} New {Inserted} Update {Updated} {BackupPath} {Message}"),
        new("ja-JP", "ui.text.statusfilenamerowrowcountnewinsertedupdadbe106.message", "{Status} {FileName} 行 {RowCount} 新規 {Inserted} 更新 {Updated} {BackupPath} {Message}"),
        new("zh-CN", "ui.text.statusfilenamerowrowcountnewinsertedupdadbe106.message", "{Status}  {FileName}  行 {RowCount}  新增 {Inserted}  更新 {Updated}  {BackupPath}  {Message}"),
        new("zh-HK", "ui.text.statusfilenamerowrowcountnewinsertedupdadbe106.message", "{Status}  {FileName}  行 {RowCount}  新增 {Inserted}  更新 {Updated}  {BackupPath}  {Message}"),

        new("en-US", "ui.text.statusstatusdetailsstatusdetail.message", "Status: {Status}; Details: {StatusDetail}"),
        new("ja-JP", "ui.text.statusstatusdetailsstatusdetail.message", "ステータス：{Status}；詳細：{StatusDetail}"),
        new("zh-CN", "ui.text.statusstatusdetailsstatusdetail.message", "状态：{Status}；详情：{StatusDetail}"),
        new("zh-HK", "ui.text.statusstatusdetailsstatusdetail.message", "狀態：{Status}；詳情：{StatusDetail}"),

        new("en-US", "ui.text.stofeverymonth.message", "1st of every month 00:00:00"),
        new("ja-JP", "ui.text.stofeverymonth.message", "毎月1日 00:00:00"),
        new("zh-CN", "ui.text.stofeverymonth.message", "每月 1日 00:00:00"),
        new("zh-HK", "ui.text.stofeverymonth.message", "每月 1日 00:00:00"),

        new("en-US", "ui.text.stopscheduledtasks.message", "Stop scheduled tasks"),
        new("ja-JP", "ui.text.stopscheduledtasks.message", "スケジュールされたタスクを停止する"),
        new("zh-CN", "ui.text.stopscheduledtasks.message", "停止定时任务"),
        new("zh-HK", "ui.text.stopscheduledtasks.message", "停止定時任務"),

        new("en-US", "ui.text.stoptiming.message", "Stop timing"),
        new("ja-JP", "ui.text.stoptiming.message", "タイマーを停止する"),
        new("zh-CN", "ui.text.stoptiming.message", "停止定时"),
        new("zh-HK", "ui.text.stoptiming.message", "停止定時"),

        new("en-US", "ui.text.striprole.fragment", " records, roles "),
        new("ja-JP", "ui.text.striprole.fragment", " 件、ロール "),
        new("zh-CN", "ui.text.striprole.fragment", " 条，角色 "),
        new("zh-HK", "ui.text.striprole.fragment", " 條，角色 "),

        new("en-US", "ui.text.success.success", "Success"),
        new("ja-JP", "ui.text.success.success", "成功"),
        new("zh-CN", "ui.text.success.success", "成功"),
        new("zh-HK", "ui.text.success.success", "成功"),

        new("en-US", "ui.text.sunday.message", "Sunday"),
        new("ja-JP", "ui.text.sunday.message", "日曜日"),
        new("zh-CN", "ui.text.sunday.message", "星期日"),
        new("zh-HK", "ui.text.sunday.message", "星期日"),

        new("en-US", "ui.text.superuser.message", "Super user"),
        new("ja-JP", "ui.text.superuser.message", "スーパーユーザー"),
        new("zh-CN", "ui.text.superuser.message", "超级用户"),
        new("zh-HK", "ui.text.superuser.message", "超級用戶"),

        new("en-US", "ui.text.switch.label", "Switch"),
        new("ja-JP", "ui.text.switch.label", "切り替え"),
        new("zh-CN", "ui.text.switch.label", "切换"),
        new("zh-HK", "ui.text.switch.label", "切換"),

        new("en-US", "ui.text.switchworkingdirectory.message", "Switch working directory"),
        new("ja-JP", "ui.text.switchworkingdirectory.message", "作業ディレクトリを切り替える"),
        new("zh-CN", "ui.text.switchworkingdirectory.message", "切换工作目录"),
        new("zh-HK", "ui.text.switchworkingdirectory.message", "切換工作目錄"),

        new("en-US", "ui.text.sync.message", "Sync"),
        new("ja-JP", "ui.text.sync.message", "同期"),
        new("zh-CN", "ui.text.sync.message", "同步"),
        new("zh-HK", "ui.text.sync.message", "同步"),

        new("en-US", "ui.text.system.label", "System"),
        new("ja-JP", "ui.text.system.label", "システム"),
        new("zh-CN", "ui.text.system.label", "系统"),
        new("zh-HK", "ui.text.system.label", "系統"),

        new("en-US", "ui.text.systemhelp.message", "Help"),
        new("ja-JP", "ui.text.systemhelp.message", "ヘルプ"),
        new("zh-CN", "ui.text.systemhelp.message", "系统帮助"),
        new("zh-HK", "ui.text.systemhelp.message", "系統幫助"),

        new("en-US", "ui.text.systeminfocontainsspecialcharactersp.invalid", "System info contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.systeminfocontainsspecialcharactersp.invalid", "システム情報に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.systeminfocontainsspecialcharactersp.invalid", "系统信息包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.systeminfocontainsspecialcharactersp.invalid", "系統資訊包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.systeminfocopied.success", "System information copied."),
        new("ja-JP", "ui.text.systeminfocopied.success", "システム情報をコピーしました。"),
        new("zh-CN", "ui.text.systeminfocopied.success", "系统信息已复制。"),
        new("zh-HK", "ui.text.systeminfocopied.success", "系統資訊已複製。"),

        new("en-US", "ui.text.systeminfocopyfailed.error", "Failed to copy system information."),
        new("ja-JP", "ui.text.systeminfocopyfailed.error", "システム情報のコピーに失敗しました。"),
        new("zh-CN", "ui.text.systeminfocopyfailed.error", "复制系统信息失败。"),
        new("zh-HK", "ui.text.systeminfocopyfailed.error", "複製系統資訊失敗。"),

        new("en-US", "ui.text.systeminformation.hint", "Host"),
        new("ja-JP", "ui.text.systeminformation.hint", "システム情報"),
        new("zh-CN", "ui.text.systeminformation.hint", "系统信息"),
        new("zh-HK", "ui.text.systeminformation.hint", "系統資訊"),

        new("en-US", "ui.text.systeminformation.menu", "Host"),
        new("ja-JP", "ui.text.systeminformation.menu", "システム情報"),
        new("zh-CN", "ui.text.systeminformation.menu", "系统信息"),
        new("zh-HK", "ui.text.systeminformation.menu", "系統資訊"),

        new("en-US", "ui.text.systemlog.hint", "View logs"),
        new("ja-JP", "ui.text.systemlog.hint", "ログを表示"),
        new("zh-CN", "ui.text.systemlog.hint", "查看系统日志"),
        new("zh-HK", "ui.text.systemlog.hint", "查看系統日誌"),

        new("en-US", "ui.text.systemlog.menu", "Logs"),
        new("ja-JP", "ui.text.systemlog.menu", "ログ"),
        new("zh-CN", "ui.text.systemlog.menu", "系统日志"),
        new("zh-HK", "ui.text.systemlog.menu", "系統日誌"),

        new("en-US", "ui.text.systemlog.title", "Logs"),
        new("ja-JP", "ui.text.systemlog.title", "ログ"),
        new("zh-CN", "ui.text.systemlog.title", "系统日志"),
        new("zh-HK", "ui.text.systemlog.title", "系統日誌"),

        new("en-US", "ui.text.systemlogquery.hint", "Query logs"),
        new("ja-JP", "ui.text.systemlogquery.hint", "ログを照会"),
        new("zh-CN", "ui.text.systemlogquery.hint", "查询系统日志"),
        new("zh-HK", "ui.text.systemlogquery.hint", "查詢系統日誌"),

        new("en-US", "ui.text.systemlogquery.label", "Query logs"),
        new("ja-JP", "ui.text.systemlogquery.label", "ログを照会"),
        new("zh-CN", "ui.text.systemlogquery.label", "查询系统日志"),
        new("zh-HK", "ui.text.systemlogquery.label", "查詢系統日誌"),

        new("en-US", "ui.text.systemlogquerycompleted.success", "Logs query completed"),
        new("ja-JP", "ui.text.systemlogquerycompleted.success", "システムログ照会完了"),
        new("zh-CN", "ui.text.systemlogquerycompleted.success", "系统日志查询完成"),
        new("zh-HK", "ui.text.systemlogquerycompleted.success", "系統日誌查詢完成"),

        new("en-US", "ui.text.systemlogqueryfailed.error", "Logs query failed"),
        new("ja-JP", "ui.text.systemlogqueryfailed.error", "システムログ照会失敗"),
        new("zh-CN", "ui.text.systemlogqueryfailed.error", "系统日志查询失败"),
        new("zh-HK", "ui.text.systemlogqueryfailed.error", "系統日誌查詢失敗"),

        new("en-US", "ui.text.systemparameters.hint", "System parameters"),
        new("ja-JP", "ui.text.systemparameters.hint", "システムパラメータ"),
        new("zh-CN", "ui.text.systemparameters.hint", "系统参数"),
        new("zh-HK", "ui.text.systemparameters.hint", "系統參數"),

        new("en-US", "ui.text.systemparameters.menu", "System parameters"),
        new("ja-JP", "ui.text.systemparameters.menu", "システムパラメータ"),
        new("zh-CN", "ui.text.systemparameters.menu", "系统参数"),
        new("zh-HK", "ui.text.systemparameters.menu", "系統參數"),

        new("en-US", "ui.text.systemsettings.hint", "View settings"),
        new("ja-JP", "ui.text.systemsettings.hint", "設定を表示"),
        new("zh-CN", "ui.text.systemsettings.hint", "查看系统设置"),
        new("zh-HK", "ui.text.systemsettings.hint", "查看系統設定"),

        new("en-US", "ui.text.systemsettings.menu", "Settings"),
        new("ja-JP", "ui.text.systemsettings.menu", "設定"),
        new("zh-CN", "ui.text.systemsettings.menu", "系统设置"),
        new("zh-HK", "ui.text.systemsettings.menu", "系統設定"),

        new("en-US", "ui.text.systemuilanguagecontainsspecialchara.invalid", "System UI Language contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.systemuilanguagecontainsspecialchara.invalid", "システム UI 言語に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.systemuilanguagecontainsspecialchara.invalid", "系统 UI 语言包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.systemuilanguagecontainsspecialchara.invalid", "系統 UI 語言包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.systemuser.label", "System User"),
        new("ja-JP", "ui.text.systemuser.label", "システムユーザー"),
        new("zh-CN", "ui.text.systemuser.label", "系统用户"),
        new("zh-HK", "ui.text.systemuser.label", "系統用戶"),

        new("en-US", "ui.text.takestime.fragment", ") takes time:"),
        new("ja-JP", "ui.text.takestime.fragment", ") 時間がかかります:"),
        new("zh-CN", "ui.text.takestime.fragment", "）耗时："),
        new("zh-HK", "ui.text.takestime.fragment", "）耗時："),

        new("en-US", "ui.text.taktdatatablepaginationpagesizepagesizep24841d.message", "TaktDataTable Pagination PageSize={PageSize} PageItems={PageItems} Display={Shown}"),
        new("ja-JP", "ui.text.taktdatatablepaginationpagesizepagesizep24841d.message", "TaktDataTable ページング PageSize={PageSize} PageItems={PageItems} 表示={Shown}"),
        new("zh-CN", "ui.text.taktdatatablepaginationpagesizepagesizep24841d.message", "TaktDataTable 分页 PageSize={PageSize} PageItems={PageItems} 显示={Shown}"),
        new("zh-HK", "ui.text.taktdatatablepaginationpagesizepagesizep24841d.message", "TaktDataTable 分頁 PageSize={PageSize} PageItems={PageItems} 顯示={Shown}"),

        new("en-US", "ui.text.taktdialogserviceisnotattachedtoxamlroot219ff7.message", "TaktDialogService is not attached to XamlRoot, and the confirmation box is regarded as canceled: {Title}"),
        new("ja-JP", "ui.text.taktdialogserviceisnotattachedtoxamlroot219ff7.message", "TaktDialogService に XamlRoot が未設定のため、確認ダイアログをキャンセル扱いにします：{Title}"),
        new("zh-CN", "ui.text.taktdialogserviceisnotattachedtoxamlroot219ff7.message", "TaktDialogService 未附着 XamlRoot，确认框视为取消：{Title}"),
        new("zh-HK", "ui.text.taktdialogserviceisnotattachedtoxamlroot219ff7.message", "TaktDialogService 未附著 XamlRoot，確認框視為取消：{Title}"),

        new("en-US", "ui.text.taktdialogserviceisnotattachedtoxamlroot3ea01d.message", "TaktDialogService is not attached to XamlRoot and the message box is not displayed: {Title}"),
        new("ja-JP", "ui.text.taktdialogserviceisnotattachedtoxamlroot3ea01d.message", "TaktDialogService に XamlRoot が未設定のため、メッセージダイアログを表示しません：{Title}"),
        new("zh-CN", "ui.text.taktdialogserviceisnotattachedtoxamlroot3ea01d.message", "TaktDialogService 未附着 XamlRoot，消息框未显示：{Title}"),
        new("zh-HK", "ui.text.taktdialogserviceisnotattachedtoxamlroot3ea01d.message", "TaktDialogService 未附著 XamlRoot，消息框未顯示：{Title}"),

        new("en-US", "ui.text.taktdialogserviceisnotattachedtoxamlroot40a2f6.message", "TaktDialogService is not attached to XamlRoot, and the import box is regarded as canceled: {Title}"),
        new("ja-JP", "ui.text.taktdialogserviceisnotattachedtoxamlroot40a2f6.message", "TaktDialogService に XamlRoot が未設定のため、インポートダイアログをキャンセル扱いにします：{Title}"),
        new("zh-CN", "ui.text.taktdialogserviceisnotattachedtoxamlroot40a2f6.message", "TaktDialogService 未附着 XamlRoot，导入框视为取消：{Title}"),
        new("zh-HK", "ui.text.taktdialogserviceisnotattachedtoxamlroot40a2f6.message", "TaktDialogService 未附著 XamlRoot，匯入框視為取消：{Title}"),

        new("en-US", "ui.text.taktdialogserviceisnotattachedtoxamlroota709c9.message", "TaktDialogService is not attached to XamlRoot, and the field box is considered canceled: {Title}"),
        new("ja-JP", "ui.text.taktdialogserviceisnotattachedtoxamlroota709c9.message", "TaktDialogService に XamlRoot が未設定のため、項目ダイアログをキャンセル扱いにします：{Title}"),
        new("zh-CN", "ui.text.taktdialogserviceisnotattachedtoxamlroota709c9.message", "TaktDialogService 未附着 XamlRoot，字段框视为取消：{Title}"),
        new("zh-HK", "ui.text.taktdialogserviceisnotattachedtoxamlroota709c9.message", "TaktDialogService 未附著 XamlRoot，字段框視為取消：{Title}"),

        new("en-US", "ui.text.taktdialogserviceisnotattachedtoxamlrooteb781f.message", "TaktDialogService is not attached to XamlRoot, and the shuttle box is regarded as canceled: {Title}"),
        new("ja-JP", "ui.text.taktdialogserviceisnotattachedtoxamlrooteb781f.message", "TaktDialogService に XamlRoot が未設定のため、シャトルダイアログをキャンセル扱いにします：{Title}"),
        new("zh-CN", "ui.text.taktdialogserviceisnotattachedtoxamlrooteb781f.message", "TaktDialogService 未附着 XamlRoot，穿梭框视为取消：{Title}"),
        new("zh-HK", "ui.text.taktdialogserviceisnotattachedtoxamlrooteb781f.message", "TaktDialogService 未附著 XamlRoot，穿梭框視為取消：{Title}"),

        new("en-US", "ui.text.taktdialogserviceisnotattachedtoxamlrootfea2c4.message", "TaktDialogService is not attached to XamlRoot, and the export box is regarded as canceled: {Title}"),
        new("ja-JP", "ui.text.taktdialogserviceisnotattachedtoxamlrootfea2c4.message", "TaktDialogService に XamlRoot が未設定のため、エクスポートダイアログをキャンセル扱いにします：{Title}"),
        new("zh-CN", "ui.text.taktdialogserviceisnotattachedtoxamlrootfea2c4.message", "TaktDialogService 未附着 XamlRoot，导出框视为取消：{Title}"),
        new("zh-HK", "ui.text.taktdialogserviceisnotattachedtoxamlrootfea2c4.message", "TaktDialogService 未附著 XamlRoot，匯出框視為取消：{Title}"),

        new("en-US", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure recycling failed"),
        new("ja-JP", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure の回収に失敗しました"),
        new("zh-CN", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure 回收失败"),
        new("zh-HK", "ui.text.taktmemoryguardreleasepressurerecyclingfailed.error", "TaktMemoryGuard.ReleasePressure 回收失敗"),

        new("en-US", "ui.text.targettable.message", "Target table"),
        new("ja-JP", "ui.text.targettable.message", "対象テーブル"),
        new("zh-CN", "ui.text.targettable.message", "目标表"),
        new("zh-HK", "ui.text.targettable.message", "目標表"),

        new("en-US", "ui.text.targettablecontainsspecialcharacters.invalid", "Target table contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.targettablecontainsspecialcharacters.invalid", "対象テーブルに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.targettablecontainsspecialcharacters.invalid", "目标表包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.targettablecontainsspecialcharacters.invalid", "目標表包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.tcj20.invalid", "TCJ dependency cannot exceed 20 characters"),
        new("ja-JP", "ui.text.tcj20.invalid", "TCJ依存は20文字を超えることはできません"),
        new("zh-CN", "ui.text.tcj20.invalid", "TCJ依赖长度不能超过20个字符"),
        new("zh-HK", "ui.text.tcj20.invalid", "TCJ依賴長度不能超過20個字元"),

        new("en-US", "ui.text.tcj40.invalid", "TCJ owner cannot exceed 40 characters"),
        new("ja-JP", "ui.text.tcj40.invalid", "TCJ担当は40文字を超えることはできません"),
        new("zh-CN", "ui.text.tcj40.invalid", "TCJ担当长度不能超过40个字符"),
        new("zh-HK", "ui.text.tcj40.invalid", "TCJ擔當長度不能超過40個字元"),

        new("en-US", "ui.text.tcjdependency.message", "TCJ dependency"),
        new("ja-JP", "ui.text.tcjdependency.message", "TCJ依存"),
        new("zh-CN", "ui.text.tcjdependency.message", "TCJ依赖"),
        new("zh-HK", "ui.text.tcjdependency.message", "TCJ依賴"),

        new("en-US", "ui.text.tcjdependencycontainsspecialcharacte.invalid", "TCJ dependency contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.tcjdependencycontainsspecialcharacte.invalid", "TCJ依存に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.tcjdependencycontainsspecialcharacte.invalid", "TCJ依赖包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.tcjdependencycontainsspecialcharacte.invalid", "TCJ依賴包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.tcjresponsible.message", "TCJ Responsible"),
        new("ja-JP", "ui.text.tcjresponsible.message", "TCJ担当"),
        new("zh-CN", "ui.text.tcjresponsible.message", "TCJ担当"),
        new("zh-HK", "ui.text.tcjresponsible.message", "TCJ擔當"),

        new("en-US", "ui.text.tcjresponsiblecontainsspecialcharact.invalid", "TCJ Responsible contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.tcjresponsiblecontainsspecialcharact.invalid", "TCJ担当に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.tcjresponsiblecontainsspecialcharact.invalid", "TCJ担当包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.tcjresponsiblecontainsspecialcharact.invalid", "TCJ擔當包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.techlinkbook.message", "Technical notice"),
        new("ja-JP", "ui.text.techlinkbook.message", "技連書"),
        new("zh-CN", "ui.text.techlinkbook.message", "技联书"),
        new("zh-HK", "ui.text.techlinkbook.message", "技聯書"),

        new("en-US", "ui.text.techlinkbookcontainsspecialcharacter.invalid", "Techlink book contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.techlinkbookcontainsspecialcharacter.invalid", "技連書に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.techlinkbookcontainsspecialcharacter.invalid", "技联书包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.techlinkbookcontainsspecialcharacter.invalid", "技聯書包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.templatedownload.hint", "Template download"),
        new("ja-JP", "ui.text.templatedownload.hint", "テンプレートのダウンロード"),
        new("zh-CN", "ui.text.templatedownload.hint", "模板下载"),
        new("zh-HK", "ui.text.templatedownload.hint", "模板下載"),

        new("en-US", "ui.text.templatedownload.label", "Template"),
        new("ja-JP", "ui.text.templatedownload.label", "テンプレート"),
        new("zh-CN", "ui.text.templatedownload.label", "模板下载"),
        new("zh-HK", "ui.text.templatedownload.label", "模板下載"),

        new("en-US", "ui.text.templatedownload.message", "Template download"),
        new("ja-JP", "ui.text.templatedownload.message", "テンプレートのダウンロード"),
        new("zh-CN", "ui.text.templatedownload.message", "模板下载"),
        new("zh-HK", "ui.text.templatedownload.message", "模板下載"),

        new("en-US", "ui.text.templatedownloadcanceled.message", "Template download canceled."),
        new("ja-JP", "ui.text.templatedownloadcanceled.message", "テンプレートのダウンロードがキャンセルされました。"),
        new("zh-CN", "ui.text.templatedownloadcanceled.message", "已取消模板下载。"),
        new("zh-HK", "ui.text.templatedownloadcanceled.message", "已取消模板下載。"),

        new("en-US", "ui.text.templatedownloadfailed.error", "Template download failed"),
        new("ja-JP", "ui.text.templatedownloadfailed.error", "テンプレートのダウンロードに失敗しました"),
        new("zh-CN", "ui.text.templatedownloadfailed.error", "模板下载失败"),
        new("zh-HK", "ui.text.templatedownloadfailed.error", "模板下載失敗"),

        new("en-US", "ui.text.templatedownloadfailed2.error", "Template download failed:"),
        new("ja-JP", "ui.text.templatedownloadfailed2.error", "テンプレートのダウンロードに失敗しました："),
        new("zh-CN", "ui.text.templatedownloadfailed2.error", "模板下载失败："),
        new("zh-HK", "ui.text.templatedownloadfailed2.error", "模板下載失敗："),

        new("en-US", "ui.text.templatedownloadsuccessful.success", "Template download successful:"),
        new("ja-JP", "ui.text.templatedownloadsuccessful.success", "テンプレートのダウンロードに成功しました："),
        new("zh-CN", "ui.text.templatedownloadsuccessful.success", "模板下载成功："),
        new("zh-HK", "ui.text.templatedownloadsuccessful.success", "模板下載成功："),

        new("en-US", "ui.text.termsofservice.hint", "Terms of Service"),
        new("ja-JP", "ui.text.termsofservice.hint", "利用規約"),
        new("zh-CN", "ui.text.termsofservice.hint", "服务条款"),
        new("zh-HK", "ui.text.termsofservice.hint", "服務條款"),

        new("en-US", "ui.text.termsofservice.message", "Terms of Service"),
        new("ja-JP", "ui.text.termsofservice.message", "利用規約"),
        new("zh-CN", "ui.text.termsofservice.message", "服务条款"),
        new("zh-HK", "ui.text.termsofservice.message", "服務條款"),

        new("en-US", "ui.text.test.label", "Test"),
        new("ja-JP", "ui.text.test.label", "テスト"),
        new("zh-CN", "ui.text.test.label", "测试"),
        new("zh-HK", "ui.text.test.label", "測試"),

        new("en-US", "ui.text.testdatabaseconnection.hint", "Test database connection"),
        new("ja-JP", "ui.text.testdatabaseconnection.hint", "データベース接続のテスト"),
        new("zh-CN", "ui.text.testdatabaseconnection.hint", "测试数据库连接"),
        new("zh-HK", "ui.text.testdatabaseconnection.hint", "測試資料庫連線"),

        new("en-US", "ui.text.testdatabaseconnection.label", "Test database connection"),
        new("ja-JP", "ui.text.testdatabaseconnection.label", "データベース接続のテスト"),
        new("zh-CN", "ui.text.testdatabaseconnection.label", "测试数据库连接"),
        new("zh-HK", "ui.text.testdatabaseconnection.label", "測試資料庫連線"),

        new("en-US", "ui.text.testdatabaseconnection.message", "Test database connection"),
        new("ja-JP", "ui.text.testdatabaseconnection.message", "データベース接続のテスト"),
        new("zh-CN", "ui.text.testdatabaseconnection.message", "测试数据库连接"),
        new("zh-HK", "ui.text.testdatabaseconnection.message", "測試資料庫連線"),

        new("en-US", "ui.text.testftp.message", "Test FTP"),
        new("ja-JP", "ui.text.testftp.message", "FTPのテスト"),
        new("zh-CN", "ui.text.testftp.message", "测试FTP"),
        new("zh-HK", "ui.text.testftp.message", "測試FTP"),

        new("en-US", "ui.text.testingftpconnection.message", "Testing FTP connection"),
        new("ja-JP", "ui.text.testingftpconnection.message", "FTP接続のテスト"),
        new("zh-CN", "ui.text.testingftpconnection.message", "测试 FTP 连接中"),
        new("zh-HK", "ui.text.testingftpconnection.message", "測試 FTP 連線中"),

        new("en-US", "ui.text.testingftpconnection2.status", "Testing FTP connection..."),
        new("ja-JP", "ui.text.testingftpconnection2.status", "FTP接続をテストしています…"),
        new("zh-CN", "ui.text.testingftpconnection2.status", "正在测试 FTP 连接…"),
        new("zh-HK", "ui.text.testingftpconnection2.status", "正在測試 FTP 連線…"),

        new("en-US", "ui.text.testingftpconnectionsandlistingdirectories.hint", "Testing FTP connections and listing directories"),
        new("ja-JP", "ui.text.testingftpconnectionsandlistingdirectories.hint", "FTP 接続のテストとディレクトリの一覧表示"),
        new("zh-CN", "ui.text.testingftpconnectionsandlistingdirectories.hint", "测试 FTP 连接与列目录"),
        new("zh-HK", "ui.text.testingftpconnectionsandlistingdirectories.hint", "測試 FTP 連線與列目錄"),

        new("en-US", "ui.text.text12ff28fa.label", "Translations transposed"),
        new("ja-JP", "ui.text.text12ff28fa.label", "翻訳を転置しました"),
        new("zh-CN", "ui.text.text12ff28fa.label", "翻译已转置"),
        new("zh-HK", "ui.text.text12ff28fa.label", "翻譯已轉置"),

        new("en-US", "ui.text.text156c8ed3.required", "Role name cannot be empty"),
        new("ja-JP", "ui.text.text156c8ed3.required", "ロール名は空にできません"),
        new("zh-CN", "ui.text.text156c8ed3.required", "角色名称不能为空"),
        new("zh-HK", "ui.text.text156c8ed3.required", "角色名稱不能為空"),

        new("en-US", "ui.text.text158156b0.message", "Language does not exist:"),
        new("ja-JP", "ui.text.text158156b0.message", "言語が存在しません："),
        new("zh-CN", "ui.text.text158156b0.message", "语言不存在："),
        new("zh-HK", "ui.text.text158156b0.message", "語言不存在："),

        new("en-US", "ui.text.text16aafc3c.invalid", "Role name format is invalid"),
        new("ja-JP", "ui.text.text16aafc3c.invalid", "ロール名の形式が正しくありません"),
        new("zh-CN", "ui.text.text16aafc3c.invalid", "角色名称格式不正确"),
        new("zh-HK", "ui.text.text16aafc3c.invalid", "角色名稱格式不正確"),

        new("en-US", "ui.text.text16b6ecd8.success", "Translation key deleted:"),
        new("ja-JP", "ui.text.text16b6ecd8.success", "翻訳キーを削除しました："),
        new("zh-CN", "ui.text.text16b6ecd8.success", "已删除翻译键："),
        new("zh-HK", "ui.text.text16b6ecd8.success", "已刪除翻譯鍵："),

        new("en-US", "ui.text.text170414ca.confirm", " translation values for all languages?"),
        new("ja-JP", "ui.text.text170414ca.confirm", " のすべての言語の翻訳値ですか？"),
        new("zh-CN", "ui.text.text170414ca.confirm", " 的全部语言翻译值？"),
        new("zh-HK", "ui.text.text170414ca.confirm", " 的全部語言翻譯值？"),

        new("en-US", "ui.text.text1746cf78.success", "{OperType} {OperMethod} succeeded {ElapsedMs}ms\\nRequest:\\n{Request}\\nResult:\\n{Result}"),
        new("ja-JP", "ui.text.text1746cf78.success", "{OperType} {OperMethod} 成功 {ElapsedMs}ms\\nRequest:\\n{Request}\\nResult:\\n{Result}"),
        new("zh-CN", "ui.text.text1746cf78.success", "{OperType} {OperMethod} 成功 {ElapsedMs}ms\\nRequest:\\n{Request}\\nResult:\\n{Result}"),
        new("zh-HK", "ui.text.text1746cf78.success", "{OperType} {OperMethod} 成功 {ElapsedMs}ms\\nRequest:\\n{Request}\\nResult:\\n{Result}"),

        new("en-US", "ui.text.text184c808.message", "Load languages after login."),
        new("ja-JP", "ui.text.text184c808.message", "ログイン後に言語を読み込みます。"),
        new("zh-CN", "ui.text.text184c808.message", "登录后加载语言。"),
        new("zh-HK", "ui.text.text184c808.message", "登入後載入語言。"),

        new("en-US", "ui.text.text18e207be.invalid", "Role code format is invalid"),
        new("ja-JP", "ui.text.text18e207be.invalid", "ロールコードの形式が正しくありません"),
        new("zh-CN", "ui.text.text18e207be.invalid", "角色编码格式不正确"),
        new("zh-HK", "ui.text.text18e207be.invalid", "角色編碼格式不正確"),

        new("en-US", "ui.text.text1947c956.required", "Work order cannot be empty"),
        new("ja-JP", "ui.text.text1947c956.required", "作業指図は空にできません"),
        new("zh-CN", "ui.text.text1947c956.required", "工单不能为空"),
        new("zh-HK", "ui.text.text1947c956.required", "工單不能為空"),

        new("en-US", "ui.text.text1b082ed8.message", "Language does not exist."),
        new("ja-JP", "ui.text.text1b082ed8.message", "言語が存在しません。"),
        new("zh-CN", "ui.text.text1b082ed8.message", "语言不存在。"),
        new("zh-HK", "ui.text.text1b082ed8.message", "語言不存在。"),

        new("en-US", "ui.text.text1f26d9fe.required", "Material cannot be empty"),
        new("ja-JP", "ui.text.text1f26d9fe.required", "品目は空にできません"),
        new("zh-CN", "ui.text.text1f26d9fe.required", "物料不能为空"),
        new("zh-HK", "ui.text.text1f26d9fe.required", "物料不能為空"),

        new("en-US", "ui.text.text21a89b54.required", "Language name cannot be empty"),
        new("ja-JP", "ui.text.text21a89b54.required", "言語名は空にできません"),
        new("zh-CN", "ui.text.text21a89b54.required", "语言名称不能为空"),
        new("zh-HK", "ui.text.text21a89b54.required", "語言名稱不能為空"),

        new("en-US", "ui.text.text22ccecde.required", "ECN number cannot be empty"),
        new("ja-JP", "ui.text.text22ccecde.required", "設変番号は空にできません"),
        new("zh-CN", "ui.text.text22ccecde.required", "设变号码不能为空"),
        new("zh-HK", "ui.text.text22ccecde.required", "設變號碼不能為空"),

        new("en-US", "ui.text.text23760116.success", "Exported"),
        new("ja-JP", "ui.text.text23760116.success", "エクスポート済み"),
        new("zh-CN", "ui.text.text23760116.success", "已导出"),
        new("zh-HK", "ui.text.text23760116.success", "已匯出"),

        new("en-US", "ui.text.text25876532.message", "Import file does not have enough rows or columns."),
        new("ja-JP", "ui.text.text25876532.message", "インポートの行数または列数が不足しています。"),
        new("zh-CN", "ui.text.text25876532.message", "导入行列数不足。"),
        new("zh-HK", "ui.text.text25876532.message", "匯入行列數不足。"),

        new("en-US", "ui.text.text259aa572.label", " rows"),
        new("ja-JP", "ui.text.text259aa572.label", " 行"),
        new("zh-CN", "ui.text.text259aa572.label", " 行"),
        new("zh-HK", "ui.text.text259aa572.label", " 行"),

        new("en-US", "ui.text.text25b3cd56.label", "About"),
        new("ja-JP", "ui.text.text25b3cd56.label", "情報"),
        new("zh-CN", "ui.text.text25b3cd56.label", "关于"),
        new("zh-HK", "ui.text.text25b3cd56.label", "關於"),

        new("en-US", "ui.text.text25f1892c.message", " rows:"),
        new("ja-JP", "ui.text.text25f1892c.message", " 行："),
        new("zh-CN", "ui.text.text25f1892c.message", " 行："),
        new("zh-HK", "ui.text.text25f1892c.message", " 行："),

        new("en-US", "ui.text.text27d09a0f.message", "This item will not be processed this time.\\r\\n"),
        new("ja-JP", "ui.text.text27d09a0f.message", "今回は処理しません。\\r\\n"),
        new("zh-CN", "ui.text.text27d09a0f.message", "本次不处理。\\r\\n"),
        new("zh-HK", "ui.text.text27d09a0f.message", "本次不處理。\\r\\n"),

        new("en-US", "ui.text.text282a17af.message", "Records\\r\\n"),
        new("ja-JP", "ui.text.text282a17af.message", "件\\r\\n"),
        new("zh-CN", "ui.text.text282a17af.message", "笔\\r\\n"),
        new("zh-HK", "ui.text.text282a17af.message", "筆\\r\\n"),

        new("en-US", "ui.text.text29a2bd0f.required", "Role code cannot be empty"),
        new("ja-JP", "ui.text.text29a2bd0f.required", "ロールコードは空にできません"),
        new("zh-CN", "ui.text.text29a2bd0f.required", "角色编码不能为空"),
        new("zh-HK", "ui.text.text29a2bd0f.required", "角色編碼不能為空"),

        new("en-US", "ui.text.text29c075ce.label", "Other"),
        new("ja-JP", "ui.text.text29c075ce.label", "その他"),
        new("zh-CN", "ui.text.text29c075ce.label", "其他"),
        new("zh-HK", "ui.text.text29c075ce.label", "其他"),

        new("en-US", "ui.text.text29cc8598.fragment", " records) upload completed.\\r\\n"),
        new("ja-JP", "ui.text.text29cc8598.fragment", " 件のアップロードが完了しました。\\r\\n"),
        new("zh-CN", "ui.text.text29cc8598.fragment", " 条记录）的上传已完成。\\r\\n"),
        new("zh-HK", "ui.text.text29cc8598.fragment", " 條記錄）的上傳已完成。\\r\\n"),

        new("en-US", "ui.text.text2a949c73.message", "Keep at least one enabled language."),
        new("ja-JP", "ui.text.text2a949c73.message", "有効な言語を少なくとも 1 つ残してください。"),
        new("zh-CN", "ui.text.text2a949c73.message", "至少保留一种启用语言。"),
        new("zh-HK", "ui.text.text2a949c73.message", "至少保留一種啟用語言。"),

        new("en-US", "ui.text.text2b9a201b.message", "Translation key must be lowercase English with at least three segments."),
        new("ja-JP", "ui.text.text2b9a201b.message", "翻訳キーは少なくとも 3 区分の小文字英字である必要があります。"),
        new("zh-CN", "ui.text.text2b9a201b.message", "翻译键必须是至少三段的全小写英文。"),
        new("zh-HK", "ui.text.text2b9a201b.message", "翻譯鍵必須是至少三段的全小寫英文。"),

        new("en-US", "ui.text.text2dc02544.label", "Languages refreshed"),
        new("ja-JP", "ui.text.text2dc02544.label", "言語を更新しました"),
        new("zh-CN", "ui.text.text2dc02544.label", "语言已刷新"),
        new("zh-HK", "ui.text.text2dc02544.label", "語言已重新整理"),

        new("en-US", "ui.text.text2e3566fd.success", "Languages exported"),
        new("ja-JP", "ui.text.text2e3566fd.success", "言語をエクスポートしました"),
        new("zh-CN", "ui.text.text2e3566fd.success", "语言已导出"),
        new("zh-HK", "ui.text.text2e3566fd.success", "語言已匯出"),

        new("en-US", "ui.text.text30e9487d.invalid", "Permission code format is invalid"),
        new("ja-JP", "ui.text.text30e9487d.invalid", "権限コードの形式が正しくありません"),
        new("zh-CN", "ui.text.text30e9487d.invalid", "权限编码格式不正确"),
        new("zh-HK", "ui.text.text30e9487d.invalid", "權限編碼格式不正確"),

        new("en-US", "ui.text.text33209a15.message", "This ECN has not been processed by the technical department.\\r\\n"),
        new("ja-JP", "ui.text.text33209a15.message", "この設変は技術部門で未処理です。\\r\\n"),
        new("zh-CN", "ui.text.text33209a15.message", "此设变技术部门未处理。\\r\\n"),
        new("zh-HK", "ui.text.text33209a15.message", "此設變技術部門未處理。\\r\\n"),

        new("en-US", "ui.text.text3370b5d5.label", "Close"),
        new("ja-JP", "ui.text.text3370b5d5.label", "閉じる"),
        new("zh-CN", "ui.text.text3370b5d5.label", "关闭"),
        new("zh-HK", "ui.text.text3370b5d5.label", "關閉"),

        new("en-US", "ui.text.text3546fe.label", "Languages found "),
        new("ja-JP", "ui.text.text3546fe.label", "言語の検索結果 "),
        new("zh-CN", "ui.text.text3546fe.label", "查询到语言 "),
        new("zh-HK", "ui.text.text3546fe.label", "查詢到語言 "),

        new("en-US", "ui.text.text36073ba.required", "Menu name cannot be empty"),
        new("ja-JP", "ui.text.text36073ba.required", "メニュー名は空にできません"),
        new("zh-CN", "ui.text.text36073ba.required", "菜单名称不能为空"),
        new("zh-HK", "ui.text.text36073ba.required", "選單名稱不能為空"),

        new("en-US", "ui.text.text3616b827.success", "Execution log exported"),
        new("ja-JP", "ui.text.text3616b827.success", "実行ログをエクスポートしました"),
        new("zh-CN", "ui.text.text3616b827.success", "执行日志已导出"),
        new("zh-HK", "ui.text.text3616b827.success", "執行日誌已匯出"),

        new("en-US", "ui.text.text37b3c34d.required", "Language code cannot be empty."),
        new("ja-JP", "ui.text.text37b3c34d.required", "言語コードは空にできません。"),
        new("zh-CN", "ui.text.text37b3c34d.required", "语言代码不能为空。"),
        new("zh-HK", "ui.text.text37b3c34d.required", "語言代碼不能為空。"),

        new("en-US", "ui.text.text37b70997.required", "Display name cannot be empty"),
        new("ja-JP", "ui.text.text37b70997.required", "表示名は空にできません"),
        new("zh-CN", "ui.text.text37b70997.required", "显示名称不能为空"),
        new("zh-HK", "ui.text.text37b70997.required", "顯示名稱不能為空"),

        new("en-US", "ui.text.text3889b9de.required", " translation value cannot be empty."),
        new("ja-JP", "ui.text.text3889b9de.required", " の翻訳値は空にできません。"),
        new("zh-CN", "ui.text.text3889b9de.required", " 的翻译值不能为空。"),
        new("zh-HK", "ui.text.text3889b9de.required", " 的翻譯值不能為空。"),

        new("en-US", "ui.text.text38b9de2d.success", "Language added:"),
        new("ja-JP", "ui.text.text38b9de2d.success", "言語を追加しました："),
        new("zh-CN", "ui.text.text38b9de2d.success", "已新增语言："),
        new("zh-HK", "ui.text.text38b9de2d.success", "已新增語言："),

        new("en-US", "ui.text.text3b65157.message", "Translation does not exist:"),
        new("ja-JP", "ui.text.text3b65157.message", "翻訳が存在しません："),
        new("zh-CN", "ui.text.text3b65157.message", "翻译不存在："),
        new("zh-HK", "ui.text.text3b65157.message", "翻譯不存在："),

        new("en-US", "ui.text.text3bef42bf.label", " days "),
        new("ja-JP", "ui.text.text3bef42bf.label", " 日 "),
        new("zh-CN", "ui.text.text3bef42bf.label", " 天 "),
        new("zh-HK", "ui.text.text3bef42bf.label", " 天 "),

        new("en-US", "ui.text.text3cc4645e.message", "Record does not exist."),
        new("ja-JP", "ui.text.text3cc4645e.message", "レコードが存在しません。"),
        new("zh-CN", "ui.text.text3cc4645e.message", "记录不存在。"),
        new("zh-HK", "ui.text.text3cc4645e.message", "記錄不存在。"),

        new("en-US", "ui.text.text3d450816.message", "System menu does not exist:"),
        new("ja-JP", "ui.text.text3d450816.message", "システムメニューが存在しません："),
        new("zh-CN", "ui.text.text3d450816.message", "系统菜单不存在："),
        new("zh-HK", "ui.text.text3d450816.message", "系統選單不存在："),

        new("en-US", "ui.text.text3e3bc54e.status", "Select the language to edit first."),
        new("ja-JP", "ui.text.text3e3bc54e.status", "編集する言語を先に選択してください。"),
        new("zh-CN", "ui.text.text3e3bc54e.status", "请先选择要编辑的语言。"),
        new("zh-HK", "ui.text.text3e3bc54e.status", "請先選擇要編輯的語言。"),

        new("en-US", "ui.text.text413e7b61.invalid", "Menu name format is invalid"),
        new("ja-JP", "ui.text.text413e7b61.invalid", "メニュー名の形式が正しくありません"),
        new("zh-CN", "ui.text.text413e7b61.invalid", "菜单名称格式不正确"),
        new("zh-HK", "ui.text.text413e7b61.invalid", "選單名稱格式不正確"),

        new("en-US", "ui.text.text417f0273.success", "Language deleted:"),
        new("ja-JP", "ui.text.text417f0273.success", "言語を削除しました："),
        new("zh-CN", "ui.text.text417f0273.success", "已删除语言："),
        new("zh-HK", "ui.text.text417f0273.success", "已刪除語言："),

        new("en-US", "ui.text.text419be8be.invalid", "Import file header is incorrect. Expected:"),
        new("ja-JP", "ui.text.text419be8be.invalid", "インポートファイルのヘッダーが正しくありません。期待値："),
        new("zh-CN", "ui.text.text419be8be.invalid", "导入文件表头不正确，期望："),
        new("zh-HK", "ui.text.text419be8be.invalid", "匯入檔案表頭不正確，期望："),

        new("en-US", "ui.text.text41ca0060.success", "Translation key updated:"),
        new("ja-JP", "ui.text.text41ca0060.success", "翻訳キーを更新しました："),
        new("zh-CN", "ui.text.text41ca0060.success", "已更新翻译键："),
        new("zh-HK", "ui.text.text41ca0060.success", "已更新翻譯鍵："),

        new("en-US", "ui.text.text434ba880.required", "User code cannot be empty"),
        new("ja-JP", "ui.text.text434ba880.required", "ユーザーコードは空にできません"),
        new("zh-CN", "ui.text.text434ba880.required", "用户编码不能为空"),
        new("zh-HK", "ui.text.text434ba880.required", "用戶編碼不能為空"),

        new("en-US", "ui.text.text4356957f.message", "Translation does not exist."),
        new("ja-JP", "ui.text.text4356957f.message", "翻訳が存在しません。"),
        new("zh-CN", "ui.text.text4356957f.message", "翻译不存在。"),
        new("zh-HK", "ui.text.text4356957f.message", "翻譯不存在。"),

        new("en-US", "ui.text.text4381c483.message", " rows are not in runtime log format."),
        new("ja-JP", "ui.text.text4381c483.message", " 行は実行ログ形式ではありません。"),
        new("zh-CN", "ui.text.text4381c483.message", " 行不是运行日志格式。"),
        new("zh-HK", "ui.text.text4381c483.message", " 行不是運行日誌格式。"),

        new("en-US", "ui.text.text44b7a6e9.message", "Load translations after login."),
        new("ja-JP", "ui.text.text44b7a6e9.message", "ログイン後に翻訳を読み込みます。"),
        new("zh-CN", "ui.text.text44b7a6e9.message", "登录后加载翻译。"),
        new("zh-HK", "ui.text.text44b7a6e9.message", "登入後載入翻譯。"),

        new("en-US", "ui.text.text44e8866a.message", "Thank you for your cooperation.\\r\\n"),
        new("ja-JP", "ui.text.text44e8866a.message", "よろしくお願いいたします。\\r\\n"),
        new("zh-CN", "ui.text.text44e8866a.message", "请予支持为盼。\\r\\n"),
        new("zh-HK", "ui.text.text44e8866a.message", "請予支援為盼。\\r\\n"),

        new("en-US", "ui.text.text44effcdf.message", "ECN database system\\r\\n"),
        new("ja-JP", "ui.text.text44effcdf.message", "設変データベースシステム\\r\\n"),
        new("zh-CN", "ui.text.text44effcdf.message", "「设变数据库系统\\r\\n"),
        new("zh-HK", "ui.text.text44effcdf.message", "「設變資料庫系統\\r\\n"),

        new("en-US", "ui.text.text46f35356.required", "Permission code cannot be empty"),
        new("ja-JP", "ui.text.text46f35356.required", "権限コードは空にできません"),
        new("zh-CN", "ui.text.text46f35356.required", "权限编码不能为空"),
        new("zh-HK", "ui.text.text46f35356.required", "權限編碼不能為空"),

        new("en-US", "ui.text.text473a9955.status", "Select the translation to edit first."),
        new("ja-JP", "ui.text.text473a9955.status", "編集する翻訳を先に選択してください。"),
        new("zh-CN", "ui.text.text473a9955.status", "请先选择要编辑的翻译。"),
        new("zh-HK", "ui.text.text473a9955.status", "請先選擇要編輯的翻譯。"),

        new("en-US", "ui.text.text47704c35.required", "Language code cannot be empty"),
        new("ja-JP", "ui.text.text47704c35.required", "言語コードは空にできません"),
        new("zh-CN", "ui.text.text47704c35.required", "语言代码不能为空"),
        new("zh-HK", "ui.text.text47704c35.required", "語言代碼不能為空"),

        new("en-US", "ui.text.text4789b487.required", "Menu type cannot be empty"),
        new("ja-JP", "ui.text.text4789b487.required", "メニュータイプは空にできません"),
        new("zh-CN", "ui.text.text4789b487.required", "菜单类型不能为空"),
        new("zh-HK", "ui.text.text4789b487.required", "選單類型不能為空"),

        new("en-US", "ui.text.text48f93ff1.success", "Languages exported "),
        new("ja-JP", "ui.text.text48f93ff1.success", "言語をエクスポートしました "),
        new("zh-CN", "ui.text.text48f93ff1.success", "已导出语言 "),
        new("zh-HK", "ui.text.text48f93ff1.success", "已匯出語言 "),

        new("en-US", "ui.text.text4e433009.required", "User type cannot be empty"),
        new("ja-JP", "ui.text.text4e433009.required", "ユーザータイプは空にできません"),
        new("zh-CN", "ui.text.text4e433009.required", "用户类型不能为空"),
        new("zh-HK", "ui.text.text4e433009.required", "用戶類型不能為空"),

        new("en-US", "ui.text.text4e7af4.required", "Submitted data cannot be empty."),
        new("ja-JP", "ui.text.text4e7af4.required", "送信データは空にできません。"),
        new("zh-CN", "ui.text.text4e7af4.required", "提交的数据不能为空。"),
        new("zh-HK", "ui.text.text4e7af4.required", "提交的資料不能為空。"),

        new("en-US", "ui.text.text4f106a95.label", "Printer"),
        new("ja-JP", "ui.text.text4f106a95.label", "プリンター"),
        new("zh-CN", "ui.text.text4f106a95.label", "打印机"),
        new("zh-HK", "ui.text.text4f106a95.label", "印表機"),

        new("en-US", "ui.text.text4f256108.invalid", "Display name format is invalid"),
        new("ja-JP", "ui.text.text4f256108.invalid", "表示名の形式が正しくありません"),
        new("zh-CN", "ui.text.text4f256108.invalid", "显示名称格式不正确"),
        new("zh-HK", "ui.text.text4f256108.invalid", "顯示名稱格式不正確"),

        new("en-US", "ui.text.text4f4691fb.success", "Language query reset."),
        new("ja-JP", "ui.text.text4f4691fb.success", "言語検索をリセットしました。"),
        new("zh-CN", "ui.text.text4f4691fb.success", "已重置语言查询。"),
        new("zh-HK", "ui.text.text4f4691fb.success", "已重設語言查詢。"),

        new("en-US", "ui.text.text506c612f.error", "Failed to load translations:"),
        new("ja-JP", "ui.text.text506c612f.error", "翻訳の読み込みに失敗しました："),
        new("zh-CN", "ui.text.text506c612f.error", "加载翻译失败："),
        new("zh-HK", "ui.text.text506c612f.error", "載入翻譯失敗："),

        new("en-US", "ui.text.text533909db.label", "Translation keys found "),
        new("ja-JP", "ui.text.text533909db.label", "翻訳キーの検索結果 "),
        new("zh-CN", "ui.text.text533909db.label", "查询到翻译键 "),
        new("zh-HK", "ui.text.text533909db.label", "查詢到翻譯鍵 "),

        new("en-US", "ui.text.text53ff5ac5.success", "Language updated:"),
        new("ja-JP", "ui.text.text53ff5ac5.success", "言語を更新しました："),
        new("zh-CN", "ui.text.text53ff5ac5.success", "已更新语言："),
        new("zh-HK", "ui.text.text53ff5ac5.success", "已更新語言："),

        new("en-US", "ui.text.text551b8e75.success", "Translation keys loaded "),
        new("ja-JP", "ui.text.text551b8e75.success", "翻訳キーを読み込みました "),
        new("zh-CN", "ui.text.text551b8e75.success", "已加载翻译键 "),
        new("zh-HK", "ui.text.text551b8e75.success", "已載入翻譯鍵 "),

        new("en-US", "ui.text.text560fce3a.invalid", "Log file name contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.text560fce3a.invalid", "ログファイル名に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.text560fce3a.invalid", "日志文件名包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.text560fce3a.invalid", "日誌檔案名包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.text57b3447c.success", "Language import template downloaded."),
        new("ja-JP", "ui.text.text57b3447c.success", "言語インポートテンプレートをダウンロードしました。"),
        new("zh-CN", "ui.text.text57b3447c.success", "已下载语言导入模板。"),
        new("zh-HK", "ui.text.text57b3447c.success", "已下載語言匯入模板。"),

        new("en-US", "ui.text.text57e0096c.message", "Extension: 696\\r\\n"),
        new("ja-JP", "ui.text.text57e0096c.message", "内線：696\\r\\n"),
        new("zh-CN", "ui.text.text57e0096c.message", "内线：696\\r\\n"),
        new("zh-HK", "ui.text.text57e0096c.message", "內線：696\\r\\n"),

        new("en-US", "ui.text.text57fd50f8.label", "Close"),
        new("ja-JP", "ui.text.text57fd50f8.label", "閉じる"),
        new("zh-CN", "ui.text.text57fd50f8.label", "关闭"),
        new("zh-HK", "ui.text.text57fd50f8.label", "關閉"),

        new("en-US", "ui.text.text586fffde.message", "An asynchronous operation did not start correctly"),
        new("ja-JP", "ui.text.text586fffde.message", "非同期操作が正常に開始されませんでした"),
        new("zh-CN", "ui.text.text586fffde.message", "某个异步操作没有正常启动"),
        new("zh-HK", "ui.text.text586fffde.message", "某個異步操作沒有正常啟動"),

        new("en-US", "ui.text.text593b46be.success", "Translations exported"),
        new("ja-JP", "ui.text.text593b46be.success", "翻訳をエクスポートしました"),
        new("zh-CN", "ui.text.text593b46be.success", "翻译已导出"),
        new("zh-HK", "ui.text.text593b46be.success", "翻譯已匯出"),

        new("en-US", "ui.text.text5a4e07ed.required", "Serial number cannot be empty"),
        new("ja-JP", "ui.text.text5a4e07ed.required", "シリアル番号は空にできません"),
        new("zh-CN", "ui.text.text5a4e07ed.required", "序列号不能为空"),
        new("zh-HK", "ui.text.text5a4e07ed.required", "序列號不能為空"),

        new("en-US", "ui.text.text5ab01bd1.message", "Is empty. There are no files to process.\\r\\n"),
        new("ja-JP", "ui.text.text5ab01bd1.message", "が空のため、処理するファイルはありません。\\r\\n"),
        new("zh-CN", "ui.text.text5ab01bd1.message", "为空，没有文件需要处理。\\r\\n"),
        new("zh-HK", "ui.text.text5ab01bd1.message", "為空，沒有檔案需要處理。\\r\\n"),

        new("en-US", "ui.text.text5b259f2b.message", "Please have the responsible person in your department handle this promptly.\\r\\n"),
        new("ja-JP", "ui.text.text5b259f2b.message", "貴部門の担当者にて速やかにご対応ください。\\r\\n"),
        new("zh-CN", "ui.text.text5b259f2b.message", "请贵部门担当者及时处理为盼。\\r\\n"),
        new("zh-HK", "ui.text.text5b259f2b.message", "請貴部門擔當者及時處理為盼。\\r\\n"),

        new("en-US", "ui.text.text5ff0c92d.invalid", "Translation key format is invalid"),
        new("ja-JP", "ui.text.text5ff0c92d.invalid", "翻訳キーの形式が正しくありません"),
        new("zh-CN", "ui.text.text5ff0c92d.invalid", "翻译键格式不正确"),
        new("zh-HK", "ui.text.text5ff0c92d.invalid", "翻譯鍵格式不正確"),

        new("en-US", "ui.text.text60a86972.message", "Hello\\r\\n"),
        new("ja-JP", "ui.text.text60a86972.message", "こんにちは\\r\\n"),
        new("zh-CN", "ui.text.text60a86972.message", "您好\\r\\n"),
        new("zh-HK", "ui.text.text60a86972.message", "您好\\r\\n"),

        new("en-US", "ui.text.text60e3763b.invalid", "Translation value format is invalid"),
        new("ja-JP", "ui.text.text60e3763b.invalid", "翻訳値の形式が正しくありません"),
        new("zh-CN", "ui.text.text60e3763b.invalid", "翻译值格式不正确"),
        new("zh-HK", "ui.text.text60e3763b.invalid", "翻譯值格式不正確"),

        new("en-US", "ui.text.text617051d3.message", "Source log path contains illegal characters"),
        new("ja-JP", "ui.text.text617051d3.message", "ソースログパスに不正な文字が含まれています"),
        new("zh-CN", "ui.text.text617051d3.message", "源日志路径包含非法字符"),
        new("zh-HK", "ui.text.text617051d3.message", "源日誌路徑包含非法字元"),

        new("en-US", "ui.text.text63c39f0a.message", "Synchronized to the database.\\r\\n"),
        new("ja-JP", "ui.text.text63c39f0a.message", "データベースへ同期しました。\\r\\n"),
        new("zh-CN", "ui.text.text63c39f0a.message", "已同步至数据库。\\r\\n"),
        new("zh-HK", "ui.text.text63c39f0a.message", "已同步至資料庫。\\r\\n"),

        new("en-US", "ui.text.text64ffc1a.required", "Translation key cannot be empty"),
        new("ja-JP", "ui.text.text64ffc1a.required", "翻訳キーは空にできません"),
        new("zh-CN", "ui.text.text64ffc1a.required", "翻译键不能为空"),
        new("zh-HK", "ui.text.text64ffc1a.required", "翻譯鍵不能為空"),

        new("en-US", "ui.text.text661769a8.message", "Translation key already exists:"),
        new("ja-JP", "ui.text.text661769a8.message", "翻訳キーは既に存在します："),
        new("zh-CN", "ui.text.text661769a8.message", "翻译键已存在："),
        new("zh-HK", "ui.text.text661769a8.message", "翻譯鍵已存在："),

        new("en-US", "ui.text.text66391142.error", "Error details:\\r\\n"),
        new("ja-JP", "ui.text.text66391142.error", "エラー詳細：\\r\\n"),
        new("zh-CN", "ui.text.text66391142.error", "错误详情：\\r\\n"),
        new("zh-HK", "ui.text.text66391142.error", "錯誤詳情：\\r\\n"),

        new("en-US", "ui.text.text665a7912.success", "Translation query reset."),
        new("ja-JP", "ui.text.text665a7912.success", "翻訳検索をリセットしました。"),
        new("zh-CN", "ui.text.text665a7912.success", "已重置翻译查询。"),
        new("zh-HK", "ui.text.text665a7912.success", "已重設翻譯查詢。"),

        new("en-US", "ui.text.text699d4768.invalid", "Extra field contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.text699d4768.invalid", "拡張フィールドに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.text699d4768.invalid", "扩展字段包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.text699d4768.invalid", "擴展欄位包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.text69c16d53.message", "The file does not exist in the remote server directory:\\r\\n"),
        new("ja-JP", "ui.text.text69c16d53.message", "リモートサーバーのディレクトリにファイルが存在しません：\\r\\n"),
        new("zh-CN", "ui.text.text69c16d53.message", "远程服务器目录中不存在该文件：\\r\\n"),
        new("zh-HK", "ui.text.text69c16d53.message", "遠端伺服器目錄中不存在該檔案：\\r\\n"),

        new("en-US", "ui.text.text6a66a379.invalid", "Remark contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.text6a66a379.invalid", "備考に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.text6a66a379.invalid", "备注包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.text6a66a379.invalid", "備註包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.text6b3faf86.message", " has no sort order."),
        new("ja-JP", "ui.text.text6b3faf86.message", " に並び順がありません。"),
        new("zh-CN", "ui.text.text6b3faf86.message", " 没有排序号。"),
        new("zh-HK", "ui.text.text6b3faf86.message", " 沒有排序號。"),

        new("en-US", "ui.text.text6b54c66e.success", "Languages loaded "),
        new("ja-JP", "ui.text.text6b54c66e.success", "言語を読み込みました "),
        new("zh-CN", "ui.text.text6b54c66e.success", "已加载语言 "),
        new("zh-HK", "ui.text.text6b54c66e.success", "已載入語言 "),

        new("en-US", "ui.text.text6bd1cf9c.message", "Built-in languages cannot be deleted."),
        new("ja-JP", "ui.text.text6bd1cf9c.message", "組み込み言語は削除できません。"),
        new("zh-CN", "ui.text.text6bd1cf9c.message", "内置语言不能删除。"),
        new("zh-HK", "ui.text.text6bd1cf9c.message", "內置語言不能刪除。"),

        new("en-US", "ui.text.text6bf599d4.label", " min"),
        new("ja-JP", "ui.text.text6bf599d4.label", " 分"),
        new("zh-CN", "ui.text.text6bf599d4.label", " 分"),
        new("zh-HK", "ui.text.text6bf599d4.label", " 分"),

        new("en-US", "ui.text.text6c71659c.invalid", "Language code format is invalid"),
        new("ja-JP", "ui.text.text6c71659c.invalid", "言語コードの形式が正しくありません"),
        new("zh-CN", "ui.text.text6c71659c.invalid", "语言代码格式不正确"),
        new("zh-HK", "ui.text.text6c71659c.invalid", "語言代碼格式不正確"),

        new("en-US", "ui.text.text6c84c921.required", "Remote file name cannot be empty"),
        new("ja-JP", "ui.text.text6c84c921.required", "リモートファイル名は空にできません"),
        new("zh-CN", "ui.text.text6c84c921.required", "远程文件名不能为空"),
        new("zh-HK", "ui.text.text6c84c921.required", "遠端檔案名不能為空"),

        new("en-US", "ui.text.text6ef93bd3.required", "Operation type cannot be empty"),
        new("ja-JP", "ui.text.text6ef93bd3.required", "操作タイプは空にできません"),
        new("zh-CN", "ui.text.text6ef93bd3.required", "操作类型不能为空"),
        new("zh-HK", "ui.text.text6ef93bd3.required", "操作類型不能為空"),

        new("en-US", "ui.text.text6f1c1817.required", "Plant cannot be empty"),
        new("ja-JP", "ui.text.text6f1c1817.required", "工場は空にできません"),
        new("zh-CN", "ui.text.text6f1c1817.required", "工厂不能为空"),
        new("zh-HK", "ui.text.text6f1c1817.required", "工廠不能為空"),

        new("en-US", "ui.text.text6f5806e3.message", "This mailbox does not accept replies. Thank you for your understanding.\\r\\n"),
        new("ja-JP", "ui.text.text6f5806e3.message", "このメールボックスでは返信を受け付けていません。ご了承ください。\\r\\n"),
        new("zh-CN", "ui.text.text6f5806e3.message", "本邮箱不接收回复，敬请谅解。\\r\\n"),
        new("zh-HK", "ui.text.text6f5806e3.message", "本郵箱不接收回復，敬請諒解。\\r\\n"),

        new("en-US", "ui.text.text70dbdbca.message", "Validator is not configured:"),
        new("ja-JP", "ui.text.text70dbdbca.message", "バリデーターが設定されていません："),
        new("zh-CN", "ui.text.text70dbdbca.message", "未配置验证器："),
        new("zh-HK", "ui.text.text70dbdbca.message", "未設定驗證器："),

        new("en-US", "ui.text.text74fbdcef.invalid", "Source log path contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.text74fbdcef.invalid", "ソースログパスに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.text74fbdcef.invalid", "源日志路径包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.text74fbdcef.invalid", "源日誌路徑包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.text757b8b93.success", "Translation import template downloaded."),
        new("ja-JP", "ui.text.text757b8b93.success", "翻訳インポートテンプレートをダウンロードしました。"),
        new("zh-CN", "ui.text.text757b8b93.success", "已下载翻译导入模板。"),
        new("zh-HK", "ui.text.text757b8b93.success", "已下載翻譯匯入模板。"),

        new("en-US", "ui.text.text765af926.required", "Log level cannot be empty"),
        new("ja-JP", "ui.text.text765af926.required", "ログレベルは空にできません"),
        new("zh-CN", "ui.text.text765af926.required", "日志级别不能为空"),
        new("zh-HK", "ui.text.text765af926.required", "日誌級別不能為空"),

        new("en-US", "ui.text.text7795a30a.status", "Maintain languages first."),
        new("ja-JP", "ui.text.text7795a30a.status", "先に言語を登録してください。"),
        new("zh-CN", "ui.text.text7795a30a.status", "请先维护语言。"),
        new("zh-HK", "ui.text.text7795a30a.status", "請先維護語言。"),

        new("en-US", "ui.text.text7839e7a2.success", "Translation key added:"),
        new("ja-JP", "ui.text.text7839e7a2.success", "翻訳キーを追加しました："),
        new("zh-CN", "ui.text.text7839e7a2.success", "已新增翻译键："),
        new("zh-HK", "ui.text.text7839e7a2.success", "已新增翻譯鍵："),

        new("en-US", "ui.text.text78a5206d.invalid", "User code format is invalid"),
        new("ja-JP", "ui.text.text78a5206d.invalid", "ユーザーコードの形式が正しくありません"),
        new("zh-CN", "ui.text.text78a5206d.invalid", "用户编码格式不正确"),
        new("zh-HK", "ui.text.text78a5206d.invalid", "用戶編碼格式不正確"),

        new("en-US", "ui.text.text78c8e7f5.message", "Restored to a normal table."),
        new("ja-JP", "ui.text.text78c8e7f5.message", "通常の表に戻しました。"),
        new("zh-CN", "ui.text.text78c8e7f5.message", "已恢复为普通表。"),
        new("zh-HK", "ui.text.text78c8e7f5.message", "已恢復為普通表。"),

        new("en-US", "ui.text.text791f753c.message", "Transposed to translation-key rows and language columns "),
        new("ja-JP", "ui.text.text791f753c.message", "翻訳キー行と言語列に転置しました "),
        new("zh-CN", "ui.text.text791f753c.message", "已转置为翻译键行，语言列 "),
        new("zh-HK", "ui.text.text791f753c.message", "已轉置為翻譯鍵行，語言列 "),

        new("en-US", "ui.text.text792663c2.message", "This message was sent automatically by the database system.\\r\\n\\n"),
        new("ja-JP", "ui.text.text792663c2.message", "このメッセージはデータベースシステムから自動で送信されています。\\r\\n\\n"),
        new("zh-CN", "ui.text.text792663c2.message", "本消息由数据库系统自动发送。\\r\\n\\n"),
        new("zh-HK", "ui.text.text792663c2.message", "本消息由資料庫系統自動發送。\\r\\n\\n"),

        new("en-US", "ui.text.text7b2ef9af.error", "FTP connection failed. This task exited without download or upload.\\r\\n"),
        new("ja-JP", "ui.text.text7b2ef9af.error", "FTP 接続に失敗したため、今回のタスクは終了し、ダウンロードとアップロードは行いませんでした。\\r\\n"),
        new("zh-CN", "ui.text.text7b2ef9af.error", "FTP 连接失败，本次任务已退出，未进行下载上传。\\r\\n"),
        new("zh-HK", "ui.text.text7b2ef9af.error", "FTP 連線失敗，本次任務已退出，未進行下載上傳。\\r\\n"),

        new("en-US", "ui.text.text7c27e244.invalid", "Import file header is incorrect."),
        new("ja-JP", "ui.text.text7c27e244.invalid", "インポートファイルのヘッダーが正しくありません。"),
        new("zh-CN", "ui.text.text7c27e244.invalid", "导入文件表头不正确。"),
        new("zh-HK", "ui.text.text7c27e244.invalid", "匯入檔案表頭不正確。"),

        new("en-US", "ui.text.text8e9c5ac.error", "Failed to load languages:"),
        new("ja-JP", "ui.text.text8e9c5ac.error", "言語の読み込みに失敗しました："),
        new("zh-CN", "ui.text.text8e9c5ac.error", "加载语言失败："),
        new("zh-HK", "ui.text.text8e9c5ac.error", "載入語言失敗："),

        new("en-US", "ui.text.text93384dcb.message", "If you have questions, please contact us.\\r\\n"),
        new("ja-JP", "ui.text.text93384dcb.message", "ご不明な点はお問い合わせください。\\r\\n"),
        new("zh-CN", "ui.text.text93384dcb.message", "如有疑问，请联系。\\r\\n"),
        new("zh-HK", "ui.text.text93384dcb.message", "如有疑問，請聯系。\\r\\n"),

        new("en-US", "ui.text.text99e7828.error", "Failed to load system menus"),
        new("ja-JP", "ui.text.text99e7828.error", "システムメニューの読み込みに失敗しました"),
        new("zh-CN", "ui.text.text99e7828.error", "系统菜单加载失败"),
        new("zh-HK", "ui.text.text99e7828.error", "系統選單載入失敗"),

        new("en-US", "ui.text.text9e62d7e.error", "Failed to write seed data at startup."),
        new("ja-JP", "ui.text.text9e62d7e.error", "起動時のシード書き込みに失敗しました。"),
        new("zh-CN", "ui.text.text9e62d7e.error", "启动写入种子失败。"),
        new("zh-HK", "ui.text.text9e62d7e.error", "啟動寫入種子失敗。"),

        new("en-US", "ui.text.textaa127e31.message", "This email was sent automatically by the system.\\r\\n"),
        new("ja-JP", "ui.text.textaa127e31.message", "このメールはシステムから自動送信されています。\\r\\n"),
        new("zh-CN", "ui.text.textaa127e31.message", "本邮件由系统自动发送。\\r\\n"),
        new("zh-HK", "ui.text.textaa127e31.message", "本郵件由系統自動發送。\\r\\n"),

        new("en-US", "ui.text.textaa5474a.invalid", "Created by contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.textaa5474a.invalid", "作成者に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.textaa5474a.invalid", "新建人包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.textaa5474a.invalid", "新建人包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.textac812b1.required", "Material code cannot be empty"),
        new("ja-JP", "ui.text.textac812b1.required", "品目コードは空にできません"),
        new("zh-CN", "ui.text.textac812b1.required", "物料编码不能为空"),
        new("zh-HK", "ui.text.textac812b1.required", "物料編碼不能為空"),

        new("en-US", "ui.text.textadf45f35.fragment", " ms.\\r\\n"),
        new("ja-JP", "ui.text.textadf45f35.fragment", " ミリ秒。\\r\\n"),
        new("zh-CN", "ui.text.textadf45f35.fragment", " 毫秒。\\r\\n"),
        new("zh-HK", "ui.text.textadf45f35.fragment", " 毫秒。\\r\\n"),

        new("en-US", "ui.text.textb174b1a.success", "Translations exported "),
        new("ja-JP", "ui.text.textb174b1a.success", "翻訳をエクスポートしました "),
        new("zh-CN", "ui.text.textb174b1a.success", "已导出翻译 "),
        new("zh-HK", "ui.text.textb174b1a.success", "已匯出翻譯 "),

        new("en-US", "ui.text.textb470f35.label", "Translations refreshed"),
        new("ja-JP", "ui.text.textb470f35.label", "翻訳を更新しました"),
        new("zh-CN", "ui.text.textb470f35.label", "翻译已刷新"),
        new("zh-HK", "ui.text.textb470f35.label", "翻譯已重新整理"),

        new("en-US", "ui.text.textdaa06160.message", "Current remote list:\\r\\n"),
        new("ja-JP", "ui.text.textdaa06160.message", "現在のリモート一覧：\\r\\n"),
        new("zh-CN", "ui.text.textdaa06160.message", "当前远程清单：\\r\\n"),
        new("zh-HK", "ui.text.textdaa06160.message", "目前遠端清單：\\r\\n"),

        new("en-US", "ui.text.textf3707aab.message", "This email was sent automatically by the system. Please do not reply directly.\\r\\n"),
        new("ja-JP", "ui.text.textf3707aab.message", "このメールはシステムから自動送信されています。直接返信しないでください。\\r\\n"),
        new("zh-CN", "ui.text.textf3707aab.message", "此邮件由系统自动发送，请勿直接回复。\\r\\n"),
        new("zh-HK", "ui.text.textf3707aab.message", "此郵件由系統自動發送，請勿直接回復。\\r\\n"),

        new("en-US", "ui.text.textf62c2a9.invalid", "Language name format is invalid"),
        new("ja-JP", "ui.text.textf62c2a9.invalid", "言語名の形式が正しくありません"),
        new("zh-CN", "ui.text.textf62c2a9.invalid", "语言名称格式不正确"),
        new("zh-HK", "ui.text.textf62c2a9.invalid", "語言名稱格式不正確"),

        new("en-US", "ui.text.textfc747244.error", "File processing failed:\\r\\n"),
        new("ja-JP", "ui.text.textfc747244.error", "ファイル処理に失敗しました：\\r\\n"),
        new("zh-CN", "ui.text.textfc747244.error", "文件处理失败：\\r\\n"),
        new("zh-HK", "ui.text.textfc747244.error", "檔案處理失敗：\\r\\n"),

        new("en-US", "ui.text.textffb9dc45.message", "The following tables\\r\\n"),
        new("ja-JP", "ui.text.textffb9dc45.message", "以下のデータ表\\r\\n"),
        new("zh-CN", "ui.text.textffb9dc45.message", "以下数据表\\r\\n"),
        new("zh-HK", "ui.text.textffb9dc45.message", "以下資料表\\r\\n"),

        new("en-US", "ui.text.thecallstackwasexhaustedandtheoperationwf1e630.message", "The call stack was exhausted and the operation was aborted. Please reduce the amount of data and try again."),
        new("ja-JP", "ui.text.thecallstackwasexhaustedandtheoperationwf1e630.message", "呼び出しスタックが枯渇したため、操作が中止されました。データ量を減らして再度お試しください。"),
        new("zh-CN", "ui.text.thecallstackwasexhaustedandtheoperationwf1e630.message", "调用堆栈耗尽，操作已中止。请减少数据量后重试。"),
        new("zh-HK", "ui.text.thecallstackwasexhaustedandtheoperationwf1e630.message", "調用堆棧耗盡，操作已中止。請減少資料量後重試。"),

        new("en-US", "ui.text.thecharactercodelengthcannotexceed.message", "The character code length cannot exceed 20."),
        new("ja-JP", "ui.text.thecharactercodelengthcannotexceed.message", "ロールコードの長さは20文字を超えてはなりません。"),
        new("zh-CN", "ui.text.thecharactercodelengthcannotexceed.message", "角色编码长度不能超过 20。"),
        new("zh-HK", "ui.text.thecharactercodelengthcannotexceed.message", "角色編碼長度不能超過 20。"),

        new("en-US", "ui.text.thecharacterdoesntexist.message", "The character doesn't exist."),
        new("ja-JP", "ui.text.thecharacterdoesntexist.message", "ロールが存在しません。"),
        new("zh-CN", "ui.text.thecharacterdoesntexist.message", "角色不存在。"),
        new("zh-HK", "ui.text.thecharacterdoesntexist.message", "角色不存在。"),

        new("en-US", "ui.text.thecompressionsuccessnotificationemailisd94b01.success", "The compression success notification email is skipped: /Root/Upload of MesAccdbMail.xml is not fully configured"),
        new("ja-JP", "ui.text.thecompressionsuccessnotificationemailisd94b01.success", "圧縮成功通知メールをスキップ：MesAccdbMail.xmlの/Root/Uploadが完全に構成されていません"),
        new("zh-CN", "ui.text.thecompressionsuccessnotificationemailisd94b01.success", "压缩成功通知邮件跳过：MesAccdbMail.xml 的 /Root/Upload 未配置完整"),
        new("zh-HK", "ui.text.thecompressionsuccessnotificationemailisd94b01.success", "壓縮成功通知郵件跳過：MesAccdbMail.xml 的 /Root/Upload 未設定完整"),

        new("en-US", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "The currently logged in user cannot be deleted."),
        new("ja-JP", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "現在ログインしているユーザーは削除できません。"),
        new("zh-CN", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "不能删除当前登录用户。"),
        new("zh-HK", "ui.text.thecurrentlyloggedinusercannotbedeleted.message", "不能刪除目前登入用戶。"),

        new("en-US", "ui.text.thecurrentprogramisbitandthismachineonly25b6b1.message", "The current program is 32-bit, and this machine only registers 64-bit Microsoft.ACE.OLEDB ({ace64}), and the number of bits does not match. Please install 32-bit Access/ACE, or use a 64-bit program instead."),
        new("ja-JP", "ui.text.thecurrentprogramisbitandthismachineonly25b6b1.message", "現在のプログラムは 32 ビットですが、本機では 64 ビットの Microsoft.ACE.OLEDB ({ace64}) しか登録されておらず、ビット数が一致しません。 32 ビット Access/ACE をインストールするか、代わりに 64 ビット プログラムを使用してください。"),
        new("zh-CN", "ui.text.thecurrentprogramisbitandthismachineonly25b6b1.message", "当前程序是 32 位，本机只注册了 64 位 Microsoft.ACE.OLEDB（{ace64}），位数不匹配。请安装 32 位 Access/ACE，或改用 64 位程序。"),
        new("zh-HK", "ui.text.thecurrentprogramisbitandthismachineonly25b6b1.message", "目前程式是 32 位，本機只註冊了 64 位 Microsoft.ACE.OLEDB（{ace64}），位數不匹配。請安裝 32 位 Access/ACE，或改用 64 位程式。"),

        new("en-US", "ui.text.thecurrentprogramisbitandthismachineonlyc9149b.message", "The current program is 64-bit, and this machine only registers 32-bit Microsoft.ACE.OLEDB ({ace32}), and the number of bits does not match. Please install 64-bit Access/ACE, or use a 32-bit program instead."),
        new("ja-JP", "ui.text.thecurrentprogramisbitandthismachineonlyc9149b.message", "現在のプログラムは 64 ビットですが、本機では 32 ビットの Microsoft.ACE.OLEDB ({ace32}) しか登録されておらず、ビット数が一致しません。 64 ビット Access/ACE をインストールするか、代わりに 32 ビット プログラムを使用してください。"),
        new("zh-CN", "ui.text.thecurrentprogramisbitandthismachineonlyc9149b.message", "当前程序是 64 位，本机只注册了 32 位 Microsoft.ACE.OLEDB（{ace32}），位数不匹配。请安装 64 位 Access/ACE，或改用 32 位程序。"),
        new("zh-HK", "ui.text.thecurrentprogramisbitandthismachineonlyc9149b.message", "目前程式是 64 位，本機只註冊了 32 位 Microsoft.ACE.OLEDB（{ace32}），位數不匹配。請安裝 64 位 Access/ACE，或改用 32 位程式。"),

        new("en-US", "ui.text.thecurrentuserdoesnothavepermission.message", "The current user does not have permission:"),
        new("ja-JP", "ui.text.thecurrentuserdoesnothavepermission.message", "現在のユーザーには権限がありません:"),
        new("zh-CN", "ui.text.thecurrentuserdoesnothavepermission.message", "当前用户没有权限："),
        new("zh-HK", "ui.text.thecurrentuserdoesnothavepermission.message", "目前用戶沒有權限："),

        new("en-US", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "The database connection string cannot be empty."),
        new("ja-JP", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "データベース接続文字列は空にできません。"),
        new("zh-CN", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "数据库连接字符串不能为空。"),
        new("zh-HK", "ui.text.thedatabaseconnectionstringcannotbeempty.required", "資料庫連線字元串不能為空。"),

        new("en-US", "ui.text.thedatabaseconnectionstringpasswordmustb53c618.error", "The database connection string Password must be Windows DPAPI (CurrentUser) Base64 cipher text. Decryption failed for the current user:"),
        new("ja-JP", "ui.text.thedatabaseconnectionstringpasswordmustb53c618.error", "データベース接続文字列のパスワードは、Windows DPAPI（CurrentUser）Base64暗号文である必要があります。現在のユーザーの復号化に失敗しました："),
        new("zh-CN", "ui.text.thedatabaseconnectionstringpasswordmustb53c618.error", "数据库连接串 Password 必须是 Windows DPAPI（CurrentUser）Base64 密文，当前用户解密失败："),
        new("zh-HK", "ui.text.thedatabaseconnectionstringpasswordmustb53c618.error", "資料庫連線串 Password 必須是 Windows DPAPI（CurrentUser）Base64 密文，目前用戶解密失敗："),

        new("en-US", "ui.text.thedateandtimeofataskmustbelaterthanthec0fdbf2.message", "The date and time of a task must be later than the current time."),
        new("ja-JP", "ui.text.thedateandtimeofataskmustbelaterthanthec0fdbf2.message", "1回限りのタスクの日時は、現在時刻より後でなければなりません。"),
        new("zh-CN", "ui.text.thedateandtimeofataskmustbelaterthanthec0fdbf2.message", "一次任务的日期时间必须晚于当前时间。"),
        new("zh-HK", "ui.text.thedateandtimeofataskmustbelaterthanthec0fdbf2.message", "一次任務的日期時間必須晚於目前時間。"),

        new("en-US", "ui.text.thefilewanteddoesnotexistandwillnotbepro148a93.message", "The file {wanted} does not exist and will not be processed this time. remote list=[{inventory}]"),
        new("ja-JP", "ui.text.thefilewanteddoesnotexistandwillnotbepro148a93.message", "ファイル{wanted}が存在しないため、今回は処理されません。リモートリスト=[{inventory}]"),
        new("zh-CN", "ui.text.thefilewanteddoesnotexistandwillnotbepro148a93.message", "文件 {wanted} 不存在，本次不处理。远程清单=[{inventory}]"),
        new("zh-HK", "ui.text.thefilewanteddoesnotexistandwillnotbepro148a93.message", "檔案 {wanted} 不存在，本次不處理。遠端清單=[{inventory}]"),

        new("en-US", "ui.text.thefilewanteddoesnotexistandwillnotbepro2ac872.message", "The file {wanted} does not exist and will not be processed this time."),
        new("ja-JP", "ui.text.thefilewanteddoesnotexistandwillnotbepro2ac872.message", "ファイル{wanted}が存在しないため、今回は処理されません。"),
        new("zh-CN", "ui.text.thefilewanteddoesnotexistandwillnotbepro2ac872.message", "文件 {wanted} 不存在，本次不处理。"),
        new("zh-HK", "ui.text.thefilewanteddoesnotexistandwillnotbepro2ac872.message", "檔案 {wanted} 不存在，本次不處理。"),

        new("en-US", "ui.text.theftpconnectionfailedanerrormessagewassa8c48b.error", "The FTP connection failed, an error message was sent and the user exited."),
        new("ja-JP", "ui.text.theftpconnectionfailedanerrormessagewassa8c48b.error", "FTP 接続失敗。エラーメールを送信して終了しました。"),
        new("zh-CN", "ui.text.theftpconnectionfailedanerrormessagewassa8c48b.error", "FTP 连接失败，已发邮件报错并退出。"),
        new("zh-HK", "ui.text.theftpconnectionfailedanerrormessagewassa8c48b.error", "FTP 連線失敗，已發郵件報錯並退出。"),

        new("en-US", "ui.text.theftpportisinvalid.invalid", "The FTP port is invalid."),
        new("ja-JP", "ui.text.theftpportisinvalid.invalid", "FTP ポートが無効です。"),
        new("zh-CN", "ui.text.theftpportisinvalid.invalid", "FTP 端口无效。"),
        new("zh-HK", "ui.text.theftpportisinvalid.invalid", "FTP 端口無效。"),

        new("en-US", "ui.text.theftpremotedirectorycannotbeempty.required", "The FTP remote directory cannot be empty."),
        new("ja-JP", "ui.text.theftpremotedirectorycannotbeempty.required", "FTP リモートディレクトリは空にできません。"),
        new("zh-CN", "ui.text.theftpremotedirectorycannotbeempty.required", "FTP 远程目录不能为空。"),
        new("zh-HK", "ui.text.theftpremotedirectorycannotbeempty.required", "FTP 遠端目錄不能為空。"),

        new("en-US", "ui.text.theimportfiledoesnotexist.message", "The import file does not exist."),
        new("ja-JP", "ui.text.theimportfiledoesnotexist.message", "インポートファイルが存在しません。"),
        new("zh-CN", "ui.text.theimportfiledoesnotexist.message", "导入文件不存在。"),
        new("zh-HK", "ui.text.theimportfiledoesnotexist.message", "匯入檔案不存在。"),

        new("en-US", "ui.text.theimportfilehasnodata.message", "The import file has no data."),
        new("ja-JP", "ui.text.theimportfilehasnodata.message", "インポート ファイルにはデータがありません。"),
        new("zh-CN", "ui.text.theimportfilehasnodata.message", "导入文件没有数据。"),
        new("zh-HK", "ui.text.theimportfilehasnodata.message", "匯入檔案沒有資料。"),

        new("en-US", "ui.text.theme.hint", "Theme"),
        new("ja-JP", "ui.text.theme.hint", "テーマ"),
        new("zh-CN", "ui.text.theme.hint", "主题"),
        new("zh-HK", "ui.text.theme.hint", "主題"),

        new("en-US", "ui.text.themebright.message", "Theme: bright"),
        new("ja-JP", "ui.text.themebright.message", "テーマ：明るい"),
        new("zh-CN", "ui.text.themebright.message", "主题：明亮"),
        new("zh-HK", "ui.text.themebright.message", "主題：明亮"),

        new("en-US", "ui.text.themedark.message", "Theme: Dark"),
        new("ja-JP", "ui.text.themedark.message", "テーマ：ダーク"),
        new("zh-CN", "ui.text.themedark.message", "主题：暗黑"),
        new("zh-HK", "ui.text.themedark.message", "主題：暗黑"),

        new("en-US", "ui.text.themeloaded.success", "Theme loaded"),
        new("ja-JP", "ui.text.themeloaded.success", "テーマの読み込みが完了しました"),
        new("zh-CN", "ui.text.themeloaded.success", "主题加载完成"),
        new("zh-HK", "ui.text.themeloaded.success", "主題載入完成"),

        new("en-US", "ui.text.thenotificationemailfornewchangeswasnots9e7efa.message", "Engineering change notification email was not sent: SMTP is not configured."),
        new("ja-JP", "ui.text.thenotificationemailfornewchangeswasnots9e7efa.message", "設計変更の追加通知メールが送信されませんでした：SMTPが設定されていません。"),
        new("zh-CN", "ui.text.thenotificationemailfornewchangeswasnots9e7efa.message", "设变新增通知邮件未发送：未配置 SMTP。"),
        new("zh-HK", "ui.text.thenotificationemailfornewchangeswasnots9e7efa.message", "設變新增通知郵件未發送：未設定 SMTP。"),

        new("en-US", "ui.text.thenumberoffilenamecolumnsistablecolumns8f2991.message", "The number of {fileName} columns is {table.Columns.Count} and the target table requires {expected} columns. Actual column: {names}"),
        new("ja-JP", "ui.text.thenumberoffilenamecolumnsistablecolumns8f2991.message", "{fileName} 列の数は {table.Columns.Count} で、ターゲット テーブルには {expected} 列が必要です。実際の列: {names}"),
        new("zh-CN", "ui.text.thenumberoffilenamecolumnsistablecolumns8f2991.message", "{fileName} 列数为 {table.Columns.Count}，目标表需要 {expected} 列。实际列：{names}"),
        new("zh-HK", "ui.text.thenumberoffilenamecolumnsistablecolumns8f2991.message", "{fileName} 列數為 {table.Columns.Count}，目標表需要 {expected} 列。實際列：{names}"),

        new("en-US", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "The number of imported header columns is insufficient."),
        new("ja-JP", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "インポートされたヘッダー列の数が不十分です。"),
        new("zh-CN", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "导入表头列数不足。"),
        new("zh-HK", "ui.text.thenumberofimportedheadercolumnsisinsufficient.message", "匯入表頭列數不足。"),

        new("en-US", "ui.text.thepermissioncodemustbealllowercaseandhad54835.message", "The permission code must be all lowercase and have at least three paragraphs, such as mesaccdb:system:list or mesaccdb:schedule:run."),
        new("ja-JP", "ui.text.thepermissioncodemustbealllowercaseandhad54835.message", "権限コードはすべて小文字で、少なくとも3つのセクションで構成されている必要があります。例：mesaccdb:system:listまたはmesaccdb:schedule:run。"),
        new("zh-CN", "ui.text.thepermissioncodemustbealllowercaseandhad54835.message", "权限编码必须全部小写且最少三段，例如 mesaccdb:system:list 或 mesaccdb:schedule:run。"),
        new("zh-HK", "ui.text.thepermissioncodemustbealllowercaseandhad54835.message", "權限編碼必須全部小寫且最少三段，例如 mesaccdb:system:list 或 mesaccdb:schedule:run。"),

        new("en-US", "ui.text.theprocessingfailurenotificationemailiss977a58.error", "The processing failure notification email is skipped: /Root/Upload of MesAccdbMail.xml is not fully configured"),
        new("ja-JP", "ui.text.theprocessingfailurenotificationemailiss977a58.error", "処理失敗通知メールはスキップされます: MesAccdbMail.xml の /Root/Upload が完全に構成されていません"),
        new("zh-CN", "ui.text.theprocessingfailurenotificationemailiss977a58.error", "处理失败通知邮件跳过：MesAccdbMail.xml 的 /Root/Upload 未配置完整"),
        new("zh-HK", "ui.text.theprocessingfailurenotificationemailiss977a58.error", "處理失敗通知郵件跳過：MesAccdbMail.xml 的 /Root/Upload 未設定完整"),

        new("en-US", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "There are no exportable records for the current page."),
        new("ja-JP", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "現在のページにはエクスポート可能なレコードがありません。"),
        new("zh-CN", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "当前页没有可导出的记录。"),
        new("zh-HK", "ui.text.therearenoexportablerecordsforthecurrentpage.message", "目前頁沒有可匯出的記錄。"),

        new("en-US", "ui.text.therearenoworksheetsavailableinexcel.message", "There are no worksheets available in Excel to import."),
        new("ja-JP", "ui.text.therearenoworksheetsavailableinexcel.message", "Excel にインポート可能なシートがありません。"),
        new("zh-CN", "ui.text.therearenoworksheetsavailableinexcel.message", "Excel 中没有可导入的工作表。"),
        new("zh-HK", "ui.text.therearenoworksheetsavailableinexcel.message", "Excel 中沒有可匯入的工作表。"),

        new("en-US", "ui.text.thereisalreadyadownloadanduploadbeingexef90e4d.message", "There is already a download and upload being executed, skip this time."),
        new("ja-JP", "ui.text.thereisalreadyadownloadanduploadbeingexef90e4d.message", "ダウンロードとアップロードが既に実行中です。今回はスキップします"),
        new("zh-CN", "ui.text.thereisalreadyadownloadanduploadbeingexef90e4d.message", "已有下载上传在执行，跳过本次"),
        new("zh-HK", "ui.text.thereisalreadyadownloadanduploadbeingexef90e4d.message", "已有下載上傳在執行，跳過本次"),

        new("en-US", "ui.text.thereisalreadyadownloadanduploadinprogre17e7e5.message", "There is already a download and upload in progress, so this compression will be skipped."),
        new("ja-JP", "ui.text.thereisalreadyadownloadanduploadinprogre17e7e5.message", "ダウンロードとアップロードが既に実行されているため、今回の圧縮はスキップされます。"),
        new("zh-CN", "ui.text.thereisalreadyadownloadanduploadinprogre17e7e5.message", "已有下载上传在执行，跳过本次压缩。"),
        new("zh-HK", "ui.text.thereisalreadyadownloadanduploadinprogre17e7e5.message", "已有下載上傳在執行，跳過本次壓縮。"),

        new("en-US", "ui.text.thereisalreadyadownloaduploadorcompressi9008aa.message", "There is already a download, upload or compression being executed, this time is delayed."),
        new("ja-JP", "ui.text.thereisalreadyadownloaduploadorcompressi9008aa.message", "ダウンロード、アップロード、または圧縮が既に実行中です。今回のスケジュールは延期されます。"),
        new("zh-CN", "ui.text.thereisalreadyadownloaduploadorcompressi9008aa.message", "已有下载上传或压缩在执行，本次定时延后 "),
        new("zh-HK", "ui.text.thereisalreadyadownloaduploadorcompressi9008aa.message", "已有下載上傳或壓縮在執行，本次定時延後 "),

        new("en-US", "ui.text.thereisalreadydownloadanduploadinprogres658e6f.message", "There is already download and upload in progress, skip this time."),
        new("ja-JP", "ui.text.thereisalreadydownloadanduploadinprogres658e6f.message", "ダウンロードとアップロードが既に実行されているため、今回はスキップします。"),
        new("zh-CN", "ui.text.thereisalreadydownloadanduploadinprogres658e6f.message", "已有下载上传在执行，跳过本次。"),
        new("zh-HK", "ui.text.thereisalreadydownloadanduploadinprogres658e6f.message", "已有下載上傳在執行，跳過本次。"),

        new("en-US", "ui.text.thesavedscheduledtaskmesaccdbtaskxmlwasnd7809e.message", "The saved scheduled task MesAccdbTask.xml was not found, and this scheduled task was skipped."),
        new("ja-JP", "ui.text.thesavedscheduledtaskmesaccdbtaskxmlwasnd7809e.message", "保存済みのスケジュールタスクMesAccdbTask.xmlが見つかりません。今回のスケジュールをスキップします。"),
        new("zh-CN", "ui.text.thesavedscheduledtaskmesaccdbtaskxmlwasnd7809e.message", "未找到已保存的定时任务 MesAccdbTask.xml，跳过本次定时。"),
        new("zh-HK", "ui.text.thesavedscheduledtaskmesaccdbtaskxmlwasnd7809e.message", "未找到已儲存的定時任務 MesAccdbTask.xml，跳過本次定時。"),

        new("en-US", "ui.text.thescheduledstartfailedandthescheduleddo78ceb4.error", "The scheduled start failed, and the scheduled download and upload was not started."),
        new("ja-JP", "ui.text.thescheduledstartfailedandthescheduleddo78ceb4.error", "スケジュールされた開始に失敗し、スケジュールされたダウンロードとアップロードは開始されませんでした。"),
        new("zh-CN", "ui.text.thescheduledstartfailedandthescheduleddo78ceb4.error", "定时启动失败，未启动定时下载上传。"),
        new("zh-HK", "ui.text.thescheduledstartfailedandthescheduleddo78ceb4.error", "定時啟動失敗，未啟動定時下載上傳。"),

        new("en-US", "ui.text.thescheduledtaskhasbeenactionfilefilemod144b4a.message", "The scheduled task has been {Action} File={File} Mode={Mode} Date={Date} Time={Time} WeekDays={WeekDays} MonthDay={MonthDay}"),
        new("ja-JP", "ui.text.thescheduledtaskhasbeenactionfilefilemod144b4a.message", "スケジュールされたタスクは {Action} ファイル={File} モード={Mode} 日付={Date} 時刻={Time} WeekDays={WeekDays} MonthDay={MonthDay} です。"),
        new("zh-CN", "ui.text.thescheduledtaskhasbeenactionfilefilemod144b4a.message", "定时任务已{Action} File={File} Mode={Mode} Date={Date} Time={Time} WeekDays={WeekDays} MonthDay={MonthDay}"),
        new("zh-HK", "ui.text.thescheduledtaskhasbeenactionfilefilemod144b4a.message", "定時任務已{Action} File={File} Mode={Mode} Date={Date} Time={Time} WeekDays={WeekDays} MonthDay={MonthDay}"),

        new("en-US", "ui.text.thestarttimetaskstartatyyyymmddhhmmsshas28e4e0.message", "The start time {task.StartAt:yyyy-MM-dd HH:mm:ss} has not yet arrived, skip this timing."),
        new("ja-JP", "ui.text.thestarttimetaskstartatyyyymmddhhmmsshas28e4e0.message", "開始時間{task.StartAt:yyyy-MM-dd HH:mm:ss}になっていないため、今回のタイマーはスキップされます。"),
        new("zh-CN", "ui.text.thestarttimetaskstartatyyyymmddhhmmsshas28e4e0.message", "未到开始时间 {task.StartAt:yyyy-MM-dd HH:mm:ss}，跳过本次定时。"),
        new("zh-HK", "ui.text.thestarttimetaskstartatyyyymmddhhmmsshas28e4e0.message", "未到開始時間 {task.StartAt:yyyy-MM-dd HH:mm:ss}，跳過本次定時。"),

        new("en-US", "ui.text.thestatusbarcopyexceedsmaxwordsthecallerd7012f.message", "The status bar copy exceeds {Max} words (the caller should give short copy directly). Original text: {Status}"),
        new("ja-JP", "ui.text.thestatusbarcopyexceedsmaxwordsthecallerd7012f.message", "ステータスバーのテキストが{Max}文字を超えています（呼び出し側は短いテキストを直接提供する必要があります）。原文：{Status}"),
        new("zh-CN", "ui.text.thestatusbarcopyexceedsmaxwordsthecallerd7012f.message", "状态栏文案超过 {Max} 字（调用方应直接给出短文案）。原文：{Status}"),
        new("zh-HK", "ui.text.thestatusbarcopyexceedsmaxwordsthecallerd7012f.message", "狀態欄文案超過 {Max} 字（調用方應直接給出短文案）。原文：{Status}"),

        new("en-US", "ui.text.thesuperuserrolecannotbedeactivated.message", "The superuser role cannot be deactivated."),
        new("ja-JP", "ui.text.thesuperuserrolecannotbedeactivated.message", "スーパーユーザーの役割を非アクティブ化することはできません。"),
        new("zh-CN", "ui.text.thesuperuserrolecannotbedeactivated.message", "超级角色用户不能停用。"),
        new("zh-HK", "ui.text.thesuperuserrolecannotbedeactivated.message", "超級角色用戶不能停用。"),

        new("en-US", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "The system user cannot be identified and cannot log in."),
        new("ja-JP", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "システムユーザーを認識できないため、ログインできません。"),
        new("zh-CN", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "无法识别系统用户，不能登录。"),
        new("zh-HK", "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message", "無法識別系統用戶，不能登入。"),

        new("en-US", "ui.text.thetranslationtablefailedtoloadandthisse9ee246.error", "The translation table failed to load, and this session fell back to the caller's original text."),
        new("ja-JP", "ui.text.thetranslationtablefailedtoloadandthisse9ee246.error", "変換テーブルのロードに失敗したため、このセッションは呼び出し元の元のテキストに戻りました。"),
        new("zh-CN", "ui.text.thetranslationtablefailedtoloadandthisse9ee246.error", "翻译表加载失败，本次会话回退调用方原文"),
        new("zh-HK", "ui.text.thetranslationtablefailedtoloadandthisse9ee246.error", "翻譯表載入失敗，本次會話回退調用方原文"),

        new("en-US", "ui.text.theusershallbeartheconsequencescausedbyi8c1c86.message", "4. The user shall bear the consequences caused by improper use, unauthorized modification or unauthorized deployment."),
        new("ja-JP", "ui.text.theusershallbeartheconsequencescausedbyi8c1c86.message", "4. ユーザーは、不適切な使用、不正な改造、または不正な展開によって引き起こされる結果を負担するものとします。"),
        new("zh-CN", "ui.text.theusershallbeartheconsequencescausedbyi8c1c86.message", "4. 因不当使用、擅自改动或越权部署造成的后果，由使用者自行承担。"),
        new("zh-HK", "ui.text.theusershallbeartheconsequencescausedbyi8c1c86.message", "4. 因不當使用、擅自改動或越權部署造成的後果，由使用者自行承擔。"),

        new("en-US", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "The user type must be Super User, Guest User, or End User."),
        new("ja-JP", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "ユーザータイプは、スーパーユーザー、ゲストユーザー、またはエンドユーザーである必要があります。"),
        new("zh-CN", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "用户类型必须是超级用户、来宾用户或终端用户。"),
        new("zh-HK", "ui.text.theusertypemustbesuperuserguestuserorenduser.message", "用戶類型必須是超級用戶、來賓用戶或終端用戶。"),

        new("en-US", "ui.text.thisconnectionftp.message", "FTP for this connection ("),
        new("ja-JP", "ui.text.thisconnectionftp.message", "今回の接続 FTP（"),
        new("zh-CN", "ui.text.thisconnectionftp.message", "本次连接FTP（"),
        new("zh-HK", "ui.text.thisconnectionftp.message", "本次連線FTP（"),

        new("en-US", "ui.text.thissoftwareisproprietarysoftwareandthecf7c203.message", "1. This software is proprietary software and the copyright belongs to the developer."),
        new("ja-JP", "ui.text.thissoftwareisproprietarysoftwareandthecf7c203.message", "1. このソフトウェアは独自のソフトウェアであり、著作権は開発者に属します。"),
        new("zh-CN", "ui.text.thissoftwareisproprietarysoftwareandthecf7c203.message", "1. 本软件为专有软件，著作权归开发者所有。"),
        new("zh-HK", "ui.text.thissoftwareisproprietarysoftwareandthecf7c203.message", "1. 本軟件為專有軟件，著作權歸開發者所有。"),

        new("en-US", "ui.text.thistimetakes.message", "This time takes:"),
        new("ja-JP", "ui.text.thistimetakes.message", "この所要時間は次のとおりです。"),
        new("zh-CN", "ui.text.thistimetakes.message", "本次耗时："),
        new("zh-HK", "ui.text.thistimetakes.message", "本次耗時："),

        new("en-US", "ui.text.three.message", "Three"),
        new("ja-JP", "ui.text.three.message", "水"),
        new("zh-CN", "ui.text.three.message", "三"),
        new("zh-HK", "ui.text.three.message", "三"),

        new("en-US", "ui.text.thursday.message", "Thursday"),
        new("ja-JP", "ui.text.thursday.message", "木曜日"),
        new("zh-CN", "ui.text.thursday.message", "星期四"),
        new("zh-HK", "ui.text.thursday.message", "星期四"),

        new("en-US", "ui.text.timerhasbeenstarted.message", "Timer has been started"),
        new("ja-JP", "ui.text.timerhasbeenstarted.message", "タイマーが開始されました"),
        new("zh-CN", "ui.text.timerhasbeenstarted.message", "定时已启动"),
        new("zh-HK", "ui.text.timerhasbeenstarted.message", "定時已啟動"),

        new("en-US", "ui.text.timerhasstopped.message", "Timer has stopped"),
        new("ja-JP", "ui.text.timerhasstopped.message", "タイマーが停止しました"),
        new("zh-CN", "ui.text.timerhasstopped.message", "定时已停止"),
        new("zh-HK", "ui.text.timerhasstopped.message", "定時已停止"),

        new("en-US", "ui.text.timetoconnecttoftp.fragment", "| Time to connect to FTP ="),
        new("ja-JP", "ui.text.timetoconnecttoftp.fragment", "| FTP に接続する時間 ="),
        new("zh-CN", "ui.text.timetoconnecttoftp.fragment", " | 连接 FTP 用时="),
        new("zh-HK", "ui.text.timetoconnecttoftp.fragment", " | 連線 FTP 用時="),

        new("en-US", "ui.text.timing.message", "Timing"),
        new("ja-JP", "ui.text.timing.message", "タイミング"),
        new("zh-CN", "ui.text.timing.message", "定时"),
        new("zh-HK", "ui.text.timing.message", "定時"),

        new("en-US", "ui.text.timingcompression.message", "Timing compression..."),
        new("ja-JP", "ui.text.timingcompression.message", "タイミング圧縮..."),
        new("zh-CN", "ui.text.timingcompression.message", "定时压缩中…"),
        new("zh-HK", "ui.text.timingcompression.message", "定時壓縮中…"),

        new("en-US", "ui.text.timinghasbeenstartedsuccessandfailureare466d3d.error", "Timing has been started; success and failure are written to OperLog, FileLog, and local logs (failure includes complete exception and FTP context)"),
        new("ja-JP", "ui.text.timinghasbeenstartedsuccessandfailureare466d3d.error", "計時が開始されました。成功と失敗は OperLog、FileLog、およびローカル ログに書き込まれます (失敗には完全な例外と FTP コンテキストが含まれます)。"),
        new("zh-CN", "ui.text.timinghasbeenstartedsuccessandfailureare466d3d.error", "定时已启动；成功与失败均写 OperLog、FileLog、本地日志（失败含完整异常与 FTP 上下文）"),
        new("zh-HK", "ui.text.timinghasbeenstartedsuccessandfailureare466d3d.error", "定時已啟動；成功與失敗均寫 OperLog、FileLog、本地日誌（失敗含完整異常與 FTP 上下文）"),

        new("en-US", "ui.text.timinghasstoppedmanualexecutionortestftp9167f1.message", "Timing has stopped; manual execution or test FTP can be used"),
        new("ja-JP", "ui.text.timinghasstoppedmanualexecutionortestftp9167f1.message", "タイミングが止まってしまった。手動実行またはテストFTPを使用可能"),
        new("zh-CN", "ui.text.timinghasstoppedmanualexecutionortestftp9167f1.message", "定时已停止；可使用手工执行或测试 FTP"),
        new("zh-HK", "ui.text.timinghasstoppedmanualexecutionortestftp9167f1.message", "定時已停止；可使用手工執行或測試 FTP"),

        new("en-US", "ui.text.timinghasstoppedmanualexecutionortestftpd62e0c.message", "Timing has stopped; manual execution or test FTP can be used."),
        new("ja-JP", "ui.text.timinghasstoppedmanualexecutionortestftpd62e0c.message", "タイミングが止まってしまった。手動実行またはテスト FTP を使用できます。"),
        new("zh-CN", "ui.text.timinghasstoppedmanualexecutionortestftpd62e0c.message", "定时已停止；可使用手工执行或测试 FTP。"),
        new("zh-HK", "ui.text.timinghasstoppedmanualexecutionortestftpd62e0c.message", "定時已停止；可使用手工執行或測試 FTP。"),

        new("en-US", "ui.text.timingstartedprocessingtasktodisplaytextca2a3c.message", "Timing started, processing {task.ToDisplayText()}; compression {TaktHangfireScheduler.CompressDisplayText}. Manual execution, manual compression and testing FTP is disabled and the timing must be stopped first."),
        new("ja-JP", "ui.text.timingstartedprocessingtasktodisplaytextca2a3c.message", "計時が開始され、{task.ToDisplayText()} を処理しています。圧縮{TaktHangfireScheduler.CompressDisplayText}。手動実行、手動圧縮およびテスト FTP は無効になっており、最初にタイミングを停止する必要があります。"),
        new("zh-CN", "ui.text.timingstartedprocessingtasktodisplaytextca2a3c.message", "定时已启动，处理 {task.ToDisplayText()}；压缩 {TaktHangfireScheduler.CompressDisplayText}。手工执行、手工压缩与测试 FTP 已禁用，须先停止定时。"),
        new("zh-HK", "ui.text.timingstartedprocessingtasktodisplaytextca2a3c.message", "定時已啟動，處理 {task.ToDisplayText()}；壓縮 {TaktHangfireScheduler.CompressDisplayText}。手工執行、手工壓縮與測試 FTP 已禁用，須先停止定時。"),

        new("en-US", "ui.text.tips.message", "Tips"),
        new("ja-JP", "ui.text.tips.message", "ヒント"),
        new("zh-CN", "ui.text.tips.message", "提示"),
        new("zh-HK", "ui.text.tips.message", "提示"),

        new("en-US", "ui.text.title.message", "Title"),
        new("ja-JP", "ui.text.title.message", "タイトル"),
        new("zh-CN", "ui.text.title.message", "标题"),
        new("zh-HK", "ui.text.title.message", "標題"),

        new("en-US", "ui.text.titlecontainsspecialcharactersplease.invalid", "Title contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.titlecontainsspecialcharactersplease.invalid", "タイトルに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.titlecontainsspecialcharactersplease.invalid", "标题包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.titlecontainsspecialcharactersplease.invalid", "標題包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.todayisnotthetaskmonthdaydayselectedfort216eff.message", "Today is not the {task.MonthDay} day selected for the monthly task, skip this timing."),
        new("ja-JP", "ui.text.todayisnotthetaskmonthdaydayselectedfort216eff.message", "今日は毎月のタスクで選択された{task.MonthDay}日ではありません。今回のスケジュールはスキップされます。"),
        new("zh-CN", "ui.text.todayisnotthetaskmonthdaydayselectedfort216eff.message", "今天不是每月任务选定的 {task.MonthDay} 日，跳过本次定时。"),
        new("zh-HK", "ui.text.todayisnotthetaskmonthdaydayselectedfort216eff.message", "今天不是每月任務選定的 {task.MonthDay} 日，跳過本次定時。"),

        new("en-US", "ui.text.todayisnottheweekselectedfortheweeklytasf68516.message", "Today is not the week selected for the weekly task, skip this timing."),
        new("ja-JP", "ui.text.todayisnottheweekselectedfortheweeklytasf68516.message", "今日は毎週のタスクで選択された曜日ではありません。今回のスケジュールはスキップされます。"),
        new("zh-CN", "ui.text.todayisnottheweekselectedfortheweeklytasf68516.message", "今天不是每周任务选定的星期，跳过本次定时。"),
        new("zh-HK", "ui.text.todayisnottheweekselectedfortheweeklytasf68516.message", "今天不是每周任務選定的星期，跳過本次定時。"),

        new("en-US", "ui.text.total.message", "(Total"),
        new("ja-JP", "ui.text.total.message", "(合計"),
        new("zh-CN", "ui.text.total.message", "（共 "),
        new("zh-HK", "ui.text.total.message", "（共 "),

        new("en-US", "ui.text.total2.message", "Total"),
        new("ja-JP", "ui.text.total2.message", "合計"),
        new("zh-CN", "ui.text.total2.message", "合计"),
        new("zh-HK", "ui.text.total2.message", "合計"),

        new("en-US", "ui.text.totalcapacity.label", "Total"),
        new("ja-JP", "ui.text.totalcapacity.label", "合計"),
        new("zh-CN", "ui.text.totalcapacity.label", "总量"),
        new("zh-HK", "ui.text.totalcapacity.label", "總量"),

        new("en-US", "ui.text.totaltotalcountitems.message", "Total {TotalCount}"),
        new("ja-JP", "ui.text.totaltotalcountitems.message", "全{TotalCount}件"),
        new("zh-CN", "ui.text.totaltotalcountitems.message", "共 {TotalCount} 条"),
        new("zh-HK", "ui.text.totaltotalcountitems.message", "共 {TotalCount} 條"),

        new("en-US", "ui.text.traditionalchinese.message", "Traditional Chinese"),
        new("ja-JP", "ui.text.traditionalchinese.message", "繁体字中国語"),
        new("zh-CN", "ui.text.traditionalchinese.message", "繁體中文"),
        new("zh-HK", "ui.text.traditionalchinese.message", "繁體中文"),

        new("en-US", "ui.text.translation.hint", "Localization translation"),
        new("ja-JP", "ui.text.translation.hint", "ローカライズ翻訳"),
        new("zh-CN", "ui.text.translation.hint", "本地化翻译"),
        new("zh-HK", "ui.text.translation.hint", "本地化翻譯"),

        new("en-US", "ui.text.translation.title", "Localization translation"),
        new("ja-JP", "ui.text.translation.title", "ローカライズ翻訳"),
        new("zh-CN", "ui.text.translation.title", "本地化翻译"),
        new("zh-HK", "ui.text.translation.title", "本地化翻譯"),

        new("en-US", "ui.text.translationinformationtable.message", "Translation information table"),
        new("ja-JP", "ui.text.translationinformationtable.message", "翻訳情報テーブル"),
        new("zh-CN", "ui.text.translationinformationtable.message", "翻译信息表"),
        new("zh-HK", "ui.text.translationinformationtable.message", "翻譯資訊表"),

        new("en-US", "ui.text.translationkey.label", "Translation Key"),
        new("ja-JP", "ui.text.translationkey.label", "翻訳キー"),
        new("zh-CN", "ui.text.translationkey.label", "翻译键"),
        new("zh-HK", "ui.text.translationkey.label", "翻譯鍵"),

        new("en-US", "ui.text.translationkey.placeholder", "Translation key"),
        new("ja-JP", "ui.text.translationkey.placeholder", "翻訳キー"),
        new("zh-CN", "ui.text.translationkey.placeholder", "翻译键"),
        new("zh-HK", "ui.text.translationkey.placeholder", "翻譯鍵"),

        new("en-US", "ui.text.translationkeycontainsspecialcharact.invalid", "Translation key contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.translationkeycontainsspecialcharact.invalid", "翻訳キーに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.translationkeycontainsspecialcharact.invalid", "翻译键包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.translationkeycontainsspecialcharact.invalid", "翻譯鍵包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.translationrecords.fragment", " translation records."),
        new("ja-JP", "ui.text.translationrecords.fragment", " 件の翻訳。"),
        new("zh-CN", "ui.text.translationrecords.fragment", " 条翻译。"),
        new("zh-HK", "ui.text.translationrecords.fragment", " 條翻譯。"),

        new("en-US", "ui.text.translationrecordsirreversible.fragment", " translation records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.translationrecordsirreversible.fragment", " 件の翻訳を削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.translationrecordsirreversible.fragment", " 条翻译？删除后不可恢复。"),
        new("zh-HK", "ui.text.translationrecordsirreversible.fragment", " 條翻譯？刪除後不可恢復。"),

        new("en-US", "ui.text.translationsloaded.success", "Translations loaded"),
        new("ja-JP", "ui.text.translationsloaded.success", "翻訳の読み込みが完了しました"),
        new("zh-CN", "ui.text.translationsloaded.success", "翻译加载完成"),
        new("zh-HK", "ui.text.translationsloaded.success", "翻譯載入完成"),

        new("en-US", "ui.text.translationtemplate.message", "Translation template"),
        new("ja-JP", "ui.text.translationtemplate.message", "翻訳テンプレート"),
        new("zh-CN", "ui.text.translationtemplate.message", "翻译模板"),
        new("zh-HK", "ui.text.translationtemplate.message", "翻譯模板"),

        new("en-US", "ui.text.translationvalue.label", "Translation Value"),
        new("ja-JP", "ui.text.translationvalue.label", "翻訳値"),
        new("zh-CN", "ui.text.translationvalue.label", "翻译值"),
        new("zh-HK", "ui.text.translationvalue.label", "翻譯值"),

        new("en-US", "ui.text.translationvaluecontainsspecialchara.invalid", "Translation value contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.translationvaluecontainsspecialchara.invalid", "翻訳値に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.translationvaluecontainsspecialchara.invalid", "翻译值包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.translationvaluecontainsspecialchara.invalid", "翻譯值包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.transpose.hint", "Transpose"),
        new("ja-JP", "ui.text.transpose.hint", "転置"),
        new("zh-CN", "ui.text.transpose.hint", "转置"),
        new("zh-HK", "ui.text.transpose.hint", "轉置"),

        new("en-US", "ui.text.transvalue.invalid", "Translation value format is invalid."),
        new("ja-JP", "ui.text.transvalue.invalid", "翻訳値の形式が正しくありません。"),
        new("zh-CN", "ui.text.transvalue.invalid", "翻译值格式不正确。"),
        new("zh-HK", "ui.text.transvalue.invalid", "翻譯值格式不正確。"),

        new("en-US", "ui.text.tuesday.message", "Tuesday"),
        new("ja-JP", "ui.text.tuesday.message", "火曜日"),
        new("zh-CN", "ui.text.tuesday.message", "星期二"),
        new("zh-HK", "ui.text.tuesday.message", "星期二"),

        new("en-US", "ui.text.two.message", "Two"),
        new("ja-JP", "ui.text.two.message", "2つ"),
        new("zh-CN", "ui.text.two.message", "二"),
        new("zh-HK", "ui.text.two.message", "二"),

        new("en-US", "ui.text.type.label", "Type"),
        new("ja-JP", "ui.text.type.label", "タイプ"),
        new("zh-CN", "ui.text.type.label", "类型"),
        new("zh-HK", "ui.text.type.label", "類型"),

        new("en-US", "ui.text.ui20.invalid", "System UI language cannot exceed 20 characters"),
        new("ja-JP", "ui.text.ui20.invalid", "システム UI 言語は20文字を超えることはできません"),
        new("zh-CN", "ui.text.ui20.invalid", "系统 UI 语言长度不能超过20个字符"),
        new("zh-HK", "ui.text.ui20.invalid", "系統 UI 語言長度不能超過20個字元"),

        new("en-US", "ui.text.unabletogenerateuniquefilenamesintheback43f21c.message", "Unable to generate unique file names in the backup directory:"),
        new("ja-JP", "ui.text.unabletogenerateuniquefilenamesintheback43f21c.message", "バックアップ ディレクトリ内に一意のファイル名を生成できません:"),
        new("zh-CN", "ui.text.unabletogenerateuniquefilenamesintheback43f21c.message", "备份目录中无法生成不重复的文件名："),
        new("zh-HK", "ui.text.unabletogenerateuniquefilenamesintheback43f21c.message", "備份目錄中無法生成不重複的檔案名："),

        new("en-US", "ui.text.unabletoopenfilenameviasqlsugarexmessage.message", "Unable to open {fileName} via SqlSugar. {ex.Message}"),
        new("ja-JP", "ui.text.unabletoopenfilenameviasqlsugarexmessage.message", "SqlSugarで{fileName}を開くことができません。{ex.Message}"),
        new("zh-CN", "ui.text.unabletoopenfilenameviasqlsugarexmessage.message", "无法通过 SqlSugar 打开 {fileName}。{ex.Message}"),
        new("zh-HK", "ui.text.unabletoopenfilenameviasqlsugarexmessage.message", "無法通過 SqlSugar 開啟 {fileName}。{ex.Message}"),

        new("en-US", "ui.text.unabletoopenhelpinwindow.message", "Unable to open help in window:"),
        new("ja-JP", "ui.text.unabletoopenhelpinwindow.message", "ウィンドウでヘルプを開くことができません："),
        new("zh-CN", "ui.text.unabletoopenhelpinwindow.message", "无法在窗口中打开帮助："),
        new("zh-HK", "ui.text.unabletoopenhelpinwindow.message", "無法在視窗中開啟幫助："),

        new("en-US", "ui.text.unabletoparseintegertext.message", "Unable to parse integer: {text}"),
        new("ja-JP", "ui.text.unabletoparseintegertext.message", "整数を解析できません：{text}"),
        new("zh-CN", "ui.text.unabletoparseintegertext.message", "无法解析整数：{text}"),
        new("zh-HK", "ui.text.unabletoparseintegertext.message", "無法解析整數：{text}"),

        new("en-US", "ui.text.unabletoparsequantitytext.message", "Unable to parse quantity: {text}"),
        new("ja-JP", "ui.text.unabletoparsequantitytext.message", "数量を解析できません：{text}"),
        new("zh-CN", "ui.text.unabletoparsequantitytext.message", "无法解析数量：{text}"),
        new("zh-HK", "ui.text.unabletoparsequantitytext.message", "無法解析數量：{text}"),

        new("en-US", "ui.text.unassignedusers.message", "Unassigned users"),
        new("ja-JP", "ui.text.unassignedusers.message", "未割り当てのユーザー"),
        new("zh-CN", "ui.text.unassignedusers.message", "未分配用户"),
        new("zh-HK", "ui.text.unassignedusers.message", "未分配用戶"),

        new("en-US", "ui.text.unimplementedfiletypefilename.message", "Unimplemented file type: {fileName}"),
        new("ja-JP", "ui.text.unimplementedfiletypefilename.message", "実装されていないファイルタイプ：{fileName}"),
        new("zh-CN", "ui.text.unimplementedfiletypefilename.message", "未实现的文件类型：{fileName}"),
        new("zh-HK", "ui.text.unimplementedfiletypefilename.message", "未實現的檔案類型：{fileName}"),

        new("en-US", "ui.text.unita.message", "Unit A"),
        new("ja-JP", "ui.text.unita.message", "単位A"),
        new("zh-CN", "ui.text.unita.message", "单位A"),
        new("zh-HK", "ui.text.unita.message", "單位A"),

        new("en-US", "ui.text.unitacontainsspecialcharactersplease.invalid", "Unit A contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.unitacontainsspecialcharactersplease.invalid", "単位Aに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.unitacontainsspecialcharactersplease.invalid", "单位A包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.unitacontainsspecialcharactersplease.invalid", "單位A包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.unitb.message", "Unit B"),
        new("ja-JP", "ui.text.unitb.message", "単位B"),
        new("zh-CN", "ui.text.unitb.message", "单位B"),
        new("zh-HK", "ui.text.unitb.message", "單位B"),

        new("en-US", "ui.text.unitbcontainsspecialcharactersplease.invalid", "Unit B contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.unitbcontainsspecialcharactersplease.invalid", "単位Bに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.unitbcontainsspecialcharactersplease.invalid", "单位B包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.unitbcontainsspecialcharactersplease.invalid", "單位B包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.unknown.message", "Unknown"),
        new("ja-JP", "ui.text.unknown.message", "不明"),
        new("zh-CN", "ui.text.unknown.message", "未知"),
        new("zh-HK", "ui.text.unknown.message", "未知"),

        new("en-US", "ui.text.unknownerror.error", "Unknown error"),
        new("ja-JP", "ui.text.unknownerror.error", "不明なエラー"),
        new("zh-CN", "ui.text.unknownerror.error", "未知错误"),
        new("zh-HK", "ui.text.unknownerror.error", "未知錯誤"),

        new("en-US", "ui.text.unknownuploaddestination.message", "Unknown upload destination."),
        new("ja-JP", "ui.text.unknownuploaddestination.message", "不明なアップロード先です。"),
        new("zh-CN", "ui.text.unknownuploaddestination.message", "未知上传目标。"),
        new("zh-HK", "ui.text.unknownuploaddestination.message", "未知上傳目標。"),

        new("en-US", "ui.text.unselected.message", "Unselected"),
        new("ja-JP", "ui.text.unselected.message", "未選択"),
        new("zh-CN", "ui.text.unselected.message", "未选中"),
        new("zh-HK", "ui.text.unselected.message", "未選中"),

        new("en-US", "ui.text.unspecified.message", "(unspecified)"),
        new("ja-JP", "ui.text.unspecified.message", "(詳細不明)"),
        new("zh-CN", "ui.text.unspecified.message", "（未指定）"),
        new("zh-HK", "ui.text.unspecified.message", "（未指定）"),

        new("en-US", "ui.text.unsupportedsmtpencryptionmethods.message", "Unsupported SMTP encryption methods:"),
        new("ja-JP", "ui.text.unsupportedsmtpencryptionmethods.message", "サポートされていない SMTP 暗号化方式:"),
        new("zh-CN", "ui.text.unsupportedsmtpencryptionmethods.message", "不支持的 SMTP 加密方式："),
        new("zh-HK", "ui.text.unsupportedsmtpencryptionmethods.message", "不支援的 SMTP 加密方式："),

        new("en-US", "ui.text.update.fragment", ", update"),
        new("ja-JP", "ui.text.update.fragment", "、更新"),
        new("zh-CN", "ui.text.update.fragment", "，更新 "),
        new("zh-HK", "ui.text.update.fragment", "，更新 "),

        new("en-US", "ui.text.update2.message", "Update:"),
        new("ja-JP", "ui.text.update2.message", "更新:"),
        new("zh-CN", "ui.text.update2.message", "更新："),
        new("zh-HK", "ui.text.update2.message", "更新："),

        new("en-US", "ui.text.updated.message", "Updated"),
        new("ja-JP", "ui.text.updated.message", "更新"),
        new("zh-CN", "ui.text.updated.message", "更新"),
        new("zh-HK", "ui.text.updated.message", "更新"),

        new("en-US", "ui.text.updatedatabasepassword.hint", "Re-encrypt and save the database password with the current Windows user"),
        new("ja-JP", "ui.text.updatedatabasepassword.hint", "現在の Windows ユーザーでデータベースパスワードを再暗号化して保存"),
        new("zh-CN", "ui.text.updatedatabasepassword.hint", "用当前 Windows 用户重新加密并保存数据库密码"),
        new("zh-HK", "ui.text.updatedatabasepassword.hint", "用目前 Windows 用戶重新加密並儲存資料庫密碼"),

        new("en-US", "ui.text.updatedatabasepassword.label", "Update database password"),
        new("ja-JP", "ui.text.updatedatabasepassword.label", "データベースパスワードを更新"),
        new("zh-CN", "ui.text.updatedatabasepassword.label", "更新数据库密码"),
        new("zh-HK", "ui.text.updatedatabasepassword.label", "更新資料庫密碼"),

        new("en-US", "ui.text.updatedatabasepasswordfailed.error", "Failed to update the database password."),
        new("ja-JP", "ui.text.updatedatabasepasswordfailed.error", "データベースパスワードの更新に失敗しました。"),
        new("zh-CN", "ui.text.updatedatabasepasswordfailed.error", "更新数据库密码失败。"),
        new("zh-HK", "ui.text.updatedatabasepasswordfailed.error", "更新資料庫密碼失敗。"),

        new("en-US", "ui.text.updateecnmailpassword.hint", "Re-encrypt and save the engineering-change mail password with the current Windows user"),
        new("ja-JP", "ui.text.updateecnmailpassword.hint", "現在の Windows ユーザーで設変メールパスワードを再暗号化して保存"),
        new("zh-CN", "ui.text.updateecnmailpassword.hint", "用当前 Windows 用户重新加密并保存设变邮件密码"),
        new("zh-HK", "ui.text.updateecnmailpassword.hint", "用目前 Windows 用戶重新加密並儲存設變郵件密碼"),

        new("en-US", "ui.text.updateecnmailpassword.label", "Update engineering-change mail password"),
        new("ja-JP", "ui.text.updateecnmailpassword.label", "設変メールパスワードを更新"),
        new("zh-CN", "ui.text.updateecnmailpassword.label", "更新设变邮件密码"),
        new("zh-HK", "ui.text.updateecnmailpassword.label", "更新設變郵件密碼"),

        new("en-US", "ui.text.updateecnmailpasswordfailed.error", "Failed to update the engineering-change mail password."),
        new("ja-JP", "ui.text.updateecnmailpasswordfailed.error", "設変メールパスワードの更新に失敗しました。"),
        new("zh-CN", "ui.text.updateecnmailpasswordfailed.error", "更新设变邮件密码失败。"),
        new("zh-HK", "ui.text.updateecnmailpasswordfailed.error", "更新設變郵件密碼失敗。"),

        new("en-US", "ui.text.updateftppassword.hint", "Re-encrypt and save the FTP password with the current Windows user"),
        new("ja-JP", "ui.text.updateftppassword.hint", "現在の Windows ユーザーで FTP パスワードを再暗号化して保存"),
        new("zh-CN", "ui.text.updateftppassword.hint", "用当前 Windows 用户重新加密并保存 FTP 密码"),
        new("zh-HK", "ui.text.updateftppassword.hint", "用目前 Windows 用戶重新加密並儲存 FTP 密碼"),

        new("en-US", "ui.text.updateftppassword.label", "Update FTP password"),
        new("ja-JP", "ui.text.updateftppassword.label", "FTP パスワードを更新"),
        new("zh-CN", "ui.text.updateftppassword.label", "更新FTP密码"),
        new("zh-HK", "ui.text.updateftppassword.label", "更新FTP密碼"),

        new("en-US", "ui.text.updateftppasswordfailed.error", "Failed to update the FTP password."),
        new("ja-JP", "ui.text.updateftppasswordfailed.error", "FTP パスワードの更新に失敗しました。"),
        new("zh-CN", "ui.text.updateftppasswordfailed.error", "更新 FTP 密码失败。"),
        new("zh-HK", "ui.text.updateftppasswordfailed.error", "更新 FTP 密碼失敗。"),

        new("en-US", "ui.text.updateuploadmailpassword.hint", "Re-encrypt and save the upload mail password with the current Windows user"),
        new("ja-JP", "ui.text.updateuploadmailpassword.hint", "現在の Windows ユーザーでアップロードメールパスワードを再暗号化して保存"),
        new("zh-CN", "ui.text.updateuploadmailpassword.hint", "用当前 Windows 用户重新加密并保存上传邮件密码"),
        new("zh-HK", "ui.text.updateuploadmailpassword.hint", "用目前 Windows 用戶重新加密並儲存上傳郵件密碼"),

        new("en-US", "ui.text.updateuploadmailpassword.label", "Update upload mail password"),
        new("ja-JP", "ui.text.updateuploadmailpassword.label", "アップロードメールパスワードを更新"),
        new("zh-CN", "ui.text.updateuploadmailpassword.label", "更新上传邮件密码"),
        new("zh-HK", "ui.text.updateuploadmailpassword.label", "更新上傳郵件密碼"),

        new("en-US", "ui.text.updateuploadmailpasswordfailed.error", "Failed to update the upload mail password."),
        new("ja-JP", "ui.text.updateuploadmailpasswordfailed.error", "アップロードメールパスワードの更新に失敗しました。"),
        new("zh-CN", "ui.text.updateuploadmailpasswordfailed.error", "更新上传邮件密码失败。"),
        new("zh-HK", "ui.text.updateuploadmailpasswordfailed.error", "更新上傳郵件密碼失敗。"),

        new("en-US", "ui.text.updateip.message", "Update IP"),
        new("ja-JP", "ui.text.updateip.message", "IPの更新"),
        new("zh-CN", "ui.text.updateip.message", "更新IP"),
        new("zh-HK", "ui.text.updateip.message", "更新IP"),

        new("en-US", "ui.text.updater.message", "Updater"),
        new("ja-JP", "ui.text.updater.message", "更新者"),
        new("zh-CN", "ui.text.updater.message", "更新人"),
        new("zh-HK", "ui.text.updater.message", "更新人"),

        new("en-US", "ui.text.updaterowcount.message", "Update row count"),
        new("ja-JP", "ui.text.updaterowcount.message", "行数を更新する"),
        new("zh-CN", "ui.text.updaterowcount.message", "更新行数"),
        new("zh-HK", "ui.text.updaterowcount.message", "更新行數"),

        new("en-US", "ui.text.updatetime.message", "Update time"),
        new("ja-JP", "ui.text.updatetime.message", "更新時間"),
        new("zh-CN", "ui.text.updatetime.message", "更新时间"),
        new("zh-HK", "ui.text.updatetime.message", "更新時間"),

        new("en-US", "ui.text.upload.hint", "Upload"),
        new("ja-JP", "ui.text.upload.hint", "アップロード"),
        new("zh-CN", "ui.text.upload.hint", "上传"),
        new("zh-HK", "ui.text.upload.hint", "上傳"),

        new("en-US", "ui.text.upload.message", "Upload"),
        new("ja-JP", "ui.text.upload.message", "アップロード"),
        new("zh-CN", "ui.text.upload.message", "上传"),
        new("zh-HK", "ui.text.upload.message", "上傳"),

        new("en-US", "ui.text.uploadcompletedok.fragment", "Upload completed, OK"),
        new("ja-JP", "ui.text.uploadcompletedok.fragment", "アップロード完了、OK"),
        new("zh-CN", "ui.text.uploadcompletedok.fragment", " 上传完成，行 "),
        new("zh-HK", "ui.text.uploadcompletedok.fragment", " 上傳完成，行 "),

        new("en-US", "ui.text.uploaddatabase.message", "Upload database"),
        new("ja-JP", "ui.text.uploaddatabase.message", "データベースをアップロードする"),
        new("zh-CN", "ui.text.uploaddatabase.message", "上传数据库"),
        new("zh-HK", "ui.text.uploaddatabase.message", "上傳資料庫"),

        new("en-US", "ui.text.uploadedandmovedtobackupdirectory.message", "Uploaded and moved to backup directory."),
        new("ja-JP", "ui.text.uploadedandmovedtobackupdirectory.message", "アップロードされ、バックアップディレクトリに移動されました。"),
        new("zh-CN", "ui.text.uploadedandmovedtobackupdirectory.message", "已上传，并移动到备份目录。"),
        new("zh-HK", "ui.text.uploadedandmovedtobackupdirectory.message", "已上傳，並移動到備份目錄。"),

        new("en-US", "ui.text.uploadmailpassword.hint", "Enter the upload mail password to re-encrypt with the current Windows user"),
        new("ja-JP", "ui.text.uploadmailpassword.hint", "現在の Windows ユーザーで再暗号化するアップロードメールパスワードを入力"),
        new("zh-CN", "ui.text.uploadmailpassword.hint", "输入要用当前 Windows 用户重新加密的上传邮件密码"),
        new("zh-HK", "ui.text.uploadmailpassword.hint", "輸入要用目前 Windows 用戶重新加密的上傳郵件密碼"),

        new("en-US", "ui.text.uploadmailpassword.label", "Upload mail password"),
        new("ja-JP", "ui.text.uploadmailpassword.label", "アップロードメールパスワード"),
        new("zh-CN", "ui.text.uploadmailpassword.label", "上传邮件密码"),
        new("zh-HK", "ui.text.uploadmailpassword.label", "上傳郵件密碼"),

        new("en-US", "ui.text.uploadmailpassword.placeholder", "Enter the upload mail password"),
        new("ja-JP", "ui.text.uploadmailpassword.placeholder", "アップロードメールパスワードを入力"),
        new("zh-CN", "ui.text.uploadmailpassword.placeholder", "请输入上传邮件密码"),
        new("zh-HK", "ui.text.uploadmailpassword.placeholder", "請輸入上傳郵件密碼"),

        new("en-US", "ui.text.uploadmailpassword.required", "Enter the upload mail password."),
        new("ja-JP", "ui.text.uploadmailpassword.required", "アップロードメールパスワードを入力してください。"),
        new("zh-CN", "ui.text.uploadmailpassword.required", "请输入上传邮件密码。"),
        new("zh-HK", "ui.text.uploadmailpassword.required", "請輸入上傳郵件密碼。"),

        new("en-US", "ui.text.uploadmailpasswordupdated.success", "Upload mail password updated."),
        new("ja-JP", "ui.text.uploadmailpasswordupdated.success", "アップロードメールパスワードを更新しました。"),
        new("zh-CN", "ui.text.uploadmailpasswordupdated.success", "上传邮件密码已更新。"),
        new("zh-HK", "ui.text.uploadmailpasswordupdated.success", "上傳郵件密碼已更新。"),

        new("en-US", "ui.text.uploadreport.fragment", ") upload report,"),
        new("ja-JP", "ui.text.uploadreport.fragment", ") レポートのアップロード、"),
        new("zh-CN", "ui.text.uploadreport.fragment", "）上传报告,"),
        new("zh-HK", "ui.text.uploadreport.fragment", "）上傳報告,"),

        new("en-US", "ui.text.upperlevel.message", "Upper level"),
        new("ja-JP", "ui.text.upperlevel.message", "上位"),
        new("zh-CN", "ui.text.upperlevel.message", "上阶"),
        new("zh-HK", "ui.text.upperlevel.message", "上階"),

        new("en-US", "ui.text.upperlevelcontainsspecialcharactersp.invalid", "Upper level contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.upperlevelcontainsspecialcharactersp.invalid", "上位に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.upperlevelcontainsspecialcharactersp.invalid", "上阶包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.upperlevelcontainsspecialcharactersp.invalid", "上階包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.user.hint", "System user"),
        new("ja-JP", "ui.text.user.hint", "システムユーザー"),
        new("zh-CN", "ui.text.user.hint", "系统用户"),
        new("zh-HK", "ui.text.user.hint", "系統用戶"),

        new("en-US", "ui.text.user.title", "System user"),
        new("ja-JP", "ui.text.user.title", "システムユーザー"),
        new("zh-CN", "ui.text.user.title", "系统用户"),
        new("zh-HK", "ui.text.user.title", "系統用戶"),

        new("en-US", "ui.text.user2.label", "System user"),
        new("ja-JP", "ui.text.user2.label", "システムユーザー"),
        new("zh-CN", "ui.text.user2.label", "系统用户"),
        new("zh-HK", "ui.text.user2.label", "系統用戶"),

        new("en-US", "ui.text.useralreadyexists.message", "User already exists:"),
        new("ja-JP", "ui.text.useralreadyexists.message", "ユーザーは既に存在します："),
        new("zh-CN", "ui.text.useralreadyexists.message", "用户已存在："),
        new("zh-HK", "ui.text.useralreadyexists.message", "用戶已存在："),

        new("en-US", "ui.text.usercancelslogin.message", "User cancels login."),
        new("ja-JP", "ui.text.usercancelslogin.message", "ユーザーがログインをキャンセルしました。"),
        new("zh-CN", "ui.text.usercancelslogin.message", "用户取消登录。"),
        new("zh-HK", "ui.text.usercancelslogin.message", "用戶取消登入。"),

        new("en-US", "ui.text.userdeactivated.message", "User deactivated:"),
        new("ja-JP", "ui.text.userdeactivated.message", "ユーザーは無効化されています："),
        new("zh-CN", "ui.text.userdeactivated.message", "用户已停用："),
        new("zh-HK", "ui.text.userdeactivated.message", "用戶已停用："),

        new("en-US", "ui.text.userdisplayname.message", "User display name"),
        new("ja-JP", "ui.text.userdisplayname.message", "ユーザーの表示名"),
        new("zh-CN", "ui.text.userdisplayname.message", "用户显示名称"),
        new("zh-HK", "ui.text.userdisplayname.message", "用戶顯示名稱"),

        new("en-US", "ui.text.userdoesnotexist.message", "User does not exist."),
        new("ja-JP", "ui.text.userdoesnotexist.message", "ユーザーが存在しません。"),
        new("zh-CN", "ui.text.userdoesnotexist.message", "用户不存在。"),
        new("zh-HK", "ui.text.userdoesnotexist.message", "用戶不存在。"),

        new("en-US", "ui.text.userdoesnotexist2.message", "User does not exist:"),
        new("ja-JP", "ui.text.userdoesnotexist2.message", "ユーザーが存在しません："),
        new("zh-CN", "ui.text.userdoesnotexist2.message", "用户不存在："),
        new("zh-HK", "ui.text.userdoesnotexist2.message", "用戶不存在："),

        new("en-US", "ui.text.userinformation.title", "User information"),
        new("ja-JP", "ui.text.userinformation.title", "ユーザー情報"),
        new("zh-CN", "ui.text.userinformation.title", "用户信息"),
        new("zh-HK", "ui.text.userinformation.title", "用戶資訊"),

        new("en-US", "ui.text.userinformationtable.message", "User information table"),
        new("ja-JP", "ui.text.userinformationtable.message", "ユーザー情報表"),
        new("zh-CN", "ui.text.userinformationtable.message", "系统用户表"),
        new("zh-HK", "ui.text.userinformationtable.message", "系統用戶表"),

        new("en-US", "ui.text.userloaded.message", "User loaded"),
        new("ja-JP", "ui.text.userloaded.message", "ユーザーが読み込まれました"),
        new("zh-CN", "ui.text.userloaded.message", "已加载用户 "),
        new("zh-HK", "ui.text.userloaded.message", "已載入用戶 "),

        new("en-US", "ui.text.usermanualrevision.message", "User manual revision"),
        new("ja-JP", "ui.text.usermanualrevision.message", "ユーザーマニュアル訂正"),
        new("zh-CN", "ui.text.usermanualrevision.message", "用户手册订正"),
        new("zh-HK", "ui.text.usermanualrevision.message", "用戶手冊訂正"),

        new("en-US", "ui.text.usermanualrevisioncontainsspecialcha.invalid", "User manual revision contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usermanualrevisioncontainsspecialcha.invalid", "ユーザーマニュアル訂正に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usermanualrevisioncontainsspecialcha.invalid", "用户手册订正包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usermanualrevisioncontainsspecialcha.invalid", "用戶手冊訂正包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.username.invalid", "User code format is invalid."),
        new("ja-JP", "ui.text.username.invalid", "ユーザーコードの形式が正しくありません。"),
        new("zh-CN", "ui.text.username.invalid", "用户编码格式不正确。"),
        new("zh-HK", "ui.text.username.invalid", "用戶編碼格式不正確。"),

        new("en-US", "ui.text.username.label", "User code"),
        new("ja-JP", "ui.text.username.label", "ユーザーコード"),
        new("zh-CN", "ui.text.username.label", "用户编码"),
        new("zh-HK", "ui.text.username.label", "用戶編碼"),

        new("en-US", "ui.text.usernameandrolecodecannotbeempty.required", "User code and role code cannot be empty."),
        new("ja-JP", "ui.text.usernameandrolecodecannotbeempty.required", "ユーザーコードとロールコードは空にできません。"),
        new("zh-CN", "ui.text.usernameandrolecodecannotbeempty.required", "用户编码和角色编码不能为空。"),
        new("zh-HK", "ui.text.usernameandrolecodecannotbeempty.required", "用戶編碼和角色編碼不能為空。"),

        new("en-US", "ui.text.usernamecannotbeempty.required", "User code cannot be empty."),
        new("ja-JP", "ui.text.usernamecannotbeempty.required", "ユーザーコードは空にできません。"),
        new("zh-CN", "ui.text.usernamecannotbeempty.required", "用户编码不能为空。"),
        new("zh-HK", "ui.text.usernamecannotbeempty.required", "用戶編碼不能為空。"),

        new("en-US", "ui.text.usernamecontainsspecialcharactersple.invalid", "User code contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usernamecontainsspecialcharactersple.invalid", "ユーザーコードに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usernamecontainsspecialcharactersple.invalid", "用户编码包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usernamecontainsspecialcharactersple.invalid", "用戶編碼包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.usernamedisplayname.placeholder", "User code / display name"),
        new("ja-JP", "ui.text.usernamedisplayname.placeholder", "ユーザーコード/表示名"),
        new("zh-CN", "ui.text.usernamedisplayname.placeholder", "用户编码 / 显示名称"),
        new("zh-HK", "ui.text.usernamedisplayname.placeholder", "用戶編碼 / 顯示名稱"),

        new("en-US", "ui.text.usernamerolecoderolename.placeholder", "User code/role code/role name"),
        new("ja-JP", "ui.text.usernamerolecoderolename.placeholder", "ユーザーコード/ロールコード/ロール名"),
        new("zh-CN", "ui.text.usernamerolecoderolename.placeholder", "用户编码 / 角色编码 / 角色名称"),
        new("zh-HK", "ui.text.usernamerolecoderolename.placeholder", "用戶編碼 / 角色編碼 / 角色名稱"),

        new("en-US", "ui.text.userrecords.fragment", " user records."),
        new("ja-JP", "ui.text.userrecords.fragment", " 件のユーザー。"),
        new("zh-CN", "ui.text.userrecords.fragment", " 条用户。"),
        new("zh-HK", "ui.text.userrecords.fragment", " 條用戶。"),

        new("en-US", "ui.text.userrecordsirreversible.fragment", " user records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.userrecordsirreversible.fragment", " 件のユーザーを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.userrecordsirreversible.fragment", " 条用户？删除后不可恢复。"),
        new("zh-HK", "ui.text.userrecordsirreversible.fragment", " 條用戶？刪除後不可恢復。"),

        new("en-US", "ui.text.userrole.hint", "User role"),
        new("ja-JP", "ui.text.userrole.hint", "ユーザーロール"),
        new("zh-CN", "ui.text.userrole.hint", "用户角色"),
        new("zh-HK", "ui.text.userrole.hint", "用戶角色"),

        new("en-US", "ui.text.userrole.title", "User role"),
        new("ja-JP", "ui.text.userrole.title", "ユーザーロール"),
        new("zh-CN", "ui.text.userrole.title", "用户角色"),
        new("zh-HK", "ui.text.userrole.title", "用戶角色"),

        new("en-US", "ui.text.userroledeleted.message", "User role deleted:"),
        new("ja-JP", "ui.text.userroledeleted.message", "削除されたユーザーロール："),
        new("zh-CN", "ui.text.userroledeleted.message", "已删除角色用户："),
        new("zh-HK", "ui.text.userroledeleted.message", "已刪除角色用戶："),

        new("en-US", "ui.text.userroledoesnotexist.message", "User role does not exist."),
        new("ja-JP", "ui.text.userroledoesnotexist.message", "ユーザーロールが存在しません。"),
        new("zh-CN", "ui.text.userroledoesnotexist.message", "角色用户不存在。"),
        new("zh-HK", "ui.text.userroledoesnotexist.message", "角色用戶不存在。"),

        new("en-US", "ui.text.userrolerecords.fragment", " user role records."),
        new("ja-JP", "ui.text.userrolerecords.fragment", " 件のユーザーロール。"),
        new("zh-CN", "ui.text.userrolerecords.fragment", " 条角色用户。"),
        new("zh-HK", "ui.text.userrolerecords.fragment", " 條角色用戶。"),

        new("en-US", "ui.text.userrolerecordsirreversible.fragment", " user role records? They cannot be recovered after deletion."),
        new("ja-JP", "ui.text.userrolerecordsirreversible.fragment", " 件のユーザーロールを削除しますか？削除後は復元できません。"),
        new("zh-CN", "ui.text.userrolerecordsirreversible.fragment", " 条角色用户？删除后不可恢复。"),
        new("zh-HK", "ui.text.userrolerecordsirreversible.fragment", " 條角色用戶？刪除後不可恢復。"),

        new("en-US", "ui.text.userroleselected.message", "User role selected:"),
        new("ja-JP", "ui.text.userroleselected.message", "選択済みのユーザーロール："),
        new("zh-CN", "ui.text.userroleselected.message", "已选用角色用户："),
        new("zh-HK", "ui.text.userroleselected.message", "已選用角色用戶："),

        new("en-US", "ui.text.userroletable.message", "User role table"),
        new("ja-JP", "ui.text.userroletable.message", "ユーザーロールテーブル"),
        new("zh-CN", "ui.text.userroletable.message", "角色用户表"),
        new("zh-HK", "ui.text.userroletable.message", "角色用戶表"),

        new("en-US", "ui.text.usertype.label", "User type"),
        new("ja-JP", "ui.text.usertype.label", "ユーザータイプ"),
        new("zh-CN", "ui.text.usertype.label", "用户类型"),
        new("zh-HK", "ui.text.usertype.label", "用戶類型"),

        new("en-US", "ui.text.usertypecontainsspecialcharactersple.invalid", "User type contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.usertypecontainsspecialcharactersple.invalid", "ユーザータイプに特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.usertypecontainsspecialcharactersple.invalid", "用户类型包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.usertypecontainsspecialcharactersple.invalid", "用戶類型包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.userverified.success", "User verified"),
        new("ja-JP", "ui.text.userverified.success", "ユーザー情報の検証が完了しました"),
        new("zh-CN", "ui.text.userverified.success", "用户信息验证完成"),
        new("zh-HK", "ui.text.userverified.success", "用戶資訊驗證完成"),

        new("en-US", "ui.text.userverifiedsigninuser.message", "User verified Sign inUser"),
        new("ja-JP", "ui.text.userverifiedsigninuser.message", "ユーザー情報の検証が完了しました ログインユーザー"),
        new("zh-CN", "ui.text.userverifiedsigninuser.message", "用户信息验证完成 登录用户"),
        new("zh-HK", "ui.text.userverifiedsigninuser.message", "用戶資訊驗證完成 登入用戶"),

        new("en-US", "ui.text.version.message", "Version"),
        new("ja-JP", "ui.text.version.message", "バージョン"),
        new("zh-CN", "ui.text.version.message", "版本"),
        new("zh-HK", "ui.text.version.message", "版本"),

        new("en-US", "ui.text.versionversion.message", "Version {Version}"),
        new("ja-JP", "ui.text.versionversion.message", "バージョン {Version}"),
        new("zh-CN", "ui.text.versionversion.message", "版本 {Version}"),
        new("zh-HK", "ui.text.versionversion.message", "版本 {Version}"),

        new("en-US", "ui.text.videomemory.label", "Video memory"),
        new("ja-JP", "ui.text.videomemory.label", "ビデオメモリ"),
        new("zh-CN", "ui.text.videomemory.label", "显存"),
        new("zh-HK", "ui.text.videomemory.label", "顯存"),

        new("en-US", "ui.text.videoprocessor.label", "Processor"),
        new("ja-JP", "ui.text.videoprocessor.label", "プロセッサ"),
        new("zh-CN", "ui.text.videoprocessor.label", "处理器"),
        new("zh-HK", "ui.text.videoprocessor.label", "處理器"),

        new("en-US", "ui.text.viewlicense.hint", "License"),
        new("ja-JP", "ui.text.viewlicense.hint", "ライセンス"),
        new("zh-CN", "ui.text.viewlicense.hint", "查看许可"),
        new("zh-HK", "ui.text.viewlicense.hint", "查看許可"),

        new("en-US", "ui.text.viewlicense.menu", "License"),
        new("ja-JP", "ui.text.viewlicense.menu", "ライセンス"),
        new("zh-CN", "ui.text.viewlicense.menu", "查看许可"),
        new("zh-HK", "ui.text.viewlicense.menu", "查看許可"),

        new("en-US", "ui.text.viewmanual.menu", "View guide"),
        new("ja-JP", "ui.text.viewmanual.menu", "マニュアルを表示"),
        new("zh-CN", "ui.text.viewmanual.menu", "查看手册"),
        new("zh-HK", "ui.text.viewmanual.menu", "查看手冊"),

        new("en-US", "ui.text.volumelabel.label", "Volume label"),
        new("ja-JP", "ui.text.volumelabel.label", "ボリュームラベル"),
        new("zh-CN", "ui.text.volumelabel.label", "卷标"),
        new("zh-HK", "ui.text.volumelabel.label", "卷標"),

        new("en-US", "ui.text.wednesday.message", "Wednesday"),
        new("ja-JP", "ui.text.wednesday.message", "水曜日"),
        new("zh-CN", "ui.text.wednesday.message", "星期三"),
        new("zh-HK", "ui.text.wednesday.message", "星期三"),

        new("en-US", "ui.text.weekly.message", "Weekly"),
        new("ja-JP", "ui.text.weekly.message", "毎週"),
        new("zh-CN", "ui.text.weekly.message", "每周"),
        new("zh-HK", "ui.text.weekly.message", "每周"),

        new("en-US", "ui.text.weeklyformatweekdaysclockstartsdateyyyymmdd.message", "Weekly {FormatWeekDays()} {clock} starts {Date:yyyy-MM-dd}"),
        new("ja-JP", "ui.text.weeklyformatweekdaysclockstartsdateyyyymmdd.message", "毎週 {FormatWeekDays()}  {clock}  開始 {Date:yyyy-MM-dd}"),
        new("zh-CN", "ui.text.weeklyformatweekdaysclockstartsdateyyyymmdd.message", "每周 {FormatWeekDays()}  {clock}  开始 {Date:yyyy-MM-dd}"),
        new("zh-HK", "ui.text.weeklyformatweekdaysclockstartsdateyyyymmdd.message", "每周 {FormatWeekDays()}  {clock}  開始 {Date:yyyy-MM-dd}"),

        new("en-US", "ui.text.welcome.label", "Welcome"),
        new("ja-JP", "ui.text.welcome.label", "ようこそ"),
        new("zh-CN", "ui.text.welcome.label", "欢迎"),
        new("zh-HK", "ui.text.welcome.label", "歡迎"),

        new("en-US", "ui.text.whethertogrant.confirm", "Granted"),
        new("ja-JP", "ui.text.whethertogrant.confirm", "付与済みかどうか"),
        new("zh-CN", "ui.text.whethertogrant.confirm", "是否授予"),
        new("zh-HK", "ui.text.whethertogrant.confirm", "是否授予"),

        new("en-US", "ui.text.wideningtablecolumnnotcompleted.error", "Widening {Table}.{Column} Not completed"),
        new("ja-JP", "ui.text.wideningtablecolumnnotcompleted.error", "{Table}.{Column}の幅広げが未完了"),
        new("zh-CN", "ui.text.wideningtablecolumnnotcompleted.error", "加宽 {Table}.{Column} 未完成"),
        new("zh-HK", "ui.text.wideningtablecolumnnotcompleted.error", "加寬 {Table}.{Column} 未完成"),

        new("en-US", "ui.text.widthandheightmustbepositive.message", "Width and height must be positive."),
        new("ja-JP", "ui.text.widthandheightmustbepositive.message", "幅と高さは正の値でなければなりません。"),
        new("zh-CN", "ui.text.widthandheightmustbepositive.message", "宽高必须为正。"),
        new("zh-HK", "ui.text.widthandheightmustbepositive.message", "寬高必須為正。"),

        new("en-US", "ui.text.workcenter.message", "Work center"),
        new("ja-JP", "ui.text.workcenter.message", "作業区"),
        new("zh-CN", "ui.text.workcenter.message", "工作中心"),
        new("zh-HK", "ui.text.workcenter.message", "工作中心"),

        new("en-US", "ui.text.workcentercontainsspecialcharactersp.invalid", "Work center contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.workcentercontainsspecialcharactersp.invalid", "作業区に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.workcentercontainsspecialcharactersp.invalid", "工作中心包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.workcentercontainsspecialcharactersp.invalid", "工作中心包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.workingdirectory.hint", "Folder"),
        new("ja-JP", "ui.text.workingdirectory.hint", "フォルダー"),
        new("zh-CN", "ui.text.workingdirectory.hint", "工作目录"),
        new("zh-HK", "ui.text.workingdirectory.hint", "工作目錄"),

        new("en-US", "ui.text.workingdirectory.menu", "Folder"),
        new("ja-JP", "ui.text.workingdirectory.menu", "フォルダー"),
        new("zh-CN", "ui.text.workingdirectory.menu", "工作目录"),
        new("zh-HK", "ui.text.workingdirectory.menu", "工作目錄"),

        new("en-US", "ui.text.workingmodemodename.message", "Working mode: {modeName}"),
        new("ja-JP", "ui.text.workingmodemodename.message", "動作モード: {modeName}"),
        new("zh-CN", "ui.text.workingmodemodename.message", "工作模式：{modeName}"),
        new("zh-HK", "ui.text.workingmodemodename.message", "工作模式：{modeName}"),

        new("en-US", "ui.text.workorder.message", "Work order"),
        new("ja-JP", "ui.text.workorder.message", "作業指図"),
        new("zh-CN", "ui.text.workorder.message", "工单"),
        new("zh-HK", "ui.text.workorder.message", "工單"),

        new("en-US", "ui.text.workordercontainsspecialcharacterspl.invalid", "Work order contains special characters. Please revise and try again."),
        new("ja-JP", "ui.text.workordercontainsspecialcharacterspl.invalid", "作業指図に特殊文字が含まれています。修正してから再試行してください。"),
        new("zh-CN", "ui.text.workordercontainsspecialcharacterspl.invalid", "工单包含特殊字符，请修改后重试。"),
        new("zh-HK", "ui.text.workordercontainsspecialcharacterspl.invalid", "工單包含特殊字元，請修改後重試。"),

        new("en-US", "ui.text.workorderserialnumber.message", "Work order serial number"),
        new("ja-JP", "ui.text.workorderserialnumber.message", "作業指示書のシリアル番号"),
        new("zh-CN", "ui.text.workorderserialnumber.message", "工单序列号"),
        new("zh-HK", "ui.text.workorderserialnumber.message", "工單序列號"),

        new("en-US", "ui.text.writingtotaktwpfmesaccdbfilelogfailedfilefile.error", "Writing to Takt_Wpf_MesAccdb_FileLog failed file={File}"),
        new("ja-JP", "ui.text.writingtotaktwpfmesaccdbfilelogfailedfilefile.error", "Takt_Wpf_MesAccdb_FileLogへの書き込みに失敗しました ファイル={File}"),
        new("zh-CN", "ui.text.writingtotaktwpfmesaccdbfilelogfailedfilefile.error", "写入 Takt_Wpf_MesAccdb_FileLog 失败 文件={File}"),
        new("zh-HK", "ui.text.writingtotaktwpfmesaccdbfilelogfailedfilefile.error", "寫入 Takt_Wpf_MesAccdb_FileLog 失敗 檔案={File}"),

        new("en-US", "ui.text.writingtotaktwpfmesaccdboperlogfailed.error", "Writing to Takt_Wpf_MesAccdb_OperLog failed"),
        new("ja-JP", "ui.text.writingtotaktwpfmesaccdboperlogfailed.error", "Takt_Wpf_MesAccdb_OperLogへの書き込みに失敗しました"),
        new("zh-CN", "ui.text.writingtotaktwpfmesaccdboperlogfailed.error", "写入 Takt_Wpf_MesAccdb_OperLog 失败"),
        new("zh-HK", "ui.text.writingtotaktwpfmesaccdboperlogfailed.error", "寫入 Takt_Wpf_MesAccdb_OperLog 失敗"),

        new("en-US", "ui.text.wronglocalpassworddpapidecryptionfailedt790b16.error", "Wrong local password: DPAPI decryption failed. The current Windows user cannot decrypt the ciphertext. Please use the same user who runs this program to execute pwd\\protect-pwd.bat to rewrite it."),
        new("ja-JP", "ui.text.wronglocalpassworddpapidecryptionfailedt790b16.error", "ローカル パスワードが間違っています: DPAPI の復号化に失敗しました。現在の Windows ユーザーは暗号文を復号化できません。このプログラムを実行しているユーザーと同じユーザーで pwd\\protect-pwd.bat を実行し、書き換えてください。"),
        new("zh-CN", "ui.text.wronglocalpassworddpapidecryptionfailedt790b16.error", "本地密码错误：DPAPI 解密失败。当前 Windows 用户解不开该密文，请用运行本程序的同一用户执行 pwd\\protect-pwd.bat 重写。"),
        new("zh-HK", "ui.text.wronglocalpassworddpapidecryptionfailedt790b16.error", "本地密碼錯誤：DPAPI 解密失敗。目前 Windows 用戶解不開該密文，請用運行本程式的同一用戶執行 pwd\\protect-pwd.bat 重寫。"),

        new("en-US", "ui.text.wronglocalpassworddpapidecryptionsuccesse9d000.error", "Wrong local password: DPAPI decryption successful but plaintext is empty."),
        new("ja-JP", "ui.text.wronglocalpassworddpapidecryptionsuccesse9d000.error", "ローカル パスワードが間違っています: DPAPI 復号化は成功しましたが、プレーンテキストが空です。"),
        new("zh-CN", "ui.text.wronglocalpassworddpapidecryptionsuccesse9d000.error", "本地密码错误：DPAPI 解密成功但明文为空。"),
        new("zh-HK", "ui.text.wronglocalpassworddpapidecryptionsuccesse9d000.error", "本地密碼錯誤：DPAPI 解密成功但明文為空。"),

        new("en-US", "ui.text.wronglocalpasswordthepasswordisemptyafte6ffad5.error", "Wrong local password: the password is empty after decryption."),
        new("ja-JP", "ui.text.wronglocalpasswordthepasswordisemptyafte6ffad5.error", "ローカル パスワードが間違っています: 復号化後のパスワードは空です。"),
        new("zh-CN", "ui.text.wronglocalpasswordthepasswordisemptyafte6ffad5.error", "本地密码错误：解密后密码为空。"),
        new("zh-HK", "ui.text.wronglocalpasswordthepasswordisemptyafte6ffad5.error", "本地密碼錯誤：解密後密碼為空。"),

        new("en-US", "ui.text.xlsx.message", "Only xlsx files can be imported."),
        new("ja-JP", "ui.text.xlsx.message", "xlsx ファイルのみインポートできます。"),
        new("zh-CN", "ui.text.xlsx.message", "只支持导入 xlsx 文件。"),
        new("zh-HK", "ui.text.xlsx.message", "只支援匯入 xlsx 檔案。"),

        new("en-US", "ui.text.year.message", "Year"),
        new("ja-JP", "ui.text.year.message", "年"),
        new("zh-CN", "ui.text.year.message", "年"),
        new("zh-HK", "ui.text.year.message", "年"),

        new("en-US", "ui.text.yes.label", "Yes"),
        new("ja-JP", "ui.text.yes.label", "はい"),
        new("zh-CN", "ui.text.yes.label", "是"),
        new("zh-HK", "ui.text.yes.label", "是"),

        new("en-US", "ui.text.yes.message", "Yes"),
        new("ja-JP", "ui.text.yes.message", "はい"),
        new("zh-CN", "ui.text.yes.message", "是"),
        new("zh-HK", "ui.text.yes.message", "是"),

        new("en-US", "ui.text.yyyymmdd8.invalid", "Release date (yyyyMMdd) cannot exceed 8 characters"),
        new("ja-JP", "ui.text.yyyymmdd8.invalid", "発行日（yyyyMMdd）は8文字を超えることはできません"),
        new("zh-CN", "ui.text.yyyymmdd8.invalid", "发行日期（yyyyMMdd）长度不能超过8个字符"),
        new("zh-HK", "ui.text.yyyymmdd8.invalid", "發行日期（yyyyMMdd）長度不能超過8個字元"),

    ];

    /// <summary>
    /// 生成界面翻译种子。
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
            rows.Add(Row(item.LanguageCode, item.Key, item.Value, sort++));

        return rows;
    }

    /// <summary>
    /// 构造一条翻译种子。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="transValue">
    /// 翻译值。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    private static TaktAccdbTranslation Row(string languageCode, string transKey, string transValue, int sortOrder) =>
        new()
        {
            LanguageCode = languageCode,
            TransKey = transKey,
            TransValue = transValue,
            Module = "Ui",
            Description = "界面文案",
            SortOrder = sortOrder
        };
}

/// <summary>
/// 一条界面翻译种子。
/// </summary>
/// <param name="LanguageCode">
/// 语言代码。
/// </param>
/// <param name="Key">
/// 翻译键。
/// </param>
/// <param name="Value">
/// 译文。
/// </param>
internal readonly record struct TaktUiText(string LanguageCode, string Key, string Value);
