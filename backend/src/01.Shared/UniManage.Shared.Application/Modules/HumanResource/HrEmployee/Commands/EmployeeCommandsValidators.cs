namespace UniManage.Shared.Application.Modules.HrEmployee.Commands;

/// <summary>
/// Helper class for employee command validators to share database existence checks.
/// </summary>
public static class EmployeeValidatorHelper
{
    /// <summary>
    /// Checks whether an employee exists by identifier.
    /// </summary>
    public static async Task<bool> IsEmployeeExistsByIdAsync(long id, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            return await dbContext.Set<HrEmployees>().AnyAsync(x => x.Id == id, cancellationToken);
        }
    }

    /// <summary>
    /// Checks whether an email address is already used by another employee.
    /// </summary>
    public static async Task<bool> IsEmailTakenByAnotherAsync(string email, long id, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            return await dbContext.Set<HrEmployees>().AnyAsync(x => x.Email == email && x.Id != id, cancellationToken);
        }
    }

    /// <summary>
    /// Checks whether a department exists by code.
    /// </summary>
    public static async Task<bool> DepartmentExistsAsync(string departmentCode, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            return await dbContext.Set<HrDepartments>().AnyAsync(x => x.Code == departmentCode, cancellationToken);
        }
    }

    /// <summary>
    /// Checks whether a position exists by code.
    /// </summary>
    public static async Task<bool> PositionExistsAsync(string positionCode, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            return await dbContext.Set<HrPositions>().AnyAsync(x => x.Code == positionCode, cancellationToken);
        }
    }
}

/// <summary>
/// Validator for CreateEmployeeCommand ensuring all mandatory fields are valid.
/// </summary>
public sealed class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    /// <summary>
    /// Initializes validation rules for creating an employee.
    /// </summary>
    public CreateEmployeeCommandValidator()
    {
        RuleFor(x => x.EmployeeCode)
            .NotEmpty()
            .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_employeeCode))
            .MaximumLength(50)
            .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_employeeCode, 50))
            .DependentRules(() =>
            {
                RuleFor(x => x.FullName)
                    .NotEmpty()
                    .WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_fullName))
                    .MaximumLength(150)
                    .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_fullName, 150));

                RuleFor(x => x.Email)
                    .Must(ValidationHelper.IsValidEmail)
                    .When(x => !string.IsNullOrEmpty(x.Email))
                    .WithMessage(CoreResource.validation_invalidEmail);

                RuleFor(x => x.PhoneNumber)
                    .Must(ValidationHelper.IsValidPhoneNumber)
                    .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                    .WithMessage(CoreResource.validation_invalidPhone);
            });
    }
}

/// <summary>
/// Validator for UpdateEmployeeCommand ensuring all fields and foreign references are valid.
/// </summary>
public sealed class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    /// <summary>
    /// Initializes validation rules for updating an employee.
    /// </summary>
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage(string.Format(CoreResource.validation_required, "Id"))
            .MustAsync(EmployeeValidatorHelper.IsEmployeeExistsByIdAsync)
            .WithMessage(string.Format(CoreResource.common_notFound, CoreResource.entity_employee));

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_fullName))
            .MaximumLength(150).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_fullName, 150));

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(100).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_email, 100))
            .Must(email => string.IsNullOrEmpty(email) || ValidationHelper.IsValidEmail(email))
            .WithMessage(CoreResource.validation_invalidEmail)
            .MustAsync(async (command, email, cancellationToken) =>
                string.IsNullOrEmpty(email) || !await EmployeeValidatorHelper.IsEmailTakenByAnotherAsync(email, command.Id, cancellationToken))
            .WithMessage(CoreResource.validation_alreadyExists);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_phoneNumber, 20))
            .Must(phone => string.IsNullOrEmpty(phone) || ValidationHelper.IsValidPhoneNumber(phone))
            .WithMessage(CoreResource.validation_invalidPhone);

        RuleFor(x => x.Gender)
            .MaximumLength(20).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_gender, 20));

        RuleFor(x => x.Address)
            .MaximumLength(250).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_address, 250));

        RuleFor(x => x.DepartmentCode)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(50).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_departmentCode, 50))
            .MustAsync(async (code, cancellationToken) => string.IsNullOrEmpty(code) || await EmployeeValidatorHelper.DepartmentExistsAsync(code, cancellationToken))
            .When(x => !string.IsNullOrEmpty(x.DepartmentCode))
            .WithMessage(string.Format(CoreResource.common_notFound, CoreResource.entity_department));

        RuleFor(x => x.PositionCode)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(50).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_positionCode, 50))
            .MustAsync(async (code, cancellationToken) => string.IsNullOrEmpty(code) || await EmployeeValidatorHelper.PositionExistsAsync(code, cancellationToken))
            .When(x => !string.IsNullOrEmpty(x.PositionCode))
            .WithMessage(string.Format(CoreResource.common_notFound, CoreResource.entity_position));

        RuleFor(x => x.RowVersion)
            .NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_rowVersion));
    }
}

/// <summary>
/// Validator for DeleteEmployeeCommand.
/// </summary>
public sealed class DeleteEmployeeCommandValidator : AbstractValidator<DeleteEmployeeCommand>
{
    /// <summary>
    /// Initializes validation rules for deleting an employee.
    /// </summary>
    public DeleteEmployeeCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage(string.Format(CoreResource.validation_required, "Id"))
            .MustAsync(EmployeeValidatorHelper.IsEmployeeExistsByIdAsync)
            .WithMessage(string.Format(CoreResource.validation_notFound, CoreResource.entity_employee));
    }
}
