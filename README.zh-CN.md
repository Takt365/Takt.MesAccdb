# 生产数据

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Accdb/Assets/takt-accdb.png" alt="生产数据" width="96" />
</p>

<p align="center"><strong>算节拍 · 调平衡 · 稳产线</strong></p>

从 FTP 下载 Access 文件，写入 `Sap_Data` 既有生产表，成功后移到备份目录。本程序不建、不改业务表。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含发布 · 需匹配位数的 ACE

> [!NOTE]
> 工程 **Takt.MesAccdb** · 版本 **0.1.0.1** · 开发者 **Takt365**。
> FTP 与邮件配置中的密码必须是 DPAPI 密文，不要写明文。

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center"><em>主界面。左侧：主页、系统设置、定时任务、身份认证、本地化、系统日志、系统帮助。</em></p>

[要点](#要点) ·
[安装](#安装) ·
[首次运行](#首次运行) ·
[日常使用](#日常使用) ·
[处理流程](#处理流程) ·
[配置](#配置) ·
[工程结构](#工程结构) ·
[开发](#开发) ·
[帮助](#帮助) ·
[截图](#截图) ·
[许可](#许可)

---

## 要点

### 按固定顺序写入
按 `item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model` 处理。键已存在则更新，否则新增。

### 写入成功才清源
落库成功后删除 FTP 源文件，并把本地文件移到备份。失败时文件留在下载目录，远程文件不删。

### 定时开启后锁定手工操作
可选一次、每天、每周或每月，计划保存在 `MesAccdbTask.xml`。定时开启后，执行、压缩、测试、切换不可用。

---

## 安装

1. 运行 `Takt.MesAccdb-{版本}-win-x86_64.exe` 或 `Takt.MesAccdb-{版本}-win-arm64.exe`。也可以解压 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 后运行 `Takt.Accdb.exe`。
2. 确认安装目录已有：
   - `appsettings.json`（`Sap_Data` 连接串）
   - `MesAccdbFtpSetting.xml`
   - `MesAccdbMail.xml`
3. 安装与程序位数匹配的 **ACE**（Access 引擎）。

安装程序先核对本机 OS、架构、.NET Desktop Runtime 8.0 或更高、匹配位数的 ACE、Visual C++ 可再发行组件。不匹配时提示当前版本、需要版本，以及如何安装和升级。

---

## 首次运行

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center"><em>登录窗：当前域用户，取消 / 登录。</em></p>

1. 启动程序，用当前域用户登录。
2. **没有目录记录时**选择数据根。选择器从「文档」开始。例如选 `C:\takt`。程序使用或创建 `DownFile`、`BackFile`，并写入 `MesAccdbDirs.xml`。下次启动沿用该选择。
3. 进入主界面。ACE 位数不匹配时，界面会提示安装对应驱动，操作按钮不可用。

---

## 日常使用

| 页面 | 作用 |
|---|---|
| 主页 | 常用任务入口。 |
| 系统设置 | 分页：FTP服务器、工作目录、系统参数、密码管理。FTP服务器填写主机、远程目录、用户；「测试」检查连接并列出目录。工作目录是下载与备份路径；「切换」重选数据根并保存。系统参数显示 ACE 与数据库环境。 |
| 定时任务 | 执行计划、定时、执行、压缩与执行日志。 |
| 系统帮助 | 分页：文档、许可、关于、系统信息。 |

定时开启后，执行、压缩、测试、切换不可用。

---

## 处理流程

1. 列出 FTP 远程目录（默认 `DTA_ec`）。为空则结束。
2. 按序处理：`item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model`（均为 `.accdb`）。
3. 键存在则更新，否则新增。
4. 成功：删除 FTP 源，移到备份，文件名为 `yyyyMMdd_原文件名`。重名加 `_1`、`_2`。失败留在下载目录，不删远程。
5. 压缩：定时每月 1 日 `00:00` 写出 `yyyyMM_task.zip`；手工写出 `yyyyMM_manual.zip`。
6. 写 `Takt_Wpf_MesAccdb_FileLog`。邮件主题 `[DB生产数据-xxx]`，xxx 为具体文件，例如 `[DB生产数据-item]`。

| 文件 | 表 | 说明 |
|---|---|---|
| `item.accdb` | `PP_SapMaterial` | 跳过第 1 列和空行。`C100` 全量写入并统计。`H100` 只覆盖 C100 的 Z019，单独统计。 |
| `ec.accdb` | `PP_SapEcn` | 按设变号。空行跳过。新增时发设变通知。 |
| `ec_sub.accdb` | `PP_SapEcnSub` | 多键唯一。空行跳过。 |
| `order.accdb` | `PP_SapOrders` | 工厂 `C100`。空行跳过。 |
| `serial.accdb` | `PP_SapOrderSerial` | 跳过第 1 列。工厂 `C100`。空行跳过。 |
| `st.accdb` | `PP_SapManhour` | 物料 + 工作中心。工厂 `C100`。空行跳过。 |
| `model.accdb` | `PP_SapModelDest` | 跳过第 1 列。空行跳过。 |

`InitDb=true` 只建 `Takt_Wpf_MesAccdb_OperLog`、`Takt_Wpf_MesAccdb_FileLog`。全部 `PP_Sap*` 不参与建改表。

**审计。** 新增写 `Creator` / `CreateTime`。更新写 `Modifier` / `ModifyTime` 且 `isDelete=0`。操作人截断为 50 字符。

---

## 配置

| 文件 | 用途 |
|---|---|
| `appsettings.json` | 连接串、`InitDb`、`Accdb:Files` |
| `MesAccdbFtpSetting.xml` | FTP 主机、目录、用户、密文密码 |
| `MesAccdbMail.xml` | SMTP；上传完成与压缩；设变提醒 |
| `MesAccdbTask.xml` | 界面保存的定时 |
| `MesAccdbDirs.xml` | 运行期数据根与 `DownFile` / `BackFile` |

版本与版权以根目录 `Directory.Build.props` 为准。

---

## 工程结构

```
src/
├── Takt.Models          ← 贫血实体（SqlSugar 特性）+ Dto/常量与种子/枚举/分页与通用工具；仓储与端口接口、RBAC、配置选项
├── Takt.Infrastructure  ← SqlSugar 上下文与建表、通用仓储 TaktRepository<T>（含事务）、配置、Serilog 日志、DPAPI 加密、ACE/FTP/Mail 访问
├── Takt.Services        ← 业务用例与接口：Auth/Biz 服务接口与实现、FluentValidation 校验、Mapster 映射；注入 ITaktRepository<T> 协调仓储，不持数据库连接
└── Takt.Accdb          ← 启动项目（WinUI 3）：窗口/页面/控件、ViewModel(MVVM)、命令/绑定/导航、本地化、Hangfire 调度；业务走 Services，连接测试/密码重加密/配置读写直达 Infrastructure
    └── Docs
        ├── Images/{语言}/              ← README 与手册共用截图
        └── Guides/{语言}/index.html    ← 应用内手册
```

依赖方向：`Takt.Accdb → Takt.Services → Takt.Models`、`Takt.Accdb → Takt.Infrastructure → Takt.Models`（UI 同时引用 Services 与 Infrastructure）。

---

## 开发

开发机：Windows 10.0.17763 或更高。  
目标安装版本：Windows 10.0.17763 或更高。

| 脚本 | 作用 |
|---|---|
| `build.bat` | 编译 |
| `startup.bat` | 开发运行 |
| `publish.bat` | 自包含发布：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先发布，再用 Inno Setup 7 打出 `-win-x86_64` 与 `-win-arm64` 安装包。支持 .NET 8 及以上。 |
| `tools\Capture-Window.ps1` | 捕获指定窗口到 PNG |
| `tools\Capture-DocsScreenshots.ps1` | 启动程序，更新 `src\Takt.Accdb\Docs\Images\{语言}` 下各页截图，并同步到输出目录 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.MesAccdb-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.MesAccdb-{版本}-win-arm64.exe
```

打包前关闭本程序。图标：`Assets\takt-accdb.ico`（须与 `setup\Takt.MesAccdb.iss` 一致）。

---

## 帮助

打开左侧「系统帮助」：

- **文档**：应用内手册，加载 `Docs\Guides\{语言}\index.html`。
- **许可**：专有许可与版权说明。
- **关于**：产品名、版本、开发者。内含「服务条款」「许可状态」。
- **系统信息**：ACE 与数据库环境。

---

## 截图

应用内手册按当前语言加载 `src/Takt.Accdb/Docs/Guides/{语言}/index.html`。截图只放在 `src/Takt.Accdb/Docs/Images/{语言}/`，手册与本 README 共用这一份。其余语言目录内容相同、界面语言不同：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/ftp.png" alt="FTP服务器" width="860" />
</p>

<p align="center"><em>系统设置 → FTP服务器</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/dirs.png" alt="工作目录" width="860" />
</p>

<p align="center"><em>系统设置 → 工作目录</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/system.png" alt="系统信息" width="860" />
</p>

<p align="center"><em>系统帮助 → 系统信息</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/schedule.png" alt="定时任务" width="860" />
</p>

<p align="center"><em>定时任务</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/perm.png" alt="身份认证" width="860" />
</p>

<p align="center"><em>身份认证</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/culture.png" alt="本地化" width="860" />
</p>

<p align="center"><em>本地化</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/help.png" alt="文档" width="860" />
</p>

<p align="center"><em>文档</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/license.png" alt="许可" width="860" />
</p>

<p align="center"><em>许可</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-CN/about.png" alt="关于" width="860" />
</p>

<p align="center"><em>关于</em></p>

更新截图：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App MesAccdb
```

---

## 许可

| 项 | 内容 |
|---|---|
| 项目名称 | Takt.MesAccdb |
| 产品名称 | 生产数据 |
| 开发者 | Takt365 |
| 版本号 | 0.1.0.1 |
| 许可 | 专有软件。未经授权不得复制、修改、分发或用于其他用途。 |
| 版权 | Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。 |

让产线，踩准客户的节拍。
