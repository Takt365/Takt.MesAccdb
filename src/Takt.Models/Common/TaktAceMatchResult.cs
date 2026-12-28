// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Common
// 文件名称：TaktAceMatchResult.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：本机 ACE 与当前进程位数的核对结果。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Common;
/// <summary>
/// 本机 ACE 与当前进程位数的核对结果。
/// </summary>
public sealed class TaktAceMatchResult
{
    /// <summary>
    /// 本机 ACE 与当前进程位数是否匹配。
    /// </summary>
    public bool Matched { get; init; }

    /// <summary>
    /// 当前进程位数。
    /// </summary>
    /// <remarks>
    /// 取值 32 或 64。
    /// </remarks>
    public int ProcessBits { get; init; } = 0;

    /// <summary>
    /// 64 位 ACE Provider 名。未安装时为空。
    /// </summary>
    public string? Ace64 { get; init; }

    /// <summary>
    /// 32 位 ACE Provider 名。未安装时为空。
    /// </summary>
    public string? Ace32 { get; init; }

    /// <summary>
    /// 当前进程可用的 ACE Provider。不匹配时为空。
    /// </summary>
    public string? Provider { get; init; }

    /// <summary>
    /// 核对结论。
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// 匹配状况全文。
    /// </summary>
    public string StatusText { get; init; } = string.Empty;

    /// <summary>
    /// 不匹配时的下载提示。
    /// </summary>
    public string DownloadHint { get; init; } = string.Empty;

    /// <summary>
    /// Access Runtime 说明页。
    /// </summary>
    public string RuntimePageUrl { get; init; } = string.Empty;

    /// <summary>
    /// 与进程位数一致的 Runtime 安装包地址。
    /// </summary>
    public string RuntimeSetupUrl { get; init; } = string.Empty;

    /// <summary>
    /// Access Database Engine 说明页。
    /// </summary>
    public string EnginePageUrl { get; init; } = string.Empty;

    /// <summary>
    /// 与进程位数一致的 Engine 安装包地址。
    /// </summary>
    public string EngineSetupUrl { get; init; } = string.Empty;

    /// <summary>
    /// Engine 安装包文件名。
    /// </summary>
    public string EngineSetupFileName { get; init; } = string.Empty;
}
