// =============================================================================
// STANDARD COMMAND TEMPLATE — UniManage CQRS Pattern (SyRole & SyUser Golden Standard)
// =============================================================================
// Rules:
//   - Follow SyRole (CRUD) and SyUser (Account/IDOR) architecture strictly as Golden Reference.
//   - Always use file-scoped namespace and name CancellationToken parameter 'cancellationToken'.
//   - Implement ILoggableCommand (logging is automated by MediatR pipeline).
//   - Nested Response record or class inside Command class (suffix 'Response' or 'Result').
//   - NEVER use 'Dto' suffix.
//   - Write operations: using (var dbContext = new DbContext(openTransaction: true)) OUTSIDE try-catch.
//   - CommitAsync on success, RollbackAsync on failure.
//   - Catch block: NEVER 'throw;'. Always return ResponseHelper.Error<TResponse>(CoreResource.common_error).
//   - Concurrency: Pass byte[] DataRowVersion for optimistic concurrency control.
//   - Audit fields: CreatedBy, CreatedAt, UpdatedBy, UpdatedAt.
// =============================================================================

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Domain.Entities;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.{Module}.Commands;

// =============================================================================
// EXAMPLE 1: Create Command
// =============================================================================

#region Command

/// <summary>
/// Command to create a new entity
/// </summary>
public sealed class Create{Entity}Command : BaseCommand, IRequest<ApiResponse<Create{Entity}Command.Response>>, ILoggableCommand
{
    public string Code { get; init; } = default!;
    public string NameVi { get; init; } = default!;
    public string? NameEn { get; init; }
    public string Status { get; init; } = CoreCommon.Value.Commonstatus.Active;

    /// <summary>
    /// Response model returning created entity ID
    /// </summary>
    public sealed class Response
    {
        public long Id { get; init; }
        public bool Success => Id > 0;
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for creating a new entity
/// </summary>
public sealed class Create{Entity}CommandHandler : IRequestHandler<Create{Entity}Command, ApiResponse<Create{Entity}Command.Response>>
{
    public async Task<ApiResponse<Create{Entity}Command.Response>> Handle(Create{Entity}Command request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var entity = new {Entity}
                {
                    Code = request.Code.Trim().ToUpperInvariant(),
                    NameVi = request.NameVi.Trim(),
                    NameEn = string.IsNullOrWhiteSpace(request.NameEn) ? null : request.NameEn.Trim(),
                    Status = request.Status,
                    CreatedBy = request.HeaderInfo?.Username ?? CoreConstant.SystemUser,
                    CreatedAt = DateTimeHelper.Now
                };

                dbContext.Set<{Entity}>().Add(entity);
                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync();

                // Clear related cache pattern
                await CacheHelper.RemoveByPatternAsync(CacheKeyConstant.{Module}.ComboboxPattern);

                var responseData = new Create{Entity}Command.Response { Id = entity.Id };
                return ResponseHelper.Success(responseData, string.Format(CoreResource.common_createSuccess, CoreResource.entity_{entity}));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error creating {entity}: {ex.Message}", ex);
                return ResponseHelper.Error<Create{Entity}Command.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion


// =============================================================================
// EXAMPLE 2: Update Command (with Concurrency Check)
// =============================================================================

#region Command

/// <summary>
/// Command to update an existing entity
/// </summary>
public sealed class Update{Entity}Command : BaseCommand, IRequest<ApiResponse<bool>>, ILoggableCommand
{
    public string Code { get; init; } = default!;
    public string NameVi { get; init; } = default!;
    public string? NameEn { get; init; }
    public string Status { get; init; } = default!;
    public byte[] DataRowVersion { get; init; } = default!;
}

#endregion

#region Handler

/// <summary>
/// Handler for updating an existing entity
/// </summary>
public sealed class Update{Entity}CommandHandler : IRequestHandler<Update{Entity}Command, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(Update{Entity}Command request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var entity = await dbContext.Set<{Entity}>()
                    .FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken);

                if (entity == null)
                {
                    return ResponseHelper.NotFound<bool>(string.Format(CoreResource.common_notFound, CoreResource.entity_{entity}));
                }

                // Optimistic concurrency check
                if (!entity.DataRowVersion.SequenceEqual(request.DataRowVersion))
                {
                    return ResponseHelper.Error<bool>(CoreResource.validation_concurrencyConflict);
                }

                entity.NameVi = request.NameVi.Trim();
                entity.NameEn = request.NameEn?.Trim();
                entity.Status = request.Status;
                entity.UpdatedBy = request.HeaderInfo?.Username ?? CoreConstant.SystemUser;
                entity.UpdatedAt = DateTimeHelper.Now;

                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync();

                await CacheHelper.RemoveByPatternAsync(CacheKeyConstant.{Module}.ComboboxPattern);

                return ResponseHelper.Success(true, string.Format(CoreResource.common_updateSuccess, CoreResource.entity_{entity}));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error updating {entity}: {ex.Message}", ex);
                return ResponseHelper.Error<bool>(CoreResource.common_error);
            }
        }
    }
}

#endregion


// =============================================================================
// EXAMPLE 3: Delete Command
// =============================================================================

#region Command

/// <summary>
/// Command to delete an entity by Code
/// </summary>
public sealed class Delete{Entity}Command : BaseCommand, IRequest<ApiResponse<bool>>, ILoggableCommand
{
    public string Code { get; init; } = default!;
}

#endregion

#region Handler

/// <summary>
/// Handler for deleting an entity
/// </summary>
public sealed class Delete{Entity}CommandHandler : IRequestHandler<Delete{Entity}Command, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(Delete{Entity}Command request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext(openTransaction: true))
        {
            try
            {
                var entity = await dbContext.Set<{Entity}>()
                    .FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken);

                if (entity == null)
                {
                    return ResponseHelper.NotFound<bool>(string.Format(CoreResource.common_notFound, CoreResource.entity_{entity}));
                }

                dbContext.Set<{Entity}>().Remove(entity);
                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync();

                await CacheHelper.RemoveByPatternAsync(CacheKeyConstant.{Module}.ComboboxPattern);

                return ResponseHelper.Success(true, string.Format(CoreResource.common_deleteSuccess, CoreResource.entity_{entity}));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error deleting {entity}: {ex.Message}", ex);
                return ResponseHelper.Error<bool>(CoreResource.common_error);
            }
        }
    }
}

#endregion
