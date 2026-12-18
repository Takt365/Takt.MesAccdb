using System.Data;
using SqlSugar;
using Takt.Models.Entities;

namespace Takt.Services;

public sealed partial class TaktMesAccdbImportService
{
    /// <summary>
    /// order.accdb → PP_SapOrders。只处理工厂 C100。已有工单号+物料则全量更新 C001–C009。没有则新增全量。
    /// </summary>
    private static (int Inserted, int Updated) UpsertOrders(ISqlSugarClient client, DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 9, "order.accdb");
        var rows = new List<TaktPpSapOrders>();
        foreach (DataRow row in table.Rows)
        {
            var mapped = MapOrder(row);
            if (mapped.D_SAP_COOIS_C001 == "C100")
                rows.Add(mapped);
        }

        var inserted = 0;
        var updated = 0;
        var existed = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var matches = client.Queryable<TaktPpSapOrders>()
                .Where(x => x.D_SAP_COOIS_C002 == row.D_SAP_COOIS_C002 && x.D_SAP_COOIS_C003 == row.D_SAP_COOIS_C003)
                .ToList();
            if (matches.Count == 0)
                continue;

            existed.Add(OrderKey(row.D_SAP_COOIS_C002, row.D_SAP_COOIS_C003));
            foreach (var item in matches)
            {
                item.D_SAP_COOIS_C001 = row.D_SAP_COOIS_C001;
                item.D_SAP_COOIS_C002 = row.D_SAP_COOIS_C002;
                item.D_SAP_COOIS_C003 = row.D_SAP_COOIS_C003;
                item.D_SAP_COOIS_C004 = row.D_SAP_COOIS_C004;
                item.D_SAP_COOIS_C005 = row.D_SAP_COOIS_C005;
                item.D_SAP_COOIS_C006 = row.D_SAP_COOIS_C006;
                item.D_SAP_COOIS_C007 = row.D_SAP_COOIS_C007;
                item.D_SAP_COOIS_C008 = row.D_SAP_COOIS_C008;
                item.D_SAP_COOIS_C009 = row.D_SAP_COOIS_C009;
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                client.Updateable(item)
                    .UpdateColumns(x => new
                    {
                        x.D_SAP_COOIS_C001,
                        x.D_SAP_COOIS_C002,
                        x.D_SAP_COOIS_C003,
                        x.D_SAP_COOIS_C004,
                        x.D_SAP_COOIS_C005,
                        x.D_SAP_COOIS_C006,
                        x.D_SAP_COOIS_C007,
                        x.D_SAP_COOIS_C008,
                        x.D_SAP_COOIS_C009,
                        x.IsDelete,
                        x.Modifier,
                        x.ModifyTime
                    })
                    .ExecuteCommand();
            }

            updated++;
        }

        foreach (var row in rows)
        {
            if (existed.Contains(OrderKey(row.D_SAP_COOIS_C002, row.D_SAP_COOIS_C003)))
                continue;

            StampNewOrder(row, now, op);
            client.Insertable(row).ExecuteCommand();
            inserted++;
        }

        return (inserted, updated);
    }

    /// <summary>
    /// serial.accdb 第 1 列跳过，其后 4 列对应 C001–C004。工单+物料+序列号已存在则全量更新，否则新增全量。
    /// </summary>
    private static (int Inserted, int Updated) UpsertSerials(ISqlSugarClient client, DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 5, "serial.accdb");
        var inserted = 0;
        var updated = 0;
        foreach (DataRow row in table.Rows)
        {
            var plant = Fit(CellText(row[1]), 4);
            var orderNo = Fit(CellText(row[2]), 10);
            var material = Fit(CellText(row[3]), 20);
            var serial = Fit(CellText(row[4]), 40);
            var matches = client.Queryable<TaktPpSapOrderSerial>()
                .Where(x =>
                    x.D_SAP_SER05_C002 == orderNo
                    && x.D_SAP_SER05_C003 == material
                    && x.D_SAP_SER05_C004 == serial)
                .ToList();
            if (matches.Count == 0)
            {
                client.Insertable(new TaktPpSapOrderSerial
                {
                    Guid = Guid.NewGuid(),
                    D_SAP_SER05_C001 = plant,
                    D_SAP_SER05_C002 = orderNo,
                    D_SAP_SER05_C003 = material,
                    D_SAP_SER05_C004 = serial,
                    IsDelete = 0,
                    Creator = op,
                    CreateTime = now,
                    Modifier = null,
                    ModifyTime = null
                }).ExecuteCommand();
                inserted++;
                continue;
            }

            foreach (var item in matches)
            {
                item.D_SAP_SER05_C001 = plant;
                item.D_SAP_SER05_C002 = orderNo;
                item.D_SAP_SER05_C003 = material;
                item.D_SAP_SER05_C004 = serial;
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                client.Updateable(item)
                    .UpdateColumns(x => new
                    {
                        x.D_SAP_SER05_C001,
                        x.D_SAP_SER05_C002,
                        x.D_SAP_SER05_C003,
                        x.D_SAP_SER05_C004,
                        x.IsDelete,
                        x.Modifier,
                        x.ModifyTime
                    })
                    .ExecuteCommand();
            }

            updated++;
        }

        return (inserted, updated);
    }

    /// <summary>
    /// st.accdb → PP_SapManhour。键为物料 + 工作中心。已存在则全量更新 Z001–Z008，否则新增全量。
    /// </summary>
    private static (int Inserted, int Updated) UpsertManhours(ISqlSugarClient client, DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 8, "st.accdb");
        var inserted = 0;
        var updated = 0;
        foreach (DataRow row in table.Rows)
        {
            var material = Fit(CellText(row[1]), 20);
            var center = Fit(CellText(row[2]), 10);
            var matches = client.Queryable<TaktPpSapManhour>()
                .Where(x => x.D_SAP_ZPBLD_Z002 == material && x.D_SAP_ZPBLD_Z003 == center)
                .ToList();
            if (matches.Count == 0)
            {
                client.Insertable(new TaktPpSapManhour
                {
                    Guid = Guid.NewGuid(),
                    D_SAP_ZPBLD_Z001 = Fit(CellText(row[0]), 4),
                    D_SAP_ZPBLD_Z002 = material,
                    D_SAP_ZPBLD_Z003 = center,
                    D_SAP_ZPBLD_Z004 = Fit(CellText(row[3]), 40),
                    D_SAP_ZPBLD_Z005 = CellDecimal(row[4]),
                    D_SAP_ZPBLD_Z006 = Fit(CellText(row[5]), 1),
                    D_SAP_ZPBLD_Z007 = CellDecimal(row[6]),
                    D_SAP_ZPBLD_Z008 = Fit(CellText(row[7]), 3),
                    IsDelete = 0,
                    Creator = op,
                    CreateTime = now,
                    Modifier = null,
                    ModifyTime = null
                }).ExecuteCommand();
                inserted++;
                continue;
            }

            foreach (var item in matches)
            {
                item.D_SAP_ZPBLD_Z001 = Fit(CellText(row[0]), 4);
                item.D_SAP_ZPBLD_Z002 = material;
                item.D_SAP_ZPBLD_Z003 = center;
                item.D_SAP_ZPBLD_Z004 = Fit(CellText(row[3]), 40);
                item.D_SAP_ZPBLD_Z005 = CellDecimal(row[4]);
                item.D_SAP_ZPBLD_Z006 = Fit(CellText(row[5]), 1);
                item.D_SAP_ZPBLD_Z007 = CellDecimal(row[6]);
                item.D_SAP_ZPBLD_Z008 = Fit(CellText(row[7]), 3);
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                client.Updateable(item)
                    .UpdateColumns(x => new
                    {
                        x.D_SAP_ZPBLD_Z001,
                        x.D_SAP_ZPBLD_Z002,
                        x.D_SAP_ZPBLD_Z003,
                        x.D_SAP_ZPBLD_Z004,
                        x.D_SAP_ZPBLD_Z005,
                        x.D_SAP_ZPBLD_Z006,
                        x.D_SAP_ZPBLD_Z007,
                        x.D_SAP_ZPBLD_Z008,
                        x.IsDelete,
                        x.Modifier,
                        x.ModifyTime
                    })
                    .ExecuteCommand();
            }

            updated++;
        }

        return (inserted, updated);
    }

    /// <summary>
    /// item.accdb 第 1 列跳过，其后 34 列对应 Z001–Z034。
    /// C100 只处理品目タイプ为 ROH、FERT、HALB 的行：按物料全量更新 Z001–Z034 并补新增。
    /// 同物料若还有 H100 行，C100 全量写完后再用 H100 的検査中在庫登録覆盖 C100 的 D_SAP_ZCA1D_Z019。
    /// H100 不新增；目标库没有该 C100 物料则跳过。
    /// </summary>
    private static (int Inserted, int Updated) UpsertMaterials(ISqlSugarClient client, DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 35, "item.accdb");
        var rows = new List<TaktPpSapMaterial>();
        foreach (DataRow row in table.Rows)
            rows.Add(MapMaterial(row));

        var inserted = 0;
        var updated = 0;
        var existed = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows.Where(x => x.D_SAP_ZCA1D_Z001 == "C100" && IsHandledMaterialType(x.D_SAP_ZCA1D_Z004)))
        {
            var matches = client.Queryable<TaktPpSapMaterial>()
                .Where(x => x.D_SAP_ZCA1D_Z002 == row.D_SAP_ZCA1D_Z002)
                .ToList();
            if (matches.Count == 0)
                continue;

            existed.Add(row.D_SAP_ZCA1D_Z002);
            foreach (var item in matches)
            {
                ApplyMaterial(item, row);
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                client.Updateable(item)
                    .UpdateColumns(x => new
                    {
                        x.D_SAP_ZCA1D_Z001,
                        x.D_SAP_ZCA1D_Z002,
                        x.D_SAP_ZCA1D_Z003,
                        x.D_SAP_ZCA1D_Z004,
                        x.D_SAP_ZCA1D_Z005,
                        x.D_SAP_ZCA1D_Z006,
                        x.D_SAP_ZCA1D_Z007,
                        x.D_SAP_ZCA1D_Z008,
                        x.D_SAP_ZCA1D_Z009,
                        x.D_SAP_ZCA1D_Z010,
                        x.D_SAP_ZCA1D_Z011,
                        x.D_SAP_ZCA1D_Z012,
                        x.D_SAP_ZCA1D_Z013,
                        x.D_SAP_ZCA1D_Z014,
                        x.D_SAP_ZCA1D_Z015,
                        x.D_SAP_ZCA1D_Z016,
                        x.D_SAP_ZCA1D_Z017,
                        x.D_SAP_ZCA1D_Z018,
                        x.D_SAP_ZCA1D_Z019,
                        x.D_SAP_ZCA1D_Z020,
                        x.D_SAP_ZCA1D_Z021,
                        x.D_SAP_ZCA1D_Z022,
                        x.D_SAP_ZCA1D_Z023,
                        x.D_SAP_ZCA1D_Z024,
                        x.D_SAP_ZCA1D_Z025,
                        x.D_SAP_ZCA1D_Z026,
                        x.D_SAP_ZCA1D_Z027,
                        x.D_SAP_ZCA1D_Z028,
                        x.D_SAP_ZCA1D_Z029,
                        x.D_SAP_ZCA1D_Z030,
                        x.D_SAP_ZCA1D_Z031,
                        x.D_SAP_ZCA1D_Z032,
                        x.D_SAP_ZCA1D_Z033,
                        x.D_SAP_ZCA1D_Z034,
                        x.IsDelete,
                        x.Modifier,
                        x.ModifyTime
                    })
                    .ExecuteCommand();
            }

            updated++;
        }

        foreach (var row in rows.Where(x => x.D_SAP_ZCA1D_Z001 == "C100" && IsHandledMaterialType(x.D_SAP_ZCA1D_Z004)))
        {
            if (existed.Contains(row.D_SAP_ZCA1D_Z002))
                continue;

            StampNewMaterial(row, now, op);
            client.Insertable(row).ExecuteCommand();
            inserted++;
        }

        foreach (var row in rows.Where(x => x.D_SAP_ZCA1D_Z001 == "H100"))
        {
            var matches = client.Queryable<TaktPpSapMaterial>()
                .Where(x => x.D_SAP_ZCA1D_Z001 == "C100" && x.D_SAP_ZCA1D_Z002 == row.D_SAP_ZCA1D_Z002)
                .ToList();
            if (matches.Count == 0)
                continue;

            foreach (var item in matches)
            {
                item.D_SAP_ZCA1D_Z019 = row.D_SAP_ZCA1D_Z019;
                client.Updateable(item)
                    .UpdateColumns(x => new { x.D_SAP_ZCA1D_Z019 })
                    .ExecuteCommand();
            }

            updated++;
        }

        return (inserted, updated);
    }

    /// <summary>
    /// model.accdb 第 1 列跳过，其后 3 列对应物料、机种、仕向。物料已存在则全量更新，否则新增全量。
    /// </summary>
    private static (int Inserted, int Updated) UpsertModels(ISqlSugarClient client, DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 4, "model.accdb");
        var inserted = 0;
        var updated = 0;
        foreach (DataRow row in table.Rows)
        {
            var material = Fit(CellText(row[1]), 20);
            var model = Fit(CellText(row[2]), 40);
            var dest = Fit(CellText(row[3]), 40);
            var matches = client.Queryable<TaktPpSapModelDest>().Where(x => x.D_SAP_DEST_Z001 == material).ToList();
            if (matches.Count == 0)
            {
                client.Insertable(new TaktPpSapModelDest
                {
                    Guid = Guid.NewGuid(),
                    D_SAP_DEST_Z001 = material,
                    D_SAP_DEST_Z002 = model,
                    D_SAP_DEST_Z003 = dest,
                    IsDelete = 0,
                    Creator = op,
                    CreateTime = now,
                    Modifier = null,
                    ModifyTime = null
                }).ExecuteCommand();
                inserted++;
                continue;
            }

            foreach (var item in matches)
            {
                item.D_SAP_DEST_Z001 = material;
                item.D_SAP_DEST_Z002 = model;
                item.D_SAP_DEST_Z003 = dest;
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                client.Updateable(item)
                    .UpdateColumns(x => new
                    {
                        x.D_SAP_DEST_Z001,
                        x.D_SAP_DEST_Z002,
                        x.D_SAP_DEST_Z003,
                        x.IsDelete,
                        x.Modifier,
                        x.ModifyTime
                    })
                    .ExecuteCommand();
            }

            updated++;
        }

        return (inserted, updated);
    }

    private static TaktPpSapOrders MapOrder(DataRow row)
        => new()
        {
            D_SAP_COOIS_C001 = Fit(CellText(row[0]), 4),
            D_SAP_COOIS_C002 = Fit(CellText(row[1]), 10),
            D_SAP_COOIS_C003 = Fit(CellText(row[2]), 20),
            D_SAP_COOIS_C004 = Fit(CellText(row[3]), 100),
            D_SAP_COOIS_C005 = CellDecimal(row[4]),
            D_SAP_COOIS_C006 = CellDecimal(row[5]),
            D_SAP_COOIS_C007 = Fit(CellText(row[6]), 8),
            D_SAP_COOIS_C008 = Fit(CellText(row[7]), 10),
            D_SAP_COOIS_C009 = Fit(CellText(row[8]), 5)
        };

    private static bool IsHandledMaterialType(string? materialType)
        => materialType is "ROH" or "FERT" or "HALB";

    private static int CountHandledMaterials(DataTable table)
    {
        var count = 0;
        foreach (DataRow row in table.Rows)
        {
            if (IsHandledMaterialType(Fit(CellText(row[4]), 4)))
                count++;
        }

        return count;
    }

    private static void ApplyMaterial(TaktPpSapMaterial target, TaktPpSapMaterial source)
    {
        target.D_SAP_ZCA1D_Z001 = source.D_SAP_ZCA1D_Z001;
        target.D_SAP_ZCA1D_Z002 = source.D_SAP_ZCA1D_Z002;
        target.D_SAP_ZCA1D_Z003 = source.D_SAP_ZCA1D_Z003;
        target.D_SAP_ZCA1D_Z004 = source.D_SAP_ZCA1D_Z004;
        target.D_SAP_ZCA1D_Z005 = source.D_SAP_ZCA1D_Z005;
        target.D_SAP_ZCA1D_Z006 = source.D_SAP_ZCA1D_Z006;
        target.D_SAP_ZCA1D_Z007 = source.D_SAP_ZCA1D_Z007;
        target.D_SAP_ZCA1D_Z008 = source.D_SAP_ZCA1D_Z008;
        target.D_SAP_ZCA1D_Z009 = source.D_SAP_ZCA1D_Z009;
        target.D_SAP_ZCA1D_Z010 = source.D_SAP_ZCA1D_Z010;
        target.D_SAP_ZCA1D_Z011 = source.D_SAP_ZCA1D_Z011;
        target.D_SAP_ZCA1D_Z012 = source.D_SAP_ZCA1D_Z012;
        target.D_SAP_ZCA1D_Z013 = source.D_SAP_ZCA1D_Z013;
        target.D_SAP_ZCA1D_Z014 = source.D_SAP_ZCA1D_Z014;
        target.D_SAP_ZCA1D_Z015 = source.D_SAP_ZCA1D_Z015;
        target.D_SAP_ZCA1D_Z016 = source.D_SAP_ZCA1D_Z016;
        target.D_SAP_ZCA1D_Z017 = source.D_SAP_ZCA1D_Z017;
        target.D_SAP_ZCA1D_Z018 = source.D_SAP_ZCA1D_Z018;
        target.D_SAP_ZCA1D_Z019 = source.D_SAP_ZCA1D_Z019;
        target.D_SAP_ZCA1D_Z020 = source.D_SAP_ZCA1D_Z020;
        target.D_SAP_ZCA1D_Z021 = source.D_SAP_ZCA1D_Z021;
        target.D_SAP_ZCA1D_Z022 = source.D_SAP_ZCA1D_Z022;
        target.D_SAP_ZCA1D_Z023 = source.D_SAP_ZCA1D_Z023;
        target.D_SAP_ZCA1D_Z024 = source.D_SAP_ZCA1D_Z024;
        target.D_SAP_ZCA1D_Z025 = source.D_SAP_ZCA1D_Z025;
        target.D_SAP_ZCA1D_Z026 = source.D_SAP_ZCA1D_Z026;
        target.D_SAP_ZCA1D_Z027 = source.D_SAP_ZCA1D_Z027;
        target.D_SAP_ZCA1D_Z028 = source.D_SAP_ZCA1D_Z028;
        target.D_SAP_ZCA1D_Z029 = source.D_SAP_ZCA1D_Z029;
        target.D_SAP_ZCA1D_Z030 = source.D_SAP_ZCA1D_Z030;
        target.D_SAP_ZCA1D_Z031 = source.D_SAP_ZCA1D_Z031;
        target.D_SAP_ZCA1D_Z032 = source.D_SAP_ZCA1D_Z032;
        target.D_SAP_ZCA1D_Z033 = source.D_SAP_ZCA1D_Z033;
        target.D_SAP_ZCA1D_Z034 = source.D_SAP_ZCA1D_Z034;
    }

    private static TaktPpSapMaterial MapMaterial(DataRow row)
        => new()
        {
            D_SAP_ZCA1D_Z001 = Fit(CellText(row[1]), 4),
            D_SAP_ZCA1D_Z002 = Fit(CellText(row[2]), 20),
            D_SAP_ZCA1D_Z003 = Fit(CellText(row[3]), 1),
            D_SAP_ZCA1D_Z004 = Fit(CellText(row[4]), 4),
            D_SAP_ZCA1D_Z005 = Fit(CellText(row[5]), 40),
            D_SAP_ZCA1D_Z006 = Fit(CellText(row[6]), 4),
            D_SAP_ZCA1D_Z007 = Fit(CellText(row[7]), 40),
            D_SAP_ZCA1D_Z008 = Fit(CellText(row[8]), 10),
            D_SAP_ZCA1D_Z009 = Fit(CellText(row[9]), 4),
            D_SAP_ZCA1D_Z010 = Fit(CellText(row[10]), 1),
            D_SAP_ZCA1D_Z011 = Fit(CellText(row[11]), 2),
            D_SAP_ZCA1D_Z012 = Fit(CellText(row[12]), 1),
            D_SAP_ZCA1D_Z013 = CellInt(row[13]),
            D_SAP_ZCA1D_Z014 = Fit(CellText(row[14]), 4),
            D_SAP_ZCA1D_Z015 = CellInt(row[15]),
            D_SAP_ZCA1D_Z016 = Fit(CellText(row[16]), 4),
            D_SAP_ZCA1D_Z017 = Fit(CellText(row[17]), 8),
            D_SAP_ZCA1D_Z018 = CellDecimal(row[18]),
            D_SAP_ZCA1D_Z019 = Fit(CellText(row[19]), 1),
            D_SAP_ZCA1D_Z020 = Fit(CellText(row[20]), 5),
            D_SAP_ZCA1D_Z021 = Fit(CellText(row[21]), 10),
            D_SAP_ZCA1D_Z022 = Fit(CellText(row[22]), 1),
            D_SAP_ZCA1D_Z023 = Fit(CellText(row[23]), 40),
            D_SAP_ZCA1D_Z024 = Fit(CellText(row[24]), 40),
            D_SAP_ZCA1D_Z025 = Fit(CellText(row[25]), 4),
            D_SAP_ZCA1D_Z026 = CellDecimal(row[26]),
            D_SAP_ZCA1D_Z027 = Fit(CellText(row[27]), 4),
            D_SAP_ZCA1D_Z028 = Fit(CellText(row[28]), 1),
            D_SAP_ZCA1D_Z029 = Fit(CellText(row[29]), 4),
            D_SAP_ZCA1D_Z030 = Fit(CellText(row[30]), 4),
            D_SAP_ZCA1D_Z031 = Fit(CellText(row[31]), 4),
            D_SAP_ZCA1D_Z032 = Fit(CellText(row[32]), 40),
            D_SAP_ZCA1D_Z033 = CellDecimal(row[33]),
            D_SAP_ZCA1D_Z034 = Fit(CellText(row[34]), 2)
        };

    private static string OrderKey(string orderNo, string material)
        => orderNo + "\u001f" + material;

    private static void StampNewOrder(TaktPpSapOrders row, DateTime now, string op)
    {
        row.Guid = Guid.NewGuid();
        row.IsDelete = 0;
        row.Creator = op;
        row.CreateTime = now;
        row.Modifier = null;
        row.ModifyTime = null;
    }

    private static void StampNewMaterial(TaktPpSapMaterial row, DateTime now, string op)
    {
        row.Guid = Guid.NewGuid();
        row.IsDelete = 0;
        row.Creator = op;
        row.CreateTime = now;
        row.Modifier = null;
        row.ModifyTime = null;
    }
}
