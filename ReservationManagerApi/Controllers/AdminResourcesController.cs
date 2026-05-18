using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Dtos.Responses;
using ReservationManagerApi.Services.Interfaces;

namespace ReservationManagerApi.Controllers;

/// <summary>
/// リソース管理 API（Admin のみ）
/// </summary>
[ApiController]
[Route("admin/resources")]
[Authorize(Roles = "Admin")]
public class AdminResourcesController : ControllerBase
{
    private readonly IResourceService _resourceService;

    public AdminResourcesController(IResourceService resourceService)
    {
        _resourceService = resourceService;
    }

    /// <summary>リソースを新規作成</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ResourceResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ResourceResponse>> Create([FromBody] CreateResourceRequest request)
    {
        var result = await _resourceService.CreateAsync(request);
        return Created($"/admin/resources/{result.Id}", result);
    }

    /// <summary>リソースを更新</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ResourceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResourceResponse>> Update(Guid id, [FromBody] UpdateResourceRequest request)
    {
        var result = await _resourceService.UpdateAsync(id, request);
        return Ok(result);
    }

    /// <summary>リソースを削除</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _resourceService.DeleteAsync(id);
        return NoContent();
    }
}
