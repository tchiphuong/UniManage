using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyRole.Queries;
    #region Query

    /// <summary>
    /// Query to get paginated role list with filters
    /// </summary>
    public sealed class GetRoleListQuery : BaseListQuery, IRequest<PagedResponse<GetRoleListQuery.Result>>, ILoggableCommand
    {
        public string? Status { get; set; }

        public sealed class Result
        {
            public long Id { get; set; }
            public string Code { get; set; } = default!;
            public string NameVi { get; set; } = default!;
            public string? NameEn { get; set; }
            public string RoleName { get; set; } = default!;
            public string Status { get; set; } = default!;
            public DateTime CreatedAt { get; set; }
        }
    }

    #endregion

    #region Handler

    /// <summary>
    /// Handler for getting role list using EF Core
    /// </summary>
    public sealed class GetRoleListQueryHandler : IRequestHandler<GetRoleListQuery, PagedResponse<GetRoleListQuery.Result>>
    {
        public async Task<PagedResponse<GetRoleListQuery.Result>> Handle(GetRoleListQuery request, CancellationToken cancellationToken)
        {
            using (var dbContext = new DbContext())
            {
                var query = dbContext.Set<SyRoles>()
                    .AsNoTracking()
                    .WhereIf(!string.IsNullOrEmpty(request.Status), r => r.Status == request.Status)
                    .WhereKeyword(request.Keyword, r => r.Code, r => r.NameVi, r => r.NameEn);

                var totalItems = await query.CountAsync(cancellationToken);

                var isDesc = request.SortDirection == SortDirection.Desc;
                query = (request.SortBy?.ToLowerInvariant()) switch
                {
                    "code" => isDesc ? query.OrderByDescending(r => r.Code) : query.OrderBy(r => r.Code),
                    "status" => isDesc ? query.OrderByDescending(r => r.Status) : query.OrderBy(r => r.Status),
                    "createdat" => isDesc ? query.OrderByDescending(r => r.CreatedAt) : query.OrderBy(r => r.CreatedAt),
                    _ => query.OrderBy(r => r.Code)
                };

                var items = await query
                    .Skip(request.Offset)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                var mappedItems = items.Select(r => new GetRoleListQuery.Result
                {
                    Id = r.Id,
                    Code = r.Code,
                    NameVi = r.NameVi,
                    NameEn = r.NameEn,
                    RoleName = r.GetLocalizedName(request.HeaderInfo?.Language),
                    Status = r.Status,
                    CreatedAt = r.CreatedAt.GetValueOrDefault()
                }).ToList();

                var result = new PagedResult<GetRoleListQuery.Result>
                {
                    Items = mappedItems,
                    Paging = new PagingInfo
                    {
                        PageIndex = request.PageIndex,
                        PageSize = request.PageSize,
                        TotalItems = totalItems
                    }
                };

                return ResponseHelper.PagedSuccess(result, string.Format(CoreResource.common_listSuccess, CoreResource.entity_role));
            }
        }
    }

    #endregion
