# 生产数据

<p align="center">
  <img src="src/Takt.Wpf/Assets/takt-accdb.png" alt="生产数据" width="96" />
</p>

<p align="center"><strong>算节拍 · 调平衡 · 稳产线</strong></p>

从 FTP 下载 accdb，写入 `Sap_Data` 既有生产表，成功后移到备份目录。不建、不改业务表。  
Windows 10.0.17763 或更高 · WinUI 3 · 自包含发布 · 需匹配位数的 ACE

工程名：**Takt.MesAccdb**　版本：**0.1.0.0**　开发者：**Takt365**

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center"><em>左侧：FTP服务器 / 工作目录 / 系统信息 / 定时任务；帮助在栏底</em></p>

[要点](#要点) ·
[安装](#安装) ·
[首次运行](#首次运行) ·
[日常使用](#日常使用) ·
[处理流程](#处理流程) ·
[配置](#配置) ·
[工程结构](#工程结构) ·
[开发与打包](#开发与打包) ·
[帮助](#帮助) ·
[截图](#截图) ·
[许可与致谢](#许可与致谢)

---

## 要点

### 按序落库
`item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model`，键存在则更新，否则新增。

### 成功才清源
落库成功后删除 FTP 源并移到备份；失败留在下载目录，不删远程。

### 定时可配
一次 / 每天 / 每周 / 每月，写入 `MesAccdbTask.xml`；定时开启后手工操作锁定。

---

## 安装

1. 运行 `Takt.MesAccdb-{版本}-win-x86_64.exe` 或 `Takt.MesAccdb-{版本}-win-arm64.exe`，或解压 `artifacts\publish\{tfm}\win-x86` / `win-x64` / `win-arm64` 后运行 `Takt.Wpf.exe`。
2. 确认安装目录已有：
   - `appsettings.json`（`Sap_Data` 连接串）
   - `MesAccdbFtpSetting.xml`
   - `MesAccdbMail.xml`
3. 密码须为 DPAPI 密文（`Takt.Dpapi\pwd`），勿写明文。
4. 本机需安装与程序位数匹配的 **ACE**（Access 引擎）。

目标安装版本：Windows 10.0.17763 或更高。安装程序先核对该机器已安装的 OS、架构、.NET Desktop Runtime 8.0 或更高、匹配位数的 ACE、Visual C++ 可再发行组件；不匹配时提示当前版本、需要版本，以及如何安装和升级。

---

## 首次运行

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center"><em>登录窗：域用户、取消 / 登录</em></p>

1. 启动 → 登录（当前域用户）。
2. **无目录记录时**选择数据根（起点：文档目录）。例如 `C:\takt` → 使用/创建 `DownFile`、`BackFile`，写入 `MesAccdbDirs.xml`；下次自动沿用。
3. 进入主界面。ACE 不匹配时界面会提示下载对应位数驱动，操作按钮不可用。

---

## 日常使用

| 按钮 | 作用 |
|------|------|
| FTP服务器 | 主机 / 远程目录 / 用户；「测试」测连接与列目录 |
| 工作目录 | 下载 / 备份路径；「切换」重选数据根并保存 |
| 系统信息 | ACE / 数据库环境 |
| 定时任务 | 执行计划、定时 / 执行 / 压缩与执行日志 |
| 帮助 | 左侧栏底部手风琴：手册 / 许可 / 关于 |

定时开启后：执行 / 压缩 / 测试 / 切换不可用。

---

## 处理流程

1. 列出 FTP 远程目录（默认 `DTA_ec`）；空则结束。
2. 按序：`item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model`（均为 `.accdb`）。
3. 键存在则更新，否则新增。
4. 成功：删 FTP 源 → 移到备份（`yyyyMMdd_原文件名`，重名 `_1`…）；失败留在下载目录，不删远程。
5. 压缩：定时每月 1 日 `00:00` → `yyyyMM_task.zip`；手工 → `yyyyMM_manual.zip`。
6. 写 `Takt_Wpf_MesAccdb_FileLog`；邮件主题 `[DB生产数据-xxx]`，xxx 为具体文件，例如 `[DB生产数据-item]`。

| 文件 | 表 | 要点 |
|------|-----|------|
| `item.accdb` | `PP_SapMaterial` | 跳过第 1 列；空行不计；`C100` 全量写入并统计；`H100` 只覆盖 C100 的 Z019，单独统计 |
| `ec.accdb` | `PP_SapEcn` | 按设变号；空行不计；新增发设变通知 |
| `ec_sub.accdb` | `PP_SapEcnSub` | 多键唯一；空行不计 |
| `order.accdb` | `PP_SapOrders` | 工厂 `C100`；空行不计 |
| `serial.accdb` | `PP_SapOrderSerial` | 跳过第 1 列；工厂 `C100`；空行不计 |
| `st.accdb` | `PP_SapManhour` | 物料 + 工作中心；工厂 `C100`；空行不计 |
| `model.accdb` | `PP_SapModelDest` | 跳过第 1 列；空行不计 |

`InitDb=true` 只建 `Takt_Wpf_MesAccdb_OperLog`、`Takt_Wpf_MesAccdb_FileLog`。全部 `PP_Sap*` 不参与建改表。

审计：新增写 `Creator` / `CreateTime`；更新写 `Modifier` / `ModifyTime` 且 `isDelete=0`（操作人截断 50 字符）。

---

## 配置

| 文件 | 用途 |
|------|------|
| `appsettings.json` | 连接串、`InitDb`、`Accdb:Files` |
| `MesAccdbFtpSetting.xml` | FTP（密文密码） |
| `MesAccdbMail.xml` | SMTP；Upload 完成/压缩；ecn 设变提醒 |
| `MesAccdbTask.xml` | 界面保存的定时 |
| `MesAccdbDirs.xml` | 运行期：数据根与 DownFile / BackFile |

版本与版权以根目录 `Directory.Build.props` 为准。

---

## 工程结构

```
src/
├── Takt.Models
├── Takt.Infrastructure
├── Takt.Services
└── Takt.Wpf          ← 启动项目
    └── Docs
        ├── Images/{语言}/     ← README 与手册共用截图
        └── Guides/{语言}/index.html ← 应用内手册
```

---

## 开发与打包

开发机需：Windows 10.0.17763 或更高。  
目标安装版本：Windows 10.0.17763 或更高。

| 脚本 | 作用 |
|------|------|
| `build.bat` | 编译 |
| `startup.bat` | 开发运行 |
| `publish.bat` | .NET 8/9/10 × win-x86 / win-x64 / win-arm64 自包含 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | publish + Inno Setup 7 → 打出 `-win-x86_64` 与 `-win-arm64` 两个安装包，支持 .NET 8 及以上 |
| `tools\Capture-Window.ps1` | 捕获指定窗口到 PNG |
| `tools\Capture-DocsScreenshots.ps1` | 启动程序并更新 `src\Takt.Wpf\Docs\Images\{语言}` 下各页截图，并同步到输出目录 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.MesAccdb-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.MesAccdb-{版本}-win-arm64.exe
```

打包前关闭本程序。图标：`Assets\takt-accdb.ico`（与 `setup\Takt.MesAccdb.iss` 一致）。

---

## 帮助

左侧栏底部「帮助」手风琴展开后：

- **文档**：应用内手册窗，加载 `Docs\Guides\{语言}\index.html`
- **许可**：专有许可与版权说明
- **关于**：产品名、版本、开发者；内含「服务条款」「许可状态」

---

## 截图

应用内手册按当前语言加载 `src/Takt.Wpf/Docs/Guides/{语言}/index.html`。截图只放在 `src/Takt.Wpf/Docs/Images/{语言}/`，手册与 README 共用这一份。其余语言目录内容相同、界面语言不同。

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/ftp.png" alt="FTP服务器" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/dirs.png" alt="工作目录" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/system.png" alt="系统信息" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/schedule.png" alt="定时任务" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/perm.png" alt="身份认证" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/language.png" alt="本地化" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/help.png" alt="文档" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/license.png" alt="许可" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/about.png" alt="关于" width="860" />
</p>

| 文件 | 说明 |
|------|------|
| `src/Takt.Wpf/Assets/takt-accdb.png` | 产品图标 |
| `src/Takt.Wpf/Docs/Images/{语言}/login.png` | 登录窗口 |
| `src/Takt.Wpf/Docs/Images/{语言}/main.png` | 主界面 |
| `src/Takt.Wpf/Docs/Images/{语言}/ftp.png` | FTP服务器 |
| `src/Takt.Wpf/Docs/Images/{语言}/dirs.png` | 工作目录 |
| `src/Takt.Wpf/Docs/Images/{语言}/system.png` | 系统信息 |
| `src/Takt.Wpf/Docs/Images/{语言}/schedule.png` | 定时任务 |
| `src/Takt.Wpf/Docs/Images/{语言}/perm.png` | 身份认证 |
| `src/Takt.Wpf/Docs/Images/{语言}/language.png` | 本地化 |
| `src/Takt.Wpf/Docs/Images/{语言}/help.png` | 文档 |
| `src/Takt.Wpf/Docs/Images/{语言}/license.png` | 许可 |
| `src/Takt.Wpf/Docs/Images/{语言}/about.png` | 关于 |

语言目录：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

更新截图：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App MesAccdb
```

---

## 许可与致谢

| 项 | 内容 |
|----|------|
| 项目名称 | Takt.MesAccdb |
| 产品名称 | 生产数据 |
| 开发者 | Takt365 |
| 版本号 | 0.1.0.0 |
| 许可 | 专有软件。未经授权不得复制、修改、分发或用于其他用途。 |
| 版权 | Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。 |

口号：让产线，踩准客户的节拍。
