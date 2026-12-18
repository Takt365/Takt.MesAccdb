using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using Serilog;
using Takt.Infrastructure.Accdb;
using Takt.Infrastructure.Config;
using Takt.Infrastructure.Ftp;
using Takt.Infrastructure.Mail;
using Takt.Infrastructure.Db;
using Takt.Models.Dtos;
using Takt.Models.Entities;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces;

namespace Takt.Services;

/// <summary>
/// 生产数据步骤：
/// 1) 连接 FTP，不通发邮件退出；
/// 2) 目录空发邮件结束；非空则缺文件发邮件跳过，存在的文件下载→上传→备份，任一步出错发邮件并继续后续文件。
/// </summary>
public sealed class TaktMesAccdbDownloadService : ITaktMesAccdbDownloadService
{
    private readonly TaktFtpClient _ftp;
    private readonly TaktAccdbReader _reader;
    private readonly TaktMesAccdbImportService _import;
    private readonly TaktAccdbOptions _accdbOptions;
    private readonly TaktDbOptions _dbOptions;
    private readonly TaktRuntimeSettings _runtime;
    private readonly ITaktHostInfoService _hostInfoService;
    private readonly TaktMailClient _mail;
    private int _busy;

    public bool IsRunning => Volatile.Read(ref _busy) == 1;

    public TaktMesAccdbDownloadService(
        TaktFtpClient ftp,
        TaktAccdbReader reader,
        TaktMesAccdbImportService import,
        TaktAccdbOptions accdbOptions,
        TaktDbOptions dbOptions,
        TaktRuntimeSettings runtime,
        ITaktHostInfoService hostInfoService,
        TaktMailClient mail)
    {
        _ftp = ftp;
        _reader = reader;
        _import = import;
        _accdbOptions = accdbOptions;
        _dbOptions = dbOptions;
        _runtime = runtime;
        _hostInfoService = hostInfoService;
        _mail = mail;
    }

    public TaktAccdbDownloadResult Download(CancellationToken cancellationToken = default)
        => Download(null, cancellationToken);

    public TaktAccdbDownloadResult Download(Action<string>? progress, CancellationToken cancellationToken = default)
    {
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
        {
            Log.Information("已有下载上传在执行，跳过本次");
            Report(progress, "已有下载上传在执行，跳过本次。");
            return new TaktAccdbDownloadResult
            {
                Skipped = true,
                Message = "已有下载上传在执行，跳过本次。"
            };
        }

        try
        {
            return DownloadUnlocked(progress, cancellationToken);
        }
        finally
        {
            Interlocked.Exchange(ref _busy, 0);
        }
    }

    private TaktAccdbDownloadResult DownloadUnlocked(Action<string>? progress, CancellationToken cancellationToken)
    {
        var result = new TaktAccdbDownloadResult();
        var expected = (_accdbOptions.Files ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (expected.Length == 0)
            expected = ["item.accdb", "ec.accdb", "ec_sub.accdb", "order.accdb", "serial.accdb", "st.accdb", "model.accdb"];

        var ftpOptions = TaktXmlConfig.LoadFtp();
        var ftpContext =
            $"Host={ftpOptions.Host}:{ftpOptions.Port} Dir=/{ftpOptions.RemoteDir.Trim('/')} User={ftpOptions.User} Xml={TaktXmlConfig.FtpSettingPath}";
        Log.Information(
            "生产数据开始 期望=[{Files}] {Ftp}",
            string.Join(", ", expected),
            ftpContext);
        Report(progress, "开始下载上传，期望文件：" + string.Join("、", expected));

        // 1) 连接 FTP 并列目录：通则继续；不通发邮件报错并退出
        IReadOnlyList<string> remoteFiles;
        var ftpWatch = Stopwatch.StartNew();
        Report(progress, "正在连接 FTP " + ftpOptions.Host + ":" + ftpOptions.Port + " …");
        try
        {
            remoteFiles = _ftp.ListFiles(ftpOptions);
        }
        catch (Exception ex)
        {
            var ftpElapsedMs = (int)ftpWatch.ElapsedMilliseconds;
            var detail = FormatFailure("FTP 连接失败，本次退出", ftpContext, "远程清单=无法获取", expected, ex)
                + " | 连接 FTP 用时=" + ftpElapsedMs + "ms";
            Log.Error(ex, "FTP 连接失败 {Ftp} 用时={ElapsedMs}ms", ftpContext, ftpElapsedMs);
            Report(progress, "FTP 连接失败，用时 " + ftpElapsedMs + " 毫秒。");
            var mailWarning = _mail.SendFtpConnectFailed(detail, TimeSpan.FromMilliseconds(ftpElapsedMs));
            result.Files.Add(RecordFailure("*", detail + mailWarning, ftpElapsedMs, mailAlreadySent: true));
            result.Message = "FTP 连接失败，已发邮件报错并退出。" + mailWarning;
            Report(progress, result.Message);
            return result;
        }

        var ftpConnectMs = (int)ftpWatch.ElapsedMilliseconds;
        Log.Information("FTP 连接并列目录完成 用时={ElapsedMs}ms {Ftp}", ftpConnectMs, ftpContext);
        Report(progress, "FTP 连接成功，远程文件 " + remoteFiles.Count + " 个，用时 " + ftpConnectMs + " 毫秒。");

        // 2) 目录空：发邮件通知，本次无任务（不阻断为重大失败）
        if (remoteFiles.Count == 0)
        {
            var remoteDirName = ftpOptions.RemoteDir.Trim().Trim('/');
            var emptyMsg =
                "本次连接FTP（" + ftpOptions.Host.Trim() + "）耗时：" + ftpConnectMs + " 毫秒。"
                + "FTP服务器中" + remoteDirName + "为空，没有文件需要处理。";
            Log.Information("{Message} {Ftp}", emptyMsg, ftpContext);
            Report(progress, emptyMsg);
            var mailWarning = _mail.SendEmptyDirectory(ftpConnectMs, ftpOptions.Host, ftpOptions.RemoteDir);
            var uiMsg = emptyMsg + mailWarning;
            Report(progress, uiMsg);
            WriteFileLog("*", string.Empty, string.Empty, string.Empty, 0, 0, 0, ftpConnectMs, true, uiMsg + " " + ftpContext);
            result.Files.Add(new TaktAccdbFileResult
            {
                FileName = "*",
                Status = "跳过",
                Message = uiMsg
            });
            result.Message = uiMsg;
            return result;
        }

        // 3) 非空：缺文件发邮件并跳过；存在的文件下载→上传→备份；任一步出错发邮件，继续后续文件
        var inventory = string.Join(", ", remoteFiles);
        foreach (var wanted in expected)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var remoteName = remoteFiles.FirstOrDefault(x => x.Equals(wanted, StringComparison.OrdinalIgnoreCase));
            if (remoteName is null)
            {
                var miss = $"文件 {wanted} 不存在，本次不处理。远程清单=[{inventory}]";
                Log.Information("{Message} {Ftp}", miss, ftpContext);
                Report(progress, $"文件 {wanted} 不存在，本次不处理。");
                var mailWarning = _mail.SendMissingFile(wanted, inventory);
                var uiMsg = $"文件 {wanted} 不存在，本次不处理。" + mailWarning;
                if (!string.IsNullOrWhiteSpace(mailWarning))
                    Report(progress, uiMsg);
                WriteFileLog(wanted, string.Empty, string.Empty, string.Empty, 0, 0, 0, 0, true, miss + " | " + ftpContext + mailWarning);
                result.Files.Add(new TaktAccdbFileResult
                {
                    FileName = wanted,
                    Status = "跳过",
                    Message = uiMsg
                });
                continue;
            }

            Report(progress, "开始处理 " + wanted);
            var fileResult = DownloadOne(ftpOptions, wanted, remoteName, ftpContext, progress, cancellationToken);
            result.Files.Add(fileResult);
            Report(progress, fileResult.Summary);
        }

        var ok = result.Files.Count(x => x.Status == "成功");
        var failed = result.Files.Count(x => x.Status == "失败");
        var skipped = result.Files.Count(x => x.Status == "跳过");
        result.Message = $"完成：成功 {ok}，失败 {failed}，跳过 {skipped}。";
        if (failed > 0)
            Log.Error("生产数据结束 {Message}", result.Message);
        else
            Log.Information("生产数据结束 {Message}", result.Message);
        Report(progress, result.Message);
        return result;
    }

    private TaktAccdbFileResult DownloadOne(
        TaktFtpOptions ftpOptions,
        string wanted,
        string remoteName,
        string ftpContext,
        Action<string>? progress,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var watch = Stopwatch.StartNew();
        var started = DateTime.Now;
        var downloadDir = _accdbOptions.ResolveDownloadDirectory();
        var backupDir = _accdbOptions.ResolveBackupDirectory();
        Directory.CreateDirectory(downloadDir);
        Directory.CreateDirectory(backupDir);

        var localPath = Path.Combine(downloadDir, wanted);
        var backupName = started.ToString("yyyyMMdd") + "_" + wanted;
        var backupPath = Path.Combine(backupDir, backupName);

        try
        {
            Report(progress, "正在下载 " + wanted);
            _ftp.Download(ftpOptions, remoteName, localPath);
            Log.Information("FTP 已落到下载目录 {Path}", localPath);
            Report(progress, "已下载 " + wanted);

            Report(progress, "正在读取并上传 " + wanted);
            var table = _reader.ReadUserTable(localPath, wanted);
            var outcome = _import.Import(wanted, table);
            Report(progress, wanted + " 上传完成，行 " + outcome.RowCount + "，新增 " + outcome.Inserted + "，更新 " + outcome.Updated);

            if (_accdbOptions.DeleteRemoteAfterSuccess)
                _ftp.Delete(ftpOptions, remoteName);

            (backupName, backupPath) = UniqueBackup(backupDir, backupName);
            File.Move(localPath, backupPath);
            Log.Information("上传完成后已移到备份目录 源={Src} 目标={Dest}", localPath, backupPath);
            Report(progress, wanted + " 已移到备份目录。");

            var mailWarning = _mail.SendCompletion(wanted, outcome.RowCount, outcome.Inserted, outcome.Updated, watch.Elapsed);
            if (!string.IsNullOrWhiteSpace(mailWarning))
                Report(progress, wanted + mailWarning);
            else
                Report(progress, wanted + " 完成通知邮件已发送。");
            var detail = outcome.Warning + mailWarning;
            var message = string.IsNullOrWhiteSpace(detail)
                ? "已上传，并移动到备份目录。"
                : "已上传，并移动到备份目录。" + detail;
            WriteFileLog(wanted, backupName, backupPath, outcome.Target, outcome.RowCount, outcome.Inserted, outcome.Updated, (int)watch.ElapsedMilliseconds, true, message);

            return new TaktAccdbFileResult
            {
                FileName = wanted,
                Status = "成功",
                RowCount = outcome.RowCount,
                Inserted = outcome.Inserted,
                Updated = outcome.Updated,
                BackupPath = backupPath,
                Message = message
            };
        }
        catch (Exception ex)
        {
            var message = FormatFailure(
                "单文件下载上传失败 File=" + wanted + " Remote=" + remoteName + " Local=" + localPath,
                ftpContext,
                "Backup=" + backupPath,
                [wanted],
                ex);
            Log.Error(ex, "生产数据单文件失败 {File}", wanted);
            Report(progress, wanted + " 失败：" + TaktSecretSanitizer.Mask(ex.Message));
            var mailWarning = _mail.SendProcessError(wanted, message, watch.Elapsed);
            return RecordFailure(wanted, message + mailWarning, (int)watch.ElapsedMilliseconds, mailAlreadySent: true);
        }
    }

    private TaktAccdbFileResult RecordFailure(string fileName, string detail, int elapsedMs, bool mailAlreadySent = false)
    {
        if (!mailAlreadySent)
        {
            var mailWarning = _mail.SendProcessError(fileName, detail, TimeSpan.FromMilliseconds(elapsedMs));
            detail += mailWarning;
        }

        WriteFileLog(fileName, string.Empty, string.Empty, string.Empty, 0, 0, 0, elapsedMs, false, detail);
        return new TaktAccdbFileResult
        {
            FileName = fileName,
            Status = "失败",
            Message = detail
        };
    }

    private static string FormatFailure(
        string reason,
        string ftpContext,
        string inventory,
        IReadOnlyList<string> files,
        Exception? ex)
    {
        var text =
            reason
            + " | "
            + ftpContext
            + " | "
            + inventory
            + " | 涉及文件=["
            + string.Join(", ", files)
            + "]";
        if (ex is not null)
            text += " | 异常=" + ex;
        return TaktSecretSanitizer.Mask(text);
    }

    private static (string Name, string Path) UniqueBackup(string backupDir, string baseName)
    {
        var name = baseName;
        var path = Path.Combine(backupDir, name);
        if (!File.Exists(path))
            return (name, path);

        var stem = Path.GetFileNameWithoutExtension(baseName);
        var ext = Path.GetExtension(baseName);
        for (var seq = 1; seq < int.MaxValue; seq++)
        {
            name = stem + "_" + seq + ext;
            path = Path.Combine(backupDir, name);
            if (!File.Exists(path))
                return (name, path);
        }

        throw new IOException("备份目录中无法生成不重复的文件名：" + baseName);
    }

    public TaktBackupCompressResult CompressScheduled(Action<string>? progress = null, CancellationToken cancellationToken = default)
        => CompressCore(monthFilter: null, zipTag: "task", progress, cancellationToken);

    public TaktBackupCompressResult CompressMonth(int year, int month, Action<string>? progress = null, CancellationToken cancellationToken = default)
    {
        if (year < 2000 || year > 2100 || month < 1 || month > 12)
        {
            var invalid = "手工压缩月份无效：" + year.ToString("0000", CultureInfo.InvariantCulture) + "-" + month.ToString("00", CultureInfo.InvariantCulture) + "。";
            Report(progress, invalid);
            return new TaktBackupCompressResult { Message = invalid };
        }

        var filter = year.ToString("0000", CultureInfo.InvariantCulture) + month.ToString("00", CultureInfo.InvariantCulture);
        return CompressCore(filter, zipTag: "manual", progress, cancellationToken);
    }

    private TaktBackupCompressResult CompressCore(string? monthFilter, string zipTag, Action<string>? progress, CancellationToken cancellationToken)
    {
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
        {
            const string skip = "已有下载上传在执行，跳过本次压缩。";
            Log.Information(skip);
            Report(progress, skip);
            return new TaktBackupCompressResult { Skipped = true, Message = skip };
        }

        var watch = Stopwatch.StartNew();
        var triggerLabel = monthFilter is null ? "定时" : "手工";
        var backupDir = string.Empty;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            backupDir = _accdbOptions.ResolveBackupDirectory();
            var trigger = monthFilter is null ? "scheduled" : "manual";
            Report(progress, monthFilter is null
                ? "定时压缩开始：压缩早于当月的散备份。"
                : "手工压缩开始：月份 " + monthFilter + "。");
            var zipped = CompressBackups(backupDir, DateTime.Now, monthFilter, zipTag);
            var message = zipped.Count == 0
                ? (monthFilter is null ? "定时压缩完成：无待处理散文件。" : "手工压缩完成：该月无散文件。")
                : "压缩完成：" + string.Join("、", zipped) + "。";
            Report(progress, message);
            Log.Information("BackFile 压缩结果 Trigger={Trigger} Tag={Tag} Month={Month} Zips=[{Zips}]", trigger, zipTag, monthFilter ?? "(before-current)", string.Join(", ", zipped));

            var mailResult = _mail.SendCompressSuccess(triggerLabel, backupDir, zipped, watch.Elapsed);
            if (!string.IsNullOrWhiteSpace(mailResult))
            {
                Report(progress, mailResult);
                message += mailResult;
            }
            else
            {
                Report(progress, "压缩通知邮件已发送。");
            }

            var result = new TaktBackupCompressResult { Message = message };
            result.ZipFiles.AddRange(zipped);
            return result;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "BackFile 压缩失败 Trigger={Trigger}", triggerLabel);
            var detail = TaktSecretSanitizer.Mask(ex.Message) + " | " + ex;
            var mailResult = _mail.SendCompressFailure(triggerLabel, backupDir, detail, watch.Elapsed);
            if (!string.IsNullOrWhiteSpace(mailResult))
                Report(progress, mailResult);
            else
                Report(progress, "压缩失败通知邮件已发送。");
            throw;
        }
        finally
        {
            Volatile.Write(ref _busy, 0);
        }
    }

    /// <summary>
    /// 把 BackFile 散备份打进 yyyyMM.zip，成功后删除散文件。
    /// monthFilter 为空：定时模式，只压早于 asOf 当月；非空：手工模式，只压该 yyyyMM。
    /// </summary>
    /// <summary>
    /// 定时：yyyyMM_task.zip；手工：yyyyMM_manual.zip。已存在则加序号，不覆盖。
    /// </summary>
    private static IReadOnlyList<string> CompressBackups(string backupDir, DateTime asOf, string? monthFilter, string zipTag)
    {
        if (string.IsNullOrWhiteSpace(backupDir))
        {
            Log.Information("BackFile 按月压缩跳过：备份目录为空");
            return [];
        }

        if (!Directory.Exists(backupDir))
        {
            Log.Information("BackFile 按月压缩跳过：目录不存在 Dir={Dir}", backupDir);
            return [];
        }

        var currentMonth = asOf.ToString("yyyyMM", CultureInfo.InvariantCulture);
        Log.Information(
            "BackFile 按月压缩开始 Dir={Dir} CurrentMonth={Month} Mode={Mode} Filter={Filter} Tag={Tag}",
            backupDir,
            currentMonth,
            monthFilter is null ? "ScheduledBeforeCurrent" : "ManualMonth",
            monthFilter ?? string.Empty,
            zipTag);

        var groups = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var scanned = 0;
        var skippedZip = 0;
        var skippedName = 0;
        var skippedFilter = 0;
        foreach (var path in Directory.EnumerateFiles(backupDir))
        {
            scanned++;
            var name = Path.GetFileName(path);
            if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                skippedZip++;
                continue;
            }

            if (!TryGetBackupMonth(name, out var month))
            {
                skippedName++;
                continue;
            }

            if (monthFilter is null)
            {
                if (string.CompareOrdinal(month, currentMonth) >= 0)
                {
                    skippedFilter++;
                    continue;
                }
            }
            else if (!string.Equals(month, monthFilter, StringComparison.Ordinal))
            {
                skippedFilter++;
                continue;
            }

            if (!groups.TryGetValue(month, out var list))
            {
                list = [];
                groups[month] = list;
            }

            list.Add(path);
        }

        Log.Information(
            "BackFile 按月压缩扫描完成 Scanned={Scanned} Months={Months} SkipZip={SkipZip} SkipName={SkipName} SkipFilter={SkipFilter}",
            scanned,
            groups.Count,
            skippedZip,
            skippedName,
            skippedFilter);

        if (groups.Count == 0)
        {
            Log.Information("BackFile 按月压缩无待处理散文件 Dir={Dir}", backupDir);
            return [];
        }

        var created = new List<string>();
        foreach (var (month, files) in groups.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var (zipName, zipPath) = UniqueBackup(backupDir, month + "_" + zipTag + ".zip");
            var ordered = files.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
            var totalBytes = ordered.Sum(f => new FileInfo(f).Length);
            Log.Information(
                "BackFile 按月压缩处理 Month={Month} Zip={Zip} Tag={Tag} Mode=Create Files={Count} Bytes={Bytes} List=[{List}]",
                month,
                zipPath,
                zipTag,
                ordered.Count,
                totalBytes,
                string.Join(", ", ordered.Select(Path.GetFileName)));

            var packed = new List<string>();
            var usedEntries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                foreach (var file in ordered)
                {
                    var entryName = Path.GetFileName(file);
                    var fileBytes = new FileInfo(file).Length;
                    if (!usedEntries.Add(entryName))
                    {
                        Log.Warning("BackFile 按月压缩跳过重复条目（不覆盖） Entry={Entry} File={File}", entryName, file);
                        continue;
                    }

                    Log.Information("BackFile 按月压缩写入条目 Entry={Entry} File={File} Bytes={Bytes}", entryName, file, fileBytes);
                    zip.CreateEntryFromFile(file, entryName, CompressionLevel.Optimal);
                    packed.Add(file);
                }
            }

            if (packed.Count == 0)
            {
                try
                {
                    File.Delete(zipPath);
                    Log.Warning("BackFile 按月压缩无有效条目，已删除空 Zip={Zip}", zipPath);
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "BackFile 按月压缩删除空 Zip 失败 Zip={Zip}", zipPath);
                }

                continue;
            }

            var zipBytes = new FileInfo(zipPath).Length;
            Log.Information("BackFile 按月压缩归档完成 Zip={Zip} ZipBytes={ZipBytes} Entries={Count}", zipPath, zipBytes, packed.Count);

            var deleted = 0;
            foreach (var file in packed)
            {
                try
                {
                    File.Delete(file);
                    deleted++;
                    Log.Information("BackFile 按月压缩后删除散文件 File={File}", file);
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "BackFile 按月压缩后删除散文件失败 File={File}", file);
                }
            }

            created.Add(zipName);
            Log.Information(
                "BackFile 按月压缩完成 Zip={Zip} Packed={Packed} Deleted={Deleted}",
                zipName,
                packed.Count,
                deleted);
        }

        Log.Information("BackFile 按月压缩结束 Zips=[{Zips}]", string.Join(", ", created));
        return created;
    }

    private static bool TryGetBackupMonth(string fileName, out string yyyyMM)
    {
        yyyyMM = string.Empty;
        if (string.IsNullOrEmpty(fileName) || fileName.Length < 9 || fileName[8] != '_')
            return false;

        var day = fileName.AsSpan(0, 8);
        for (var i = 0; i < 8; i++)
        {
            if (!char.IsDigit(day[i]))
                return false;
        }

        if (!DateTime.TryParseExact(
                day,
                "yyyyMMdd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _))
            return false;

        yyyyMM = day[..6].ToString();
        return true;
    }

    private static void Report(Action<string>? progress, string message)
    {
        if (progress is null || string.IsNullOrWhiteSpace(message))
            return;
        progress(TaktSecretSanitizer.Mask(message.Trim()));
    }

    private void WriteFileLog(
        string remoteFileName,
        string backupName,
        string backupPath,
        string target,
        int rows,
        int inserted,
        int updated,
        int elapsedMs,
        bool success,
        string message)
    {
        if (string.IsNullOrWhiteSpace(_runtime.ConnectionString))
            return;

        try
        {
            var host = _hostInfoService.GetCurrent();
            using var db = new TaktDbContext(_runtime.ConnectionString);
            db.InitDb(_dbOptions.InitDb);
            db.EnsureLogTables();
            db.Client.Insertable(new TaktAccdbFileLog
            {
                RemoteFileName = remoteFileName,
                BackupFileName = backupName,
                BackupPath = backupPath,
                TargetTable = target,
                RowCount = rows,
                Inserted = inserted,
                Updated = updated,
                ElapsedMs = elapsedMs,
                OperStatus = success ? 1 : 0,
                Message = TaktSecretSanitizer.Mask(message),
                CreatedBy = host.UserDisplayName,
                CreatedIpAddr = host.LocalIpv4Addresses,
                CreatedAt = DateTime.Now,
                IsDeleted = 0
            }).ExecuteCommand();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 Takt_MesAccdb_FileLog 失败 文件={File}", remoteFileName);
        }
    }

}
