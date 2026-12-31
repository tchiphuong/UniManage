using MediatR;
using Microsoft.AspNetCore.Mvc;
using UniManage.Shared.Application.Modules.HrEmployee.Commands;
using UniManage.Shared.Application.Modules.HrEmployee.Queries;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;
using UniManage.WebApi.Authorization;

namespace UniManage.WebApi.Controllers.HumanResource;

/// <summary>
/// Controller for managing employees.
/// </summary>
[ApiController]
[Route("api/v1/employees")]
public class HrEmployeesController : BaseController
{
    #region Properties

    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of <see cref="HrEmployeesController"/>.
    /// </summary>
    public HrEmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #endregion

    #region GET: /api/v1/employees

    /// <summary>
    /// Gets a paginated list of employees.
    /// </summary>
    [HttpGet]
    [PermissionAuthorize(CoreFunction.HrEmployee, CoreAction.View)]
    [ProducesResponseType(typeof(PagedResponse<GetEmployeeListQuery.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PagedResponse<GetEmployeeListQuery.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<GetEmployeeListQuery.Response>>> GetList([FromQuery] GetEmployeeListQuery query, CancellationToken cancellationToken)
    {
        query ??= new GetEmployeeListQuery();
        query.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region GET: /api/v1/employees/{id}

    /// <summary>
    /// Gets employee details by identifier.
    /// </summary>
    [HttpGet("{id}")]
    [PermissionAuthorize(CoreFunction.HrEmployee, CoreAction.View)]
    [ProducesResponseType(typeof(ApiResponse<GetEmployeeByIdQuery.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<GetEmployeeByIdQuery.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<GetEmployeeByIdQuery.Response>>> GetById([FromRoute] long id, CancellationToken cancellationToken)
    {
        var query = new GetEmployeeByIdQuery { Id = id, HeaderInfo = HeaderInfo };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region POST: /api/v1/employees

    /// <summary>
    /// Creates a new employee.
    /// </summary>
    [HttpPost]
    [PermissionAuthorize(CoreFunction.HrEmployee, CoreAction.Create)]
    [ProducesResponseType(typeof(ApiResponse<CreateEmployeeCommand.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CreateEmployeeCommand.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CreateEmployeeCommand.Response>>> Create([FromBody] CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region PUT: /api/v1/employees/{id}

    /// <summary>
    /// Updates an existing employee's information.
    /// </summary>
    [HttpPut("{id}")]
    [PermissionAuthorize(CoreFunction.HrEmployee, CoreAction.Update)]
    [ProducesResponseType(typeof(ApiResponse<UpdateEmployeeCommand.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<UpdateEmployeeCommand.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<UpdateEmployeeCommand.Response>>> Update([FromRoute] long id, [FromBody] UpdateEmployeeCommand command, CancellationToken cancellationToken)
    {
        if (command.Id != 0 && id != command.Id)
        {
            return BadRequest(ResponseHelper.Error<UpdateEmployeeCommand.Response>(CoreResource.validation_invalidFormat));
        }

        command.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region DELETE: /api/v1/employees

    /// <summary>
    /// Deletes an employee by identifier.
    /// </summary>
    [HttpDelete]
    [PermissionAuthorize(CoreFunction.HrEmployee, CoreAction.Delete)]
    [ProducesResponseType(typeof(ApiResponse<DeleteEmployeeCommand.Response>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DeleteEmployeeCommand.Response>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<DeleteEmployeeCommand.Response>>> Delete([FromBody] List<long> ids, CancellationToken cancellationToken)
    {
        var command = new DeleteEmployeeCommand { Id = ids.FirstOrDefault(), HeaderInfo = HeaderInfo };
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    #endregion
}
