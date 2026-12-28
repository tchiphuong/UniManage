// =============================================================================
// STANDARD CONTROLLER TEMPLATE — UniManage (SyRole & SyUser Golden Standard)
// =============================================================================
// Rules:
//   - File-scoped namespace.
//   - Route: plural noun lowercase, e.g., /api/v1/roles, /api/v1/users.
//   - Thin Controller: Delegates immediately to MediatR.
//   - Short REST action names without repeating entity name (GetList, GetByCode, GetCombobox, Create, Update, Delete).
//   - List endpoint returns PagedResponse<Get{Entity}ListQuery.Response>.
//   - Always decorate actions with [PermissionAuthorize] and [ProducesResponseType].
//   - BaseController inheritance provides HeaderInfo property.
//   - MUST assign command.HeaderInfo = HeaderInfo / query.HeaderInfo = HeaderInfo before Send().
//   - Validate route vs body key match on PUT using CoreResource.validation_invalidFormat.
//   - All actions use CancellationToken cancellationToken.
// =============================================================================

using MediatR;
using Microsoft.AspNetCore.Mvc;
using UniManage.Shared.Application.Modules.{Module}.Commands;
using UniManage.Shared.Application.Modules.{Module}.Queries;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;
using UniManage.WebApi.Authorization;

namespace UniManage.WebApi.Controllers.{Group};

/// <summary>
/// Controller for managing {Entity}
/// </summary>
[ApiController]
[Route("api/v1/{entities}")]
public class {Entity}sController : BaseController
{
    #region Properties

    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of {Entity}sController
    /// </summary>
    public {Entity}sController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #endregion

    #region GET: /api/v1/{entities}/combobox

    /// <summary>
    /// Get {entities} combobox items
    /// </summary>
    [HttpGet("combobox")]
    [PermissionAuthorize(CoreFunction.{Entity}, CoreAction.View)]
    [ProducesResponseType(typeof(ApiResponse<List<ComboboxItem>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ComboboxItem>>>> GetCombobox([FromQuery] Get{Entity}ComboboxQuery query, CancellationToken cancellationToken)
    {
        query ??= new Get{Entity}ComboboxQuery();
        query.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region GET: /api/v1/{entities}

    /// <summary>
    /// Get paginated list of {entities}
    /// </summary>
    [HttpGet]
    [PermissionAuthorize(CoreFunction.{Entity}, CoreAction.View)]
    [ProducesResponseType(typeof(PagedResponse<Get{Entity}ListQuery.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PagedResponse<Get{Entity}ListQuery.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<Get{Entity}ListQuery.Response>>> GetList([FromQuery] Get{Entity}ListQuery query, CancellationToken cancellationToken)
    {
        query ??= new Get{Entity}ListQuery();
        query.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region GET: /api/v1/{entities}/{code}

    /// <summary>
    /// Get {entity} detail by code
    /// </summary>
    [HttpGet("{code}")]
    [PermissionAuthorize(CoreFunction.{Entity}, CoreAction.View)]
    [ProducesResponseType(typeof(ApiResponse<Get{Entity}ByCodeQuery.Response>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<Get{Entity}ByCodeQuery.Response>>> GetByCode([FromRoute] string code, CancellationToken cancellationToken)
    {
        var query = new Get{Entity}ByCodeQuery { Code = code, HeaderInfo = HeaderInfo };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region POST: /api/v1/{entities}

    /// <summary>
    /// Create new {entity}
    /// </summary>
    [HttpPost]
    [PermissionAuthorize(CoreFunction.{Entity}, CoreAction.Create)]
    [ProducesResponseType(typeof(ApiResponse<Create{Entity}Command.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<Create{Entity}Command.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<Create{Entity}Command.Response>>> Create([FromBody] Create{Entity}Command command, CancellationToken cancellationToken)
    {
        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region PUT: /api/v1/{entities}/{code}

    /// <summary>
    /// Update existing {entity}
    /// </summary>
    [HttpPut("{code}")]
    [PermissionAuthorize(CoreFunction.{Entity}, CoreAction.Update)]
    [ProducesResponseType(typeof(ApiResponse<Update{Entity}Command.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<Update{Entity}Command.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<Update{Entity}Command.Response>>> Update([FromRoute] string code, [FromBody] Update{Entity}Command command, CancellationToken cancellationToken)
    {
        if (code != command.Code)
        {
            return BadRequest(ResponseHelper.Error<Update{Entity}Command.Response>(CoreResource.validation_invalidFormat));
        }

        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region DELETE: /api/v1/{entities}

    /// <summary>
    /// Delete {entities} by codes
    /// </summary>
    [HttpDelete]
    [PermissionAuthorize(CoreFunction.{Entity}, CoreAction.Delete)]
    [ProducesResponseType(typeof(ApiResponse<Delete{Entity}Command.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<Delete{Entity}Command.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<Delete{Entity}Command.Response>>> Delete([FromBody] Delete{Entity}Command command, CancellationToken cancellationToken)
    {
        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion
}
