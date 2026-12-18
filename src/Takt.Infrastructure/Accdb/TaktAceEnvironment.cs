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

using System.Runtime.Versioning;
using Microsoft.Win32;
using Serilog;

namespace Takt.Infrastructure.Accdb;

/// <summary>
/// 本机 ACE 与当前进程位数的核对结果。
/// </summary>
public sealed class TaktAceMatchResult
{
    public bool Matched { get; init; }

    public int ProcessBits { get; init; }

    public string? Ace64 { get; init; }

    public string? Ace32 { get; init; }

    public string? Provider { get; init; }

    public string Message { get; init; } = string.Empty;

    public string StatusText { get; init; } = string.Empty;

    public string DownloadHint { get; init; } = string.Empty;

    public string RuntimePageUrl { get; init; } = string.Empty;

    public string RuntimeSetupUrl { get; init; } = string.Empty;

    public string EnginePageUrl { get; init; } = string.Empty;

    public string EngineSetupUrl { get; init; } = string.Empty;

    public string EngineSetupFileName { get; init; } = string.Empty;
}

/// <summary>
/// 读取本机 Microsoft.ACE.OLEDB 注册信息，并与当前进程 32/64 位比对。
/// </summary>
public static class TaktAceEnvironment
{
    public const string RuntimePageUrl =
        "https://support.microsoft.com/zh-cn/access/download-and-install-microsoft-365-access-runtime";

    public const string RuntimeSetupX64Url =
        "https://c2rsetup.officeapps.live.com/c2r/download.aspx?ProductreleaseID=AccessRuntimeRetail&language=zh-cn&platform=x64";

    public const string RuntimeSetupX86Url =
        "https://c2rsetup.officeapps.live.com/c2r/download.aspx?ProductreleaseID=AccessRuntimeRetail&language=zh-cn&platform=x86";

    public const string EnginePageUrl =
        "https://www.microsoft.com/en-us/download/details.aspx?id=54920";

    public const string EngineSetupX64Url =
        "https://download.microsoft.com/download/3/5/c/35c84c36-661a-44e6-9324-8786b8dbe231/accessdatabaseengine_X64.exe";

    public const string EngineSetupX86Url =
        "https://download.microsoft.com/download/3/5/c/35c84c36-661a-44e6-9324-8786b8dbe231/accessdatabaseengine.exe";

    private static readonly string[] Providers =
    [
        "Microsoft.ACE.OLEDB.16.0",
        "Microsoft.ACE.OLEDB.15.0",
        "Microsoft.ACE.OLEDB.12.0"
    ];

    /// <summary>
    /// 核对本机 ACE。匹配时返回可用 Provider；不匹配时 Matched=false。
    /// </summary>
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
                    $"本机 Microsoft.ACE.OLEDB 匹配：程序 64 位，ACE 64 位，Provider={ace64}。");
            }

            if (ace32 is not null)
            {
                return Finish(false, processBits, ace64, ace32, null,
                    $"当前程序是 64 位，本机只注册了 32 位 Microsoft.ACE.OLEDB（{ace32}），位数不匹配。请安装 64 位 Access/ACE，或改用 32 位程序。");
            }
        }
        else
        {
            if (ace32 is not null)
            {
                return Finish(true, processBits, ace64, ace32, ace32,
                    $"本机 Microsoft.ACE.OLEDB 匹配：程序 32 位，ACE 32 位，Provider={ace32}。");
            }

            if (ace64 is not null)
            {
                return Finish(false, processBits, ace64, ace32, null,
                    $"当前程序是 32 位，本机只注册了 64 位 Microsoft.ACE.OLEDB（{ace64}），位数不匹配。请安装 32 位 Access/ACE，或改用 64 位程序。");
            }
        }

        return Finish(false, processBits, ace64, ace32, null,
            "本机未安装 Microsoft.ACE.OLEDB.16.0 / 15.0 / 12.0，无法打开 accdb。请安装与程序位数一致的 Access 或 Access Database Engine。");
    }

    /// <summary>
    /// 不匹配时抛出，供打开 accdb 前调用。
    /// </summary>
    [SupportedOSPlatform("windows")]
    public static string EnsureMatchedProvider()
    {
        var result = Check();
        if (!result.Matched || string.IsNullOrWhiteSpace(result.Provider))
            throw new InvalidOperationException(result.Message + Environment.NewLine + result.DownloadHint);
        return result.Provider;
    }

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
            : $"请下载正确的 {processBits} 位驱动，安装完成后重新打开本程序。";

        return new TaktAceMatchResult
        {
            Matched = matched,
            ProcessBits = processBits,
            Ace64 = ace64,
            Ace32 = ace32,
            Provider = provider,
            Message = message,
            StatusText =
                $"Microsoft.ACE.OLEDB 匹配状况：程序 {processBits} 位；ACE 64 位={ace64 ?? "无"}；ACE 32 位={ace32 ?? "无"}；结果={(matched ? "匹配" : "不匹配")}；Provider={provider ?? "无"}。运行时按 16.0 / 15.0 / 12.0 探测。",
            DownloadHint = downloadHint,
            RuntimePageUrl = RuntimePageUrl,
            RuntimeSetupUrl = runtimeSetup,
            EnginePageUrl = EnginePageUrl,
            EngineSetupUrl = engineSetup,
            EngineSetupFileName = engineFile
        };
    }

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
            if (string.IsNullOrWhiteSpace(dll) || !File.Exists(dll))
                continue;

            var dllBits = ReadPeBits(dll);
            if (dllBits != expectedBits)
                continue;

            return name;
        }

        return null;
    }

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
