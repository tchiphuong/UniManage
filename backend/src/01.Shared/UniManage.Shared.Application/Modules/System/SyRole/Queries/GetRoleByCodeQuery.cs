using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyRole.Queries;
    #region Query

    /// <summary>
    /// Query to get role detail by code
    /// </summary>
    public sealed class GetRoleByCodeQuery : BaseQuery, IRequest<ApiResponse<GetRoleByCodeQuery.Result>>, ILoggableCommand
    {
        public string Code { get; set; } = default!;

        public sealed class Result
        {
            public long Id { get; set; }
            public string Code { get; set; } = default!;
            public string NameVi { get; set; } = default!;
            public string? NameEn { get; set; }
            public string RoleName { get; set; } = default!;
            public string Status { get; set; } = default!;
            public string CreatedBy { get; set; } = default!;
            public DateTime CreatedAt { get; set; }
            public string? UpdatedBy { get; set; }
            public DateTime? UpdatedAt { get; set; }
            public byte[] DataRowVersion { get; set; } = default!;
        }
    }

    #endregion

    #region Handler

    /// <summary>
    /// Handler for GetRoleByCodeQuery using EF Core
    /// </summary>
    public sealed class GetRoleByCodeQueryHandler : IRequestHandler<GetRoleByCodeQuery, ApiResponse<GetRoleByCodeQuery.Result>>
    {
        public async Task<ApiResponse<GetRoleByCodeQuery.Result>> Handle(GetRoleByCodeQuery request, CancellationToken cancellationToken)
        {
            using (var dbContext = new DbContext())
            {
                var roleEntity = await dbContext.Set<SyRoles>()
                    .AsNoTracking()
                    .Where(r => r.Code == request.Code)
                    .FirstOrDefaultAsync(cancellationToken);

                if (roleEntity == null)
                {
                    return ResponseHelper.NotFound<GetRoleByCodeQuery.Result>(
                        string.Format(CoreResource.common_notFound, CoreResource.entity_role));
                }

                var role = new GetRoleByCodeQuery.Result
                {
                    Id = roleEntity.Id,
                    Code = roleEntity.Code,
                    NameVi = roleEntity.NameVi,
                    NameEn = roleEntity.NameEn,
                    RoleName = roleEntity.GetLocalizedName(request.HeaderInfo?.Language),
                    Status = roleEntity.Status,
                    CreatedBy = roleEntity.CreatedBy ?? string.Empty,
                    CreatedAt = roleEntity.CreatedAt.GetValueOrDefault(),
                    UpdatedBy = roleEntity.UpdatedBy,
                    UpdatedAt = roleEntity.UpdatedAt,
                    DataRowVersion = roleEntity.DataRowVersion ?? Array.Empty<byte>()
                };

                return ResponseHelper.Success(role, string.Format(CoreResource.common_getSuccess, CoreResource.entity_role));
            }
        }
    }

    #endregion
