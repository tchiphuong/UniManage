using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyUser.Commands;

#region Command

/// <summary>
/// Command to change user password
/// </summary>
public sealed class ChangePasswordCommand : BaseCommand, IRequest<ApiResponse<bool>>, ILoggableCommand
{
    /// <summary>
    /// Username extracted from JWT token (never trusted from request body)
    /// </summary>
    [Newtonsoft.Json.JsonIgnore]
    public string Username { get; set; } = default!;

    /// <summary>
    /// Current user password for verification
    /// </summary>
    public string OldPassword { get; init; } = default!;

    /// <summary>
    /// New password to set
    /// </summary>
    public string NewPassword { get; init; } = default!;

    /// <summary>
    /// Confirmation of new password
    /// </summary>
    public string ConfirmPassword { get; init; } = default!;
}

#endregion

#region Handler

/// <summary>
/// Handler for ChangePasswordCommand
/// </summary>
public sealed class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var user = await dbContext.Set<SyUsers>()
                    .FirstOrDefaultAsync(u => u.Username == request.Username, cancellationToken);

                if (user == null)
                {
                    return ResponseHelper.NotFound<bool>(string.Format(CoreResource.common_notFound, CoreResource.entity_user));
                }

                // Verify old password
                if (!PasswordHelper.VerifyPassword(request.OldPassword, user.Password))
                {
                    return ResponseHelper.Error<bool>(CoreResource.auth_oldPasswordIncorrect);
                }

                // Update new password
                user.Password = PasswordHelper.HashPassword(request.NewPassword);
                user.UpdatedBy = request.Username;
                user.UpdatedAt = DateTimeHelper.Now;

                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync();

                return ResponseHelper.Success(true, CoreResource.auth_passwordChanged);
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error changing password for user {request.Username}: {ex.Message}", ex);
                return ResponseHelper.Error<bool>(CoreResource.common_error);
            }
        }
    }
}

#endregion
