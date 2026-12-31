namespace UniManage.Shared.Application.Modules.HrEmployee.Commands;

#region Command

/// <summary>
/// Command to delete an employee.
/// </summary>
public sealed class DeleteEmployeeCommand : BaseCommand, IRequest<ApiResponse<DeleteEmployeeCommand.Response>>, ILoggableCommand
{
    /// <summary>
    /// Gets the identifier of the employee to delete.
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Represents the response payload for a deleted employee.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Gets the deleted employee identifier.
        /// </summary>
        public long Id { get; init; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for DeleteEmployeeCommand.
/// </summary>
public sealed class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, ApiResponse<DeleteEmployeeCommand.Response>>
{
    /// <summary>
    /// Handles deletion of an employee record.
    /// </summary>
    public async Task<ApiResponse<DeleteEmployeeCommand.Response>> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var employee = await dbContext.Set<HrEmployees>()
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (employee == null)
                {
                    return ResponseHelper.NotFound<DeleteEmployeeCommand.Response>(string.Format(CoreResource.common_notFound, CoreResource.entity_employee));
                }

                dbContext.Set<HrEmployees>().Remove(employee);
                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync(cancellationToken);

                var responseData = new DeleteEmployeeCommand.Response { Id = request.Id };
                return ResponseHelper.Success(responseData, string.Format(CoreResource.common_deleteSuccess, CoreResource.entity_employee));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error deleting employee {request.Id}: {ex.Message}", ex);
                return ResponseHelper.Error<DeleteEmployeeCommand.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
