using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.System.SyNumberingRule.Queries;

#region Query

/// <summary>
/// Query to retrieve a paginated list of numbering rules with optional filters.
/// </summary>
public sealed class GetNumberingRuleListQuery : BaseListQuery, IRequest<PagedResponse<GetNumberingRuleListQuery.Response>>, ILoggableCommand
{
    /// <summary>
    /// Optional status filter (e.g., active, inactive).
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Optional reset policy filter (none, yearly, monthly, daily).
    /// </summary>
    public string? ResetPolicy { get; set; }

    /// <summary>
    /// Item model representing a numbering rule in the paginated list.
    /// </summary>
    public sealed record Response
    {
        /// <summary>Rule database identifier.</summary>
        public long Id { get; init; }

        /// <summary>Rule unique global identifier.</summary>
        public Guid Uuid { get; init; }

        /// <summary>Unique rule code.</summary>
        public string RuleCode { get; init; } = default!;

        /// <summary>Vietnamese display name.</summary>
        public string NameVi { get; init; } = default!;

        /// <summary>English display name.</summary>
        public string? NameEn { get; init; }

        /// <summary>Localized display name based on request language.</summary>
        public string DisplayName { get; init; } = default!;

        /// <summary>Code prefix segment.</summary>
        public string Prefix { get; init; } = default!;

        /// <summary>Optional date format segment.</summary>
        public string? DateFormat { get; init; }

        /// <summary>Separator placed between segments.</summary>
        public string Separator { get; init; } = "-";

        /// <summary>Number of digits for zero-padded sequence.</summary>
        public int SequenceLength { get; init; }

        /// <summary>Current sequence counter value.</summary>
        public long CurrentValue { get; init; }

        /// <summary>Sequence reset policy.</summary>
        public string ResetPolicy { get; init; } = "none";

        /// <summary>Timestamp of the last sequence reset.</summary>
        public DateTime? LastResetAt { get; init; }

        /// <summary>Rule status.</summary>
        public string Status { get; init; } = default!;

        /// <summary>Generated preview code using next sequence number.</summary>
        public string SampleCode { get; init; } = default!;

        /// <summary>Last update timestamp.</summary>
        public DateTime? UpdatedAt { get; init; }

        /// <summary>Row version token for optimistic concurrency.</summary>
        public byte[] DataRowVersion { get; init; } = default!;
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for <see cref="GetNumberingRuleListQuery"/> using EF Core.
/// </summary>
public sealed class GetNumberingRuleListQueryHandler : IRequestHandler<GetNumberingRuleListQuery, PagedResponse<GetNumberingRuleListQuery.Response>>
{
    /// <summary>
    /// Executes the paginated numbering rule list query.
    /// </summary>
    public async Task<PagedResponse<GetNumberingRuleListQuery.Response>> Handle(GetNumberingRuleListQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            var query = dbContext.Set<SyNumberingRules>()
                .AsNoTracking()
                .WhereIf(!string.IsNullOrWhiteSpace(request.Status), x => x.Status == request.Status)
                .WhereIf(!string.IsNullOrWhiteSpace(request.ResetPolicy), x => x.ResetPolicy == request.ResetPolicy)
                .WhereKeyword(request.Keyword, x => x.RuleCode, x => x.NameVi, x => x.NameEn, x => x.Prefix);

            var totalItems = await query.CountAsync(cancellationToken);

            var isDesc = request.SortDirection == SortDirection.Desc;
            query = (request.SortBy?.ToLowerInvariant()) switch
            {
                "rulecode" => isDesc ? query.OrderByDescending(x => x.RuleCode) : query.OrderBy(x => x.RuleCode),
                "namevi" => isDesc ? query.OrderByDescending(x => x.NameVi) : query.OrderBy(x => x.NameVi),
                "prefix" => isDesc ? query.OrderByDescending(x => x.Prefix) : query.OrderBy(x => x.Prefix),
                "resetpolicy" => isDesc ? query.OrderByDescending(x => x.ResetPolicy) : query.OrderBy(x => x.ResetPolicy),
                "currentvalue" => isDesc ? query.OrderByDescending(x => x.CurrentValue) : query.OrderBy(x => x.CurrentValue),
                "status" => isDesc ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
                "updatedat" => isDesc ? query.OrderByDescending(x => x.UpdatedAt) : query.OrderBy(x => x.UpdatedAt),
                _ => query.OrderBy(x => x.RuleCode)
            };

            var items = await query
                .Skip(request.Offset)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var language = request.HeaderInfo?.Language;
            var mappedItems = items.Select(x => new GetNumberingRuleListQuery.Response
            {
                Id = x.Id,
                Uuid = x.Uuid,
                RuleCode = x.RuleCode,
                NameVi = x.NameVi,
                NameEn = x.NameEn,
                DisplayName = x.GetLocalizedName(language),
                Prefix = x.Prefix,
                DateFormat = x.DateFormat,
                Separator = x.Separator,
                SequenceLength = x.SequenceLength,
                CurrentValue = x.CurrentValue,
                ResetPolicy = x.ResetPolicy,
                LastResetAt = x.LastResetAt,
                Status = x.Status,
                SampleCode = NumberingRuleHelper.BuildSampleCode(x.Prefix, x.DateFormat, x.Separator, x.SequenceLength, x.CurrentValue),
                UpdatedAt = x.UpdatedAt,
                DataRowVersion = x.DataRowVersion ?? Array.Empty<byte>()
            }).ToList();

            var result = new PagedResult<GetNumberingRuleListQuery.Response>
            {
                Items = mappedItems,
                Paging = new PagingInfo
                {
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize,
                    TotalItems = totalItems
                }
            };

            return ResponseHelper.PagedSuccess(result, string.Format(CoreResource.common_listSuccess, CoreResource.lbl_config));
        }
    }
}

#endregion
