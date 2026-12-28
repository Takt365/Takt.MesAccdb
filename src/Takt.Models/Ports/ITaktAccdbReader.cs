// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Ports
// 文件名称：ITaktAccdbReader.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：Access 数据库读取契约。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Data;

namespace Takt.Models.Ports;

/// <summary>
/// Access 数据库读取。
/// </summary>
public interface ITaktAccdbReader
{
    /// <summary>
    /// 读取用户表。
    /// </summary>
    /// <param name="path">
    /// Access 文件路径。
    /// </param>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <returns>
    /// 用户表数据。
    /// </returns>
    DataTable ReadUserTable(string path, string fileName);
}
