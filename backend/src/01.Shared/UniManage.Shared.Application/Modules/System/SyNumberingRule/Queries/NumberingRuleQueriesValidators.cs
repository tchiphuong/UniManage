using FluentValidation;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.System.SyNumberingRule.Queries;

/// <summary>
/// Validator for <see cref="GetNumberingRuleListQuery"/>.
/// </summary>
public sealed class GetNumberingRuleListQueryValidator : AbstractValidator<GetNumberingRuleListQuery>
{
    /// <summary>
    /// Initializes validation rules for listing numbering rules.
    /// </summary>
    public GetNumberingRuleListQueryValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0)
            .WithMessage(string.Format(CoreResource.validation_invalidFormat, CoreResource.lbl_pageIndex));

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_pageSize, 100));

        When(x => !string.IsNullOrWhiteSpace(x.Status), () =>
        {
            RuleFor(x => x.Status!)
                .Must(status => CoreCommon.Value.Commonstatus.All.Contains(status))
                .WithMessage(CoreResource.validation_invalidStatus);
        });

        When(x => !string.IsNullOrWhiteSpace(x.ResetPolicy), () =>
        {
            RuleFor(x => x.ResetPolicy!)
                .Must(policy => NumberingRuleHelper.ValidResetPolicies.Contains(policy))
                .WithMessage(CoreResource.validation_invalidFormat);
        });
    }
}

/// <summary>
/// Validator for <see cref="GetNumberingRuleByCodeQuery"/>.
/// </summary>
public sealed class GetNumberingRuleByCodeQueryValidator : AbstractValidator<GetNumberingRuleByCodeQuery>
{
    /// <summary>
    /// Initializes validation rules for retrieving a numbering rule by code.
    /// </summary>
    public GetNumberingRuleByCodeQueryValidator()
    {
        RuleFor(x => x.RuleCode)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_code))
            .MaximumLength(50)
            .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_code, 50));
    }
}
