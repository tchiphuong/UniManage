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
/// Query to retrieve numbering rule details by rule code.
/// </summary>
public sealed class GetNumberingRuleByCodeQuery : BaseQuery, IRequest<ApiResponse<GetNumberingRuleByCodeQuery.Response>>, ILoggableCommand
{
    /// <summary>
    /// Unique rule code.
    /// </summary>
    public string RuleCode { get; set; } = default!;

    /// <summary>
    /// Detailed numbering rule response model.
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

        /// <summary>Creator username.</summary>
        public string? CreatedBy { get; init; }

        /// <summary>Creation timestamp.</summary>
        public DateTime? CreatedAt { get; init; }

        /// <summary>Last updater username.</summary>
        public string? UpdatedBy { get; init; }

        /// <summary>Last update timestamp.</summary>
        public DateTime? UpdatedAt { get; init; }

        /// <summary>Row version token for optimistic concurrency.</summary>
        public byte[] DataRowVersion { get; init; } = default!;
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for <see cref="GetNumberingRuleByCodeQuery"/> using EF Core.
/// </summary>
public sealed class GetNumberingRuleByCodeQueryHandler : IRequestHandler<GetNumberingRuleByCodeQuery, ApiResponse<GetNumberingRuleByCodeQuery.Response>>
{
    /// <summary>
    /// Executes the get-by-code numbering rule query.
    /// </summary>
    public async Task<ApiResponse<GetNumberingRuleByCodeQuery.Response>> Handle(GetNumberingRuleByCodeQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            var entity = await dbContext.Set<SyNumberingRules>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.RuleCode == request.RuleCode, cancellationToken);

            if (entity == null)
            {
                return ResponseHelper.NotFound<GetNumberingRuleByCodeQuery.Response>(
                    string.Format(CoreResource.common_notFound, "quy tắc đánh số"));
            }

            var result = new GetNumberingRuleByCodeQuery.Response
            {
                Id = entity.Id,
                Uuid = entity.Uuid,
                RuleCode = entity.RuleCode,
                NameVi = entity.NameVi,
                NameEn = entity.NameEn,
                DisplayName = entity.GetLocalizedName(request.HeaderInfo?.Language),
                Prefix = entity.Prefix,
                DateFormat = entity.DateFormat,
                Separator = entity.Separator,
                SequenceLength = entity.SequenceLength,
                CurrentValue = entity.CurrentValue,
                ResetPolicy = entity.ResetPolicy,
                LastResetAt = entity.LastResetAt,
                Status = entity.Status,
                SampleCode = NumberingRuleHelper.BuildSampleCode(entity.Prefix, entity.DateFormat, entity.Separator, entity.SequenceLength, entity.CurrentValue),
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                UpdatedBy = entity.UpdatedBy,
                UpdatedAt = entity.UpdatedAt,
                DataRowVersion = entity.DataRowVersion ?? Array.Empty<byte>()
            };

            return ResponseHelper.Success(result, string.Format(CoreResource.common_getSuccess, CoreResource.lbl_config));
        }
    }
}

#endregion
