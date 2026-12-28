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
    /// Command to create a new role in the system
    /// </summary>
    public sealed class CreateRoleCommand : BaseCommand, IRequest<ApiResponse<CreateRoleCommand.Response>>, ILoggableCommand
    {
        public string Code { get; init; } = default!;
        public string NameVi { get; init; } = default!;
        public string? NameEn { get; init; }
        public string Status { get; init; } = CoreCommon.Value.Commonstatus.Active;

        public sealed class Response
        {
            public bool Success => Id > 0;
            public long Id { get; init; }
        }
    }

    #endregion

    #region Handler

    /// <summary>
    /// Handler for CreateRoleCommand
    /// </summary>
    public sealed class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, ApiResponse<CreateRoleCommand.Response>>
    {
        public async Task<ApiResponse<CreateRoleCommand.Response>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            using (var dbContext = new DbContext(openTransaction: true))
            {
                try
                {
                    var role = new SyRoles
                    {
                        Code = request.Code,
                        NameVi = request.NameVi,
                        NameEn = string.IsNullOrWhiteSpace(request.NameEn) ? null : request.NameEn.Trim(),
                        Status = request.Status,
                        CreatedBy = request.HeaderInfo?.Username ?? CoreConstant.SystemUser,
                        CreatedAt = DateTimeHelper.Now,
                        UpdatedAt = DateTimeHelper.Now,
                        UpdatedBy = request.HeaderInfo?.Username ?? CoreConstant.SystemUser
                    };

                    dbContext.Set<SyRoles>().Add(role);
                    await dbContext.SaveChangesAsync(cancellationToken);
                    await dbContext.CommitAsync();

                    var responseData = new CreateRoleCommand.Response { Id = role.Id };
                    return ResponseHelper.Success(responseData, string.Format(CoreResource.common_createSuccess, CoreResource.entity_role));
                }
                catch (Exception ex)
                {
                    await dbContext.RollbackAsync();
                    UniLogger.Error($"Error creating role {request.Code}: {ex.Message}", ex);
                    return ResponseHelper.Error<CreateRoleCommand.Response>(CoreResource.common_error);
                }
            }
        }
    }

    #endregion
