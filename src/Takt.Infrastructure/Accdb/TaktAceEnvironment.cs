// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Infrastructure.Accdb
// 文件名称：TaktAceEnvironment.cs
// 创建时间：2026-12-16
// 创建人：Takt365(Cursor AI)
// 功能描述：核对当前进程位数与本机 Microsoft.ACE.OLEDB 是否匹配。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Runtime.Versioning;
using Microsoft.Win32;
using Serilog;
using Takt.Models.Common;

namespace Takt.Infrastructure.Accdb;

/// <summary>
/// 读取本机 Microsoft.ACE.OLEDB 注册信息，并与当前进程 32/64 位比对。
/// </summary>
public static class TaktAceEnvironment
{
    /// <summary>
    /// Access Runtime 说明页。
    /// </summary>
    public const string RuntimePageUrl =
        "https://support.microsoft.com/zh-cn/access/download-and-install-microsoft-365-access-runtime";

    /// <summary>
    /// 64 位 Access Runtime 安装包地址。
    /// </summary>
    public const string RuntimeSetupX64Url =
        "https://c2rsetup.officeapps.live.com/c2r/download.aspx?ProductreleaseID=AccessRuntimeRetail&language=zh-cn&platform=x64";

    /// <summary>
    /// 32 位 Access Runtime 安装包地址。
    /// </summary>
    public const string RuntimeSetupX86Url =
        "https://c2rsetup.officeapps.live.com/c2r/download.aspx?ProductreleaseID=AccessRuntimeRetail&language=zh-cn&platform=x86";

    /// <summary>
    /// Access Database Engine 说明页。
    /// </summary>
    public const string EnginePageUrl =
        "https://www.microsoft.com/en-us/download/details.aspx?id=54920";

    /// <summary>
    /// 64 位 Access Database Engine 安装包地址。
    /// </summary>
    public const string EngineSetupX64Url =
        "https://download.microsoft.com/download/3/5/c/35c84c36-661a-44e6-9324-8786b8dbe231/accessdatabaseengine_X64.exe";

    /// <summary>
    /// 32 位 Access Database Engine 安装包地址。
    /// </summary>
    public const string EngineSetupX86Url =
        "https://download.microsoft.com/download/3/5/c/35c84c36-661a-44e6-9324-8786b8dbe231/accessdatabaseengine.exe";

    /// <summary>
    /// 按 16.0 / 15.0 / 12.0 探测的 ACE Provider 名。
    /// </summary>
    private static readonly string[] Providers =
    [
        "Microsoft.ACE.OLEDB.16.0",
        "Microsoft.ACE.OLEDB.15.0",
        "Microsoft.ACE.OLEDB.12.0"
    ];

    /// <summary>
    /// 核对本机 ACE。匹配时返回可用 Provider；不匹配时 Matched=false。
    /// </summary>
    /// <returns>
    /// 本机 ACE 与进程位数核对结果。
    /// </returns>
    [SupportedOSPlatform("windows")]
    public static TaktAceMatchResult Check()
    {
        var processBits = Environment.Is64BitProcess ? 64 : 32;
        var ace64 = Environment.Is64BitOperatingSystem ? FindAceProvider(RegistryView.Registry64, 64) : null;
        var ace32 = FindAceProvider(RegistryView.Registry32, 32);
        Log.Information(
            "Access 位数核对 进程={ProcessBits}位 ACE64={Ace64} ACE32={Ace32}",
            processBits,
            ace64 ?? "无",
            ace32 ?? "无");

        if (Environment.Is64BitProcess)
        {
            if (ace64 is not null)
            {
                return Finish(true, processBits, ace64, ace32, ace64,
                    TaktUiRuntime.Fill(
                        "ui.text.nativemicrosoftaceoledbmatchesprogrambit2071b7.message",
                        ("ace64", ace64)));
            }

            if (ace32 is not null)
            {
                return Finish(false, processBits, ace64, ace32, null,
                    TaktUiRuntime.Fill(
                        "ui.text.thecurrentprogramisbitandthismachineonlyc9149b.message",
                        ("ace32", ace32)));
            }
        }
        else
        {
            if (ace32 is not null)
            {
                return Finish(true, processBits, ace64, ace32, ace32,
                    TaktUiRuntime.Fill(
                        "ui.text.nativemicrosoftaceoledbmatchesprogrambitc1765e.message",
                        ("ace32", ace32)));
            }

            if (ace64 is not null)
            {
                return Finish(false, processBits, ace64, ace32, null,
                    TaktUiRuntime.Fill(
                        "ui.text.thecurrentprogramisbitandthismachineonly25b6b1.message",
                        ("ace64", ace64)));
            }
        }

        return Finish(false, processBits, ace64, ace32, null,
            TaktUiRuntime.T("ui.text.microsoftaceoledbisnotinstalledonthismac057b1d.message"));
    }

    /// <summary>
    /// 不匹配时抛出，供打开 accdb 前调用。
    /// </summary>
    /// <returns>
    /// 与当前进程位数匹配的 ACE Provider。
    /// </returns>
    [SupportedOSPlatform("windows")]
    public static string EnsureMatchedProvider()
    {
        var result = Check();
        if (!result.Matched || TaktStringHelper.IsNullOrWhiteSpace(result.Provider))
            throw new InvalidOperationException(result.Message + Environment.NewLine + result.DownloadHint);
        return result.Provider;
    }

    /// <summary>
    /// 组装核对结果与下载地址。
    /// </summary>
    /// <param name="matched">
    /// 是否匹配。
    /// </param>
    /// <param name="processBits">
    /// 进程位数。
    /// </param>
    /// <param name="ace64">
    /// 64 位 ACE Provider。
    /// </param>
    /// <param name="ace32">
    /// 32 位 ACE Provider。
    /// </param>
    /// <param name="provider">
    /// 当前进程可用 Provider。
    /// </param>
    /// <param name="message">
    /// 核对结论。
    /// </param>
    /// <returns>
    /// 填充完成的核对结果。
    /// </returns>
    private static TaktAceMatchResult Finish(
        bool matched,
        int processBits,
        string? ace64,
        string? ace32,
        string? provider,
        string message)
    {
        var runtimeSetup = processBits == 64 ? RuntimeSetupX64Url : RuntimeSetupX86Url;
        var engineSetup = processBits == 64 ? EngineSetupX64Url : EngineSetupX86Url;
        var engineFile = processBits == 64 ? "accessdatabaseengine_X64.exe" : "accessdatabaseengine.exe";
        var downloadHint = matched
            ? string.Empty
            : TaktUiRuntime.Fill(
                "ui.text.pleasedownloadthecorrectprocessbitsbitdra824dd.success",
                ("processBits", processBits.ToString()));

        return new TaktAceMatchResult
        {
            Matched = matched,
            ProcessBits = processBits,
            Ace64 = ace64,
            Ace32 = ace32,
            Provider = provider,
            Message = message,
            StatusText = TaktUiRuntime.Fill(
                "ui.text.acematchstatusdetail.message",
                ("processBits", processBits.ToString()),
                ("ace64", ace64 ?? TaktUiRuntime.T("ui.text.none2.message")),
                ("ace32", ace32 ?? TaktUiRuntime.T("ui.text.none2.message")),
                ("result", TaktUiRuntime.T(matched ? "ui.text.match.message" : "ui.text.nomatch.message")),
                ("provider", provider ?? TaktUiRuntime.T("ui.text.none2.message"))),
            DownloadHint = downloadHint,
            RuntimePageUrl = RuntimePageUrl,
            RuntimeSetupUrl = runtimeSetup,
            EnginePageUrl = EnginePageUrl,
            EngineSetupUrl = engineSetup,
            EngineSetupFileName = engineFile
        };
    }

    /// <summary>
    /// 在指定注册表视图中查找位数匹配的 ACE Provider。
    /// </summary>
    /// <param name="view">
    /// 注册表视图。
    /// </param>
    /// <param name="expectedBits">
    /// 期望位数，32 或 64。
    /// </param>
    /// <returns>
    /// 匹配的 Provider 名；未找到时为空。
    /// </returns>
    [SupportedOSPlatform("windows")]
    private static string? FindAceProvider(RegistryView view, int expectedBits)
    {
        using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
        foreach (var name in Providers)
        {
            using var progKey = baseKey.OpenSubKey($@"SOFTWARE\Classes\{name}\CLSID");
            if (progKey?.GetValue(null) is not string clsid || clsid.Length == 0)
                continue;

            using var inprocKey = baseKey.OpenSubKey($@"SOFTWARE\Classes\CLSID\{clsid}\InprocServer32");
            var dll = inprocKey?.GetValue(null) as string;
            if (TaktStringHelper.IsNullOrWhiteSpace(dll) || !File.Exists(dll))
                continue;

            var dllBits = ReadPeBits(dll);
            if (dllBits != expectedBits)
                continue;

            return name;
        }

        return null;
    }

    /// <summary>
    /// 读取 PE 文件位数。
    /// </summary>
    /// <param name="path">
    /// DLL 路径。
    /// </param>
    /// <returns>
    /// 32 或 64；无法识别时为 0。
    /// </returns>
    private static int ReadPeBits(string path)
    {
        using var stream = File.OpenRead(path);
        using var reader = new BinaryReader(stream);
        if (reader.ReadUInt16() != 0x5A4D)
            return 0;

        stream.Seek(0x3C, SeekOrigin.Begin);
        var pe = reader.ReadInt32();
        stream.Seek(pe, SeekOrigin.Begin);
        if (reader.ReadUInt32() != 0x00004550)
            return 0;

        var machine = reader.ReadUInt16();
        return machine switch
        {
            0x014C => 32,
            0x8664 => 64,
            _ => 0
        };
    }
}
