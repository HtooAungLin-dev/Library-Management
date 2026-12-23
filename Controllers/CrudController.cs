using LibraryManagement.Dtos;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>Shared endpoints. Controllers only handle HTTP; the rules live in services.</summary>
[ApiController]
public abstract class CrudController<TRequest, TResponse>(ICrudService<TRequest, TResponse> service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TResponse>>> GetAll([FromQuery] PageQuery query, CancellationToken cancellationToken)
        => await service.GetAllAsync(query, cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TResponse>> GetById(int id, CancellationToken cancellationToken)
        => Ok(await service.GetAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<TResponse>> Create(TRequest request, CancellationToken cancellationToken)
    {
        var (id, item) = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TRequest request, CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
