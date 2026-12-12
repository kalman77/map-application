using MapApp.Application.Contracts.MapObjects;
using MapApp.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MapApp.Api.Controllers;

/// <summary>Create, read and delete map objects (markers and symbols).</summary>
[ApiController]
[Route("api/objects")]
[Produces("application/json")]
public sealed class ObjectsController(IMapObjectService mapObjects) : ControllerBase
{
    /// <summary>Returns every saved object, oldest first.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MapObjectDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MapObjectDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await mapObjects.GetAllAsync(cancellationToken));

    /// <summary>Saves a list of objects in one request and returns them as stored, in the same order.</summary>
    /// <remarks>If any item is invalid, nothing is saved and the response lists errors per item (<c>items[i]</c>).</remarks>
    [HttpPost]
    [ProducesResponseType<IReadOnlyList<MapObjectDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<MapObjectDto>>> CreateMany(
        [FromBody] IReadOnlyList<CreateMapObjectRequest> requests,
        CancellationToken cancellationToken)
    {
        var created = await mapObjects.CreateManyAsync(requests, cancellationToken);
        return Created("/api/objects", created);
    }

    /// <summary>Deletes one object.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await mapObjects.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
