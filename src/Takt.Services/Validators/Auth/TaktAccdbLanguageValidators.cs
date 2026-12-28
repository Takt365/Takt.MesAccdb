// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktAccdbLanguageValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktAccdbLanguage 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Helpers;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增TaktAccdbLanguage验证器。
/// </summary>
public sealed class TaktAccdbLanguageCreateValidator : AbstractValidator<TaktAccdbLanguageCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktAccdbLanguageCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text699d4768.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text6a66a379.invalid");
        RuleFor(x => x.LanguageCode)
            .NotEmpty().WithMessage("ui.text.text47704c35.required")
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languagecodecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.LanguageCodePattern).WithMessage("ui.text.text6c71659c.invalid");
        RuleFor(x => x.LanguageName)
            .NotEmpty().WithMessage("ui.text.text21a89b54.required")
            .MaximumLength(50).WithMessage("ui.text.n505.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languagenamecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.LanguageNamePattern).WithMessage("ui.text.textf62c2a9.invalid");
        RuleFor(x => x.NativeName)
            .MaximumLength(50).WithMessage("ui.text.n50.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.localnamecontainsspecialcharacterspl.invalid");
        RuleFor(x => x.LanguageIcon)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languageiconcontainsspecialcharacter.invalid");
        RuleFor(x => x.IsDefault)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n012.invalid");
        RuleFor(x => x.IsBuiltin)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n013.invalid");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n014.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}

/// <summary>
/// 更新TaktAccdbLanguage验证器。
/// </summary>
public sealed class TaktAccdbLanguageUpdateValidator : AbstractValidator<TaktAccdbLanguageUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktAccdbLanguageUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text699d4768.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text6a66a379.invalid");
        RuleFor(x => x.LanguageCode)
            .NotEmpty().WithMessage("ui.text.text47704c35.required")
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languagecodecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.LanguageCodePattern).WithMessage("ui.text.text6c71659c.invalid");
        RuleFor(x => x.LanguageName)
            .NotEmpty().WithMessage("ui.text.text21a89b54.required")
            .MaximumLength(50).WithMessage("ui.text.n505.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languagenamecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.LanguageNamePattern).WithMessage("ui.text.textf62c2a9.invalid");
        RuleFor(x => x.NativeName)
            .MaximumLength(50).WithMessage("ui.text.n50.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.localnamecontainsspecialcharacterspl.invalid");
        RuleFor(x => x.LanguageIcon)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languageiconcontainsspecialcharacter.invalid");
        RuleFor(x => x.IsDefault)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n012.invalid");
        RuleFor(x => x.IsBuiltin)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n013.invalid");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n014.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
    }
}

/// <summary>
/// 导入TaktAccdbLanguage验证器。
/// </summary>
public sealed class TaktAccdbLanguageImportValidator : AbstractValidator<TaktAccdbLanguageImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktAccdbLanguageImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text699d4768.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text6a66a379.invalid");
        RuleFor(x => x.LanguageCode)
            .NotEmpty().WithMessage("ui.text.text47704c35.required")
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languagecodecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.LanguageCodePattern).WithMessage("ui.text.text6c71659c.invalid");
        RuleFor(x => x.LanguageName)
            .NotEmpty().WithMessage("ui.text.text21a89b54.required")
            .MaximumLength(50).WithMessage("ui.text.n505.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languagenamecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.LanguageNamePattern).WithMessage("ui.text.textf62c2a9.invalid");
        RuleFor(x => x.NativeName)
            .MaximumLength(50).WithMessage("ui.text.n50.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.localnamecontainsspecialcharacterspl.invalid");
        RuleFor(x => x.LanguageIcon)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languageiconcontainsspecialcharacter.invalid");
        RuleFor(x => x.IsDefault)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n012.invalid");
        RuleFor(x => x.IsBuiltin)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n013.invalid");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n014.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}
