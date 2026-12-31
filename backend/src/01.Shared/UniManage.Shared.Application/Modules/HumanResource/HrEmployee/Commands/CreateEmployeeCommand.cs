namespace UniManage.Shared.Application.Modules.HrEmployee.Commands;

#region Command

/// <summary>
/// Command to create a new employee in the system.
/// </summary>
public sealed class CreateEmployeeCommand : BaseCommand, IRequest<ApiResponse<CreateEmployeeCommand.Response>>, ILoggableCommand
{
    /// <summary>
    /// Gets or sets the unique employee code.
    /// </summary>
    public string EmployeeCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the employee's full name.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the employee's email address.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the employee's phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the employee's gender.
    /// </summary>
    public string? Gender { get; set; }

    /// <summary>
    /// Gets or sets the employee's date of birth.
    /// </summary>
    public DateTime? BirthDate { get; set; }

    /// <summary>
    /// Gets or sets the department code the employee belongs to.
    /// </summary>
    public string? DepartmentCode { get; set; }

    /// <summary>
    /// Gets or sets the position/job title code of the employee.
    /// </summary>
    public string? PositionCode { get; set; }

    /// <summary>
    /// Represents the response data for a successfully created employee.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Gets or sets the unique database identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the confirmed employee code.
        /// </summary>
        public string EmployeeCode { get; set; } = string.Empty;
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for CreateEmployeeCommand.
/// </summary>
public sealed class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, ApiResponse<CreateEmployeeCommand.Response>>
{
    /// <summary>
    /// Handles creation of a new employee record.
    /// </summary>
    public async Task<ApiResponse<CreateEmployeeCommand.Response>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var exists = await dbContext.Set<HrEmployees>()
                    .AnyAsync(e => e.EmployeeCode == request.EmployeeCode, cancellationToken);

                if (exists)
                {
                    var errorMsg = string.Format(CoreResource.validation_alreadyExists, CoreResource.lbl_employeeCode);
                    return ResponseHelper.Error<CreateEmployeeCommand.Response>(errorMsg);
                }

                var entity = new HrEmployees
                {
                    EmployeeCode = request.EmployeeCode,
                    FullName = request.FullName,
                    Email = request.Email ?? string.Empty,
                    PhoneNumber = request.PhoneNumber ?? string.Empty,
                    Gender = request.Gender ?? string.Empty,
                    DateOfBirth = request.BirthDate,
                    DepartmentCode = request.DepartmentCode ?? string.Empty,
                    PositionCode = request.PositionCode ?? string.Empty,
                    CreatedAt = DateTimeHelper.Now,
                    CreatedBy = request.HeaderInfo?.Username ?? CoreConstant.SystemUser,
                    DataRowVersion = new byte[8]
                };

                dbContext.Set<HrEmployees>().Add(entity);
                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync(cancellationToken);

                var responseData = new CreateEmployeeCommand.Response
                {
                    Id = entity.Id,
                    EmployeeCode = entity.EmployeeCode
                };

                return ResponseHelper.Success(responseData, string.Format(CoreResource.common_createSuccess, CoreResource.entity_employee));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error creating employee {request.EmployeeCode}: {ex.Message}", ex);
                return ResponseHelper.Error<CreateEmployeeCommand.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
