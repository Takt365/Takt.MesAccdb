// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Constants
// 文件名称：TaktPermCodes.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：MesAccdb 权限编码与菜单编码。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// MesAccdb 权限编码。
/// </summary>
/// <remarks>
/// 权限标识全部小写，最少四段。
/// 目录：dir:mesaccdb:{业务}:list。
/// 菜单：menu:mesaccdb:{业务}:list。
/// 按钮：btn:mesaccdb:{业务}:{动作}。
/// 菜单编码：目录 DIR_，菜单 MENU_，按钮 BTN_。
/// </remarks>
public static class TaktPermCodes
{
    /// <summary>
    /// 种子超级用户用户编码。
    /// </summary>
    public const string UserAdmin = "admin";

    /// <summary>
    /// 种子普通用户编码 100313。
    /// </summary>
    public const string UserEndUser100313 = "100313";

    /// <summary>
    /// 种子普通用户编码 100315。
    /// </summary>
    public const string UserEndUser100315 = "100315";

    /// <summary>
    /// 种子终端用户。
    /// </summary>
    /// <remarks>
    /// 角色编码为 enduser，显示名称为终端用户。
    /// </remarks>
    public static readonly string[] EndUsers = [UserEndUser100313, UserEndUser100315];

    /// <summary>
    /// 种子来宾用户编码。
    /// </summary>
    /// <remarks>
    /// 角色编码为 guest，显示名称为来宾用户。
    /// </remarks>
    public const string UserGuest = "guest";

    /// <summary>
    /// 顶级菜单父 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单如主页、系统设置的 ParentId 统一为 1。
    /// </remarks>
    public const long RootParentId = 1;

    /// <summary>
    /// 业务领域。
    /// </summary>
    public const string Domain = "mesaccdb";

    /// <summary>
    /// 身份认证按钮权限前缀。
    /// </summary>
    /// <remarks>
    /// 值为 btn:mesaccdb:perm:。
    /// </remarks>
    public const string BtnPermPrefix = "btn:mesaccdb:perm:";

    /// <summary>
    /// 身份认证菜单编码。
    /// </summary>
    public const string MenuCodeIdentity = "DIR_MESACCDB_IDENTITY";

    /// <summary>
    /// 系统帮助菜单编码。
    /// </summary>
    public const string MenuCodeHelp = "DIR_MESACCDB_HELP";

    /// <summary>
    /// 主页菜单编码。
    /// </summary>
    public const string MenuCodeHome = "MENU_MESACCDB_HOME";

    /// <summary>
    /// 主页。
    /// </summary>
    /// <remarks>
    /// 值为 menu:mesaccdb:home:list。
    /// </remarks>
    public const string MenuHome = "menu:mesaccdb:home:list";

    /// <summary>
    /// 系统设置。
    /// </summary>
    /// <remarks>
    /// 值为 dir:mesaccdb:settings:list。
    /// 页面内 FTP 服务器、工作目录、系统参数、密码管理使用对应菜单权限。
    /// </remarks>
    public const string MenuSettings = "dir:mesaccdb:settings:list";

    /// <summary>
    /// FTP服务器。
    /// </summary>
    public const string MenuFtp = "menu:mesaccdb:ftp:list";

    /// <summary>
    /// 工作目录。
    /// </summary>
    public const string MenuDirs = "menu:mesaccdb:dirs:list";

    /// <summary>
    /// 系统参数。
    /// </summary>
    /// <remarks>
    /// 值为 menu:mesaccdb:params:list。
    /// ACE 与数据库信息。
    /// </remarks>
    public const string MenuParams = "menu:mesaccdb:params:list";

    /// <summary>
    /// 密码管理。
    /// </summary>
    /// <remarks>
    /// 值为 menu:mesaccdb:passwords:list。
    /// </remarks>
    public const string MenuPasswords = "menu:mesaccdb:passwords:list";

    /// <summary>
    /// 测试数据库连接。
    /// </summary>
    /// <remarks>
    /// 值为 btn:mesaccdb:system:test。挂在系统参数菜单下。
    /// </remarks>
    public const string ActionSystemTest = "btn:mesaccdb:system:test";

    /// <summary>
    /// 系统信息。
    /// </summary>
    /// <remarks>
    /// 值为 menu:mesaccdb:system:list。
    /// 帮助选择器栏末尾的系统信息。
    /// </remarks>
    public const string MenuSystem = "menu:mesaccdb:system:list";

    /// <summary>
    /// 系统日志。
    /// </summary>
    public const string MenuLog = "dir:mesaccdb:log:list";

    /// <summary>
    /// 登录日志菜单。
    /// </summary>
    /// <remarks>
    /// 权限码：menu:mesaccdb:loglogin:list。
    /// </remarks>
    public const string MenuLogLogin = "menu:mesaccdb:loglogin:list";

    /// <summary>
    /// 操作日志。
    /// </summary>
    public const string MenuLogOper = "menu:mesaccdb:logoper:list";

    /// <summary>
    /// 文件日志。
    /// </summary>
    public const string MenuLogFile = "menu:mesaccdb:logfile:list";

    /// <summary>
    /// 执行日志。
    /// </summary>
    public const string MenuLogRun = "menu:mesaccdb:logrun:list";

    /// <summary>
    /// 定时任务。
    /// </summary>
    public const string MenuSchedule = "menu:mesaccdb:schedule:list";

    /// <summary>
    /// 身份认证。
    /// </summary>
    public const string MenuPerm = "dir:mesaccdb:perm:list";

    /// <summary>
    /// 系统用户。
    /// </summary>
    public const string MenuUser = "menu:mesaccdb:user:list";

    /// <summary>
    /// 系统菜单。
    /// </summary>
    public const string MenuCatalog = "menu:mesaccdb:menu:list";

    /// <summary>
    /// 系统角色。
    /// </summary>
    public const string MenuRole = "menu:mesaccdb:role:list";

    /// <summary>
    /// 用户角色。
    /// </summary>
    public const string MenuUserRole = "menu:mesaccdb:userrole:list";

    /// <summary>
    /// 角色菜单。
    /// </summary>
    public const string MenuRoleMenu = "menu:mesaccdb:rolemenu:list";

    /// <summary>
    /// 本地化菜单编码。
    /// </summary>
    public const string MenuCodeLocale = "DIR_MESACCDB_LOCALE";

    /// <summary>
    /// 本地化。
    /// </summary>
    /// <remarks>
    /// 值为 dir:mesaccdb:locale:list。
    /// 页面内本地化语言、本地化翻译使用对应菜单权限。
    /// </remarks>
    public const string MenuLocale = "dir:mesaccdb:locale:list";

    /// <summary>
    /// 本地化语言。
    /// </summary>
    public const string MenuCulture = "menu:mesaccdb:culture:list";

    /// <summary>
    /// 本地化翻译。
    /// </summary>
    public const string MenuTranslation = "menu:mesaccdb:translation:list";

    /// <summary>
    /// 系统帮助。
    /// </summary>
    public const string MenuHelp = "dir:mesaccdb:help:list";

    /// <summary>
    /// 文档。
    /// </summary>
    public const string MenuHelpDoc = "menu:mesaccdb:helpdoc:list";

    /// <summary>
    /// 查看许可。
    /// </summary>
    public const string MenuHelpLicense = "menu:mesaccdb:helplicense:list";

    /// <summary>
    /// 关于生产数据。
    /// </summary>
    public const string MenuHelpAbout = "menu:mesaccdb:helpabout:list";

    /// <summary>
    /// 测试FTP。
    /// </summary>
    public const string ActionFtpTest = "btn:mesaccdb:ftp:test";

    /// <summary>
    /// 切换工作目录。
    /// </summary>
    public const string ActionDirsSwitch = "btn:mesaccdb:dirs:switch";

    /// <summary>
    /// 更新数据库密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:mesaccdb:passwords:database。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsDatabase = "btn:mesaccdb:passwords:database";

    /// <summary>
    /// 更新FTP密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:mesaccdb:passwords:ftp。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsFtp = "btn:mesaccdb:passwords:ftp";

    /// <summary>
    /// 更新上传邮件密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:mesaccdb:passwords:uploadmail。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsUploadMail = "btn:mesaccdb:passwords:uploadmail";

    /// <summary>
    /// 更新设变邮件密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:mesaccdb:passwords:Ecnmail。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsEcnMail = "btn:mesaccdb:passwords:Ecnmail";

    /// <summary>
    /// 启动或停止定时。
    /// </summary>
    public const string ActionScheduleToggle = "btn:mesaccdb:schedule:toggle";

    /// <summary>
    /// 手工执行。
    /// </summary>
    public const string ActionScheduleRun = "btn:mesaccdb:schedule:run";

    /// <summary>
    /// 手工压缩。
    /// </summary>
    public const string ActionScheduleCompress = "btn:mesaccdb:schedule:compress";

    /// <summary>
    /// 查询执行日志。
    /// </summary>
    public const string ActionScheduleQuery = "btn:mesaccdb:schedule:query";

    /// <summary>
    /// FTP 下载。
    /// </summary>
    public const string ActionScheduleDownload = "btn:mesaccdb:schedule:download";

    /// <summary>
    /// 上传数据库。
    /// </summary>
    public const string ActionScheduleUpload = "btn:mesaccdb:schedule:upload";

    /// <summary>
    /// 发送通知邮件。
    /// </summary>
    public const string ActionScheduleSend = "btn:mesaccdb:schedule:send";

    /// <summary>
    /// 系统用户查询。
    /// </summary>
    public const string ActionUserQuery = "btn:mesaccdb:user:query";

    /// <summary>
    /// 系统用户重置。
    /// </summary>
    public const string ActionUserReset = "btn:mesaccdb:user:reset";

    /// <summary>
    /// 系统用户刷新。
    /// </summary>
    public const string ActionUserReload = "btn:mesaccdb:user:reload";

    /// <summary>
    /// 系统用户新增。
    /// </summary>
    public const string ActionUserCreate = "btn:mesaccdb:user:create";

    /// <summary>
    /// 系统用户更新。
    /// </summary>
    public const string ActionUserUpdate = "btn:mesaccdb:user:update";

    /// <summary>
    /// 系统用户删除。
    /// </summary>
    public const string ActionUserDelete = "btn:mesaccdb:user:delete";

    /// <summary>
    /// 系统用户导入。
    /// </summary>
    public const string ActionUserImport = "btn:mesaccdb:user:import";

    /// <summary>
    /// 系统用户导出。
    /// </summary>
    public const string ActionUserExport = "btn:mesaccdb:user:export";

    /// <summary>
    /// 系统菜单查询。
    /// </summary>
    public const string ActionMenuQuery = "btn:mesaccdb:menu:query";

    /// <summary>
    /// 系统菜单重置。
    /// </summary>
    public const string ActionMenuReset = "btn:mesaccdb:menu:reset";

    /// <summary>
    /// 系统菜单刷新。
    /// </summary>
    public const string ActionMenuReload = "btn:mesaccdb:menu:reload";

    /// <summary>
    /// 系统菜单新增。
    /// </summary>
    public const string ActionMenuCreate = "btn:mesaccdb:menu:create";

    /// <summary>
    /// 系统菜单更新。
    /// </summary>
    public const string ActionMenuUpdate = "btn:mesaccdb:menu:update";

    /// <summary>
    /// 系统菜单删除。
    /// </summary>
    public const string ActionMenuDelete = "btn:mesaccdb:menu:delete";

    /// <summary>
    /// 系统菜单导入。
    /// </summary>
    public const string ActionMenuImport = "btn:mesaccdb:menu:import";

    /// <summary>
    /// 系统菜单导出。
    /// </summary>
    public const string ActionMenuExport = "btn:mesaccdb:menu:export";

    /// <summary>
    /// 系统角色查询。
    /// </summary>
    public const string ActionRoleQuery = "btn:mesaccdb:role:query";

    /// <summary>
    /// 系统角色重置。
    /// </summary>
    public const string ActionRoleReset = "btn:mesaccdb:role:reset";

    /// <summary>
    /// 系统角色刷新。
    /// </summary>
    public const string ActionRoleReload = "btn:mesaccdb:role:reload";

    /// <summary>
    /// 系统角色新增。
    /// </summary>
    public const string ActionRoleCreate = "btn:mesaccdb:role:create";

    /// <summary>
    /// 系统角色更新。
    /// </summary>
    public const string ActionRoleUpdate = "btn:mesaccdb:role:update";

    /// <summary>
    /// 系统角色删除。
    /// </summary>
    public const string ActionRoleDelete = "btn:mesaccdb:role:delete";

    /// <summary>
    /// 系统角色导入。
    /// </summary>
    public const string ActionRoleImport = "btn:mesaccdb:role:import";

    /// <summary>
    /// 系统角色导出。
    /// </summary>
    public const string ActionRoleExport = "btn:mesaccdb:role:export";

    /// <summary>
    /// 用户角色查询。
    /// </summary>
    public const string ActionUserRoleQuery = "btn:mesaccdb:userrole:query";

    /// <summary>
    /// 用户角色重置。
    /// </summary>
    public const string ActionUserRoleReset = "btn:mesaccdb:userrole:reset";

    /// <summary>
    /// 用户角色刷新。
    /// </summary>
    public const string ActionUserRoleReload = "btn:mesaccdb:userrole:reload";

    /// <summary>
    /// 用户角色新增。
    /// </summary>
    public const string ActionUserRoleCreate = "btn:mesaccdb:userrole:create";

    /// <summary>
    /// 用户角色更新。
    /// </summary>
    public const string ActionUserRoleUpdate = "btn:mesaccdb:userrole:update";

    /// <summary>
    /// 用户角色删除。
    /// </summary>
    public const string ActionUserRoleDelete = "btn:mesaccdb:userrole:delete";

    /// <summary>
    /// 用户角色导入。
    /// </summary>
    public const string ActionUserRoleImport = "btn:mesaccdb:userrole:import";

    /// <summary>
    /// 用户角色导出。
    /// </summary>
    public const string ActionUserRoleExport = "btn:mesaccdb:userrole:export";

    /// <summary>
    /// 用户角色分配。
    /// </summary>
    public const string ActionUserRoleAssign = "btn:mesaccdb:userrole:assign";

    /// <summary>
    /// 角色菜单查询。
    /// </summary>
    public const string ActionRoleMenuQuery = "btn:mesaccdb:rolemenu:query";

    /// <summary>
    /// 角色菜单重置。
    /// </summary>
    public const string ActionRoleMenuReset = "btn:mesaccdb:rolemenu:reset";

    /// <summary>
    /// 角色菜单刷新。
    /// </summary>
    public const string ActionRoleMenuReload = "btn:mesaccdb:rolemenu:reload";

    /// <summary>
    /// 角色菜单新增。
    /// </summary>
    public const string ActionRoleMenuCreate = "btn:mesaccdb:rolemenu:create";

    /// <summary>
    /// 角色菜单更新。
    /// </summary>
    public const string ActionRoleMenuUpdate = "btn:mesaccdb:rolemenu:update";

    /// <summary>
    /// 角色菜单删除。
    /// </summary>
    public const string ActionRoleMenuDelete = "btn:mesaccdb:rolemenu:delete";

    /// <summary>
    /// 角色菜单导入。
    /// </summary>
    public const string ActionRoleMenuImport = "btn:mesaccdb:rolemenu:import";

    /// <summary>
    /// 角色菜单导出。
    /// </summary>
    public const string ActionRoleMenuExport = "btn:mesaccdb:rolemenu:export";

    /// <summary>
    /// 角色菜单授权。
    /// </summary>
    public const string ActionRoleMenuGrant = "btn:mesaccdb:rolemenu:grant";

    /// <summary>
    /// 本地化语言查询。
    /// </summary>
    public const string ActionCultureQuery = "btn:mesaccdb:culture:query";

    /// <summary>
    /// 本地化语言刷新。
    /// </summary>
    public const string ActionCultureReload = "btn:mesaccdb:culture:reload";

    /// <summary>
    /// 本地化语言新增。
    /// </summary>
    public const string ActionCultureCreate = "btn:mesaccdb:culture:create";

    /// <summary>
    /// 本地化语言更新。
    /// </summary>
    public const string ActionCultureUpdate = "btn:mesaccdb:culture:update";

    /// <summary>
    /// 本地化语言删除。
    /// </summary>
    public const string ActionCultureDelete = "btn:mesaccdb:culture:delete";

    /// <summary>
    /// 本地化语言导入。
    /// </summary>
    public const string ActionCultureImport = "btn:mesaccdb:culture:import";

    /// <summary>
    /// 本地化语言导出。
    /// </summary>
    public const string ActionCultureExport = "btn:mesaccdb:culture:export";

    /// <summary>
    /// 本地化翻译查询。
    /// </summary>
    public const string ActionTranslationQuery = "btn:mesaccdb:translation:query";

    /// <summary>
    /// 本地化翻译刷新。
    /// </summary>
    public const string ActionTranslationReload = "btn:mesaccdb:translation:reload";

    /// <summary>
    /// 本地化翻译新增。
    /// </summary>
    public const string ActionTranslationCreate = "btn:mesaccdb:translation:create";

    /// <summary>
    /// 本地化翻译更新。
    /// </summary>
    public const string ActionTranslationUpdate = "btn:mesaccdb:translation:update";

    /// <summary>
    /// 本地化翻译删除。
    /// </summary>
    public const string ActionTranslationDelete = "btn:mesaccdb:translation:delete";

    /// <summary>
    /// 本地化翻译导入。
    /// </summary>
    public const string ActionTranslationImport = "btn:mesaccdb:translation:import";

    /// <summary>
    /// 本地化翻译导出。
    /// </summary>
    public const string ActionTranslationExport = "btn:mesaccdb:translation:export";

    /// <summary>
    /// 查询登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:mesaccdb:loglogin:query。
    /// </remarks>
    public const string ActionLogLoginQuery = "btn:mesaccdb:loglogin:query";

    /// <summary>
    /// 重置登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:mesaccdb:loglogin:reset。
    /// </remarks>
    public const string ActionLogLoginReset = "btn:mesaccdb:loglogin:reset";

    /// <summary>
    /// 刷新登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:mesaccdb:loglogin:reload。
    /// </remarks>
    public const string ActionLogLoginReload = "btn:mesaccdb:loglogin:reload";

    /// <summary>
    /// 导出登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:mesaccdb:loglogin:export。
    /// </remarks>
    public const string ActionLogLoginExport = "btn:mesaccdb:loglogin:export";

    /// <summary>
    /// 删除登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:mesaccdb:loglogin:delete。
    /// </remarks>
    public const string ActionLogLoginDelete = "btn:mesaccdb:loglogin:delete";

    /// <summary>
    /// 操作日志查询。
    /// </summary>
    public const string ActionLogOperQuery = "btn:mesaccdb:logoper:query";

    /// <summary>
    /// 操作日志重置。
    /// </summary>
    public const string ActionLogOperReset = "btn:mesaccdb:logoper:reset";

    /// <summary>
    /// 操作日志刷新。
    /// </summary>
    public const string ActionLogOperReload = "btn:mesaccdb:logoper:reload";

    /// <summary>
    /// 操作日志导出。
    /// </summary>
    public const string ActionLogOperExport = "btn:mesaccdb:logoper:export";

    /// <summary>
    /// 删除操作日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:mesaccdb:logoper:delete。
    /// </remarks>
    public const string ActionLogOperDelete = "btn:mesaccdb:logoper:delete";

    /// <summary>
    /// 文件日志查询。
    /// </summary>
    public const string ActionLogFileQuery = "btn:mesaccdb:logfile:query";

    /// <summary>
    /// 文件日志重置。
    /// </summary>
    public const string ActionLogFileReset = "btn:mesaccdb:logfile:reset";

    /// <summary>
    /// 文件日志刷新。
    /// </summary>
    public const string ActionLogFileReload = "btn:mesaccdb:logfile:reload";

    /// <summary>
    /// 文件日志导出。
    /// </summary>
    public const string ActionLogFileExport = "btn:mesaccdb:logfile:export";

    /// <summary>
    /// 删除文件日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:mesaccdb:logfile:delete。
    /// </remarks>
    public const string ActionLogFileDelete = "btn:mesaccdb:logfile:delete";

    /// <summary>
    /// 执行日志查询。
    /// </summary>
    public const string ActionLogRunQuery = "btn:mesaccdb:logrun:query";

    /// <summary>
    /// 执行日志重置。
    /// </summary>
    public const string ActionLogRunReset = "btn:mesaccdb:logrun:reset";

    /// <summary>
    /// 执行日志刷新。
    /// </summary>
    public const string ActionLogRunReload = "btn:mesaccdb:logrun:reload";

    /// <summary>
    /// 执行日志导出。
    /// </summary>
    public const string ActionLogRunExport = "btn:mesaccdb:logrun:export";

    /// <summary>
    /// 删除执行日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:mesaccdb:logrun:delete。
    /// </remarks>
    public const string ActionLogRunDelete = "btn:mesaccdb:logrun:delete";

    /// <summary>
    /// 重置执行日志查询。
    /// </summary>
    public const string ActionScheduleReset = "btn:mesaccdb:schedule:reset";

    /// <summary>
    /// 刷新执行日志。
    /// </summary>
    public const string ActionScheduleReload = "btn:mesaccdb:schedule:reload";

    /// <summary>
    /// 本地化语言重置。
    /// </summary>
    public const string ActionCultureReset = "btn:mesaccdb:culture:reset";

    /// <summary>
    /// 本地化翻译重置。
    /// </summary>
    public const string ActionTranslationReset = "btn:mesaccdb:translation:reset";

    /// <summary>
    /// 系统信息刷新。
    /// </summary>
    public const string ActionSystemReload = "btn:mesaccdb:system:reload";

    /// <summary>
    /// 菜单 Tag 对应权限编码。
    /// </summary>
    /// <param name="tag">
    /// 导航 Tag。
    /// </param>
    /// <returns>
    /// 权限编码；无对应菜单时为 null。
    /// </returns>
    public static string? MenuCodeForTag(string tag) => tag switch
    {
        "Home" => MenuHome,
        "Settings" => MenuSettings,
        "Ftp" => MenuFtp,
        "Dirs" => MenuDirs,
        "System" => MenuSystem,
        "Log" => MenuLog,
        "LoginLog" => MenuLogLogin,
        "OperLog" => MenuLogOper,
        "FileLog" => MenuLogFile,
        "RunLog" => MenuLogRun,
        "Schedule" => MenuSchedule,
        "Perm" => MenuPerm,
        "User" => MenuUser,
        "Menu" => MenuCatalog,
        "Role" => MenuRole,
        "UserRole" => MenuUserRole,
        "RoleMenu" => MenuRoleMenu,
        "Culture" => MenuLocale,
        "Translation" => MenuTranslation,
        "Locale" => MenuLocale,
        "Help" => MenuHelp,
        "HelpView" => MenuHelpDoc,
        "HelpLicense" => MenuHelpLicense,
        "HelpAbout" => MenuHelpAbout,
        "HelpSystem" => MenuSystem,
        "Params" => MenuParams,
        "Passwords" => MenuPasswords,
        _ => null
    };
}
