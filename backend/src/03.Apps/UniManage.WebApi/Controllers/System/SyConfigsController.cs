using MediatR;
using Microsoft.AspNetCore.Mvc;
using UniManage.Shared.Application.Modules.SyConfig.Commands;
using UniManage.Shared.Application.Modules.SyConfig.Queries;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.WebApi.Authorization;

namespace UniManage.WebApi.Controllers.System;

/// <summary>
/// Controller for managing system configurations and company profile settings
/// </summary>
[ApiController]
[Route("api/v1/system-configs")]
public class SyConfigsController : BaseController
{
    #region Properties

    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of SyConfigsController
    /// </summary>
    public SyConfigsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #endregion

    #region GET: /api/v1/system-configs

    /// <summary>
    /// Get paginated list of system configurations
    /// </summary>
    [HttpGet]
    [PermissionAuthorize(CoreFunction.SySystemParameters, CoreAction.View)]
    [ProducesResponseType(typeof(PagedResponse<GetSystemConfigListQuery.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PagedResponse<GetSystemConfigListQuery.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<GetSystemConfigListQuery.Response>>> GetList([FromQuery] GetSystemConfigListQuery query, CancellationToken cancellationToken)
    {
        query ??= new GetSystemConfigListQuery();
        query.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region GET: /api/v1/system-configs/company-profile

    /// <summary>
    /// Get company profile settings
    /// </summary>
    [HttpGet("company-profile")]
    [PermissionAuthorize(CoreFunction.SySystemParameters, CoreAction.View)]
    [ProducesResponseType(typeof(ApiResponse<GetCompanyProfileQuery.Response>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<GetCompanyProfileQuery.Response>>> GetCompanyProfile(CancellationToken cancellationToken)
    {
        var query = new GetCompanyProfileQuery { HeaderInfo = HeaderInfo };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region PUT: /api/v1/system-configs/company-profile

    /// <summary>
    /// Update company profile settings
    /// </summary>
    [HttpPut("company-profile")]
    [PermissionAuthorize(CoreFunction.SySystemParameters, CoreAction.Update)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateCompanyProfile([FromBody] UpdateCompanyProfileCommand command, CancellationToken cancellationToken)
    {
        command ??= new UpdateCompanyProfileCommand();
        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region GET: /api/v1/system-configs/{code}

    /// <summary>
    /// Get system configuration detail by code
    /// </summary>
    [HttpGet("{code}")]
    [PermissionAuthorize(CoreFunction.SySystemParameters, CoreAction.View)]
    [ProducesResponseType(typeof(ApiResponse<GetSystemConfigByCodeQuery.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<GetSystemConfigByCodeQuery.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<GetSystemConfigByCodeQuery.Response>>> GetByCode([FromRoute] string code, CancellationToken cancellationToken)
    {
        var query = new GetSystemConfigByCodeQuery { Code = code, HeaderInfo = HeaderInfo };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region PUT: /api/v1/system-configs/{uuid}

    /// <summary>
    /// Update a system configuration value by UUID
    /// </summary>
    [HttpPut("{uuid}")]
    [PermissionAuthorize(CoreFunction.SySystemParameters, CoreAction.Update)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<bool>>> Update([FromRoute] Guid uuid, [FromBody] UpdateSystemConfigCommand command, CancellationToken cancellationToken)
    {
        command ??= new UpdateSystemConfigCommand();
        command.Uuid = uuid;
        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion
}
