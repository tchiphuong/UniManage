// =============================================================================
// STANDARD VALIDATORS TEMPLATE — UniManage (SyRole & SyUser Golden Standard)
// =============================================================================
// MANDATORY RULES (Golden Reference - SyRole & SyUser):
//   - Group all validators into EXACTLY TWO separate files per module:
//       1. Commands/{Module}CommandsValidators.cs  (ALL Command validators + ValidatorHelper)
//       2. Queries/{Module}QueriesValidators.cs    (ALL Query validators)
//   - NEVER put inline validators inside Command or Query files.
//   - Use file-scoped namespaces in both files.
//   - Error messages: 100% sourced from CoreResource.* constants. NEVER hardcode text strings.
//   - Validation chains: Use .DependentRules() to ensure existence check only runs after format check.
// =============================================================================

using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Domain.Entities;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Resource;

// =============================================================================
// PART 1: FILE Commands/{Module}CommandsValidators.cs
// =============================================================================

// File: Commands/{Module}CommandsValidators.cs (use file-scoped namespace)
namespace UniManage.Shared.Application.Modules.{Module}.Commands;
    #region Validator Helper

    /// <summary>
    /// Helper class for {Entity} command validators to share database check logic via EF Core
    /// </summary>
    public static class {Entity}ValidatorHelper
    {
        /// <summary>
        /// Check if {Entity} code exists in database using EF Core AnyAsync
        /// </summary>
        public static async Task<bool> IsCodeExistsAsync(string code)
        {
            using (var dbContext = new DbContext())
            {
                return await dbContext.Set<{Entity}>()
                    .AnyAsync(x => x.Code == code);
            }
        }

        /// <summary>
        /// Check if status is a valid CommonStatus value
        /// </summary>
        public static bool IsValidStatus(string status)
        {
            return CoreCommon.Value.Commonstatus.All.Contains(status);
        }
    }

    #endregion

    #region Create Command Validator

    /// <summary>
    /// Validator for Create{Entity}Command
    /// </summary>
    public sealed class Create{Entity}CommandValidator : AbstractValidator<Create{Entity}Command>
    {
        public Create{Entity}CommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_{entity}Code))
                .DependentRules(() =>
                {
                    RuleFor(x => x.Code)
                        .MaximumLength(50).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_{entity}Code, 50))
                        .MustAsync(async (code, _) => !await {Entity}ValidatorHelper.IsCodeExistsAsync(code))
                        .WithMessage(string.Format(CoreResource.validation_alreadyExists, CoreResource.lbl_{entity}Code));
                });

            RuleFor(x => x.NameVi)
                .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_{entity}Name))
                .MaximumLength(255).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_{entity}Name, 255));

            RuleFor(x => x.NameEn)
                .MaximumLength(255).When(x => !string.IsNullOrEmpty(x.NameEn))
                .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_{entity}NameEn, 255));

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_status))
                .Must({Entity}ValidatorHelper.IsValidStatus).WithMessage(CoreResource.validation_invalidStatus);
        }
    }

    #endregion

    #region Update Command Validator

    /// <summary>
    /// Validator for Update{Entity}Command
    /// </summary>
    public sealed class Update{Entity}CommandValidator : AbstractValidator<Update{Entity}Command>
    {
        public Update{Entity}CommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_{entity}Code))
                .DependentRules(() =>
                {
                    RuleFor(x => x.Code)
                        .MustAsync(async (code, _) => await {Entity}ValidatorHelper.IsCodeExistsAsync(code))
                        .WithMessage(string.Format(CoreResource.common_notFound, CoreResource.lbl_{entity}Code));
                });

            RuleFor(x => x.NameVi)
                .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_{entity}Name))
                .MaximumLength(255).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_{entity}Name, 255));

            RuleFor(x => x.NameEn)
                .MaximumLength(255).When(x => !string.IsNullOrEmpty(x.NameEn))
                .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_{entity}NameEn, 255));

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_status))
                .Must({Entity}ValidatorHelper.IsValidStatus).WithMessage(CoreResource.validation_invalidStatus);

            RuleFor(x => x.DataRowVersion)
                .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, "DataRowVersion"));
        }
    }

    #endregion

    #region Delete Command Validator

    /// <summary>
    /// Validator for Delete{Entity}Command
    /// </summary>
    public sealed class Delete{Entity}CommandValidator : AbstractValidator<Delete{Entity}Command>
    {
        public Delete{Entity}CommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_{entity}Code))
                .DependentRules(() =>
                {
                    RuleFor(x => x.Code)
                        .MustAsync(async (code, _) => await {Entity}ValidatorHelper.IsCodeExistsAsync(code))
                        .WithMessage(string.Format(CoreResource.common_notFound, CoreResource.lbl_{entity}Code));
                });
        }
    }

    #endregion

// =============================================================================
// PART 2: FILE Queries/{Module}QueriesValidators.cs
// =============================================================================

// File: Queries/{Module}QueriesValidators.cs (use file-scoped namespace)
namespace UniManage.Shared.Application.Modules.{Module}.Queries;
    /// <summary>
    /// Validator for Get{Entity}ListQuery
    /// </summary>
    public sealed class Get{Entity}ListQueryValidator : AbstractValidator<Get{Entity}ListQuery>
    {
        public Get{Entity}ListQueryValidator()
        {
            RuleFor(x => x.PageIndex)
                .GreaterThan(0).WithMessage(string.Format(CoreResource.validation_invalidFormat, CoreResource.lbl_pageIndex));

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_pageSize, 100));
        }
    }

    /// <summary>
    /// Validator for Get{Entity}ByCodeQuery
    /// </summary>
    public sealed class Get{Entity}ByCodeQueryValidator : AbstractValidator<Get{Entity}ByCodeQuery>
    {
        public Get{Entity}ByCodeQueryValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_{entity}Code));
        }
    }

    /// <summary>
    /// Validator for Get{Entity}ComboboxQuery
    /// </summary>
    public sealed class Get{Entity}ComboboxQueryValidator : AbstractValidator<Get{Entity}ComboboxQuery>
    {
        public Get{Entity}ComboboxQueryValidator()
        {
        }
    }
