using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservationManagerApi.Dtos.Responses;
using ReservationManagerApi.Services.Interfaces;

namespace ReservationManagerApi.Controllers;

/// <summary>
/// 予約対象リソースの一覧（認証済みユーザー向け）
/// </summary>
[ApiController]
[Route("resources")]
[Authorize]
public class ResourcesController : ControllerBase
{
    private readonly IResourceService _resourceService;

    public ResourcesController(IResourceService resourceService)
    {
        _resourceService = resourceService;
    }

    /// <summary>有効なリソース一覧を取得</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ResourceResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ResourceResponse>>> GetResources()
    {
        var result = await _resourceService.GetActiveResourcesAsync();
        return Ok(result);
    }
}
