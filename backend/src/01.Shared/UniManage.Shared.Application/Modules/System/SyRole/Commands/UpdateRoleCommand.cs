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
    /// Command to update an existing role
    /// </summary>
    public sealed class UpdateRoleCommand : BaseCommand, IRequest<ApiResponse<UpdateRoleCommand.Response>>, ILoggableCommand
    {
        public string Code { get; init; } = default!;
        public string NameVi { get; init; } = default!;
        public string? NameEn { get; init; }
        public string Status { get; init; } = default!;
        public byte[] DataRowVersion { get; init; } = default!;

        public sealed class Response
        {
            public bool Success { get; init; }
        }
    }

    #endregion

    #region Handler

    /// <summary>
    /// Handler for UpdateRoleCommand
    /// </summary>
    public sealed class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, ApiResponse<UpdateRoleCommand.Response>>
    {
        public async Task<ApiResponse<UpdateRoleCommand.Response>> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            using (var dbContext = new DbContext(openTransaction: true))
            {
                try
                {
                    var role = await dbContext.Set<SyRoles>()
                        .FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken);

                    if (role == null)
                    {
                        return ResponseHelper.NotFound<UpdateRoleCommand.Response>(
                            string.Format(CoreResource.common_notFound, CoreResource.entity_role));
                    }

                    // Check concurrency conflict via DataRowVersion
                    if (role.DataRowVersion != null && request.DataRowVersion != null &&
                        !role.DataRowVersion.SequenceEqual(request.DataRowVersion))
                    {
                        return ResponseHelper.Error<UpdateRoleCommand.Response>(CoreResource.common_concurrencyError);
                    }

                    role.NameVi = request.NameVi;
                    role.NameEn = string.IsNullOrWhiteSpace(request.NameEn) ? null : request.NameEn.Trim();
                    role.Status = request.Status;
                    role.UpdatedAt = DateTimeHelper.Now;
                    role.UpdatedBy = request.HeaderInfo?.Username ?? CoreConstant.SystemUser;

                    await dbContext.SaveChangesAsync(cancellationToken);
                    await dbContext.CommitAsync();

                    var responseData = new UpdateRoleCommand.Response { Success = true };
                    return ResponseHelper.Success(responseData, string.Format(CoreResource.common_updateSuccess, CoreResource.entity_role));
                }
                catch (Exception ex)
                {
                    await dbContext.RollbackAsync();
                    UniLogger.Error($"Error updating role {request.Code}: {ex.Message}", ex);
                    return ResponseHelper.Error<UpdateRoleCommand.Response>(CoreResource.common_error);
                }
            }
        }
    }

    #endregion
