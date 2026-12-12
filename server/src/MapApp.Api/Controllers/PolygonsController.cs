using MapApp.Application.Contracts.Polygons;
using MapApp.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MapApp.Api.Controllers;

/// <summary>Create, read and delete polygons.</summary>
[ApiController]
[Route("api/polygons")]
[Produces("application/json")]
public sealed class PolygonsController(IPolygonService polygons) : ControllerBase
{
    /// <summary>Returns every saved polygon, oldest first.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PolygonDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PolygonDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await polygons.GetAllAsync(cancellationToken));

    /// <summary>Saves a new polygon and returns it as stored.</summary>
    /// <remarks>The ring may be open or closed; the response always has a closed ring and a centroid.</remarks>
    [HttpPost]
    [ProducesResponseType<PolygonDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PolygonDto>> Create(
        [FromBody] CreatePolygonRequest request,
        CancellationToken cancellationToken)
    {
        var created = await polygons.CreateAsync(request, cancellationToken);
        return Created($"/api/polygons/{created.Id}", created);
    }

    /// <summary>Deletes one polygon.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await polygons.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();

    /// <summary>Deletes every polygon.</summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAll(CancellationToken cancellationToken)
    {
        await polygons.DeleteAllAsync(cancellationToken);
        return NoContent();
    }
}
