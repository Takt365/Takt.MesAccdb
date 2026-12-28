// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Infrastructure.Accdb
// 文件名称：TaktAccdbReader.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：用 SqlSugar Access 读取 accdb 用户表为 DataTable。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Data;
using System.Runtime.Versioning;
using SqlSugar.Access;
using Serilog;
using SqlSugar;

using Takt.Models.Ports;
using Takt.Models.Common;

namespace Takt.Infrastructure.Accdb;

/// <summary>
/// 用 SqlSugar（DbType.Access）读取 accdb 的用户表。
/// </summary>
/// <remarks>
/// 优先选用与文件主名同名的用户表；否则取第一张非 MSys 表。
/// </remarks>
public sealed class TaktAccdbReader : ITaktAccdbReader
{
    static TaktAccdbReader()
    {
        InstanceFactory.CustomAssemblies = [typeof(AccessProvider).Assembly];
    }

    /// <summary>
    /// 读取 accdb 中一张用户表的全部行。
    /// </summary>
    /// <param name="path">
    /// 本地 accdb 绝对路径。
    /// </param>
    /// <param name="fileName">
    /// 远程/逻辑文件名，用于日志与选表。
    /// </param>
    /// <returns>
    /// 表数据。
    /// </returns>
    public DataTable ReadUserTable(string path, string fileName)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("accdb 不存在。", path);

        try
        {
            using var db = new SqlSugarClient(new ConnectionConfig
            {
                ConnectionString = BuildConnectionString(path),
                DbType = SqlSugar.DbType.Access,
                IsAutoCloseConnection = true,
                InitKeyType = InitKeyType.Attribute
            });

            var tableName = PickTable(db, fileName);
            var data = db.Ado.GetDataTable($"SELECT * FROM [{Escape(tableName)}]");
            Log.Information(
                "SqlSugar Access 读取完成 文件={File} 表={Table} 行={Rows} 列={Cols}",
                fileName,
                tableName,
                data.Rows.Count,
                data.Columns.Count);
            return data;
        }
        catch (Exception ex) when (ex is not InvalidOperationException and not FileNotFoundException)
        {
            throw new InvalidOperationException(TaktUiRuntime.Fill(
                "ui.text.unabletoopenfilenameviasqlsugarexmessage.message",
                ("fileName", fileName),
                ("ex.Message", ex.Message)), ex);
        }
    }

    /// <summary>
    /// 选出要读取的用户表名。
    /// </summary>
    private static string PickTable(ISqlSugarClient db, string fileName)
    {
        var tables = db.DbMaintenance.GetTableInfoList(false) ?? [];
        var names = tables
            .Select(t => t.Name ?? string.Empty)
            .Where(name => name.Length > 0 && !name.StartsWith("MSys", StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (names.Count == 0)
            throw new InvalidOperationException(TaktUiRuntime.Fill(
                "ui.text.filenamenousertableavailable.message",
                ("fileName", fileName)));

        var stem = Path.GetFileNameWithoutExtension(fileName);
        var preferred = names.FirstOrDefault(name => string.Equals(name, stem, StringComparison.OrdinalIgnoreCase));
        if (preferred is not null)
            return preferred;

        if (names.Count > 1)
            Log.Warning(
                "accdb 含多张用户表，使用第一张 文件={File} 表={Table} 全部=[{All}]",
                fileName,
                names[0],
                string.Join(", ", names));

        return names[0];
    }

    /// <summary>
    /// Access 方括号标识符转义。
    /// </summary>
    private static string Escape(string tableName) => tableName.Replace("]", "]]", StringComparison.Ordinal);

    /// <summary>
    /// 按本机已注册且与当前进程位数一致的 ACE 提供程序生成连接字符串。
    /// </summary>
    [SupportedOSPlatform("windows")]
    private static string BuildConnectionString(string path)
    {
        var provider = TaktAceEnvironment.EnsureMatchedProvider();
        return $"Provider={provider};Data Source={path};Persist Security Info=False;";
    }
}
