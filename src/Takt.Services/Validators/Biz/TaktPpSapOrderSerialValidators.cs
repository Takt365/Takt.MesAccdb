// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktPpSapOrderSerialValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktPpSapOrderSerial 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktPpSapOrderSerial验证器。
/// </summary>
public sealed class TaktPpSapOrderSerialCreateValidator : AbstractValidator<TaktPpSapOrderSerialCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktPpSapOrderSerialCreateValidator()
    {
        RuleFor(x => x.D_SAP_SER05_C001)
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_SER05_C002)
            .NotEmpty().WithMessage("ui.text.workordercannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.workordercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_SER05_C003)
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_SER05_C004)
            .NotEmpty().WithMessage("ui.text.serialnumbercannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.n4021.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.serialnumbercontainsspecialcharacter.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}

/// <summary>
/// 更新TaktPpSapOrderSerial验证器。
/// </summary>
public sealed class TaktPpSapOrderSerialUpdateValidator : AbstractValidator<TaktPpSapOrderSerialUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktPpSapOrderSerialUpdateValidator()
    {
        RuleFor(x => x.D_SAP_SER05_C001)
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_SER05_C002)
            .NotEmpty().WithMessage("ui.text.workordercannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.workordercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_SER05_C003)
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_SER05_C004)
            .NotEmpty().WithMessage("ui.text.serialnumbercannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.n4021.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.serialnumbercontainsspecialcharacter.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
        RuleFor(x => x.Guid)
            .NotEmpty().WithMessage("ui.text.guid.message");
    }
}

/// <summary>
/// 导入TaktPpSapOrderSerial验证器。
/// </summary>
public sealed class TaktPpSapOrderSerialImportValidator : AbstractValidator<TaktPpSapOrderSerialImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktPpSapOrderSerialImportValidator()
    {
        RuleFor(x => x.D_SAP_SER05_C001)
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_SER05_C002)
            .NotEmpty().WithMessage("ui.text.workordercannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.workordercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_SER05_C003)
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_SER05_C004)
            .NotEmpty().WithMessage("ui.text.serialnumbercannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.n4021.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.serialnumbercontainsspecialcharacter.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}
