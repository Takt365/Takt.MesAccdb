// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Ports
// 文件名称：ITaktAceEnvironment.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：本机 ACE 环境核对契约。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Ports;

/// <summary>
/// 本机 ACE 环境核对。
/// </summary>
public interface ITaktAceEnvironment
{
    /// <summary>
    /// 核对当前进程位数与本机 Microsoft.ACE.OLEDB 是否匹配。
    /// </summary>
    /// <returns>
    /// 核对结果。
    /// </returns>
    TaktAceMatchResult Check();
}
