using MediatR;
using Microsoft.AspNetCore.Mvc;
using UniManage.Shared.Application.Modules.SyRole.Commands;
using UniManage.Shared.Application.Modules.SyRole.Queries;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;
using UniManage.WebApi.Authorization;

namespace UniManage.WebApi.Controllers.System;

/// <summary>
/// Controller for managing system roles and their permissions
/// </summary>
[ApiController]
[Route("api/v1/roles")]
public class SyRolesController : BaseController
{
    #region Properties

    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of SyRolesController
    /// </summary>
    public SyRolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #endregion

    #region GET: /api/v1/roles/combobox

    /// <summary>
    /// Get roles combobox items
    /// </summary>
    [HttpGet("combobox")]
    [PermissionAuthorize(CoreFunction.SyRole, CoreAction.View)]
    [ProducesResponseType(typeof(ApiResponse<List<ComboboxItem>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ComboboxItem>>>> GetCombobox([FromQuery] GetRoleComboboxQuery query, CancellationToken cancellationToken)
    {
        query ??= new GetRoleComboboxQuery();
        query.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region GET: /api/v1/roles

    /// <summary>
    /// Get paginated list of roles
    /// </summary>
    [HttpGet]
    [PermissionAuthorize(CoreFunction.SyRole, CoreAction.View)]
    [ProducesResponseType(typeof(PagedResponse<GetRoleListQuery.Result>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PagedResponse<GetRoleListQuery.Result>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<GetRoleListQuery.Result>>> GetList([FromQuery] GetRoleListQuery query, CancellationToken cancellationToken)
    {
        query ??= new GetRoleListQuery();
        query.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region GET: /api/v1/roles/{code}

    /// <summary>
    /// Get role detail by code
    /// </summary>
    [HttpGet("{code}")]
    [PermissionAuthorize(CoreFunction.SyRole, CoreAction.View)]
    [ProducesResponseType(typeof(ApiResponse<GetRoleByCodeQuery.Result>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<GetRoleByCodeQuery.Result>>> GetByCode([FromRoute] string code, CancellationToken cancellationToken)
    {
        var query = new GetRoleByCodeQuery { Code = code, HeaderInfo = HeaderInfo };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region POST: /api/v1/roles

    /// <summary>
    /// Create new role
    /// </summary>
    [HttpPost]
    [PermissionAuthorize(CoreFunction.SyRole, CoreAction.Create)]
    [ProducesResponseType(typeof(ApiResponse<CreateRoleCommand.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CreateRoleCommand.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CreateRoleCommand.Response>>> Create([FromBody] CreateRoleCommand command, CancellationToken cancellationToken)
    {
        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region PUT: /api/v1/roles/{code}

    /// <summary>
    /// Update existing role
    /// </summary>
    [HttpPut("{code}")]
    [PermissionAuthorize(CoreFunction.SyRole, CoreAction.Update)]
    [ProducesResponseType(typeof(ApiResponse<UpdateRoleCommand.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<UpdateRoleCommand.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<UpdateRoleCommand.Response>>> Update([FromRoute] string code, [FromBody] UpdateRoleCommand command, CancellationToken cancellationToken)
    {
        if (code != command.Code)
        {
            return BadRequest(ResponseHelper.Error<UpdateRoleCommand.Response>(CoreResource.validation_invalidFormat));
        }

        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region GET: /api/v1/roles/{roleCode}/permissions

    /// <summary>
    /// Get role permission matrix
    /// </summary>
    [HttpGet("{roleCode}/permissions")]
    [PermissionAuthorize(CoreFunction.SyRole, CoreAction.View)]
    [ProducesResponseType(typeof(ApiResponse<List<GetRolePermissionsQuery.Result>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<GetRolePermissionsQuery.Result>>>> GetPermissions([FromRoute] string roleCode, CancellationToken cancellationToken)
    {
        var query = new GetRolePermissionsQuery { RoleCode = roleCode, HeaderInfo = HeaderInfo };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region PUT: /api/v1/roles/{roleCode}/permissions

    /// <summary>
    /// Update role permission matrix
    /// </summary>
    [HttpPut("{roleCode}/permissions")]
    [PermissionAuthorize(CoreFunction.SyRole, CoreAction.Update)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<bool>>> UpdatePermissions([FromRoute] string roleCode, [FromBody] UpdateRolePermissionsCommand command, CancellationToken cancellationToken)
    {
        if (roleCode != command.RoleCode)
        {
            return BadRequest(ResponseHelper.Error<bool>(CoreResource.validation_invalidFormat));
        }

        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region DELETE: /api/v1/roles

    /// <summary>
    /// Delete roles by codes
    /// </summary>
    [HttpDelete]
    [PermissionAuthorize(CoreFunction.SyRole, CoreAction.Delete)]
    [ProducesResponseType(typeof(ApiResponse<DeleteRoleCommand.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DeleteRoleCommand.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<DeleteRoleCommand.Response>>> Delete([FromBody] DeleteRoleCommand command, CancellationToken cancellationToken)
    {
        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion
}
