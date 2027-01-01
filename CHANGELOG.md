## [0.1.0.1] - 2027-01-01

### Bug Fixes
- 回填 app.manifest 版本号至 0.1.0.1，并写入同步后递增 Release 规则 — 2027-01-01

本次提交覆盖当前工程全部应入库改动。

- app.manifest 的 assemblyIdentity version 回填为 0.1.0.1，与 Directory.Build.props 一致。
- 远程同步规则改为五个项目，并要求每次有提交后递增版本、回填相关文件、推送 v* 标签更新 GitHub Release。

- 恢复 GitHub Actions 的 permissions 键，使快照与 changelog 工作流可运行 — 2026-12-31

- 上传统计按空行排除、C100 全量与 item 的 H100 分开计数 — 2026-12-29

本次提交覆盖当前工程全部未入库改动，并记录当前工程已落地的全局更新。

- 上传完成邮件、界面汇总与文件日志改为使用实际同步行数；新增与更新之和必须等于该同步行数。
- 空行不写入、不统计。ec / ec_sub 跳过设变号为空的行；model 跳过物料为空的行。
- 除 item 外，有工厂列的文件只处理并统计 C100：order、serial、st。
- item 的 C100 全量写入并统计全部品目类型，不再只限 ROH、FERT、HALB。
- item 的 H100 仍只覆盖已有 C100 物料的检查标识，并单独统计；H100 没有新增，完成报告只列出同步行数与更新数。
- item 完成邮件按 C100、H100 分开列出：C100 写总数、新增、更新；H100 写总数与更新。
- 用户表以 UserCode 为登录唯一键，UserName 为用户名称，并维护 NickName、Email；角色用户按 UserCode 关联。
- 登录前文案使用 TaktPreLogin 四语言卫星资源；运行日志写入 Logs；主窗口最小化到系统托盘。
- 手工执行时执行日志延后滚动到末行，避免 DataGrid 行尚未生成时崩溃。
- 上传完成邮件主题为 [DB生产数据-文件名] 日期 上传报告；设变通知主题为 [设变DB系统] 日期 您有新的设变请及时处理。
- 已打版本标签 v0.1.0.0 并创建 GitHub Release；Changelog 工作流按提交历史写入完整更新提要。



### Features
- 递增版本号至 0.1.0.1，回填 Directory.Build.props 与文档 — 2026-12-31

- 拆分登录与运行日志，表格显示原始值，操作列按按钮40宽，并更新文档截图 — 2026-12-31

- WinUI 化重构、Language 改 Culture 多语言、打包 Permissions 参数修正 — 2026-12-30


## [0.1.0.0] - 2026-12-28

### Features
- 打版本标签并创建 GitHub Release，CHANGELOG 写入完整更新提要 — 2026-12-28

本次提交覆盖当前工程全部未入库改动。

- 新增 Release 工作流：推送 v* 标签后，按 cliff.toml 生成当前版本的完整更新提要，并创建 GitHub Release。
- Changelog 工作流改为识别 v* 标签，按版本生成 CHANGELOG.md，不再把全部提交都写成 unreleased。
- cliff.toml 为每条提交写入标题、完整正文提要与日期，去掉 Co-authored-by 页脚。
- 版本标签与 Directory.Build.props 的 Version 对应，首个版本为 v0.1.0.0。

- 同步用户编码、登录前多语言、Logs 日志、托盘最小化、执行日志滚动与邮件主题 — 2026-12-28

本次提交覆盖当前工程全部未入库改动，不只邮件主题。

- 用户表改为 UserCode 作为登录唯一键（nvarchar 20），UserName 改为用户名称（nvarchar 100），并增加 NickName、Email；角色用户按 UserCode 关联；种子按 UserCode 插入，已存在不改写业务字段。
- 登录页按用户编码登录；权限页维护用户编码、用户名称、昵称、邮件；当前用户、RBAC、用户服务与校验同步这些字段。
- 登录前文案改为 TaktPreLogin.zh-CN、zh-HK、en-US、ja-JP 卫星资源，由 TaktPreLoginText 读取；项目默认资源语言为 zh-CN。
- 运行日志目录改为 Logs；格式化日志保留末尾换行，一条记录一行且时间戳在前；运行日志读取同步 Logs。
- 发布脚本与安装包同步创建并可写 Logs；gitignore 忽略 **/Logs/。
- 主窗口最小化后隐藏到系统托盘，托盘可恢复或退出；截图模式不进托盘。
- 启动对话框、登录记住、本地化、语言字典、界面目录、实体目录、菜单种子同步当前键；帮助文案改为文档/许可；日文关于使用概要。
- 输入、SQL、正则与审计基类收紧；语言服务与菜单服务按当前键维护。
- 手工执行时执行日志延后滚动到末行，避免 DataGrid 在行尚未生成时崩溃。
- 上传完成邮件主题为 [DB生产数据-文件名] 日期 上传报告，文件名不含扩展名，例如 [DB生产数据-item]；发件显示名保持 DTA IT部 - DB生产数据。
- 设变通知主题为 [设变DB系统] 日期 您有新的设变请及时处理。
- 邮件示例、README 与 zh-CN、zh-HK、en-US、ja-JP 手册同步上述主题与帮助文案。

- 同步当前完整工程、权限多语言与远程同步规则 — 2026-12-28

将本地已完成的 WinUI 业务、启动语言与译文回退一并入库，便于远程仓库与工作区保持一致。

- 生产数据工程首推（WinUI 壳、多目标、Actions） — 2026-12-18

同步本地完整工程；覆盖远程占位 Initial commit。


