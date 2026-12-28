// =============================================================================
// STANDARD QUERY TEMPLATE — UniManage CQRS Pattern (SyRole & SyUser Golden Standard)
// =============================================================================
// Rules:
//   - Follow SyRole architecture strictly as Golden Reference.
//   - Implement ILoggableCommand (pipeline handles logging automatically).
//   - Nested sealed record Response inside Query class. NEVER use 'Dto' suffix or mix 'Result'/'Response'.
//   - Read operations: using (var dbContext = new DbContext()) WITHOUT openTransaction.
//   - Single-entity queries (List, ByCode, Combobox): MUST use EF Core dbContext.Set<T>().AsNoTracking().
//   - Pagination: Extend BaseListQuery. Use request.Offset and request.PageSize. CountAsync() before paging.
//   - Dynamic Localization: Use entity.GetLocalizedName(request.HeaderInfo?.Language).
//   - Combobox: Take(100), filter Status == CoreCommon.Value.Commonstatus.Active.
// =============================================================================

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Domain.Entities;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.{Module}.Queries;

// =============================================================================
// EXAMPLE 1: Paginated List Query
// =============================================================================

#region Query

/// <summary>
/// Query to get paginated entity list with keyword and status filters
/// </summary>
public sealed class Get{Entity}ListQuery : BaseListQuery, IRequest<PagedResponse<Get{Entity}ListQuery.Response>>, ILoggableCommand
{
    public string? Status { get; set; }

    /// <summary>
    /// Response model for each item in the paginated list
    /// </summary>
    public sealed record Response
    {
        public long Id { get; init; }
        public string Code { get; init; } = default!;
        public string NameVi { get; init; } = default!;
        public string? NameEn { get; init; }
        public string DisplayName { get; init; } = default!;
        public string Status { get; init; } = default!;
        public DateTime CreatedAt { get; init; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for getting paginated entity list using EF Core
/// </summary>
public sealed class Get{Entity}ListQueryHandler : IRequestHandler<Get{Entity}ListQuery, PagedResponse<Get{Entity}ListQuery.Response>>
{
    public async Task<PagedResponse<Get{Entity}ListQuery.Response>> Handle(Get{Entity}ListQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            var query = dbContext.Set<{Entity}>()
                .AsNoTracking()
                .WhereIf(!string.IsNullOrEmpty(request.Status), x => x.Status == request.Status)
                .WhereKeyword(request.Keyword, x => x.Code, x => x.NameVi, x => x.NameEn);

            // Total count before pagination
            var totalItems = await query.CountAsync(cancellationToken);

            // Sorting
            var isDesc = request.SortDirection == SortDirection.Desc;
            query = (request.SortBy?.ToLowerInvariant()) switch
            {
                "code" => isDesc ? query.OrderByDescending(x => x.Code) : query.OrderBy(x => x.Code),
                "name" => isDesc ? query.OrderByDescending(x => x.NameVi) : query.OrderBy(x => x.NameVi),
                "status" => isDesc ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
                "createdat" => isDesc ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt),
                _ => query.OrderBy(x => x.Code)
            };

            // Paging using request.Offset and request.PageSize
            var items = await query
                .Skip(request.Offset)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            // Map and localize name
            var mappedItems = items.Select(x => new Get{Entity}ListQuery.Response
            {
                Id = x.Id,
                Code = x.Code,
                NameVi = x.NameVi,
                NameEn = x.NameEn,
                DisplayName = x.GetLocalizedName(request.HeaderInfo?.Language),
                Status = x.Status,
                CreatedAt = x.CreatedAt.GetValueOrDefault()
            }).ToList();

            var result = new PagedResult<Get{Entity}ListQuery.Response>
            {
                Items = mappedItems,
                Paging = new PagingInfo
                {
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize,
                    TotalItems = totalItems
                }
            };

            return ResponseHelper.PagedSuccess(result, string.Format(CoreResource.common_listSuccess, CoreResource.entity_{entity}));
        }
    }
}

#endregion


// =============================================================================
// EXAMPLE 2: Get By Code Query
// =============================================================================

#region Query

/// <summary>
/// Query to get entity detail by Code
/// </summary>
public sealed class Get{Entity}ByCodeQuery : BaseQuery, IRequest<ApiResponse<Get{Entity}ByCodeQuery.Response>>, ILoggableCommand
{
    public string Code { get; set; } = default!;

    /// <summary>
    /// Detailed entity response model
    /// </summary>
    public sealed record Response
    {
        public long Id { get; init; }
        public string Code { get; init; } = default!;
        public string NameVi { get; init; } = default!;
        public string? NameEn { get; init; }
        public string DisplayName { get; init; } = default!;
        public string Status { get; init; } = default!;
        public string CreatedBy { get; init; } = default!;
        public DateTime CreatedAt { get; init; }
        public string? UpdatedBy { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public byte[] DataRowVersion { get; init; } = default!;
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for getting entity detail by Code
/// </summary>
public sealed class Get{Entity}ByCodeQueryHandler : IRequestHandler<Get{Entity}ByCodeQuery, ApiResponse<Get{Entity}ByCodeQuery.Response>>
{
    public async Task<ApiResponse<Get{Entity}ByCodeQuery.Response>> Handle(Get{Entity}ByCodeQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            var entity = await dbContext.Set<{Entity}>()
                .AsNoTracking()
                .Where(x => x.Code == request.Code)
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
            {
                return ResponseHelper.NotFound<Get{Entity}ByCodeQuery.Response>(
                    string.Format(CoreResource.common_notFound, CoreResource.entity_{entity}));
            }

            var result = new Get{Entity}ByCodeQuery.Response
            {
                Id = entity.Id,
                Code = entity.Code,
                NameVi = entity.NameVi,
                NameEn = entity.NameEn,
                DisplayName = entity.GetLocalizedName(request.HeaderInfo?.Language),
                Status = entity.Status,
                CreatedBy = entity.CreatedBy ?? string.Empty,
                CreatedAt = entity.CreatedAt.GetValueOrDefault(),
                UpdatedBy = entity.UpdatedBy,
                UpdatedAt = entity.UpdatedAt,
                DataRowVersion = entity.DataRowVersion ?? Array.Empty<byte>()
            };

            return ResponseHelper.Success(result, string.Format(CoreResource.common_getSuccess, CoreResource.entity_{entity}));
        }
    }
}

#endregion


// =============================================================================
// EXAMPLE 3: Combobox Query
// =============================================================================

#region Query

/// <summary>
/// Query to get entity list for dropdown/combobox
/// </summary>
public sealed class Get{Entity}ComboboxQuery : BaseQuery, IRequest<ApiResponse<List<ComboboxItem>>>, ILoggableCommand
{
    public string? Status { get; set; }
    public string? Keyword { get; set; }
}

#endregion

#region Handler

/// <summary>
/// Handler for getting combobox items using EF Core
/// </summary>
public sealed class Get{Entity}ComboboxQueryHandler : IRequestHandler<Get{Entity}ComboboxQuery, ApiResponse<List<ComboboxItem>>>
{
    public async Task<ApiResponse<List<ComboboxItem>>> Handle(Get{Entity}ComboboxQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            var statusFilter = string.IsNullOrWhiteSpace(request.Status)
                ? CoreCommon.Value.Commonstatus.Active
                : request.Status;

            var query = dbContext.Set<{Entity}>()
                .AsNoTracking()
                .Where(x => x.Status == statusFilter)
                .WhereKeyword(request.Keyword, x => x.Code, x => x.NameVi, x => x.NameEn);

            var items = await query
                .OrderBy(x => x.Code)
                .Take(100) // Performance guardrail
                .ToListAsync(cancellationToken);

            var result = items.Select(x => new ComboboxItem
            {
                Code = x.Code,
                Name = x.GetLocalizedName(request.HeaderInfo?.Language),
                ExtData = x.Code
            }).ToList();

            return ResponseHelper.Success(result, string.Format(CoreResource.common_getSuccess, CoreResource.entity_{entity}));
        }
    }
}

#endregion
