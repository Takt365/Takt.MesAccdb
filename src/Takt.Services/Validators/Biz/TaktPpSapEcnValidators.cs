// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktPpSapEcnValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktPpSapEcn 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktPpSapEcn验证器。
/// </summary>
public sealed class TaktPpSapEcnCreateValidator : AbstractValidator<TaktPpSapEcnCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktPpSapEcnCreateValidator()
    {
        RuleFor(x => x.D_SAP_ZPABD_Z001)
            .NotEmpty().WithMessage("ui.text.Ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.Ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z002)
            .MaximumLength(40).WithMessage("ui.text.n4010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modelcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z003)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.titlecontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z004)
            .MaximumLength(40).WithMessage("ui.text.n4028.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.statuscontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z005)
            .MaximumLength(8).WithMessage("ui.text.yyyymmdd8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.releasedateyyyymmddcontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z006)
            .MaximumLength(40).WithMessage("ui.text.tcj40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjresponsiblecontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z007)
            .MaximumLength(20).WithMessage("ui.text.tcj20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjdependencycontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z008)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.Ecnmeetingcontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z009)
            .MaximumLength(10).WithMessage("ui.text.pp10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ppnumbercontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z010)
            .MaximumLength(10).WithMessage("ui.text.n104.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.techlinkbookcontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z011)
            .MaximumLength(40).WithMessage("ui.text.n4017.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.implementcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z012)
            .MaximumLength(40).WithMessage("ui.text.n4027.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mainreasonforchangecontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z013)
            .MaximumLength(40).WithMessage("ui.text.n407.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.reasonforchangecontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z014)
            .MaximumLength(40).WithMessage("ui.text.n40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.safetyregulationscontainsspecialchar.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z015)
            .MaximumLength(40).WithMessage("ui.text.n4012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.progressstatuscontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z016)
            .MaximumLength(40).WithMessage("ui.text.n409.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.flightmanagementcontainsspecialchara.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z017)
            .MaximumLength(40).WithMessage("ui.text.n4014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.customeracknowledgescontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z018)
            .MaximumLength(40).WithMessage("ui.text.n408.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.servicemanualrevisioncontainsspecial.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z019)
            .MaximumLength(40).WithMessage("ui.text.n4023.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usermanualrevisioncontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z020)
            .MaximumLength(40).WithMessage("ui.text.n4022.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.revisionofbrochurecontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z021)
            .MaximumLength(40).WithMessage("ui.text.n403.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.standardbookrevisioncontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z022)
            .MaximumLength(40).WithMessage("ui.text.n4016.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.informationreleasecontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z023)
            .MaximumLength(40).WithMessage("ui.text.n405.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.costchangescontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z024)
            .MaximumLength(40).WithMessage("ui.text.n406.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.costunitcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z025)
            .MaximumLength(13).WithMessage("ui.text.n132.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.moldmodificationcostcontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z026)
            .MaximumLength(210).WithMessage("ui.text.n210.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.relateddrawingscontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z027)
            .MaximumLength(4000).WithMessage("ui.text.n40002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.changecontentcontainsspecialcharacte.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}

/// <summary>
/// 更新TaktPpSapEcn验证器。
/// </summary>
public sealed class TaktPpSapEcnUpdateValidator : AbstractValidator<TaktPpSapEcnUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktPpSapEcnUpdateValidator()
    {
        RuleFor(x => x.D_SAP_ZPABD_Z001)
            .NotEmpty().WithMessage("ui.text.Ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.Ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z002)
            .MaximumLength(40).WithMessage("ui.text.n4010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modelcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z003)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.titlecontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z004)
            .MaximumLength(40).WithMessage("ui.text.n4028.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.statuscontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z005)
            .MaximumLength(8).WithMessage("ui.text.yyyymmdd8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.releasedateyyyymmddcontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z006)
            .MaximumLength(40).WithMessage("ui.text.tcj40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjresponsiblecontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z007)
            .MaximumLength(20).WithMessage("ui.text.tcj20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjdependencycontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z008)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.Ecnmeetingcontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z009)
            .MaximumLength(10).WithMessage("ui.text.pp10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ppnumbercontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z010)
            .MaximumLength(10).WithMessage("ui.text.n104.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.techlinkbookcontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z011)
            .MaximumLength(40).WithMessage("ui.text.n4017.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.implementcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z012)
            .MaximumLength(40).WithMessage("ui.text.n4027.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mainreasonforchangecontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z013)
            .MaximumLength(40).WithMessage("ui.text.n407.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.reasonforchangecontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z014)
            .MaximumLength(40).WithMessage("ui.text.n40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.safetyregulationscontainsspecialchar.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z015)
            .MaximumLength(40).WithMessage("ui.text.n4012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.progressstatuscontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z016)
            .MaximumLength(40).WithMessage("ui.text.n409.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.flightmanagementcontainsspecialchara.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z017)
            .MaximumLength(40).WithMessage("ui.text.n4014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.customeracknowledgescontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z018)
            .MaximumLength(40).WithMessage("ui.text.n408.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.servicemanualrevisioncontainsspecial.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z019)
            .MaximumLength(40).WithMessage("ui.text.n4023.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usermanualrevisioncontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z020)
            .MaximumLength(40).WithMessage("ui.text.n4022.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.revisionofbrochurecontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z021)
            .MaximumLength(40).WithMessage("ui.text.n403.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.standardbookrevisioncontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z022)
            .MaximumLength(40).WithMessage("ui.text.n4016.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.informationreleasecontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z023)
            .MaximumLength(40).WithMessage("ui.text.n405.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.costchangescontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z024)
            .MaximumLength(40).WithMessage("ui.text.n406.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.costunitcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z025)
            .MaximumLength(13).WithMessage("ui.text.n132.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.moldmodificationcostcontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z026)
            .MaximumLength(210).WithMessage("ui.text.n210.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.relateddrawingscontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z027)
            .MaximumLength(4000).WithMessage("ui.text.n40002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.changecontentcontainsspecialcharacte.invalid");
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
/// 导入TaktPpSapEcn验证器。
/// </summary>
public sealed class TaktPpSapEcnImportValidator : AbstractValidator<TaktPpSapEcnImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktPpSapEcnImportValidator()
    {
        RuleFor(x => x.D_SAP_ZPABD_Z001)
            .NotEmpty().WithMessage("ui.text.Ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.Ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z002)
            .MaximumLength(40).WithMessage("ui.text.n4010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modelcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z003)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.titlecontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z004)
            .MaximumLength(40).WithMessage("ui.text.n4028.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.statuscontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z005)
            .MaximumLength(8).WithMessage("ui.text.yyyymmdd8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.releasedateyyyymmddcontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z006)
            .MaximumLength(40).WithMessage("ui.text.tcj40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjresponsiblecontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z007)
            .MaximumLength(20).WithMessage("ui.text.tcj20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.tcjdependencycontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z008)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.Ecnmeetingcontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z009)
            .MaximumLength(10).WithMessage("ui.text.pp10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ppnumbercontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z010)
            .MaximumLength(10).WithMessage("ui.text.n104.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.techlinkbookcontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z011)
            .MaximumLength(40).WithMessage("ui.text.n4017.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.implementcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z012)
            .MaximumLength(40).WithMessage("ui.text.n4027.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mainreasonforchangecontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z013)
            .MaximumLength(40).WithMessage("ui.text.n407.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.reasonforchangecontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z014)
            .MaximumLength(40).WithMessage("ui.text.n40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.safetyregulationscontainsspecialchar.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z015)
            .MaximumLength(40).WithMessage("ui.text.n4012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.progressstatuscontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z016)
            .MaximumLength(40).WithMessage("ui.text.n409.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.flightmanagementcontainsspecialchara.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z017)
            .MaximumLength(40).WithMessage("ui.text.n4014.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.customeracknowledgescontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z018)
            .MaximumLength(40).WithMessage("ui.text.n408.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.servicemanualrevisioncontainsspecial.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z019)
            .MaximumLength(40).WithMessage("ui.text.n4023.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usermanualrevisioncontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z020)
            .MaximumLength(40).WithMessage("ui.text.n4022.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.revisionofbrochurecontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z021)
            .MaximumLength(40).WithMessage("ui.text.n403.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.standardbookrevisioncontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z022)
            .MaximumLength(40).WithMessage("ui.text.n4016.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.informationreleasecontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z023)
            .MaximumLength(40).WithMessage("ui.text.n405.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.costchangescontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z024)
            .MaximumLength(40).WithMessage("ui.text.n406.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.costunitcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z025)
            .MaximumLength(13).WithMessage("ui.text.n132.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.moldmodificationcostcontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z026)
            .MaximumLength(210).WithMessage("ui.text.n210.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.relateddrawingscontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZPABD_Z027)
            .MaximumLength(4000).WithMessage("ui.text.n40002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.changecontentcontainsspecialcharacte.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}
