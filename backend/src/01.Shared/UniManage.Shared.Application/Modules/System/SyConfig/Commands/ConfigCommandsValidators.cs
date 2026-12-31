using FluentValidation;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyConfig.Commands;

/// <summary>
/// Validator for UpdateSystemConfigCommand
/// </summary>
public sealed class UpdateSystemConfigCommandValidator : AbstractValidator<UpdateSystemConfigCommand>
{
    /// <summary>
    /// Initializes validation rules for updating a system configuration
    /// </summary>
    public UpdateSystemConfigCommandValidator()
    {
        RuleFor(x => x.Uuid)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, "Uuid"));
    }
}

/// <summary>
/// Validator for UpdateCompanyProfileCommand
/// </summary>
public sealed class UpdateCompanyProfileCommandValidator : AbstractValidator<UpdateCompanyProfileCommand>
{
    /// <summary>
    /// Initializes validation rules for updating company profile configurations
    /// </summary>
    public UpdateCompanyProfileCommandValidator()
    {
        RuleFor(x => x.CompanyEmail)
            .EmailAddress()
            .When(x => !string.IsNullOrEmpty(x.CompanyEmail))
            .WithMessage(CoreResource.validation_invalidFormat);
    }
}
