using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyRole.Commands;
    #region Command

    /// <summary>
    /// Command to update assigned permissions for a role
    /// </summary>
    public sealed class UpdateRolePermissionsCommand : BaseCommand, IRequest<ApiResponse<bool>>, ILoggableCommand
    {
        /// <summary>
        /// Role code to update permissions for
        /// </summary>
        public string RoleCode { get; set; } = default!;

        /// <summary>
        /// List of assigned permissions (function x action)
        /// </summary>
        public List<RolePermissionInputModel> Permissions { get; set; } = new();

        /// <summary>
        /// Input model for individual permission item
        /// </summary>
        public sealed class RolePermissionInputModel
        {
            /// <summary>
            /// Function code (e.g., SY_USER)
            /// </summary>
            public string FunctionCode { get; set; } = default!;

            /// <summary>
            /// Action code (e.g., VIEW, CREATE, UPDATE, DELETE)
            /// </summary>
            public string ActionCode { get; set; } = default!;
        }
    }

    #endregion

    #region Handler

    /// <summary>
    /// Handler for UpdateRolePermissionsCommand
    /// </summary>
    public sealed class UpdateRolePermissionsCommandHandler : IRequestHandler<UpdateRolePermissionsCommand, ApiResponse<bool>>
    {
        public async Task<ApiResponse<bool>> Handle(UpdateRolePermissionsCommand request, CancellationToken cancellationToken)
        {
            using (var dbContext = new DbContext(openTransaction: true))
            {
                try
                {
                    // 1. Verify existence of RoleCode
                    var roleExists = await dbContext.Set<SyRoles>().AnyAsync(x => x.Code == request.RoleCode, cancellationToken);
                    if (!roleExists)
                    {
                        return ResponseHelper.NotFound<bool>(string.Format(CoreResource.common_notFound, CoreResource.entity_role));
                    }

                    // 2. Remove existing permissions for this role
                    var oldPermissions = await dbContext.Set<SyRolePermissions>()
                        .Where(x => x.RoleCode == request.RoleCode)
                        .ToListAsync(cancellationToken);

                    if (oldPermissions.Count > 0)
                    {
                        dbContext.Set<SyRolePermissions>().RemoveRange(oldPermissions);
                    }

                    // 3. Add new permissions
                    var username = request.HeaderInfo?.Username ?? CoreConstant.SystemUser;
                    var now = DateTimeHelper.Now;

                    var newPermissions = request.Permissions.Select(p => new SyRolePermissions
                    {
                        RoleCode = request.RoleCode,
                        FunctionCode = p.FunctionCode,
                        ActionCode = p.ActionCode,
                        CreatedBy = username,
                        CreatedAt = now,
                        UpdatedBy = username,
                        UpdatedAt = now
                    }).ToList();

                    if (newPermissions.Count > 0)
                    {
                        await dbContext.Set<SyRolePermissions>().AddRangeAsync(newPermissions, cancellationToken);
                    }

                    await dbContext.SaveChangesAsync(cancellationToken);
                    await dbContext.CommitAsync();

                    return ResponseHelper.Success(true, string.Format(CoreResource.common_updateSuccess, CoreResource.entity_permission));
                }
                catch (Exception ex)
                {
                    await dbContext.RollbackAsync();
                    UniLogger.Error($"Error updating permissions for role {request.RoleCode}: {ex.Message}", ex);
                    return ResponseHelper.Error<bool>(CoreResource.common_error);
                }
            }
        }
    }

    #endregion
