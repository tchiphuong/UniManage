using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyConfig.Queries;

#region Query

/// <summary>
/// Query to retrieve company profile settings from system configurations
/// </summary>
public sealed class GetCompanyProfileQuery : BaseQuery, IRequest<ApiResponse<GetCompanyProfileQuery.Response>>, ILoggableCommand
{
    /// <summary>
    /// Response model containing company profile settings
    /// </summary>
    public sealed record Response
    {
        /// <summary>
        /// Company name
        /// </summary>
        public string? CompanyName { get; init; }

        /// <summary>
        /// Company address
        /// </summary>
        public string? CompanyAddress { get; init; }

        /// <summary>
        /// Company phone number
        /// </summary>
        public string? CompanyPhone { get; init; }

        /// <summary>
        /// Company email address
        /// </summary>
        public string? CompanyEmail { get; init; }

        /// <summary>
        /// Company tax code
        /// </summary>
        public string? CompanyTaxCode { get; init; }

        /// <summary>
        /// Company logo URL or path
        /// </summary>
        public string? CompanyLogo { get; init; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for retrieving company profile settings
/// </summary>
public sealed class GetCompanyProfileQueryHandler : IRequestHandler<GetCompanyProfileQuery, ApiResponse<GetCompanyProfileQuery.Response>>
{
    /// <summary>
    /// Executes the company profile lookup query using EF Core
    /// </summary>
    public async Task<ApiResponse<GetCompanyProfileQuery.Response>> Handle(GetCompanyProfileQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            try
            {
                var configCodes = new[]
                {
                    CoreConstant.ConfigCode.CompanyName,
                    CoreConstant.ConfigCode.CompanyAddress,
                    CoreConstant.ConfigCode.CompanyPhone,
                    CoreConstant.ConfigCode.CompanyEmail,
                    CoreConstant.ConfigCode.CompanyTaxCode,
                    CoreConstant.ConfigCode.CompanyLogo
                };

                var configs = await dbContext.Set<SyConfigs>()
                    .AsNoTracking()
                    .Where(c => configCodes.Contains(c.ConfigCode))
                    .ToListAsync(cancellationToken);

                var responseData = new GetCompanyProfileQuery.Response
                {
                    CompanyName = configs.FirstOrDefault(c => c.ConfigCode == CoreConstant.ConfigCode.CompanyName)?.ConfigValue,
                    CompanyAddress = configs.FirstOrDefault(c => c.ConfigCode == CoreConstant.ConfigCode.CompanyAddress)?.ConfigValue,
                    CompanyPhone = configs.FirstOrDefault(c => c.ConfigCode == CoreConstant.ConfigCode.CompanyPhone)?.ConfigValue,
                    CompanyEmail = configs.FirstOrDefault(c => c.ConfigCode == CoreConstant.ConfigCode.CompanyEmail)?.ConfigValue,
                    CompanyTaxCode = configs.FirstOrDefault(c => c.ConfigCode == CoreConstant.ConfigCode.CompanyTaxCode)?.ConfigValue,
                    CompanyLogo = configs.FirstOrDefault(c => c.ConfigCode == CoreConstant.ConfigCode.CompanyLogo)?.ConfigValue
                };

                return ResponseHelper.Success(responseData, string.Format(CoreResource.common_getSuccess, CoreResource.lbl_config));
            }
            catch (Exception ex)
            {
                UniLogger.Error($"Error retrieving company profile: {ex.Message}", ex);
                return ResponseHelper.Error<GetCompanyProfileQuery.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
