using FluentValidation;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyConfig.Queries;

/// <summary>
/// Validator for GetSystemConfigListQuery
/// </summary>
public sealed class GetSystemConfigListQueryValidator : AbstractValidator<GetSystemConfigListQuery>
{
    /// <summary>
    /// Initializes validation rules for system configuration list query
    /// </summary>
    public GetSystemConfigListQueryValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0)
            .WithMessage(CoreResource.validation_invalidFormat);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_pageSize, 100));
    }
}

/// <summary>
/// Validator for GetSystemConfigByCodeQuery
/// </summary>
public sealed class GetSystemConfigByCodeQueryValidator : AbstractValidator<GetSystemConfigByCodeQuery>
{
    /// <summary>
    /// Initializes validation rules for getting system configuration by code
    /// </summary>
    public GetSystemConfigByCodeQueryValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_code));
    }
}

/// <summary>
/// Validator for GetCompanyProfileQuery
/// </summary>
public sealed class GetCompanyProfileQueryValidator : AbstractValidator<GetCompanyProfileQuery>
{
    /// <summary>
    /// Initializes validation rules for company profile query
    /// </summary>
    public GetCompanyProfileQueryValidator()
    {
    }
}
