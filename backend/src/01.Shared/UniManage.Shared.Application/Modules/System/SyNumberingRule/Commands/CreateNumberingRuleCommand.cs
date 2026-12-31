using MediatR;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.System.SyNumberingRule.Commands;

#region Command

/// <summary>
/// Command to create a new numbering rule.
/// </summary>
public sealed class CreateNumberingRuleCommand : BaseCommand, IRequest<ApiResponse<CreateNumberingRuleCommand.Response>>, ILoggableCommand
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

    /// <summary>Initial sequence value (>= 0).</summary>
    public long CurrentValue { get; init; }

    /// <summary>Sequence reset policy (none, yearly, monthly, daily).</summary>
    public string ResetPolicy { get; init; } = "none";

    /// <summary>Rule status.</summary>
    public string Status { get; init; } = CoreCommon.Value.Commonstatus.Active;

    /// <summary>
    /// Response model containing created rule identifiers.
    /// </summary>
    public sealed class Response
    {
        /// <summary>Created rule database identifier.</summary>
        public long Id { get; init; }

        /// <summary>Created rule global unique identifier.</summary>
        public Guid Uuid { get; init; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for <see cref="CreateNumberingRuleCommand"/>.
/// </summary>
public sealed class CreateNumberingRuleCommandHandler : IRequestHandler<CreateNumberingRuleCommand, ApiResponse<CreateNumberingRuleCommand.Response>>
{
    /// <summary>
    /// Creates a new numbering rule within a database transaction.
    /// </summary>
    public async Task<ApiResponse<CreateNumberingRuleCommand.Response>> Handle(CreateNumberingRuleCommand request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var actor = request.HeaderInfo?.Username ?? CoreConstant.SystemUser;
                var now = DateTimeHelper.Now;

                var entity = new SyNumberingRules
                {
                    Uuid = Guid.NewGuid(),
                    RuleCode = request.RuleCode.Trim().ToUpperInvariant(),
                    NameVi = request.NameVi.Trim(),
                    NameEn = string.IsNullOrWhiteSpace(request.NameEn) ? null : request.NameEn.Trim(),
                    Prefix = request.Prefix.Trim().ToUpperInvariant(),
                    DateFormat = string.IsNullOrWhiteSpace(request.DateFormat) ? null : request.DateFormat.Trim(),
                    Separator = request.Separator ?? string.Empty,
                    SequenceLength = request.SequenceLength,
                    CurrentValue = request.CurrentValue,
                    ResetPolicy = request.ResetPolicy.Trim().ToLowerInvariant(),
                    Status = request.Status,
                    CreatedBy = actor,
                    CreatedAt = now,
                    UpdatedBy = actor,
                    UpdatedAt = now
                };

                dbContext.Set<SyNumberingRules>().Add(entity);
                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync();

                var responseData = new CreateNumberingRuleCommand.Response
                {
                    Id = entity.Id,
                    Uuid = entity.Uuid
                };

                return ResponseHelper.Success(responseData, string.Format(CoreResource.common_createSuccess, CoreResource.lbl_config));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error creating numbering rule {request.RuleCode}: {ex.Message}", ex);
                return ResponseHelper.Error<CreateNumberingRuleCommand.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
