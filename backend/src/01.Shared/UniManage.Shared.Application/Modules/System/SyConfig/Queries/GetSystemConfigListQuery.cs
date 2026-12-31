using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyConfig.Queries;

#region Query

/// <summary>
/// Query to retrieve a paginated list of system configurations
/// </summary>
public sealed class GetSystemConfigListQuery : BaseListQuery, IRequest<PagedResponse<GetSystemConfigListQuery.Response>>, ILoggableCommand
{
    /// <summary>
    /// Filter by configuration data type (e.g. STRING, INT, BOOL)
    /// </summary>
    public string? DataType { get; set; }

    /// <summary>
    /// Filter by system-protected flag
    /// </summary>
    public bool? IsSystem { get; set; }

    /// <summary>
    /// Response model for a system configuration list item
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
/// Handler for retrieving a paginated list of system configurations
/// </summary>
public sealed class GetSystemConfigListQueryHandler : IRequestHandler<GetSystemConfigListQuery, PagedResponse<GetSystemConfigListQuery.Response>>
{
    /// <summary>
    /// Executes the paginated query using EF Core
    /// </summary>
    public async Task<PagedResponse<GetSystemConfigListQuery.Response>> Handle(GetSystemConfigListQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            try
            {
                var query = dbContext.Set<SyConfigs>()
                    .AsNoTracking()
                    .WhereIf(!string.IsNullOrEmpty(request.DataType), x => x.DataType == request.DataType)
                    .WhereIf(request.IsSystem.HasValue, x => x.IsSystem == request.IsSystem)
                    .WhereKeyword(request.Keyword, x => x.ConfigCode, x => x.ConfigName, x => x.Description);

                var totalItems = await query.CountAsync(cancellationToken);

                var items = await query
                    .OrderByDescending(x => x.IsSystem)
                    .ThenBy(x => x.ConfigCode)
                    .Skip(request.Offset)
                    .Take(request.PageSize)
                    .Select(x => new GetSystemConfigListQuery.Response
                    {
                        Id = x.Id,
                        Uuid = x.Uuid,
                        ConfigCode = x.ConfigCode,
                        ConfigName = x.ConfigName,
                        ConfigValue = x.ConfigValue,
                        DataType = x.DataType,
                        Description = x.Description,
                        IsSystem = x.IsSystem,
                        UpdatedBy = x.UpdatedBy,
                        UpdatedAt = x.UpdatedAt,
                        DataRowVersion = x.DataRowVersion
                    })
                    .ToListAsync(cancellationToken);

                var result = new PagedResult<GetSystemConfigListQuery.Response>
                {
                    Items = items,
                    Paging = new PagingInfo
                    {
                        PageIndex = request.PageIndex,
                        PageSize = request.PageSize,
                        TotalItems = totalItems
                    }
                };

                return ResponseHelper.PagedSuccess(result, string.Format(CoreResource.common_listSuccess, CoreResource.lbl_config));
            }
            catch (Exception ex)
            {
                UniLogger.Error($"Error retrieving system configs: {ex.Message}", ex);
                return ResponseHelper.PagedError<GetSystemConfigListQuery.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
