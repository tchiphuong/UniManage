using FluentValidation;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyRole.Queries;
    /// <summary>
    /// Validator for GetRoleListQuery
    /// </summary>
    public sealed class GetRoleListQueryValidator : AbstractValidator<GetRoleListQuery>
    {
        /// <summary>
        /// Initializes validation rules for role list query
        /// </summary>
        public GetRoleListQueryValidator()
        {
            RuleFor(x => x.PageIndex)
                .GreaterThan(0).WithMessage(string.Format(CoreI18n.validation_invalidFormat, CoreI18n.lbl_pageIndex));

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage(string.Format(CoreI18n.validation_maxLength, CoreI18n.lbl_pageSize, 100));
        }
    }

    /// <summary>
    /// Validator for GetRoleByCodeQuery
    /// </summary>
    public sealed class GetRoleByCodeQueryValidator : AbstractValidator<GetRoleByCodeQuery>
    {
        /// <summary>
        /// Initializes validation rules for role detail by code query
        /// </summary>
        public GetRoleByCodeQueryValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_roleCode));
        }
    }

    /// <summary>
    /// Validator for GetRoleComboboxQuery
    /// </summary>
    public sealed class GetRoleComboboxQueryValidator : AbstractValidator<GetRoleComboboxQuery>
    {
        /// <summary>
        /// Initializes validation rules for role combobox query
        /// </summary>
        public GetRoleComboboxQueryValidator()
        {
        }
    }

    /// <summary>
    /// Validator for GetRolePermissionsQuery
    /// </summary>
    public sealed class GetRolePermissionsQueryValidator : AbstractValidator<GetRolePermissionsQuery>
    {
        /// <summary>
        /// Initializes validation rules for role permissions matrix query
        /// </summary>
        public GetRolePermissionsQueryValidator()
        {
            RuleFor(x => x.RoleCode)
                .NotEmpty()
                .WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_roleCode));
        }
    }
