// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktMesAccdbDownloadService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：生产数据 FTP 下载、accdb 上传与备份压缩。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using Serilog;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Repositories;

using Takt.Models.Ports;
using Takt.Models.Helpers;
using Takt.Models.Common;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 生产数据步骤：
/// 1) 连接 FTP，不通发邮件退出；
/// 2) 目录空发邮件结束；非空则缺文件发邮件跳过，存在的文件下载→上传→备份，任一步出错发邮件并继续后续文件。
/// </summary>
public sealed class TaktMesAccdbDownloadService : ITaktMesAccdbDownloadService
{
    private readonly ITaktFtpClient _ftp;
    private readonly ITaktXmlConfig _config;
    private readonly ITaktAccdbReader _reader;
    private readonly TaktMesAccdbImportService _import;
    private readonly TaktAccdbOptions _accdbOptions;
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;
    private readonly ITaktRepository<TaktMesAccdbFileLog> _fileLogRepository;
    private readonly TaktRuntimeSettings _runtime;
    private readonly ITaktHostInfoService _hostInfoService;
    private readonly ITaktMailClient _mail;

    /// <summary>
    /// 互斥标记。
    /// </summary>
    /// <remarks>
    /// 0=空闲，1=处理中。
    /// </remarks>
    private int _busy = 0;

    /// <summary>
    /// 是否已有下载上传或压缩在执行。
    /// </summary>
    public bool IsRunning => Volatile.Read(ref _busy) == 1;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="ftp">
    /// FTP 客户端。
    /// </param>
    /// <param name="reader">
    /// accdb 读取器。
    /// </param>
    /// <param name="import">
    /// 导入服务。
    /// </param>
    /// <param name="accdbOptions">
    /// accdb 目录与文件配置。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库选项。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    /// <param name="runtime">
    /// 运行时连接。
    /// </param>
    /// <param name="hostInfoService">
    /// 本机信息服务。
    /// </param>
    /// <param name="mail">
    /// 邮件客户端。
    /// </param>
    /// <param name="config">
    /// XML 配置。
    /// </param>
    /// <param name="fileLogRepository">
    /// 文件日志仓储。
    /// </param>
    public TaktMesAccdbDownloadService(
        ITaktFtpClient ftp,
        ITaktAccdbReader reader,
        TaktMesAccdbImportService import,
        TaktAccdbOptions accdbOptions,
        TaktDbOptions dbOptions, ITaktDbContext dbContext,
        TaktRuntimeSettings runtime,
        ITaktHostInfoService hostInfoService,
        ITaktMailClient mail,
        ITaktXmlConfig config,
        ITaktRepository<TaktMesAccdbFileLog> fileLogRepository)
    {
        _fileLogRepository = fileLogRepository ?? throw new ArgumentNullException(nameof(fileLogRepository));
        _config = config;
        _ftp = ftp;
        _reader = reader;
        _import = import;
        _accdbOptions = accdbOptions;
        _dbOptions = dbOptions;
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _runtime = runtime;
        _hostInfoService = hostInfoService;
        _mail = mail;
    }

    /// <summary>
    /// 执行下载上传。
    /// </summary>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 本次下载上传汇总。
    /// </returns>
    public TaktAccdbDownloadDto Download(CancellationToken cancellationToken = default)
        => Download(null, cancellationToken);

    /// <summary>
    /// 执行下载上传，并在每一步回调实时进度。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 本次下载上传汇总。
    /// </returns>
    public TaktAccdbDownloadDto Download(Action<string>? progress, CancellationToken cancellationToken = default)
    {
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
        {
            Log.Information("已有下载上传在执行，跳过本次");
            Report(progress, "ui.text.thereisalreadydownloadanduploadinprogres658e6f.message");
            return new TaktAccdbDownloadDto
            {
                Skipped = true,
                Message = "ui.text.thereisalreadydownloadanduploadinprogres658e6f.message"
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

    /// <summary>
    /// 已取得互斥后执行下载上传。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 本次下载上传汇总。
    /// </returns>
    private TaktAccdbDownloadDto DownloadUnlocked(Action<string>? progress, CancellationToken cancellationToken)
    {
        var result = new TaktAccdbDownloadDto();
        var expected = (_accdbOptions.Files ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (expected.Length == 0)
            expected = ["item.accdb", "ec.accdb", "ec_sub.accdb", "order.accdb", "serial.accdb", "st.accdb", "model.accdb"];

        var ftpOptions = _config.LoadFtp();
        var ftpContext =
            $"Host={ftpOptions.Host}:{ftpOptions.Port} Dir=/{ftpOptions.RemoteDir.Trim('/')} User={ftpOptions.User} Xml={_config.FtpSettingPath}";
        Log.Information(
            "ui.text.productiondatastartsexpectationfilesftp.message",
            string.Join(", ", expected),
            ftpContext);
        Report(progress, "ui.text.startdownloadinganduploadingexpectedfiles.message" + string.Join("、", expected));

        // 1) 连接 FTP 并列目录：通则继续；不通发邮件报错并退出
        IReadOnlyList<string> remoteFiles;
        var ftpWatch = Stopwatch.StartNew();
        Report(progress, "ui.text.connectingftp.status" + ftpOptions.Host + ":" + ftpOptions.Port + " …");
        try
        {
            remoteFiles = _ftp.ListFiles(ftpOptions);
        }
        catch (Exception ex)
        {
            var ftpElapsedMs = (int)ftpWatch.ElapsedMilliseconds;
            var detail = FormatFailure("ui.text.ftpconnectionfailedexitthistime.error", ftpContext, "ui.text.remotemanifestcannotbeobtained.message", expected, ex)
                + "ui.text.timetoconnecttoftp.fragment" + ftpElapsedMs + "ms";
            Log.Error(ex, "FTP 连接失败 {Ftp} 用时={ElapsedMs}ms", ftpContext, ftpElapsedMs);
            Report(progress, "ui.text.ftpconnectionfailedtimetaken.error" + ftpElapsedMs + "ui.text.milliseconds.fragment");
            var mailWarning = _mail.SendFtpConnectFailed(detail, TimeSpan.FromMilliseconds(ftpElapsedMs));
            result.Files.Add(RecordFailure("*", detail + mailWarning, ftpElapsedMs, mailAlreadySent: true));
            result.Message = "ui.text.theftpconnectionfailedanerrormessagewassa8c48b.error" + mailWarning;
            Report(progress, result.Message);
            return result;
        }

        var ftpConnectMs = (int)ftpWatch.ElapsedMilliseconds;
        Log.Information("FTP 连接并列目录完成 用时={ElapsedMs}ms {Ftp}", ftpConnectMs, ftpContext);
        Report(progress, "ui.text.ftpconnectionsuccessfulremotefile.success" + remoteFiles.Count + "ui.text.onetime.fragment" + ftpConnectMs + "ui.text.milliseconds.fragment");

        // 2) 目录空：发邮件通知，本次无任务（不阻断为重大失败）
        if (remoteFiles.Count == 0)
        {
            var remoteDirName = ftpOptions.RemoteDir.Trim().Trim('/');
            var emptyMsg =
                "ui.text.thisconnectionftp.message" + ftpOptions.Host.Trim() + "ui.text.takestime.fragment" + ftpConnectMs + "ui.text.milliseconds.fragment"
                + "ui.text.inftpserver.message" + remoteDirName + "ui.text.isemptytherearenofilestoprocess.message";
            Log.Information("{Message} {Ftp}", emptyMsg, ftpContext);
            Report(progress, emptyMsg);
            var mailWarning = _mail.SendEmptyDirectory(ftpConnectMs, ftpOptions.Host, ftpOptions.RemoteDir);
            var uiMsg = emptyMsg + mailWarning;
            Report(progress, uiMsg);
            WriteFileLog("*", string.Empty, string.Empty, string.Empty, 0, 0, 0, ftpConnectMs, true, uiMsg + " " + ftpContext);
            result.Files.Add(new TaktAccdbFileDownloadDto
            {
                FileName = "*",
                Status = "ui.text.skip.message",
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
                var miss = TaktUiRuntime.Fill(
                    "ui.text.thefilewanteddoesnotexistandwillnotbepro148a93.message",
                    ("wanted", wanted),
                    ("inventory", inventory));
                Log.Information("{Message} {Ftp}", miss, ftpContext);
                Report(progress, TaktUiRuntime.Fill(
                    "ui.text.thefilewanteddoesnotexistandwillnotbepro2ac872.message",
                    ("wanted", wanted)));
                var mailWarning = _mail.SendMissingFile(wanted, inventory);
                var uiMsg = TaktUiRuntime.Fill(
                    "ui.text.thefilewanteddoesnotexistandwillnotbepro2ac872.message",
                    ("wanted", wanted)) + mailWarning;
                if (!TaktStringHelper.IsNullOrWhiteSpace(mailWarning))
                    Report(progress, uiMsg);
                WriteFileLog(wanted, string.Empty, string.Empty, string.Empty, 0, 0, 0, 0, true, miss + " | " + ftpContext + mailWarning);
                result.Files.Add(new TaktAccdbFileDownloadDto
                {
                    FileName = wanted,
                    Status = "ui.text.skip.message",
                    Message = uiMsg
                });
                continue;
            }

            Report(progress, "ui.text.startprocessing2.message" + wanted);
            var fileResult = DownloadOne(ftpOptions, wanted, remoteName, ftpContext, progress, cancellationToken);
            result.Files.Add(fileResult);
            Report(progress, fileResult.Summary);
        }

        var ok = result.Files.Count(x => x.Status == "ui.text.success.success");
        var failed = result.Files.Count(x => x.Status == "ui.text.failed.error");
        var skipped = result.Files.Count(x => x.Status == "ui.text.skip.message");
        result.Message = TaktUiRuntime.Fill(
            "ui.text.completionsuccessokfailurefailedskipskipped.error",
            ("ok", ok.ToString()),
            ("failed", failed.ToString()),
            ("skipped", skipped.ToString()));
        if (failed > 0)
            Log.Error("生产数据结束 {Message}", result.Message);
        else
            Log.Information("生产数据结束 {Message}", result.Message);
        Report(progress, result.Message);
        return result;
    }

    /// <summary>
    /// 下载、上传并备份单个 accdb。
    /// </summary>
    /// <param name="ftpOptions">
    /// FTP 配置。
    /// </param>
    /// <param name="wanted">
    /// 期望文件名。
    /// </param>
    /// <param name="remoteName">
    /// 远程实际文件名。
    /// </param>
    /// <param name="ftpContext">
    /// FTP 上下文说明。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 单文件处理结果。
    /// </returns>
    private TaktAccdbFileDownloadDto DownloadOne(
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

        var safeWanted = Takt.Models.Security.TaktPathGuard.RequireFileName(wanted);
        var localPath = Takt.Models.Security.TaktPathGuard.CombineInside(downloadDir, safeWanted);
        var backupName = TaktDateHelper.FormatCompactDate(started) + "_" + safeWanted;
        var backupPath = Takt.Models.Security.TaktPathGuard.CombineInside(backupDir, backupName);

        try
        {
            Report(progress, "ui.text.downloading.status" + wanted);
            _ftp.Download(ftpOptions, remoteName, localPath);
            Log.Information("FTP 已落到下载目录 {Path}", localPath);
            Report(progress, "ui.text.downloaded.message" + wanted);

            Report(progress, "ui.text.readinganduploading.status" + wanted);
            var table = _reader.ReadUserTable(localPath, wanted);
            var outcome = _import.Import(wanted, table);
            Report(progress, FormatUploadCounts(wanted, outcome));

            if (_accdbOptions.DeleteRemoteAfterSuccess)
                _ftp.Delete(ftpOptions, remoteName);

            (backupName, backupPath) = UniqueBackup(backupDir, backupName);
            File.Move(localPath, backupPath);
            Log.Information("上传完成后已移到备份目录 源={Src} 目标={Dest}", localPath, backupPath);
            Report(progress, wanted + "ui.text.movedtobackupdirectory.fragment");

            var mailWarning = _mail.SendCompletion(wanted, outcome.RowCount, outcome.Inserted, outcome.Updated, watch.Elapsed, outcome.H100RowCount, outcome.H100Updated);
            if (!TaktStringHelper.IsNullOrWhiteSpace(mailWarning))
                Report(progress, wanted + mailWarning);
            else
                Report(progress, wanted + "ui.text.completionnotificationemailsent.fragment");
            var detail = outcome.Warning + mailWarning;
            var message = TaktStringHelper.IsNullOrWhiteSpace(detail)
                ? "ui.text.uploadedandmovedtobackupdirectory.message"
                : "ui.text.uploadedandmovedtobackupdirectory.message" + detail;
            if (wanted.Equals("item.accdb", StringComparison.OrdinalIgnoreCase))
                message += " H100=" + outcome.H100RowCount + "/" + outcome.H100Updated;
            WriteFileLog(wanted, backupName, backupPath, outcome.Target, outcome.RowCount, outcome.Inserted, outcome.Updated, (int)watch.ElapsedMilliseconds, true, message);

            return new TaktAccdbFileDownloadDto
            {
                FileName = wanted,
                Status = "ui.text.success.success",
                RowCount = outcome.RowCount,
                Inserted = outcome.Inserted,
                Updated = outcome.Updated,
                H100RowCount = outcome.H100RowCount,
                H100Inserted = outcome.H100Inserted,
                H100Updated = outcome.H100Updated,
                BackupPath = backupPath,
                Message = message
            };
        }
        catch (Exception ex)
        {
            var message = FormatFailure(
                "ui.text.singlefiledownloadanduploadfailedfile.error" + wanted + " Remote=" + remoteName + " Local=" + localPath,
                ftpContext,
                "Backup=" + backupPath,
                [wanted],
                ex);
            Log.Error(ex, "生产数据单文件失败 {File}", wanted);
            Report(progress, wanted + "ui.text.failure.fragment" + TaktSecretSanitizer.Mask(ex.Message));
            var mailWarning = _mail.SendProcessError(wanted, message, watch.Elapsed);
            return RecordFailure(wanted, message + mailWarning, (int)watch.ElapsedMilliseconds, mailAlreadySent: true);
        }
    }

    /// <summary>
    /// 记录失败并按需发邮件。
    /// </summary>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <param name="detail">
    /// 失败详情。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时毫秒。
    /// </param>
    /// <param name="mailAlreadySent">
    /// 是否已发送失败邮件。
    /// </param>
    /// <returns>
    /// Status 为失败的结果。
    /// </returns>
    private TaktAccdbFileDownloadDto RecordFailure(string fileName, string detail, int elapsedMs, bool mailAlreadySent = false)
    {
        if (!mailAlreadySent)
        {
            var mailWarning = _mail.SendProcessError(fileName, detail, TimeSpan.FromMilliseconds(elapsedMs));
            detail += mailWarning;
        }

        WriteFileLog(fileName, string.Empty, string.Empty, string.Empty, 0, 0, 0, elapsedMs, false, detail);
        return new TaktAccdbFileDownloadDto
        {
            FileName = fileName,
            Status = "ui.text.failed.error",
            Message = detail
        };
    }

    /// <summary>
    /// 拼失败说明并脱敏。
    /// </summary>
    /// <param name="reason">
    /// 失败原因。
    /// </param>
    /// <param name="ftpContext">
    /// FTP 上下文。
    /// </param>
    /// <param name="inventory">
    /// 远程清单或备份路径说明。
    /// </param>
    /// <param name="files">
    /// 涉及文件。
    /// </param>
    /// <param name="ex">
    /// 异常。
    /// </param>
    /// <returns>
    /// 脱敏后的失败文本。
    /// </returns>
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
            + "ui.text.filesinvolved.fragment"
            + string.Join(", ", files)
            + "]";
        if (ex is not null)
            text += "ui.text.exception.fragment" + ex;
        return TaktSecretSanitizer.Mask(text);
    }

    /// <summary>
    /// 备份目录中生成不重复的文件名。
    /// </summary>
    /// <param name="backupDir">
    /// 备份目录。
    /// </param>
    /// <param name="baseName">
    /// 期望文件名。
    /// </param>
    /// <returns>
    /// 实际文件名与完整路径。
    /// </returns>
    private static (string Name, string Path) UniqueBackup(string backupDir, string baseName)
    {
        var name = baseName;
        var path = Takt.Models.Security.TaktPathGuard.CombineInside(backupDir, Takt.Models.Security.TaktPathGuard.RequireFileName(name));
        if (!File.Exists(path))
            return (name, path);

        var stem = Path.GetFileNameWithoutExtension(baseName);
        var ext = Path.GetExtension(baseName);
        for (var seq = 1; seq < int.MaxValue; seq++)
        {
            name = stem + "_" + seq + ext;
            path = Takt.Models.Security.TaktPathGuard.CombineInside(backupDir, Takt.Models.Security.TaktPathGuard.RequireFileName(name));
            if (!File.Exists(path))
                return (name, path);
        }

        throw new IOException("ui.text.unabletogenerateuniquefilenamesintheback43f21c.message" + baseName);
    }

    /// <summary>
    /// 定时压缩：把 BackFile 中早于当月的散备份打进 yyyyMM.zip。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    public TaktBackupCompressDto CompressScheduled(Action<string>? progress = null, CancellationToken cancellationToken = default)
        => CompressCore(monthFilter: null, zipTag: "task", progress, cancellationToken);

    /// <summary>
    /// 手工压缩：只压缩所选年月的散备份。
    /// </summary>
    /// <param name="year">
    /// 年。
    /// </param>
    /// <param name="month">
    /// 月。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    public TaktBackupCompressDto CompressMonth(int year, int month, Action<string>? progress = null, CancellationToken cancellationToken = default)
    {
        if (year < 2000 || year > 2100 || month < 1 || month > 12)
        {
            var invalid = "ui.text.manualcompressionofmonthsisinvalid.invalid" + year.ToString("0000", CultureInfo.InvariantCulture) + "-" + month.ToString("00", CultureInfo.InvariantCulture) + "。";
            Report(progress, invalid);
            return new TaktBackupCompressDto { Message = invalid };
        }

        var filter = year.ToString("0000", CultureInfo.InvariantCulture) + month.ToString("00", CultureInfo.InvariantCulture);
        return CompressCore(filter, zipTag: "manual", progress, cancellationToken);
    }

    /// <summary>
    /// 互斥后压缩 BackFile。
    /// </summary>
    /// <param name="monthFilter">
    /// 空为定时模式；非空为手工 yyyyMM。
    /// </param>
    /// <param name="zipTag">
    /// task 或 manual。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    private TaktBackupCompressDto CompressCore(string? monthFilter, string zipTag, Action<string>? progress, CancellationToken cancellationToken)
    {
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
        {
            const string skip = "ui.text.thereisalreadyadownloadanduploadinprogre17e7e5.message";
            Log.Information(skip);
            Report(progress, skip);
            return new TaktBackupCompressDto { Skipped = true, Message = skip };
        }

        var watch = Stopwatch.StartNew();
        var triggerLabel = monthFilter is null ? "ui.text.timing.message" : "ui.text.handmade.message";
        var backupDir = string.Empty;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            backupDir = _accdbOptions.ResolveBackupDirectory();
            var trigger = monthFilter is null ? "scheduled" : "manual";
            Report(progress, monthFilter is null
                ? "ui.text.scheduledcompressionstartscompactingbulk04b6df.message"
                : "ui.text.manualcompressionstartsmonth.message" + monthFilter + "。");
            var zipped = CompressBackups(backupDir, DateTime.Now, monthFilter, zipTag);
            var message = zipped.Count == 0
                ? (monthFilter is null ? "ui.text.scheduledcompressioncompletednobulkfilescee620.success" : "ui.text.manualcompressioncompletednoloosefilesthismonth.success")
                : "ui.text.compressioncompleted2.success" + string.Join("、", zipped) + "。";
            Report(progress, message);
            Log.Information("BackFile 压缩结果 Trigger={Trigger} Tag={Tag} Month={Month} Zips=[{Zips}]", trigger, zipTag, monthFilter ?? "(before-current)", string.Join(", ", zipped));

            var mailResult = _mail.SendCompressSuccess(triggerLabel, backupDir, zipped, watch.Elapsed);
            if (!TaktStringHelper.IsNullOrWhiteSpace(mailResult))
            {
                Report(progress, mailResult);
                message += mailResult;
            }
            else
            {
                Report(progress, "ui.text.acompressednotificationemailhasbeensent.message");
            }

            var result = new TaktBackupCompressDto { Message = message };
            result.ZipFiles.AddRange(zipped);
            return result;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "BackFile 压缩失败 Trigger={Trigger}", triggerLabel);
            var detail = TaktSecretSanitizer.Mask(ex.Message) + " | " + ex;
            var mailResult = _mail.SendCompressFailure(triggerLabel, backupDir, detail, watch.Elapsed);
            if (!TaktStringHelper.IsNullOrWhiteSpace(mailResult))
                Report(progress, mailResult);
            else
                Report(progress, "ui.text.compressionfailurenotificationemailhasbeensent.error");
            throw;
        }
        finally
        {
            Volatile.Write(ref _busy, 0);
        }
    }

    /// <summary>
    /// 把 BackFile 散备份打进 zip，成功后删除散文件。
    /// </summary>
    /// <remarks>
    /// 定时：yyyyMM_task.zip；手工：yyyyMM_manual.zip。已存在则加序号，不覆盖。
    /// monthFilter 为空：定时模式，只压早于 asOf 当月；非空：手工模式，只压该 yyyyMM。
    /// </remarks>
    /// <param name="backupDir">
    /// 备份目录。
    /// </param>
    /// <param name="asOf">
    /// 作为当月基准的时间。
    /// </param>
    /// <param name="monthFilter">
    /// 手工月份；定时为空。
    /// </param>
    /// <param name="zipTag">
    /// zip 名后缀。
    /// </param>
    /// <returns>
    /// 新建 zip 文件名。
    /// </returns>
    private static IReadOnlyList<string> CompressBackups(string backupDir, DateTime asOf, string? monthFilter, string zipTag)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(backupDir))
        {
            Log.Information("BackFile 按月压缩跳过：备份目录为空");
            return [];
        }

        if (!Directory.Exists(backupDir))
        {
            Log.Information("BackFile 按月压缩跳过：目录不存在 Dir={Dir}", backupDir);
            return [];
        }

        var currentMonth = TaktDateHelper.FormatCompactMonth(asOf, CultureInfo.InvariantCulture);
        Log.Information(
            "ui.text.backfilemonthlycompressionstartsdirdircu6742cf.message",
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
            "ui.text.backfilemonthlycompressionscancompleteds22b947.success",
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
                "ui.text.backfileiscompressedbymonthmonthmonthzip3be507.message",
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
                "ui.text.backfilecompressioncompletedonamonthlyba2442c9.success",
                zipName,
                packed.Count,
                deleted);
        }

        Log.Information("BackFile 按月压缩结束 Zips=[{Zips}]", string.Join(", ", created));
        return created;
    }

    /// <summary>
    /// 从备份名取年月。格式：yyyyMMdd_原文件名。
    /// </summary>
    /// <param name="fileName">
    /// 备份文件名。
    /// </param>
    /// <param name="yyyyMM">
    /// 解析出的年月。
    /// </param>
    /// <returns>
    /// 能解析时为 true。
    /// </returns>
    private static bool TryGetBackupMonth(string fileName, out string yyyyMM)
    {
        yyyyMM = string.Empty;
        if (TaktStringHelper.IsNullOrEmpty(fileName) || fileName.Length < 9 || fileName[8] != '_')
            return false;

        var day = fileName.AsSpan(0, 8);
        for (var i = 0; i < 8; i++)
        {
            if (!char.IsDigit(day[i]))
                return false;
        }

        if (!TaktDateHelper.TryParse(
                day,
                TaktDateHelper.CompactDatePattern,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _))
            return false;

        yyyyMM = day[..6].ToString();
        return true;
    }

    /// <summary>
    /// 拼出本次上传的同步、新增、更新进度文本。item 同时给出 C100 与 H100；H100 只给出更新。
    /// </summary>
    /// <param name="fileName">
    /// 逻辑文件名。
    /// </param>
    /// <param name="outcome">
    /// 导入统计。
    /// </param>
    /// <returns>
    /// 进度文本。
    /// </returns>
    private static string FormatUploadCounts(string fileName, TaktAccdbImportDto outcome)
    {
        var text = fileName + "ui.text.uploadcompletedok.fragment" + outcome.RowCount
            + "ui.text.add.fragment" + outcome.Inserted
            + "ui.text.update.fragment" + outcome.Updated;
        if (!fileName.Equals("item.accdb", StringComparison.OrdinalIgnoreCase))
            return text;

        return text + " H100 " + outcome.H100RowCount
            + "ui.text.update.fragment" + outcome.H100Updated;
    }

    /// <summary>
    /// 向进度回调输出已脱敏文本。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="message">
    /// 进度文本。
    /// </param>
    private static void Report(Action<string>? progress, string message)
    {
        if (progress is null || TaktStringHelper.IsNullOrWhiteSpace(message))
            return;
        progress(TaktSecretSanitizer.Mask(message.Trim()));
    }

    /// <summary>
    /// 写入 Takt_Wpf_MesAccdb_FileLog。
    /// </summary>
    /// <param name="remoteFileName">
    /// 远程文件名。
    /// </param>
    /// <param name="backupName">
    /// 备份文件名。
    /// </param>
    /// <param name="backupPath">
    /// 备份路径。
    /// </param>
    /// <param name="target">
    /// 目标表。
    /// </param>
    /// <param name="rows">
    /// 行数。
    /// </param>
    /// <param name="inserted">
    /// 新增数。
    /// </param>
    /// <param name="updated">
    /// 更新数。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时毫秒。
    /// </param>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="message">
    /// 结果说明。
    /// </param>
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
        if (TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
            return;

        try
        {
            var host = _hostInfoService.GetCurrent();
            var db = _dbContext;
            db.InitDb(_dbOptions.InitDb);
            db.EnsureLogTables();
            _fileLogRepository.CreateAsync(new TaktMesAccdbFileLog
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
                CreatedBy = TaktActor.Current,
                CreatedIpAddr = host.LocalIpv4Addresses,
                CreatedAt = DateTime.Now,
                IsDeleted = 0
            }).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 Takt_Wpf_MesAccdb_FileLog 失败 文件={File}", remoteFileName);
        }
    }

}
