namespace UniManage.Shared.Application.Modules.HrEmployee.Queries;

/// <summary>
/// Validator for GetEmployeeByIdQuery.
/// </summary>
public sealed class GetEmployeeByIdQueryValidator : AbstractValidator<GetEmployeeByIdQuery>
{
    /// <summary>
    /// Initializes validation rules for getting an employee by identifier.
    /// </summary>
    public GetEmployeeByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage(string.Format(CoreResource.validation_required, "Id"));
    }
}

/// <summary>
/// Validator for GetEmployeeListQuery.
/// </summary>
public sealed class GetEmployeeListQueryValidator : AbstractValidator<GetEmployeeListQuery>
{
    /// <summary>
    /// Initializes validation rules for getting the employee list.
    /// </summary>
    public GetEmployeeListQueryValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0)
            .WithMessage(string.Format(CoreResource.validation_invalidFormat, CoreResource.lbl_pageIndex));

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_pageSize, 100));
    }
}
