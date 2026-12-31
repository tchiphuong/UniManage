using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using UniManage.Shared.Application.Modules.SySystem.Queries;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Services;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.WebApi.Controllers.System;

/// <summary>
/// System-level utility endpoints (localized resources and navigation tree)
/// </summary>
[Route("api/v1/system")]
[ApiController]
public class SySystemController : BaseController
{
    #region Properties

    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of SySystemController
    /// </summary>
    public SySystemController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #endregion

    #region GET: /api/v1/system/i18n

    /// <summary>
    /// Returns localized i18n messages from sy_resources with ETag support for client auto-sync.
    /// Responds with 304 Not Modified when client If-None-Match matches the current version.
    /// </summary>
    [HttpGet("i18n")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<Dictionary<string, string?>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status304NotModified)]
    public Task<ActionResult<ApiResponse<Dictionary<string, string?>>>> GetI18n([FromQuery] string? lang = null)
    {
        if (!string.IsNullOrWhiteSpace(lang))
        {
            var culture = CultureInfo.GetCultureInfo(lang);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }

        var resourceManager = new ResourceManager();
        var resources = resourceManager.GetResources()
            .OrderBy(kv => kv.Key, StringComparer.Ordinal)
            .ToDictionary(kv => kv.Key, kv => kv.Value);

        var payloadBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(resources));
        var hashHex = Convert.ToHexString(SHA256.HashData(payloadBytes))[..16].ToLowerInvariant();
        var etag = $"\"{hashHex}\"";

        Response.Headers.ETag = etag;
        Response.Headers.CacheControl = "public, max-age=300";

        if (Request.Headers.IfNoneMatch.Any(v => string.Equals(v, etag, StringComparison.Ordinal)))
        {
            return Task.FromResult<ActionResult<ApiResponse<Dictionary<string, string?>>>>(StatusCode(StatusCodes.Status304NotModified));
        }

        var response = ResponseHelper.Success(resources, CoreResource.common_success);
        return Task.FromResult(ToActionResult(response));
    }

    #endregion

    #region GET: /api/v1/system/navbars

    /// <summary>
    /// Get user navbar tree
    /// </summary>
    [HttpGet("navbars")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<List<GetNavbarTreeQuery.ModuleNode>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<GetNavbarTreeQuery.ModuleNode>>>> GetNavbar([FromQuery] GetNavbarTreeQuery query, CancellationToken cancellationToken)
    {
        query ??= new GetNavbarTreeQuery();
        query.HeaderInfo = HeaderInfo;
        var result = await _mediator.Send(query, cancellationToken);
        return ToActionResult(result);
    }

    #endregion
}
