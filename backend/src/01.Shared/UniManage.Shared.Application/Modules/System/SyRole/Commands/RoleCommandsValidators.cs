using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyRole.Commands;
    /// <summary>
    /// Base helper class for role validators to share common database check logic
    /// </summary>
    public static class RoleValidatorHelper
    {
        /// <summary>
        /// Check if role code exists in database
        /// </summary>
        public static async Task<bool> IsRoleCodeExistsAsync(string code)
        {
            using (var dbContext = new DbContext())
            {
                return await dbContext.Set<SyRoles>().AnyAsync(x => x.Code == code);
            }
        }

        /// <summary>
        /// Check if any of the given roles are currently assigned to users
        /// </summary>
        public static async Task<bool> IsAnyRoleInUseAsync(List<string> roleCodes)
        {
            using (var dbContext = new DbContext())
            {
                return await dbContext.Set<SyUsers>().AnyAsync(x => roleCodes.Contains(x.RoleCode));
            }
        }
    }

    /// <summary>
    /// Validator for CreateRoleCommand
    /// </summary>
    public sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
    {
        public CreateRoleCommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_roleCode))
                .DependentRules(() =>
                {
                    RuleFor(x => x.Code)
                        .Length(2, 50)
                        .WithMessage(string.Format(CoreI18n.validation_length, CoreI18n.lbl_roleCode, 2, 50))
                        .Must(ValidationHelper.IsValidUserCode)
                        .WithMessage(CoreI18n.validation_alphanumericOnly)
                        .MustAsync(async (code, cancel) => !await RoleValidatorHelper.IsRoleCodeExistsAsync(code))
                        .WithMessage(CoreI18n.validation_alreadyExists);
                });

            RuleFor(x => x.NameVi)
                .NotEmpty()
                .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_roleName))
                .DependentRules(() =>
                {
                    RuleFor(x => x.NameVi)
                        .Length(2, 250)
                        .WithMessage(string.Format(CoreI18n.validation_length, CoreI18n.lbl_roleName, 2, 250));
                });

            When(x => !string.IsNullOrEmpty(x.NameEn), () =>
            {
                RuleFor(x => x.NameEn)
                    .MaximumLength(250)
                    .WithMessage(string.Format(CoreI18n.validation_maxLength, CoreI18n.lbl_roleName, 250));
            });

            RuleFor(x => x.Status)
                .NotEmpty()
                .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_status))
                .DependentRules(() =>
                {
                    RuleFor(x => x.Status)
                        .Must(status => CoreCommon.Value.Commonstatus.All.Contains(status))
                        .WithMessage(CoreI18n.validation_invalidStatus);
                });
        }
    }

    /// <summary>
    /// Validator for UpdateRoleCommand
    /// </summary>
    public sealed class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
    {
        public UpdateRoleCommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_roleCode));

            RuleFor(x => x.NameVi)
                .NotEmpty()
                .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_roleName))
                .DependentRules(() =>
                {
                    RuleFor(x => x.NameVi)
                        .Length(2, 250)
                        .WithMessage(string.Format(CoreI18n.validation_length, CoreI18n.lbl_roleName, 2, 250));
                });

            When(x => !string.IsNullOrEmpty(x.NameEn), () =>
            {
                RuleFor(x => x.NameEn)
                    .MaximumLength(250)
                    .WithMessage(string.Format(CoreI18n.validation_maxLength, CoreI18n.lbl_roleName, 250));
            });

            RuleFor(x => x.Status)
                .NotEmpty()
                .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_status))
                .DependentRules(() =>
                {
                    RuleFor(x => x.Status)
                        .Must(status => CoreCommon.Value.Commonstatus.All.Contains(status))
                        .WithMessage(CoreI18n.validation_invalidStatus);
                });

            RuleFor(x => x.DataRowVersion)
                .NotEmpty()
                .WithMessage(string.Format(CoreI18n.validation_required, "DataRowVersion"));
        }
    }

    /// <summary>
    /// Validator for DeleteRoleCommand
    /// </summary>
    public sealed class DeleteRoleCommandValidator : AbstractValidator<DeleteRoleCommand>
    {
        public DeleteRoleCommandValidator()
        {
            RuleFor(x => x.RoleCodes)
                .NotEmpty().WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_roleCode))
                .Must(codes => codes.All(code => !string.IsNullOrEmpty(code)))
                .WithMessage(CoreI18n.validation_alphanumericOnly);

            RuleFor(x => x.RoleCodes)
                .MustAsync(async (codes, cancel) => !await RoleValidatorHelper.IsAnyRoleInUseAsync(codes))
                .WithMessage(CoreI18n.validation_invalidRole);
        }
    }

    /// <summary>
    /// Validator for UpdateRolePermissionsCommand
    /// </summary>
    public sealed class UpdateRolePermissionsCommandValidator : AbstractValidator<UpdateRolePermissionsCommand>
    {
        public UpdateRolePermissionsCommandValidator()
        {
            RuleFor(x => x.RoleCode)
                .NotEmpty()
                .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_roleCode));

            RuleFor(x => x.Permissions)
                .NotNull()
                .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.entity_permission));

            RuleForEach(x => x.Permissions).ChildRules(p =>
            {
                p.RuleFor(x => x.FunctionCode)
                    .NotEmpty()
                    .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_code));

                p.RuleFor(x => x.ActionCode)
                    .NotEmpty()
                    .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_code));
            });
        }
    }
