namespace UniManage.Shared.Application.Modules.HrEmployee.Queries;

#region Query

/// <summary>
/// Query to get employee details by identifier.
/// </summary>
public sealed class GetEmployeeByIdQuery : BaseQuery, IRequest<ApiResponse<GetEmployeeByIdQuery.Response>>, ILoggableCommand
{
    /// <summary>
    /// Gets the employee identifier.
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Represents the detailed employee response payload.
    /// </summary>
    public sealed record Response
    {
        /// <summary>
        /// Gets or sets the employee code.
        /// </summary>
        public string EmployeeCode { get; set; } = default!;

        /// <summary>
        /// Gets or sets the employee's full name.
        /// </summary>
        public string FullName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the employee's email address.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Gets or sets the employee's phone number.
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the employee's date of birth.
        /// </summary>
        public DateTime? BirthDate { get; set; }

        /// <summary>
        /// Gets or sets the employee's gender.
        /// </summary>
        public string? Gender { get; set; }

        /// <summary>
        /// Gets or sets the employee's address.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Gets or sets the department code.
        /// </summary>
        public string? DepartmentCode { get; set; }

        /// <summary>
        /// Gets or sets the localized department name.
        /// </summary>
        public string? DepartmentName { get; set; }

        /// <summary>
        /// Gets or sets the position code.
        /// </summary>
        public string? PositionCode { get; set; }

        /// <summary>
        /// Gets or sets the localized position name.
        /// </summary>
        public string? PositionName { get; set; }

        /// <summary>
        /// Gets or sets the creation timestamp.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the last update timestamp.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for GetEmployeeByIdQuery using EF Core.
/// </summary>
public sealed class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, ApiResponse<GetEmployeeByIdQuery.Response>>
{
    /// <summary>
    /// Handles retrieving employee details by identifier.
    /// </summary>
    public async Task<ApiResponse<GetEmployeeByIdQuery.Response>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            try
            {
                var employee = await dbContext.Set<HrEmployees>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

                if (employee == null)
                {
                    return ResponseHelper.NotFound<GetEmployeeByIdQuery.Response>(string.Format(CoreResource.common_notFound, CoreResource.entity_employee));
                }

                string? departmentName = null;
                if (!string.IsNullOrEmpty(employee.DepartmentCode))
                {
                    var dept = await dbContext.Set<HrDepartments>()
                        .AsNoTracking()
                        .FirstOrDefaultAsync(d => d.Code == employee.DepartmentCode, cancellationToken);

                    departmentName = dept?.GetLocalizedName(request.HeaderInfo?.Language);
                }

                string? positionName = null;
                if (!string.IsNullOrEmpty(employee.PositionCode))
                {
                    var pos = await dbContext.Set<HrPositions>()
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p => p.Code == employee.PositionCode, cancellationToken);

                    positionName = pos?.GetLocalizedName(request.HeaderInfo?.Language);
                }

                var responseData = new GetEmployeeByIdQuery.Response
                {
                    EmployeeCode = employee.EmployeeCode,
                    FullName = employee.FullName,
                    Email = employee.Email,
                    PhoneNumber = employee.PhoneNumber,
                    BirthDate = employee.DateOfBirth,
                    Gender = employee.Gender,
                    Address = employee.Address,
                    DepartmentCode = employee.DepartmentCode,
                    DepartmentName = departmentName,
                    PositionCode = employee.PositionCode,
                    PositionName = positionName,
                    CreatedAt = employee.CreatedAt,
                    UpdatedAt = employee.UpdatedAt
                };

                return ResponseHelper.Success(responseData, string.Format(CoreResource.common_getSuccess, CoreResource.entity_employee));
            }
            catch (Exception ex)
            {
                UniLogger.Error($"Error retrieving employee {request.Id}: {ex.Message}", ex);
                return ResponseHelper.Error<GetEmployeeByIdQuery.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
