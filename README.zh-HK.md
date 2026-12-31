# 生產數據

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Accdb/Assets/takt-accdb.png" alt="生產數據" width="96" />
</p>

<p align="center"><strong>算節拍 · 調平衡 · 穩產線</strong></p>

從 FTP 下載 Access 檔案，寫入 `Sap_Data` 既有生產表，成功後移到備份目錄。本程式不建、不改業務表。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含發佈 · 需匹配位數的 ACE

> [!NOTE]
> 工程 **Takt.MesAccdb** · 版本 **0.1.0.1** · 開發者 **Takt365**。
> FTP 與郵件設定中的密碼必須是 DPAPI 密文，不要寫明文。

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/main.png" alt="主介面" width="860" />
</p>

<p align="center"><em>主介面。左側：主頁、系統設定、定時任務、身份認證、本地化、系統日誌、系統幫助。</em></p>

[要點](#要點) ·
[安裝](#安裝) ·
[首次執行](#首次執行) ·
[日常使用](#日常使用) ·
[處理流程](#處理流程) ·
[設定](#設定) ·
[工程結構](#工程結構) ·
[開發](#開發) ·
[幫助](#幫助) ·
[截圖](#截圖) ·
[許可](#許可)

---

## 要點

### 按固定順序寫入
按 `item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model` 處理。鍵已存在則更新，否則新增。

### 寫入成功才清源
落庫成功後刪除 FTP 源檔，並把本機檔案移到備份。失敗時檔案留在下載目錄，遠端檔案不刪。

### 定時開啟後鎖定手工操作
可選一次、每天、每週或每月，計劃儲存在 `MesAccdbTask.xml`。定時開啟後，執行、壓縮、測試、切換不可用。

---

## 安裝

1. 執行 `Takt.MesAccdb-{版本}-win-x86_64.exe` 或 `Takt.MesAccdb-{版本}-win-arm64.exe`。也可以解壓 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 後執行 `Takt.Accdb.exe`。
2. 確認安裝目錄已有：
   - `appsettings.json`（`Sap_Data` 連接串）
   - `MesAccdbFtpSetting.xml`
   - `MesAccdbMail.xml`
3. 安裝與程式位數匹配的 **ACE**（Access 引擎）。

安裝程式先核對本機 OS、架構、.NET Desktop Runtime 8.0 或更高、匹配位數的 ACE、Visual C++ 可再發行元件。不匹配時提示目前版本、需要版本，以及如何安裝和升級。

---

## 首次執行

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/login.png" alt="登入視窗" width="640" />
</p>

<p align="center"><em>登入窗：目前網域使用者，取消 / 登入。</em></p>

1. 啟動程式，用目前網域使用者登入。
2. **沒有目錄記錄時**選擇資料根。選擇器從「文件」開始。例如選 `C:\takt`。程式使用或建立 `DownFile`、`BackFile`，並寫入 `MesAccdbDirs.xml`。下次啟動沿用該選擇。
3. 進入主介面。ACE 位數不匹配時，介面會提示安裝對應驅動，操作按鈕不可用。

---

## 日常使用

| 頁面 | 作用 |
|---|---|
| 主頁 | 常用任務入口。 |
| 系統設定 | 分頁：FTP伺服器、工作目錄、系統參數、密碼管理。FTP伺服器填寫主機、遠端目錄、使用者；「測試」檢查連線並列出目錄。工作目錄是下載與備份路徑；「切換」重選資料根並儲存。系統參數顯示 ACE 與資料庫環境。 |
| 定時任務 | 執行計劃、定時、執行、壓縮與執行日誌。 |
| 系統幫助 | 分頁：文件、許可、關於、系統資訊。 |

定時開啟後，執行、壓縮、測試、切換不可用。

---

## 處理流程

1. 列出 FTP 遠端目錄（預設 `DTA_ec`）。為空則結束。
2. 按序處理：`item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model`（均為 `.accdb`）。
3. 鍵存在則更新，否則新增。
4. 成功：刪除 FTP 源，移到備份，檔名為 `yyyyMMdd_原檔名`。重名加 `_1`、`_2`。失敗留在下載目錄，不刪遠端。
5. 壓縮：定時每月 1 日 `00:00` 寫出 `yyyyMM_task.zip`；手工寫出 `yyyyMM_manual.zip`。
6. 寫 `Takt_Wpf_MesAccdb_FileLog`。郵件主題 `[DB生产数据-xxx]`，xxx 為具體檔案，例如 `[DB生产数据-item]`。

| 檔案 | 表 | 說明 |
|---|---|---|
| `item.accdb` | `PP_SapMaterial` | 跳過第 1 列和空行。`C100` 全量寫入並統計。`H100` 只覆蓋 C100 的 Z019，單獨統計。 |
| `ec.accdb` | `PP_SapEcn` | 按設變號。空行跳過。新增時發設變通知。 |
| `ec_sub.accdb` | `PP_SapEcnSub` | 多鍵唯一。空行跳過。 |
| `order.accdb` | `PP_SapOrders` | 工廠 `C100`。空行跳過。 |
| `serial.accdb` | `PP_SapOrderSerial` | 跳過第 1 列。工廠 `C100`。空行跳過。 |
| `st.accdb` | `PP_SapManhour` | 物料 + 工作中心。工廠 `C100`。空行跳過。 |
| `model.accdb` | `PP_SapModelDest` | 跳過第 1 列。空行跳過。 |

`InitDb=true` 只建 `Takt_Wpf_MesAccdb_OperLog`、`Takt_Wpf_MesAccdb_FileLog`。全部 `PP_Sap*` 不參與建改表。

**審計。** 新增寫 `Creator` / `CreateTime`。更新寫 `Modifier` / `ModifyTime` 且 `isDelete=0`。操作人截斷為 50 字元。

---

## 設定

| 檔案 | 用途 |
|---|---|
| `appsettings.json` | 連接串、`InitDb`、`Accdb:Files` |
| `MesAccdbFtpSetting.xml` | FTP 主機、目錄、使用者、密文密碼 |
| `MesAccdbMail.xml` | SMTP；上傳完成與壓縮；設變提醒 |
| `MesAccdbTask.xml` | 介面儲存的定時 |
| `MesAccdbDirs.xml` | 執行期資料根與 `DownFile` / `BackFile` |

版本與版權以根目錄 `Directory.Build.props` 為準。

---

## 工程結構

```
src/
├── Takt.Models          ← 貧血實體（SqlSugar 特性）+ Dto/常數與種子/列舉/分頁與通用工具；倉儲與連接埠介面、RBAC、設定選項
├── Takt.Infrastructure  ← SqlSugar 內容與建表、通用倉儲 TaktRepository<T>（含事務）、設定、Serilog 記錄、DPAPI 加密、ACE/FTP/Mail 存取
├── Takt.Services        ← 業務用例與介面：Auth/Biz 服務介面與實作、FluentValidation 驗證、Mapster 對應；注入 ITaktRepository<T> 協調倉儲，不持資料庫連線
└── Takt.Accdb          ← 啟動專案（WinUI 3）：視窗/頁面/控制項、ViewModel(MVVM)、命令/繫結/導覽、本地化、Hangfire 排程；業務走 Services，連線測試/密碼重加密/設定讀寫直達 Infrastructure
    └── Docs
        ├── Images/{語言}/              ← README 與手冊共用截圖
        └── Guides/{語言}/index.html    ← 應用內手冊
```

依賴方向：`Takt.Accdb → Takt.Services → Takt.Models`、`Takt.Accdb → Takt.Infrastructure → Takt.Models`（UI 同時引用 Services 與 Infrastructure）。

---

## 開發

開發機：Windows 10.0.17763 或更高。  
目標安裝版本：Windows 10.0.17763 或更高。

| 指令碼 | 作用 |
|---|---|
| `build.bat` | 編譯 |
| `startup.bat` | 開發執行 |
| `publish.bat` | 自包含發佈：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先發佈，再用 Inno Setup 7 打出 `-win-x86_64` 與 `-win-arm64` 安裝包。支援 .NET 8 及以上。 |
| `tools\Capture-Window.ps1` | 擷取指定視窗到 PNG |
| `tools\Capture-DocsScreenshots.ps1` | 啟動程式，更新 `src\Takt.Accdb\Docs\Images\{語言}` 下各頁截圖，並同步到輸出目錄 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.MesAccdb-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.MesAccdb-{版本}-win-arm64.exe
```

打包前關閉本程式。圖示：`Assets\takt-accdb.ico`（須與 `setup\Takt.MesAccdb.iss` 一致）。

---

## 幫助

打開左側「系統幫助」：

- **文件**：應用內手冊，載入 `Docs\Guides\{語言}\index.html`。
- **許可**：專有許可與版權說明。
- **關於**：產品名、版本、開發者。內含「服務條款」「許可狀態」。
- **系統資訊**：ACE 與資料庫環境。

---

## 截圖

應用內手冊按目前語言載入 `src/Takt.Accdb/Docs/Guides/{語言}/index.html`。截圖只放在 `src/Takt.Accdb/Docs/Images/{語言}/`，手冊與本 README 共用這一份。其餘語言目錄內容相同、介面語言不同：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/ftp.png" alt="FTP伺服器" width="860" />
</p>

<p align="center"><em>系統設定 → FTP伺服器</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/dirs.png" alt="工作目錄" width="860" />
</p>

<p align="center"><em>系統設定 → 工作目錄</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/system.png" alt="系統資訊" width="860" />
</p>

<p align="center"><em>系統幫助 → 系統資訊</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/schedule.png" alt="定時任務" width="860" />
</p>

<p align="center"><em>定時任務</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/perm.png" alt="身份認證" width="860" />
</p>

<p align="center"><em>身份認證</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/culture.png" alt="本地化" width="860" />
</p>

<p align="center"><em>本地化</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/help.png" alt="文件" width="860" />
</p>

<p align="center"><em>文件</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/license.png" alt="許可" width="860" />
</p>

<p align="center"><em>許可</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/zh-HK/about.png" alt="關於" width="860" />
</p>

<p align="center"><em>關於</em></p>

更新截圖：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App MesAccdb
```

---

## 許可

| 項 | 內容 |
|---|---|
| 專案名稱 | Takt.MesAccdb |
| 產品名稱 | 生產數據 |
| 開發者 | Takt365 |
| 版本號 | 0.1.0.1 |
| 許可 | 專有軟體。未經授權不得複製、修改、分發或用於其他用途。 |
| 版權 | Copyright (c) 2025-2026 節拍科技有限公司。保留所有權利。 |

讓產線，踩準客戶的節拍。
