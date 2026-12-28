using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyRole.Queries;
    #region Query

    /// <summary>
    /// Query to get roles for combobox
    /// </summary>
    public sealed class GetRoleComboboxQuery : BaseQuery, IRequest<ApiResponse<List<ComboboxItem>>>, ILoggableCommand
    {
        public string? Status { get; set; }
        public string? Keyword { get; set; }
    }

    #endregion

    #region Handler

    /// <summary>
    /// Handler for GetRoleComboboxQuery using EF Core
    /// </summary>
    public sealed class GetRoleComboboxQueryHandler : IRequestHandler<GetRoleComboboxQuery, ApiResponse<List<ComboboxItem>>>
    {
        public async Task<ApiResponse<List<ComboboxItem>>> Handle(GetRoleComboboxQuery request, CancellationToken cancellationToken)
        {
            using (var dbContext = new DbContext())
            {
                var statusFilter = string.IsNullOrWhiteSpace(request.Status)
                    ? CoreCommon.Value.Commonstatus.Active
                    : request.Status;

                var query = dbContext.Set<SyRoles>()
                    .AsNoTracking()
                    .Where(r => r.Status == statusFilter)
                    .WhereKeyword(request.Keyword, r => r.Code, r => r.NameVi, r => r.NameEn);

                var roles = await query
                    .OrderBy(r => r.Code)
                    .ToListAsync(cancellationToken);

                var result = roles.Select(r => new ComboboxItem
                {
                    Code = r.Code,
                    Name = r.GetLocalizedName(request.HeaderInfo?.Language),
                    ExtData = r.Code
                }).ToList();

                return ResponseHelper.Success(result, string.Format(CoreResource.common_getSuccess, CoreResource.entity_role));
            }
        }
    }

    #endregion
