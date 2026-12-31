using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyConfig.Commands;

#region Command

/// <summary>
/// Command to update company profile configuration entries
/// </summary>
public sealed class UpdateCompanyProfileCommand : BaseCommand, IRequest<ApiResponse<bool>>, ILoggableCommand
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

#endregion

#region Handler

/// <summary>
/// Handler for updating company profile configuration entries
/// </summary>
public sealed class UpdateCompanyProfileCommandHandler : IRequestHandler<UpdateCompanyProfileCommand, ApiResponse<bool>>
{
    /// <summary>
    /// Executes upsert operations for company profile configurations
    /// </summary>
    public async Task<ApiResponse<bool>> Handle(UpdateCompanyProfileCommand request, CancellationToken cancellationToken)
    {
        var username = request.HeaderInfo?.Username;
        if (string.IsNullOrEmpty(username))
        {
            return ResponseHelper.Error<bool>(CoreResource.common_unauthorized);
        }

        using (var dbContext = new DbContext(openTransaction: true))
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
                    .Where(c => configCodes.Contains(c.ConfigCode))
                    .ToListAsync(cancellationToken);

                // Update existing config or insert a new entry if missing
                void UpdateOrAddConfig(string code, string? value)
                {
                    if (value == null) return;

                    var config = configs.FirstOrDefault(c => c.ConfigCode == code);
                    if (config != null)
                    {
                        config.ConfigValue = value;
                        config.UpdatedBy = username;
                        config.UpdatedAt = DateTimeHelper.Now;
                    }
                    else
                    {
                        dbContext.Set<SyConfigs>().Add(new SyConfigs
                        {
                            Uuid = Guid.CreateVersion7(),
                            ConfigCode = code,
                            ConfigName = code,
                            ConfigValue = value,
                            DataType = "STRING",
                            IsSystem = false,
                            CreatedBy = username,
                            CreatedAt = DateTimeHelper.Now,
                            DataRowVersion = new byte[8]
                        });
                    }
                }

                UpdateOrAddConfig(CoreConstant.ConfigCode.CompanyName, request.CompanyName);
                UpdateOrAddConfig(CoreConstant.ConfigCode.CompanyAddress, request.CompanyAddress);
                UpdateOrAddConfig(CoreConstant.ConfigCode.CompanyPhone, request.CompanyPhone);
                UpdateOrAddConfig(CoreConstant.ConfigCode.CompanyEmail, request.CompanyEmail);
                UpdateOrAddConfig(CoreConstant.ConfigCode.CompanyTaxCode, request.CompanyTaxCode);
                UpdateOrAddConfig(CoreConstant.ConfigCode.CompanyLogo, request.CompanyLogo);

                await dbContext.SaveChangesAsync(cancellationToken);
                await dbContext.CommitAsync();

                return ResponseHelper.Success(true, string.Format(CoreResource.common_updateSuccess, CoreResource.lbl_config));
            }
            catch (Exception ex)
            {
                await dbContext.RollbackAsync();
                UniLogger.Error($"Error updating company profile: {ex.Message}", ex);
                return ResponseHelper.Error<bool>(CoreResource.common_error);
            }
        }
    }
}

#endregion
