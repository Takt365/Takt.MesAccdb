# Mes Data

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Accdb/Assets/takt-accdb.png" alt="Mes Data" width="96" />
</p>

<p align="center"><strong>Calculate takt · Balance the line · Stabilize production</strong></p>

Download Access files from FTP, write them into the existing `Sap_Data` production tables, then move successful files to backup. The app does not create or alter business tables.

Windows 10.0.17763 or later · WinUI 3 · Self-contained · Matching-bitness ACE required

> [!NOTE]
> Project **Takt.MesAccdb** · Version **0.1.0.0** · Developer **Takt365**.
> Passwords in FTP and mail settings must be DPAPI ciphertext. Do not store plaintext.

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/main.png" alt="Main window" width="860" />
</p>

<p align="center"><em>Main window. Left pane: Home, Settings, Scheduling, Identity, Localization, Logs, and Help.</em></p>

[Highlights](#highlights) ·
[Install](#install) ·
[First run](#first-run) ·
[Daily use](#daily-use) ·
[How it works](#how-it-works) ·
[Configuration](#configuration) ·
[Project layout](#project-layout) ·
[Development](#development) ·
[Help](#help) ·
[Screenshots](#screenshots) ·
[License](#license)

---

## Highlights

### Write in a fixed order
Files are processed as `item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model`. If the key already exists, the row is updated; otherwise it is inserted.

### Keep the source until the write succeeds
After a successful write, the FTP source is deleted and the local file moves to backup. On failure, the file stays in the download folder and the remote file is left in place.

### Schedule that locks manual work
Choose once, daily, weekly, or monthly. The plan is saved in `MesAccdbTask.xml`. While the schedule is on, Run, Compress, Test, and Switch stay locked.

---

## Install

1. Run `Takt.MesAccdb-{version}-win-x86_64.exe` or `Takt.MesAccdb-{version}-win-arm64.exe`. You can also extract `artifacts\publish\{tfm}\win-x86`, `win-x64`, or `win-arm64` and run `Takt.Accdb.exe`.
2. Confirm the install folder contains:
   - `appsettings.json` (`Sap_Data` connection string)
   - `MesAccdbFtpSetting.xml`
   - `MesAccdbMail.xml`
3. Install **ACE** (the Access engine) that matches the application bitness.

Setup first checks the installed OS, architecture, .NET Desktop Runtime 8.0 or later, matching-bitness ACE, and the Visual C++ redistributable. If they do not match, it reports the current version, the required version, and how to install or upgrade.

---

## First run

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/login.png" alt="Sign-in window" width="640" />
</p>

<p align="center"><em>Sign-in window: current domain user, Cancel / Sign in.</em></p>

1. Start the app and sign in with the current domain user.
2. **If no folder record exists**, choose the data root. The picker starts at Documents. For example, choose `C:\takt`. The app uses or creates `DownFile` and `BackFile`, then writes `MesAccdbDirs.xml`. The next start reuses that choice.
3. Open the main window. If ACE bitness does not match, the UI asks for the matching driver and action buttons stay disabled.

---

## Daily use

| Page | What it does |
|---|---|
| Home | Shortcuts to the main tasks. |
| Settings | Tabs: FTP, Directory, Configs, and Passwords. FTP holds host, remote folder, and user; Test checks the connection and lists the folder. Directory holds download and backup paths; Switch reselects the data root and saves it. Configs shows ACE and the database environment. |
| Scheduling | Plan, schedule, run, compress, and the run log. |
| Help | Tabs: Docs, License, About, and System Info. |

While the schedule is on, Run, Compress, Test, and Switch are unavailable.

---

## How it works

1. List the FTP remote folder (default `DTA_ec`). Stop if it is empty.
2. Process files in order: `item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model` (all `.accdb`).
3. Update when the key exists; otherwise insert.
4. On success, delete the FTP source and move the file to backup as `yyyyMMdd_original name`. Duplicate names get `_1`, `_2`, and so on. On failure, the file stays in the download folder and the remote file is not deleted.
5. Compression: scheduled on the 1st of each month at `00:00` writes `yyyyMM_task.zip`; a manual run writes `yyyyMM_manual.zip`.
6. Write `Takt_Wpf_MesAccdb_FileLog`. Mail subject is `[DB生产数据-xxx]`, where xxx is the file, for example `[DB生产数据-item]`.

| File | Table | Notes |
|---|---|---|
| `item.accdb` | `PP_SapMaterial` | Skip column 1 and empty rows. Write and count every `C100` row. `H100` only overwrites C100 Z019 and is counted separately. |
| `ec.accdb` | `PP_SapEcn` | Keyed by change number. Empty rows are skipped. An insert sends a change notice. |
| `ec_sub.accdb` | `PP_SapEcnSub` | Multi-key unique. Empty rows are skipped. |
| `order.accdb` | `PP_SapOrders` | Plant `C100`. Empty rows are skipped. |
| `serial.accdb` | `PP_SapOrderSerial` | Skip column 1. Plant `C100`. Empty rows are skipped. |
| `st.accdb` | `PP_SapManhour` | Material + work center. Plant `C100`. Empty rows are skipped. |
| `model.accdb` | `PP_SapModelDest` | Skip column 1. Empty rows are skipped. |

`InitDb=true` creates only `Takt_Wpf_MesAccdb_OperLog` and `Takt_Wpf_MesAccdb_FileLog`. No `PP_Sap*` table is created or altered.

**Audit.** An insert writes `Creator` / `CreateTime`. An update writes `Modifier` / `ModifyTime` and `isDelete=0`. The operator name is truncated to 50 characters.

---

## Configuration

| File | Purpose |
|---|---|
| `appsettings.json` | Connection string, `InitDb`, and `Accdb:Files` |
| `MesAccdbFtpSetting.xml` | FTP host, folder, user, and encrypted password |
| `MesAccdbMail.xml` | SMTP; upload completion and compression; Ecn change reminder |
| `MesAccdbTask.xml` | Schedule saved from the UI |
| `MesAccdbDirs.xml` | Runtime data root and `DownFile` / `BackFile` |

Version and copyright come from `Directory.Build.props` in the repo root.

---

## Project layout

```
src/
├── Takt.Models          ← anemic entities (SqlSugar attributes) + DTOs/constants & seeds/enums/paging & utilities; repository & port interfaces, RBAC, config options
├── Takt.Infrastructure  ← SqlSugar context & schema, generic repository TaktRepository<T> (with transactions), config, Serilog logging, DPAPI crypto, ACE/FTP/Mail access
├── Takt.Services        ← use cases & interfaces: Auth/Biz service interfaces & implementations, FluentValidation, Mapster; coordinates ITaktRepository<T> without owning a DB connection
└── Takt.Accdb          ← startup project (WinUI 3): windows/pages/controls, ViewModels (MVVM), commands/binding/navigation, localization, Hangfire scheduling; business via Services, connection test/password re-encrypt/config read-write reach Infrastructure directly
    └── Docs
        ├── Images/{language}/              ← screenshots shared by README and the guide
        └── Guides/{language}/index.html    ← in-app guide
```

Dependency direction: `Takt.Accdb → Takt.Services → Takt.Models` and `Takt.Accdb → Takt.Infrastructure → Takt.Models` (UI references both Services and Infrastructure).

---

## Development

Development machine: Windows 10.0.17763 or later.  
Target install version: Windows 10.0.17763 or later.

| Script | Purpose |
|---|---|
| `build.bat` | Build |
| `startup.bat` | Run for development |
| `publish.bat` | Self-contained publish: .NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | Publish, then build `-win-x86_64` and `-win-arm64` installers with Inno Setup 7. Supports .NET 8 or later. |
| `tools\Capture-Window.ps1` | Capture a window to PNG |
| `tools\Capture-DocsScreenshots.ps1` | Start the app, refresh screenshots under `src\Takt.Accdb\Docs\Images\{language}`, and sync them to output `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.MesAccdb-{version}-win-x86_64.exe
→ artifacts\setup\Takt.MesAccdb-{version}-win-arm64.exe
```

Close this app before packaging. Icon: `Assets\takt-accdb.ico` (must match `setup\Takt.MesAccdb.iss`).

---

## Help

Open Help on the left pane:

- **Docs**: in-app guide. Loads `Docs\Guides\{language}\index.html`.
- **License**: proprietary license and copyright.
- **About**: product name, version, and developer. Includes Terms of Service and License status.
- **System Info**: ACE and database environment.

---

## Screenshots

The in-app guide loads `src/Takt.Accdb/Docs/Guides/{language}/index.html` for the current language. Screenshots live only in `src/Takt.Accdb/Docs/Images/{language}/` and are shared by the guide and this README. Other language folders show the same pages with a different UI language: `zh-CN`, `en-US`, `ja-JP`, `zh-HK`.

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/ftp.png" alt="Settings → FTP" width="860" />
</p>

<p align="center"><em>Settings → FTP</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/dirs.png" alt="Settings → Directory" width="860" />
</p>

<p align="center"><em>Settings → Directory</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/system.png" alt="Help → System Info" width="860" />
</p>

<p align="center"><em>Help → System Info</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/schedule.png" alt="Scheduling" width="860" />
</p>

<p align="center"><em>Scheduling</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/perm.png" alt="Authentication" width="860" />
</p>

<p align="center"><em>Authentication</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/culture.png" alt="Localization" width="860" />
</p>

<p align="center"><em>Localization</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/help.png" alt="Docs" width="860" />
</p>

<p align="center"><em>Docs</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/license.png" alt="License" width="860" />
</p>

<p align="center"><em>License</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/en-US/about.png" alt="About" width="860" />
</p>

<p align="center"><em>About</em></p>

Refresh screenshots:

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App MesAccdb
```

---

## License

| Item | Content |
|---|---|
| Project | Takt.MesAccdb |
| Product | Mes Data |
| Developer | Takt365 |
| Version | 0.1.0.0 |
| License | Proprietary software. Copying, modification, distribution, or other use without authorization is not allowed. |
| Copyright | Copyright (c) 2025-2026 Takt Technology Co., Ltd. All rights reserved. |

Keep the line on the customer's takt.
