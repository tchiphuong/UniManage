using MediatR;
using Microsoft.AspNetCore.Mvc;
using UniManage.Shared.Application.Modules.System.SyNumberingRule.Commands;
using UniManage.Shared.Application.Modules.System.SyNumberingRule.Queries;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;
using UniManage.WebApi.Authorization;

namespace UniManage.WebApi.Controllers.System;

/// <summary>
/// Controller for managing system numbering rules.
/// </summary>
[ApiController]
[Route("api/v1/numbering-rules")]
public class SyNumberingRulesController : BaseController
{
    #region Properties

    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of <see cref="SyNumberingRulesController"/>.
    /// </summary>
    public SyNumberingRulesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #endregion

    #region GET: /api/v1/numbering-rules

    /// <summary>
    /// Get a paginated list of numbering rules.
    /// </summary>
    [HttpGet]
    [PermissionAuthorize(CoreFunction.SyNumberingRule, CoreAction.View)]
    [ProducesResponseType(typeof(PagedResponse<GetNumberingRuleListQuery.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PagedResponse<GetNumberingRuleListQuery.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<GetNumberingRuleListQuery.Response>>> GetList([FromQuery] GetNumberingRuleListQuery query, CancellationToken cancellationToken)
    {
        query ??= new GetNumberingRuleListQuery();
        query.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region GET: /api/v1/numbering-rules/{code}

    /// <summary>
    /// Get numbering rule details by rule code.
    /// </summary>
    [HttpGet("{code}")]
    [PermissionAuthorize(CoreFunction.SyNumberingRule, CoreAction.View)]
    [ProducesResponseType(typeof(ApiResponse<GetNumberingRuleByCodeQuery.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<GetNumberingRuleByCodeQuery.Response>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GetNumberingRuleByCodeQuery.Response>>> GetByCode([FromRoute] string code, CancellationToken cancellationToken)
    {
        var query = new GetNumberingRuleByCodeQuery { RuleCode = code, HeaderInfo = HeaderInfo };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region POST: /api/v1/numbering-rules

    /// <summary>
    /// Create a new numbering rule.
    /// </summary>
    [HttpPost]
    [PermissionAuthorize(CoreFunction.SyNumberingRule, CoreAction.Create)]
    [ProducesResponseType(typeof(ApiResponse<CreateNumberingRuleCommand.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CreateNumberingRuleCommand.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CreateNumberingRuleCommand.Response>>> Create([FromBody] CreateNumberingRuleCommand command, CancellationToken cancellationToken)
    {
        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region PUT: /api/v1/numbering-rules/{code}

    /// <summary>
    /// Update an existing numbering rule.
    /// </summary>
    [HttpPut("{code}")]
    [PermissionAuthorize(CoreFunction.SyNumberingRule, CoreAction.Update)]
    [ProducesResponseType(typeof(ApiResponse<UpdateNumberingRuleCommand.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<UpdateNumberingRuleCommand.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<UpdateNumberingRuleCommand.Response>>> Update([FromRoute] string code, [FromBody] UpdateNumberingRuleCommand command, CancellationToken cancellationToken)
    {
        if (!string.Equals(code, command.RuleCode, StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(ResponseHelper.Error<UpdateNumberingRuleCommand.Response>(CoreResource.validation_invalidFormat));
        }

        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region DELETE: /api/v1/numbering-rules

    /// <summary>
    /// Delete numbering rules by rule codes.
    /// </summary>
    [HttpDelete]
    [PermissionAuthorize(CoreFunction.SyNumberingRule, CoreAction.Delete)]
    [ProducesResponseType(typeof(ApiResponse<DeleteNumberingRuleCommand.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DeleteNumberingRuleCommand.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<DeleteNumberingRuleCommand.Response>>> Delete([FromBody] DeleteNumberingRuleCommand command, CancellationToken cancellationToken)
    {
        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion
}
