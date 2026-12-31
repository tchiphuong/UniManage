using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.System.SyNumberingRule.Commands;

#region Validator Helper

/// <summary>
/// Shared helper methods for numbering rule command validators.
/// </summary>
public static class NumberingRuleValidatorHelper
{
    /// <summary>
    /// Checks whether a numbering rule code already exists in the database.
    /// </summary>
    public static async Task<bool> IsRuleCodeExistsAsync(string ruleCode, CancellationToken cancellationToken)
    {
        var normalized = ruleCode.Trim().ToUpperInvariant();
        using (var dbContext = new DbContext())
        {
            return await dbContext.Set<SyNumberingRules>()
                .AnyAsync(x => x.RuleCode == normalized, cancellationToken);
        }
    }

    /// <summary>
    /// Checks whether the status is a valid CommonStatus constant value.
    /// </summary>
    public static bool IsValidStatus(string status)
    {
        return CoreCommon.Value.Commonstatus.All.Contains(status);
    }

    /// <summary>
    /// Checks whether the reset policy is supported.
    /// </summary>
    public static bool IsValidResetPolicy(string resetPolicy)
    {
        return NumberingRuleHelper.ValidResetPolicies.Contains(resetPolicy);
    }
}

#endregion

#region Create Command Validator

/// <summary>
/// Validator for <see cref="CreateNumberingRuleCommand"/>.
/// </summary>
public sealed class CreateNumberingRuleCommandValidator : AbstractValidator<CreateNumberingRuleCommand>
{
    /// <summary>
    /// Initializes validation rules for creating a numbering rule.
    /// </summary>
    public CreateNumberingRuleCommandValidator()
    {
        RuleFor(x => x.RuleCode)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_code))
            .DependentRules(() =>
            {
                RuleFor(x => x.RuleCode)
                    .Length(2, 50)
                    .WithMessage(string.Format(CoreResource.validation_length, CoreResource.lbl_code, 2, 50))
                    .Must(ValidationHelper.IsValidUserCode)
                    .WithMessage(CoreResource.validation_alphanumericOnly)
                    .MustAsync(async (code, cancellationToken) => !await NumberingRuleValidatorHelper.IsRuleCodeExistsAsync(code, cancellationToken))
                    .WithMessage(string.Format(CoreResource.validation_alreadyExists, CoreResource.lbl_code));
            });

        RuleFor(x => x.NameVi)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_name_vi))
            .MaximumLength(255)
            .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_name_vi, 255));

        When(x => !string.IsNullOrEmpty(x.NameEn), () =>
        {
            RuleFor(x => x.NameEn!)
                .MaximumLength(255)
                .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_name_en, 255));
        });

        RuleFor(x => x.Prefix)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, "Tiền tố"))
            .MaximumLength(20)
            .WithMessage(string.Format(CoreResource.validation_maxLength, "Tiền tố", 20));

        When(x => !string.IsNullOrWhiteSpace(x.DateFormat), () =>
        {
            RuleFor(x => x.DateFormat!)
                .MaximumLength(20)
                .WithMessage(string.Format(CoreResource.validation_maxLength, "Định dạng ngày", 20))
                .Must(NumberingRuleHelper.IsValidDateFormat)
                .WithMessage(CoreResource.validation_invalidFormat);
        });

        RuleFor(x => x.Separator)
            .NotNull()
            .WithMessage(string.Format(CoreResource.validation_required, "Ký tự phân cách"))
            .MaximumLength(5)
            .WithMessage(string.Format(CoreResource.validation_maxLength, "Ký tự phân cách", 5));

        RuleFor(x => x.SequenceLength)
            .InclusiveBetween(1, 12)
            .WithMessage(CoreResource.validation_invalidFormat);

        RuleFor(x => x.CurrentValue)
            .GreaterThanOrEqualTo(0)
            .WithMessage(CoreResource.validation_invalidFormat);

        RuleFor(x => x.ResetPolicy)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, "Chu kỳ đặt lại"))
            .Must(NumberingRuleValidatorHelper.IsValidResetPolicy)
            .WithMessage(CoreResource.validation_invalidFormat);

        RuleFor(x => x.Status)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_status))
            .Must(NumberingRuleValidatorHelper.IsValidStatus)
            .WithMessage(CoreResource.validation_invalidStatus);
    }
}

#endregion

#region Update Command Validator

/// <summary>
/// Validator for <see cref="UpdateNumberingRuleCommand"/>.
/// </summary>
public sealed class UpdateNumberingRuleCommandValidator : AbstractValidator<UpdateNumberingRuleCommand>
{
    /// <summary>
    /// Initializes validation rules for updating a numbering rule.
    /// </summary>
    public UpdateNumberingRuleCommandValidator()
    {
        RuleFor(x => x.RuleCode)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_code))
            .MaximumLength(50)
            .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_code, 50));

        RuleFor(x => x.NameVi)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_name_vi))
            .MaximumLength(255)
            .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_name_vi, 255));

        When(x => !string.IsNullOrEmpty(x.NameEn), () =>
        {
            RuleFor(x => x.NameEn!)
                .MaximumLength(255)
                .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_name_en, 255));
        });

        RuleFor(x => x.Prefix)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, "Tiền tố"))
            .MaximumLength(20)
            .WithMessage(string.Format(CoreResource.validation_maxLength, "Tiền tố", 20));

        When(x => !string.IsNullOrWhiteSpace(x.DateFormat), () =>
        {
            RuleFor(x => x.DateFormat!)
                .MaximumLength(20)
                .WithMessage(string.Format(CoreResource.validation_maxLength, "Định dạng ngày", 20))
                .Must(NumberingRuleHelper.IsValidDateFormat)
                .WithMessage(CoreResource.validation_invalidFormat);
        });

        RuleFor(x => x.Separator)
            .NotNull()
            .WithMessage(string.Format(CoreResource.validation_required, "Ký tự phân cách"))
            .MaximumLength(5)
            .WithMessage(string.Format(CoreResource.validation_maxLength, "Ký tự phân cách", 5));

        RuleFor(x => x.SequenceLength)
            .InclusiveBetween(1, 12)
            .WithMessage(CoreResource.validation_invalidFormat);

        RuleFor(x => x.CurrentValue)
            .GreaterThanOrEqualTo(0)
            .WithMessage(CoreResource.validation_invalidFormat);

        RuleFor(x => x.ResetPolicy)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, "Chu kỳ đặt lại"))
            .Must(NumberingRuleValidatorHelper.IsValidResetPolicy)
            .WithMessage(CoreResource.validation_invalidFormat);

        RuleFor(x => x.Status)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_status))
            .Must(NumberingRuleValidatorHelper.IsValidStatus)
            .WithMessage(CoreResource.validation_invalidStatus);

        RuleFor(x => x.DataRowVersion)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, "DataRowVersion"));
    }
}

#endregion

#region Delete Command Validator

/// <summary>
/// Validator for <see cref="DeleteNumberingRuleCommand"/>.
/// </summary>
public sealed class DeleteNumberingRuleCommandValidator : AbstractValidator<DeleteNumberingRuleCommand>
{
    /// <summary>
    /// Initializes validation rules for deleting numbering rules.
    /// </summary>
    public DeleteNumberingRuleCommandValidator()
    {
        RuleFor(x => x.RuleCodes)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_code))
            .Must(codes => codes.All(code => !string.IsNullOrWhiteSpace(code)))
            .WithMessage(CoreResource.validation_invalidFormat);
    }
}

#endregion
