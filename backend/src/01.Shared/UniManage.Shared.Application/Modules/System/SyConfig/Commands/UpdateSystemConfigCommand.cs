using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyConfig.Commands;

#region Command

/// <summary>
/// Command to update a system configuration value by UUID
/// </summary>
public sealed class UpdateSystemConfigCommand : BaseCommand, IRequest<ApiResponse<bool>>, ILoggableCommand
{
    /// <summary>
    /// Unique identifier of the configuration record
    /// </summary>
    public Guid Uuid { get; set; }

    /// <summary>
    /// New configuration value
    /// </summary>
    public string? ConfigValue { get; init; }
}

#endregion

#region Handler

/// <summary>
/// Handler for updating a system configuration value
/// </summary>
public sealed class UpdateSystemConfigCommandHandler : IRequestHandler<UpdateSystemConfigCommand, ApiResponse<bool>>
{
    /// <summary>
    /// Executes the update operation for a system configuration
    /// </summary>
    public async Task<ApiResponse<bool>> Handle(UpdateSystemConfigCommand request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var config = await dbContext.Set<SyConfigs>()
                    .FirstOrDefaultAsync(x => x.Uuid == request.Uuid, cancellationToken);

                if (config == null)
                {
                    return ResponseHelper.NotFound<bool>(string.Format(CoreResource.common_notFound, CoreResource.lbl_config));
                }

                // Validate configuration value against its declared data type
                if (config.DataType == "BOOL" && request.ConfigValue != "true" && request.ConfigValue != "false")
                {
                    return ResponseHelper.Error<bool>(CoreResource.validation_invalidFormat);
                }

                if (config.DataType == "INT" && !int.TryParse(request.ConfigValue, out _))
                {
                    return ResponseHelper.Error<bool>(CoreResource.validation_invalidFormat);
                }

                config.ConfigValue = request.ConfigValue;
                config.UpdatedBy = request.HeaderInfo?.Username;
                config.UpdatedAt = DateTimeHelper.Now;

                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync();

                return ResponseHelper.Success(true, string.Format(CoreResource.common_updateSuccess, CoreResource.lbl_config));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error updating system config {request.Uuid}: {ex.Message}", ex);
                return ResponseHelper.Error<bool>(CoreResource.common_error);
            }
        }
    }
}

#endregion
