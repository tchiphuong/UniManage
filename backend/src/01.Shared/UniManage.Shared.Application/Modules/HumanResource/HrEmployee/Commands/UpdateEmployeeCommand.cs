namespace UniManage.Shared.Application.Modules.HrEmployee.Commands;

#region Command

/// <summary>
/// Command to update an existing employee's information.
/// </summary>
public sealed class UpdateEmployeeCommand : BaseCommand, IRequest<ApiResponse<UpdateEmployeeCommand.Response>>, ILoggableCommand
{
    /// <summary>
    /// Gets the identifier of the employee to update.
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Gets the employee's full name.
    /// </summary>
    public string FullName { get; init; } = default!;

    /// <summary>
    /// Gets the employee's email address.
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Gets the employee's phone number.
    /// </summary>
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// Gets the employee's date of birth.
    /// </summary>
    public DateTime? BirthDate { get; init; }

    /// <summary>
    /// Gets the employee's gender.
    /// </summary>
    public string? Gender { get; init; }

    /// <summary>
    /// Gets the employee's address.
    /// </summary>
    public string? Address { get; init; }

    /// <summary>
    /// Gets the department code the employee belongs to.
    /// </summary>
    public string? DepartmentCode { get; init; }

    /// <summary>
    /// Gets the position code of the employee.
    /// </summary>
    public string? PositionCode { get; init; }

    /// <summary>
    /// Gets the concurrency row version token.
    /// </summary>
    public byte[] RowVersion { get; init; } = default!;

    /// <summary>
    /// Represents the response payload for an updated employee.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Gets a value indicating whether the update succeeded.
        /// </summary>
        public bool Success => Id > 0;

        /// <summary>
        /// Gets the updated employee identifier.
        /// </summary>
        public long Id { get; init; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for UpdateEmployeeCommand.
/// </summary>
public sealed class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, ApiResponse<UpdateEmployeeCommand.Response>>
{
    /// <summary>
    /// Handles updating an existing employee record with concurrency check.
    /// </summary>
    public async Task<ApiResponse<UpdateEmployeeCommand.Response>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var employee = await dbContext.Set<HrEmployees>()
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (employee == null)
                {
                    return ResponseHelper.NotFound<UpdateEmployeeCommand.Response>(string.Format(CoreResource.common_notFound, CoreResource.entity_employee));
                }

                if (request.RowVersion != null && employee.DataRowVersion != null && !employee.DataRowVersion.SequenceEqual(request.RowVersion))
                {
                    return ResponseHelper.Error<UpdateEmployeeCommand.Response>(CoreResource.common_concurrencyError);
                }

                employee.FullName = request.FullName;
                employee.Email = request.Email ?? string.Empty;
                employee.PhoneNumber = request.PhoneNumber ?? string.Empty;
                employee.DateOfBirth = request.BirthDate;
                employee.Gender = request.Gender ?? string.Empty;
                employee.Address = request.Address ?? string.Empty;
                employee.DepartmentCode = request.DepartmentCode ?? string.Empty;
                employee.PositionCode = request.PositionCode ?? string.Empty;
                employee.UpdatedBy = request.HeaderInfo?.Username ?? CoreConstant.SystemUser;
                employee.UpdatedAt = DateTimeHelper.Now;

                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync(cancellationToken);

                var responseData = new UpdateEmployeeCommand.Response { Id = request.Id };
                return ResponseHelper.Success(responseData, string.Format(CoreResource.common_updateSuccess, CoreResource.entity_employee));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error updating employee {request.Id}: {ex.Message}", ex);
                return ResponseHelper.Error<UpdateEmployeeCommand.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
