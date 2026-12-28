using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyRole.Commands;
    #region Command

    /// <summary>
    /// Command to delete roles
    /// </summary>
    public sealed class DeleteRoleCommand : BaseCommand, IRequest<ApiResponse<DeleteRoleCommand.Response>>, ILoggableCommand
    {
        public List<string> RoleCodes { get; init; } = new();

        public sealed class Response
        {
            public int DeletedCount { get; init; }
        }
    }

    #endregion

    #region Handler

    /// <summary>
    /// Handler for DeleteRoleCommand
    /// </summary>
    public sealed class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, ApiResponse<DeleteRoleCommand.Response>>
    {
        public async Task<ApiResponse<DeleteRoleCommand.Response>> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            using (var dbContext = new DbContext(openTransaction: true))
            {
                try
                {
                    var rolesToDelete = await dbContext.Set<SyRoles>()
                        .Where(r => request.RoleCodes.Contains(r.Code))
                        .ToListAsync(cancellationToken);

                    if (rolesToDelete.Count == 0)
                    {
                        return ResponseHelper.NotFound<DeleteRoleCommand.Response>(
                            string.Format(CoreResource.common_notFound, CoreResource.entity_role));
                    }

                    // Remove assigned permissions first
                    var permissionsToDelete = await dbContext.Set<SyRolePermissions>()
                        .Where(p => request.RoleCodes.Contains(p.RoleCode))
                        .ToListAsync(cancellationToken);

                    if (permissionsToDelete.Count > 0)
                    {
                        dbContext.Set<SyRolePermissions>().RemoveRange(permissionsToDelete);
                    }

                    dbContext.Set<SyRoles>().RemoveRange(rolesToDelete);
                    await dbContext.SaveChangesAsync(cancellationToken);
                    await dbContext.CommitAsync();

                    var responseData = new DeleteRoleCommand.Response { DeletedCount = rolesToDelete.Count };
                    return ResponseHelper.Success(responseData, string.Format(CoreResource.common_deleteSuccess, CoreResource.entity_role));
                }
                catch (Exception ex)
                {
                    await dbContext.RollbackAsync();
                    UniLogger.Error($"Error deleting roles: {ex.Message}", ex);
                    return ResponseHelper.Error<DeleteRoleCommand.Response>(CoreResource.common_error);
                }
            }
        }
    }

    #endregion
