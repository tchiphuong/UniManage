using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyConfig.Queries;

#region Query

/// <summary>
/// Query to retrieve a single system configuration by its code
/// </summary>
public sealed class GetSystemConfigByCodeQuery : BaseQuery, IRequest<ApiResponse<GetSystemConfigByCodeQuery.Response>>, ILoggableCommand
{
    /// <summary>
    /// Configuration code
    /// </summary>
    public string Code { get; init; } = default!;

    /// <summary>
    /// Response model for a system configuration detail
    /// </summary>
    public sealed record Response
    {
        /// <summary>
        /// Configuration identifier
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Unique identifier
        /// </summary>
        public Guid Uuid { get; init; }

        /// <summary>
        /// Configuration code
        /// </summary>
        public string ConfigCode { get; init; } = default!;

        /// <summary>
        /// Configuration display name
        /// </summary>
        public string ConfigName { get; init; } = default!;

        /// <summary>
        /// Configuration value
        /// </summary>
        public string? ConfigValue { get; init; }

        /// <summary>
        /// Declared data type
        /// </summary>
        public string? DataType { get; init; }

        /// <summary>
        /// Configuration description
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Indicates whether the configuration is a system parameter
        /// </summary>
        public bool? IsSystem { get; init; }

        /// <summary>
        /// Username of creator
        /// </summary>
        public string? CreatedBy { get; init; }

        /// <summary>
        /// Timestamp of creation
        /// </summary>
        public DateTime? CreatedAt { get; init; }

        /// <summary>
        /// Username of last updater
        /// </summary>
        public string? UpdatedBy { get; init; }

        /// <summary>
        /// Timestamp of last update
        /// </summary>
        public DateTime? UpdatedAt { get; init; }

        /// <summary>
        /// Optimistic concurrency token
        /// </summary>
        public byte[]? DataRowVersion { get; init; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for retrieving a single system configuration by code
/// </summary>
public sealed class GetSystemConfigByCodeQueryHandler : IRequestHandler<GetSystemConfigByCodeQuery, ApiResponse<GetSystemConfigByCodeQuery.Response>>
{
    /// <summary>
    /// Executes the lookup query using EF Core
    /// </summary>
    public async Task<ApiResponse<GetSystemConfigByCodeQuery.Response>> Handle(GetSystemConfigByCodeQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            try
            {
                var item = await dbContext.Set<SyConfigs>()
                    .AsNoTracking()
                    .Where(x => x.ConfigCode == request.Code)
                    .Select(x => new GetSystemConfigByCodeQuery.Response
                    {
                        Id = x.Id,
                        Uuid = x.Uuid,
                        ConfigCode = x.ConfigCode,
                        ConfigName = x.ConfigName,
                        ConfigValue = x.ConfigValue,
                        DataType = x.DataType,
                        Description = x.Description,
                        IsSystem = x.IsSystem,
                        CreatedBy = x.CreatedBy,
                        CreatedAt = x.CreatedAt,
                        UpdatedBy = x.UpdatedBy,
                        UpdatedAt = x.UpdatedAt,
                        DataRowVersion = x.DataRowVersion
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (item == null)
                {
                    return ResponseHelper.NotFound<GetSystemConfigByCodeQuery.Response>(
                        string.Format(CoreResource.common_notFound, CoreResource.lbl_config));
                }

                return ResponseHelper.Success(item, string.Format(CoreResource.common_getSuccess, CoreResource.lbl_config));
            }
            catch (Exception ex)
            {
                UniLogger.Error($"Error retrieving system config {request.Code}: {ex.Message}", ex);
                return ResponseHelper.Error<GetSystemConfigByCodeQuery.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
