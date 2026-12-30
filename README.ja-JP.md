# Mesデータ

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Accdb/Assets/takt-accdb.png" alt="Mesデータ" width="96" />
</p>

<p align="center"><strong>タクトを算出 · バランスを調整 · 生産ラインを安定化</strong></p>

FTP から Access ファイルをダウンロードし、`Sap_Data` の既存生産テーブルへ書き込み、成功後にバックアップへ移します。業務テーブルは作成も変更もしません。

Windows 10.0.17763 以降 · WinUI 3 · 自己完結発行 · ビット数の一致する ACE が必要

> [!NOTE]
> プロジェクト **Takt.MesAccdb** · バージョン **0.1.0.0** · 開発者 **Takt365**。
> FTP とメール設定のパスワードは DPAPI 暗号文とし、平文は書かないでください。

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/main.png" alt="メイン画面" width="860" />
</p>

<p align="center"><em>メイン画面。左側：ホーム、設定、スケジュール、ユーザー認証、ローカライズ、ログ、ヘルプ。</em></p>

[要点](#要点) ·
[インストール](#インストール) ·
[初回起動](#初回起動) ·
[日常操作](#日常操作) ·
[処理の流れ](#処理の流れ) ·
[設定](#設定) ·
[プロジェクト構成](#プロジェクト構成) ·
[開発](#開発) ·
[ヘルプ](#ヘルプ) ·
[スクリーンショット](#スクリーンショット) ·
[ライセンス](#ライセンス)

---

## 要点

### 決まった順番で書き込む
`item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model` の順で処理します。キーがあれば更新、なければ追加します。

### 書き込み成功後にだけ元ファイルを消す
書き込み成功後に FTP の元ファイルを削除し、ローカルファイルをバックアップへ移します。失敗時はダウンロードフォルダーに残し、リモートは削除しません。

### スケジュール開始後は手動操作をロック
1回、毎日、毎週、毎月から選び、計画は `MesAccdbTask.xml` に保存します。スケジュール開始後は、実行、圧縮、テスト、切替が使えません。

---

## インストール

1. `Takt.MesAccdb-{バージョン}-win-x86_64.exe` または `Takt.MesAccdb-{バージョン}-win-arm64.exe` を実行します。`artifacts\publish\{tfm}\win-x86`、`win-x64`、`win-arm64` を展開して `Takt.Accdb.exe` を実行することもできます。
2. インストールフォルダーに次があることを確認します。
   - `appsettings.json`（`Sap_Data` 接続文字列）
   - `MesAccdbFtpSetting.xml`
   - `MesAccdbMail.xml`
3. アプリのビット数に合う **ACE**（Access エンジン）をインストールします。

セットアップは先に、本機の OS、アーキテクチャ、.NET Desktop Runtime 8.0 以降、ビット数の一致する ACE、Visual C++ 再頒布可能パッケージを確認します。一致しない場合は、現在のバージョン、必要なバージョン、インストールとアップグレード方法を表示します。

---

## 初回起動

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/login.png" alt="ログイン画面" width="640" />
</p>

<p align="center"><em>ログイン画面：現在のドメインユーザー、キャンセル / ログイン。</em></p>

1. アプリを起動し、現在のドメインユーザーでログインします。
2. **フォルダー記録がないとき**、データルートを選びます。選択画面はドキュメントから始まります。例：`C:\takt`。アプリは `DownFile` と `BackFile` を使用または作成し、`MesAccdbDirs.xml` に書き込みます。次回起動はこの選択を引き継ぎます。
3. メイン画面に入ります。ACE のビット数が合わない場合、対応ドライバーのインストールを案内し、操作ボタンは使えません。

---

## 日常操作

| 画面 | 役割 |
|---|---|
| ホーム | よく使う作業への入口。 |
| 設定 | タブ：FTP サーバー、フォルダ、構成、パスワード。FTP サーバーはホスト、リモートフォルダー、ユーザー。「テスト」で接続とフォルダー一覧を確認します。フォルダはダウンロードとバックアップのパス。「切替」でデータルートを選び直して保存します。構成は ACE とデータベース環境を表示します。 |
| スケジュール | 実行計画、スケジュール、実行、圧縮と実行ログ。 |
| ヘルプ | タブ：ドキュメント、ライセンス、バージョン情報、システム情報。 |

スケジュール開始後は、実行、圧縮、テスト、切替が使えません。

---

## 処理の流れ

1. FTP リモートフォルダーを一覧します（既定 `DTA_ec`）。空なら終了します。
2. 順番に処理します：`item` → `ec` → `ec_sub` → `order` → `serial` → `st` → `model`（すべて `.accdb`）。
3. キーがあれば更新、なければ追加します。
4. 成功：FTP 元ファイルを削除し、バックアップへ移します。ファイル名は `yyyyMMdd_元ファイル名`。重複は `_1`、`_2` を付けます。失敗時はダウンロードフォルダーに残し、リモートは削除しません。
5. 圧縮：スケジュールは毎月 1 日 `00:00` に `yyyyMM_task.zip`。手動は `yyyyMM_manual.zip`。
6. `Takt_Wpf_MesAccdb_FileLog` に書き込みます。メール件名は `[DB生产数据-xxx]`。xxx は具体的なファイルで、例は `[DB生产数据-item]`。

| ファイル | テーブル | 説明 |
|---|---|---|
| `item.accdb` | `PP_SapMaterial` | 第 1 列と空行をスキップ。`C100` は全件書き込み・集計。`H100` は C100 の Z019 だけ上書きし、別に集計。 |
| `ec.accdb` | `PP_SapEcn` | 設変番号単位。空行はスキップ。追加時に設変通知。 |
| `ec_sub.accdb` | `PP_SapEcnSub` | 複数キーで一意。空行はスキップ。 |
| `order.accdb` | `PP_SapOrders` | 工場 `C100`。空行はスキップ。 |
| `serial.accdb` | `PP_SapOrderSerial` | 第 1 列をスキップ。工場 `C100`。空行はスキップ。 |
| `st.accdb` | `PP_SapManhour` | 品目 + 作業区。工場 `C100`。空行はスキップ。 |
| `model.accdb` | `PP_SapModelDest` | 第 1 列をスキップ。空行はスキップ。 |

`InitDb=true` のとき作成するのは `Takt_Wpf_MesAccdb_OperLog` と `Takt_Wpf_MesAccdb_FileLog` だけです。`PP_Sap*` は作成も変更もしません。

**監査。** 追加は `Creator` / `CreateTime`。更新は `Modifier` / `ModifyTime` かつ `isDelete=0`。操作者は 50 文字で切り詰めます。

---

## 設定

| ファイル | 用途 |
|---|---|
| `appsettings.json` | 接続文字列、`InitDb`、`Accdb:Files` |
| `MesAccdbFtpSetting.xml` | FTP ホスト、フォルダー、ユーザー、暗号文パスワード |
| `MesAccdbMail.xml` | SMTP。アップロード完了と圧縮。設変通知 |
| `MesAccdbTask.xml` | 画面で保存したスケジュール |
| `MesAccdbDirs.xml` | 実行時のデータルートと `DownFile` / `BackFile` |

バージョンと著作権はルートの `Directory.Build.props` に従います。

---

## プロジェクト構成

```
src/
├── Takt.Models          ← 貧血エンティティ（SqlSugar 属性）+ Dto/定数とシード/列挙/ページングと共通ユーティリティ；リポジトリとポートインターフェース、RBAC、設定オプション
├── Takt.Infrastructure  ← SqlSugar コンテキストとテーブル作成、汎用リポジトリ TaktRepository<T>（トランザクション含む）、設定、Serilog ログ、DPAPI 暗号化、ACE/FTP/Mail アクセス
├── Takt.Services        ← 業務ユースケースとインターフェース：Auth/Biz サービスインターフェースと実装、FluentValidation、Mapster；ITaktRepository<T> を注入してリポジトリを調整（DB 接続は持たない）
└── Takt.Accdb          ← 起動プロジェクト（WinUI 3）：ウィンドウ/ページ/コントロール、ViewModel(MVVM)、コマンド/バインディング/ナビゲーション、ローカライズ、Hangfire スケジュール；業務は Services 経由、接続テスト/パスワード再暗号化/設定読書きは Infrastructure を直接使用
    └── Docs
        ├── Images/{言語}/              ← README とマニュアル共用のスクリーンショット
        └── Guides/{言語}/index.html    ← アプリ内マニュアル
```

依存方向：`Takt.Accdb → Takt.Services → Takt.Models`、`Takt.Accdb → Takt.Infrastructure → Takt.Models`（UI は Services と Infrastructure の両方を参照）。

---

## 開発

開発機：Windows 10.0.17763 以降。  
対象インストールバージョン：Windows 10.0.17763 以降。

| スクリプト | 役割 |
|---|---|
| `build.bat` | コンパイル |
| `startup.bat` | 開発実行 |
| `publish.bat` | 自己完結発行：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先に発行し、Inno Setup 7 で `-win-x86_64` と `-win-arm64` のインストーラーを作成。.NET 8 以降対応。 |
| `tools\Capture-Window.ps1` | 指定ウィンドウを PNG に保存 |
| `tools\Capture-DocsScreenshots.ps1` | アプリを起動し、`src\Takt.Accdb\Docs\Images\{言語}` の各画面を更新して出力先 `Docs\Images` へ同期 |

```text
.\package.bat
→ artifacts\setup\Takt.MesAccdb-{バージョン}-win-x86_64.exe
→ artifacts\setup\Takt.MesAccdb-{バージョン}-win-arm64.exe
```

パッケージ前に本アプリを終了してください。アイコン：`Assets\takt-accdb.ico`（`setup\Takt.MesAccdb.iss` と一致させる）。

---

## ヘルプ

左側の「ヘルプ」を開きます。

- **ドキュメント**：アプリ内マニュアル。`Docs\Guides\{言語}\index.html` を読み込みます。
- **ライセンス**：専有ライセンスと著作権の説明。
- **バージョン情報**：製品名、バージョン、開発者。「利用規約」「ライセンス状態」を含みます。
- **システム情報**：ACE とデータベース環境。

---

## スクリーンショット

アプリ内マニュアルは現在の言語で `src/Takt.Accdb/Docs/Guides/{言語}/index.html` を読み込みます。スクリーンショットは `src/Takt.Accdb/Docs/Images/{言語}/` だけに置き、マニュアルと本 README で共用します。他言語フォルダーは内容が同じで、画面言語だけが異なります：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/ftp.png" alt="FTPサーバー" width="860" />
</p>

<p align="center"><em>設定 → FTP サーバー</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/dirs.png" alt="作業フォルダー" width="860" />
</p>

<p align="center"><em>設定 → フォルダ</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/system.png" alt="システム情報" width="860" />
</p>

<p align="center"><em>ヘルプ → システム情報</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/schedule.png" alt="スケジュール" width="860" />
</p>

<p align="center"><em>スケジュール</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/perm.png" alt="認証" width="860" />
</p>

<p align="center"><em>認証</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/culture.png" alt="ローカライズ" width="860" />
</p>

<p align="center"><em>ローカライズ</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/help.png" alt="ドキュメント" width="860" />
</p>

<p align="center"><em>ドキュメント</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/license.png" alt="ライセンス" width="860" />
</p>

<p align="center"><em>ライセンス</em></p>

<p align="center">
  <img src="src/Takt.Accdb/Docs/Images/ja-JP/about.png" alt="バージョン情報" width="860" />
</p>

<p align="center"><em>バージョン情報</em></p>

スクリーンショット更新：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App MesAccdb
```

---

## ライセンス

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Takt.MesAccdb |
| 製品名 | Mesデータ |
| 開発者 | Takt365 |
| バージョン | 0.1.0.0 |
| ライセンス | 専有ソフトウェア。許可なく複製、改変、配布、その他の利用はできません。 |
| 著作権 | Copyright (c) 2025-2026 節拍科技有限公司。無断転載を禁じます。 |

生産ラインを、顧客のタクトに合わせる。
