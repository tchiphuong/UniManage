using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.System.SyNumberingRule.Commands;

#region Command

/// <summary>
/// Command to delete one or more numbering rules by rule code.
/// </summary>
public sealed class DeleteNumberingRuleCommand : BaseCommand, IRequest<ApiResponse<DeleteNumberingRuleCommand.Response>>, ILoggableCommand
{
    /// <summary>
    /// List of rule codes to delete.
    /// </summary>
    public List<string> RuleCodes { get; init; } = new();

    /// <summary>
    /// Response model containing the number of deleted records.
    /// </summary>
    public sealed class Response
    {
        /// <summary>Total number of deleted numbering rules.</summary>
        public int DeletedCount { get; init; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for <see cref="DeleteNumberingRuleCommand"/>.
/// </summary>
public sealed class DeleteNumberingRuleCommandHandler : IRequestHandler<DeleteNumberingRuleCommand, ApiResponse<DeleteNumberingRuleCommand.Response>>
{
    /// <summary>
    /// Deletes numbering rules matching the requested codes within a database transaction.
    /// </summary>
    public async Task<ApiResponse<DeleteNumberingRuleCommand.Response>> Handle(DeleteNumberingRuleCommand request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var rulesToDelete = await dbContext.Set<SyNumberingRules>()
                    .Where(x => request.RuleCodes.Contains(x.RuleCode))
                    .ToListAsync(cancellationToken);

                if (rulesToDelete.Count == 0)
                {
                    return ResponseHelper.NotFound<DeleteNumberingRuleCommand.Response>(
                        string.Format(CoreResource.common_notFound, "quy tắc đánh số"));
                }

                dbContext.Set<SyNumberingRules>().RemoveRange(rulesToDelete);
                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync();

                var responseData = new DeleteNumberingRuleCommand.Response { DeletedCount = rulesToDelete.Count };
                return ResponseHelper.Success(responseData, string.Format(CoreResource.common_deleteSuccess, CoreResource.lbl_config));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error deleting numbering rules: {ex.Message}", ex);
                return ResponseHelper.Error<DeleteNumberingRuleCommand.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
