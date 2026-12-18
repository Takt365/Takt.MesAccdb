using Serilog;
using SqlSugar;
using Takt.Models.Entities;

namespace Takt.Infrastructure.Db;

/// <summary>
/// MSSQL 上下文。InitDb 开启时 CodeFirst 只建 Takt_MesAccdb_OperLog、Takt_MesAccdb_FileLog。
/// PP_Sap* 只读写既有表，禁止 InitTables。
/// </summary>
public sealed class TaktDbContext : IDisposable
{
    private static readonly Type[] CodeFirstEntityTypes =
    [
        typeof(TaktOperLog),
        typeof(TaktAccdbFileLog)
    ];

    private static readonly Type[] NeverCreateTableTypes =
    [
        typeof(TaktPpSapEcn),
        typeof(TaktPpSapEcnSub),
        typeof(TaktPpSapOrders),
        typeof(TaktPpSapOrderSerial),
        typeof(TaktPpSapManhour),
        typeof(TaktPpSapMaterial),
        typeof(TaktPpSapModelDest)
    ];

    private readonly SqlSugarScope _db;

    public string ConnectionString { get; }

    public ISqlSugarClient Client => _db;

    public TaktDbContext(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("数据库连接字符串不能为空。");

        ConnectionString = connectionString;
        _db = TaktSqlSugarFactory.Create(connectionString);
    }

    /// <summary>
    /// InitDb 为 true 时创建数据库（若不存在），并只初始化 Takt_MesAccdb_OperLog、Takt_MesAccdb_FileLog。
    /// </summary>
    public void InitDb(bool enabled)
    {
        EnsureCodeFirstOnlyLogTables(CodeFirstEntityTypes);
        if (!enabled)
            return;

        _db.DbMaintenance.CreateDatabase();
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
    }

    /// <summary>
    /// 只补 Takt_MesAccdb_OperLog、Takt_MesAccdb_FileLog，不建库，不建、不改其它表。
    /// </summary>
    public void EnsureLogTables()
    {
        EnsureCodeFirstOnlyLogTables(CodeFirstEntityTypes);
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
    }

    private static void EnsureCodeFirstOnlyLogTables(IReadOnlyList<Type> types)
    {
        if (types.Count != 2
            || !types.Contains(typeof(TaktOperLog))
            || !types.Contains(typeof(TaktAccdbFileLog)))
        {
            throw new InvalidOperationException(
                "InitDb / CodeFirst 只允许 Takt_MesAccdb_OperLog 与 Takt_MesAccdb_FileLog。");
        }

        foreach (var banned in NeverCreateTableTypes)
        {
            if (types.Any(t => t == banned))
            {
                throw new InvalidOperationException(
                    $"{banned.Name} 禁止 InitDb / CodeFirst 建表。初始化只允许 Takt_MesAccdb_OperLog 与 Takt_MesAccdb_FileLog。");
            }
        }
    }

    public void Dispose() => _db.Dispose();
}
