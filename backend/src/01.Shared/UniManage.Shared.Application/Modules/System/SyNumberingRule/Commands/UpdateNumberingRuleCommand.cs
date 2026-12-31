using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.System.SyNumberingRule.Commands;

#region Command

/// <summary>
/// Command to update an existing numbering rule with optimistic concurrency checking.
/// </summary>
public sealed class UpdateNumberingRuleCommand : BaseCommand, IRequest<ApiResponse<UpdateNumberingRuleCommand.Response>>, ILoggableCommand
{
    /// <summary>Unique rule code.</summary>
    public string RuleCode { get; init; } = default!;

    /// <summary>Vietnamese display name.</summary>
    public string NameVi { get; init; } = default!;

    /// <summary>Optional English display name.</summary>
    public string? NameEn { get; init; }

    /// <summary>Code prefix segment.</summary>
    public string Prefix { get; init; } = default!;

    /// <summary>Optional date format segment.</summary>
    public string? DateFormat { get; init; }

    /// <summary>Separator placed between segments.</summary>
    public string Separator { get; init; } = "-";

    /// <summary>Number of digits for zero-padded sequence (1..12).</summary>
    public int SequenceLength { get; init; } = 4;

    /// <summary>Current sequence counter value (>= 0).</summary>
    public long CurrentValue { get; init; }

    /// <summary>Sequence reset policy (none, yearly, monthly, daily).</summary>
    public string ResetPolicy { get; init; } = "none";

    /// <summary>Rule status.</summary>
    public string Status { get; init; } = default!;

    /// <summary>Row version token for optimistic concurrency validation.</summary>
    public byte[] DataRowVersion { get; init; } = default!;

    /// <summary>
    /// Response model indicating whether the update succeeded.
    /// </summary>
    public sealed class Response
    {
        /// <summary>True if the record was updated successfully.</summary>
        public bool Success { get; init; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for <see cref="UpdateNumberingRuleCommand"/>.
/// </summary>
public sealed class UpdateNumberingRuleCommandHandler : IRequestHandler<UpdateNumberingRuleCommand, ApiResponse<UpdateNumberingRuleCommand.Response>>
{
    /// <summary>
    /// Updates an existing numbering rule within a database transaction.
    /// </summary>
    public async Task<ApiResponse<UpdateNumberingRuleCommand.Response>> Handle(UpdateNumberingRuleCommand request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var entity = await dbContext.Set<SyNumberingRules>()
                    .FirstOrDefaultAsync(x => x.RuleCode == request.RuleCode, cancellationToken);

                if (entity == null)
                {
                    return ResponseHelper.NotFound<UpdateNumberingRuleCommand.Response>(
                        string.Format(CoreResource.common_notFound, "quy tắc đánh số"));
                }

                if (entity.DataRowVersion != null && request.DataRowVersion != null &&
                    !entity.DataRowVersion.SequenceEqual(request.DataRowVersion))
                {
                    return ResponseHelper.Error<UpdateNumberingRuleCommand.Response>(CoreResource.common_concurrencyError);
                }

                entity.NameVi = request.NameVi.Trim();
                entity.NameEn = string.IsNullOrWhiteSpace(request.NameEn) ? null : request.NameEn.Trim();
                entity.Prefix = request.Prefix.Trim().ToUpperInvariant();
                entity.DateFormat = string.IsNullOrWhiteSpace(request.DateFormat) ? null : request.DateFormat.Trim();
                entity.Separator = request.Separator ?? string.Empty;
                entity.SequenceLength = request.SequenceLength;
                entity.CurrentValue = request.CurrentValue;
                entity.ResetPolicy = request.ResetPolicy.Trim().ToLowerInvariant();
                entity.Status = request.Status;
                entity.UpdatedAt = DateTimeHelper.Now;
                entity.UpdatedBy = request.HeaderInfo?.Username ?? CoreConstant.SystemUser;

                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync();

                var responseData = new UpdateNumberingRuleCommand.Response { Success = true };
                return ResponseHelper.Success(responseData, string.Format(CoreResource.common_updateSuccess, CoreResource.lbl_config));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error updating numbering rule {request.RuleCode}: {ex.Message}", ex);
                return ResponseHelper.Error<UpdateNumberingRuleCommand.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
