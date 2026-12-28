using MediatR;
using System.Globalization;
using UniManage.Shared.Infrastructure.Database;
using UniManage.Shared.Infrastructure.Logging;
using UniManage.Shared.Infrastructure.Services;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyRole.Queries;

#region Query

/// <summary>
/// Query to retrieve the role-permission matrix for a specific role
/// </summary>
public sealed class GetRolePermissionsQuery : BaseQuery, IRequest<ApiResponse<List<GetRolePermissionsQuery.Result>>>, ILoggableCommand
{
    /// <summary>
    /// Role code to retrieve permissions for
    /// </summary>
    public string RoleCode { get; set; } = default!;

    /// <summary>
    /// Matrix row representing a function and its supported actions
    /// </summary>
    public sealed class Result
    {
        /// <summary>
        /// Function code (e.g., SY_USER)
        /// </summary>
        public string FunctionCode { get; set; } = default!;

        /// <summary>
        /// Localized display name of the function
        /// </summary>
        public string FunctionName { get; set; } = default!;

        /// <summary>
        /// Group code for UI grouping (e.g., SYSTEM)
        /// </summary>
        public string GroupCode { get; set; } = default!;

        /// <summary>
        /// Supported actions for this function and their assignment status
        /// </summary>
        public List<ActionPermissionModel> Actions { get; set; } = new();
    }

    /// <summary>
    /// Detail of a single action and whether it is assigned to the role
    /// </summary>
    public sealed class ActionPermissionModel
    {
        /// <summary>
        /// Action code (e.g., VIEW, CREATE, UPDATE, DELETE)
        /// </summary>
        public string ActionCode { get; set; } = default!;

        /// <summary>
        /// Localized display name of the action
        /// </summary>
        public string ActionName { get; set; } = default!;

        /// <summary>
        /// Whether this action permission is assigned to the role
        /// </summary>
        public bool IsAssigned { get; set; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for GetRolePermissionsQuery using Dapper for multi-table read
/// </summary>
public sealed class GetRolePermissionsQueryHandler : IRequestHandler<GetRolePermissionsQuery, ApiResponse<List<GetRolePermissionsQuery.Result>>>
{
    /// <summary>
    /// Builds the permission matrix for the specified role code
    /// </summary>
    public async Task<ApiResponse<List<GetRolePermissionsQuery.Result>>> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            try
            {
                // 1. Verify role exists
                var roleExists = await dbContext.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM sy_roles WHERE Code = @RoleCode",
                    new { request.RoleCode },
                    cancellationToken);

                if (roleExists == 0)
                {
                    return ResponseHelper.NotFound<List<GetRolePermissionsQuery.Result>>(
                        string.Format(CoreResource.common_notFound, CoreResource.entity_role));
                }

                // 2. Load active functions, actions, mappings and assigned permissions
                const string sqlFunctions = "SELECT Code, ResourceKey, GroupCode FROM sy_functions WHERE IsActive = 1";
                var functions = (await dbContext.QueryAsync<FunctionRawModel>(sqlFunctions, null, cancellationToken)).ToList();

                const string sqlActions = "SELECT Code, ResourceKey FROM sy_actions WHERE IsActive = 1 ORDER BY Sort";
                var actions = (await dbContext.QueryAsync<ActionRawModel>(sqlActions, null, cancellationToken)).ToList();

                const string sqlMappings = "SELECT FunctionCode, ActionCode FROM sy_function_mapping";
                var mappings = (await dbContext.QueryAsync<MappingRawModel>(sqlMappings, null, cancellationToken)).ToList();

                const string sqlRolePermissions = "SELECT FunctionCode, ActionCode FROM sy_role_permissions WHERE RoleCode = @RoleCode";
                var assignedPermissions = (await dbContext.QueryAsync<PermissionRawModel>(sqlRolePermissions, new { request.RoleCode }, cancellationToken)).ToList();

                // 3. Resolve localized labels using request culture
                var resourceManager = new ResourceManager();
                var culture = !string.IsNullOrWhiteSpace(request.HeaderInfo?.Language)
                    ? new CultureInfo(request.HeaderInfo.Language)
                    : new CultureInfo(LocalizationHelper.DefaultLanguage);

                var mappingLookup = mappings
                    .GroupBy(m => m.FunctionCode)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.ActionCode).ToHashSet());

                var assignedSet = assignedPermissions
                    .Select(ap => (ap.FunctionCode, ap.ActionCode))
                    .ToHashSet();

                var matrix = new List<GetRolePermissionsQuery.Result>();

                foreach (var func in functions)
                {
                    var funcName = resourceManager.GetString(func.ResourceKey, culture);
                    var row = new GetRolePermissionsQuery.Result
                    {
                        FunctionCode = func.Code,
                        FunctionName = string.IsNullOrEmpty(funcName) ? func.Code : funcName,
                        GroupCode = func.GroupCode
                    };

                    if (mappingLookup.TryGetValue(func.Code, out var supportedActions))
                    {
                        foreach (var act in actions)
                        {
                            if (!supportedActions.Contains(act.Code))
                            {
                                continue;
                            }

                            var actName = resourceManager.GetString(act.ResourceKey, culture);
                            row.Actions.Add(new GetRolePermissionsQuery.ActionPermissionModel
                            {
                                ActionCode = act.Code,
                                ActionName = string.IsNullOrEmpty(actName) ? act.Code : actName,
                                IsAssigned = assignedSet.Contains((func.Code, act.Code))
                            });
                        }
                    }

                    matrix.Add(row);
                }

                return ResponseHelper.Success(matrix, CoreResource.common_getSuccess);
            }
            catch (Exception ex)
            {
                UniLogger.Error($"Error retrieving permission matrix for role {request.RoleCode}: {ex.Message}", ex);
                return ResponseHelper.Error<List<GetRolePermissionsQuery.Result>>(CoreResource.common_error);
            }
        }
    }

    #region Raw Models

    private sealed class FunctionRawModel
    {
        public string Code { get; set; } = default!;
        public string ResourceKey { get; set; } = default!;
        public string GroupCode { get; set; } = default!;
    }

    private sealed class ActionRawModel
    {
        public string Code { get; set; } = default!;
        public string ResourceKey { get; set; } = default!;
    }

    private sealed class MappingRawModel
    {
        public string FunctionCode { get; set; } = default!;
        public string ActionCode { get; set; } = default!;
    }

    private sealed class PermissionRawModel
    {
        public string FunctionCode { get; set; } = default!;
        public string ActionCode { get; set; } = default!;
    }

    #endregion
}

#endregion
