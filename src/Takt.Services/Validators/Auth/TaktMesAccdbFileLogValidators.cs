// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktMesAccdbFileLogValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktMesAccdbFileLog 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增TaktMesAccdbFileLog验证器。
/// </summary>
public sealed class TaktMesAccdbFileLogCreateValidator : AbstractValidator<TaktMesAccdbFileLogCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktMesAccdbFileLogCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.RemoteFileName)
            .NotEmpty().WithMessage("ui.text.remotefilenamecannotbeempty.required")
            .MaximumLength(260).WithMessage("ui.text.n2602.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remotefilenamecontainsspecialcharact.invalid");
        RuleFor(x => x.BackupFileName)
            .MaximumLength(260).WithMessage("ui.text.n260.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.backupfilenamecontainsspecialcharact.invalid");
        RuleFor(x => x.BackupPath)
            .MaximumLength(500).WithMessage("ui.text.n500.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.backuppathcontainsspecialcharactersp.invalid");
        RuleFor(x => x.TargetTable)
            .MaximumLength(80).WithMessage("ui.text.n802.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.targettablecontainsspecialcharacters.invalid");
        RuleFor(x => x.OperStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
    }
}

/// <summary>
/// 更新TaktMesAccdbFileLog验证器。
/// </summary>
public sealed class TaktMesAccdbFileLogUpdateValidator : AbstractValidator<TaktMesAccdbFileLogUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktMesAccdbFileLogUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.RemoteFileName)
            .NotEmpty().WithMessage("ui.text.remotefilenamecannotbeempty.required")
            .MaximumLength(260).WithMessage("ui.text.n2602.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remotefilenamecontainsspecialcharact.invalid");
        RuleFor(x => x.BackupFileName)
            .MaximumLength(260).WithMessage("ui.text.n260.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.backupfilenamecontainsspecialcharact.invalid");
        RuleFor(x => x.BackupPath)
            .MaximumLength(500).WithMessage("ui.text.n500.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.backuppathcontainsspecialcharactersp.invalid");
        RuleFor(x => x.TargetTable)
            .MaximumLength(80).WithMessage("ui.text.n802.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.targettablecontainsspecialcharacters.invalid");
        RuleFor(x => x.OperStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
    }
}

/// <summary>
/// 导入TaktMesAccdbFileLog验证器。
/// </summary>
public sealed class TaktMesAccdbFileLogImportValidator : AbstractValidator<TaktMesAccdbFileLogImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktMesAccdbFileLogImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.RemoteFileName)
            .NotEmpty().WithMessage("ui.text.remotefilenamecannotbeempty.required")
            .MaximumLength(260).WithMessage("ui.text.n2602.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remotefilenamecontainsspecialcharact.invalid");
        RuleFor(x => x.BackupFileName)
            .MaximumLength(260).WithMessage("ui.text.n260.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.backupfilenamecontainsspecialcharact.invalid");
        RuleFor(x => x.TargetTable)
            .MaximumLength(80).WithMessage("ui.text.n802.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.targettablecontainsspecialcharacters.invalid");
        RuleFor(x => x.OperStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}
