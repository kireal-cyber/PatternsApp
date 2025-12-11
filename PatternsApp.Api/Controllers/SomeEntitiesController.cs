using Microsoft.AspNetCore.Mvc;
using PatternsApp.Api.Models;
using PatternsApp.Api.Services;

namespace PatternsApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SomeEntitiesController : ControllerBase
{
    private readonly ISomeEntityService _service;

    public SomeEntitiesController(ISomeEntityService service)
    {
        _service = service;
    }

   
    [HttpPost("create")]
    public ActionResult<SomeEntity> Create([FromBody] SomeEntity entity)
    {
        var created = _service.Create(entity);
        return CreatedAtAction(nameof(GetOne), new { id = created.Id }, created);
    }

 
    [HttpPut("update/{id:int}")]
    public ActionResult<SomeEntity> Update(int id, [FromBody] SomeEntity entity)
    {
        entity.Id = id;
        var updated = _service.Update(entity);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

 
    [HttpGet("one/{id:int}")]
    public ActionResult<SomeEntity> GetOne(int id)
    {
        var entity = _service.GetOne(id);
        if (entity == null) return NotFound();
        return Ok(entity);
    }


    [HttpPost("many")]
    public ActionResult<IReadOnlyList<SomeEntity>> GetMany([FromBody] List<int> ids)
    {
        var result = _service.GetMany(ids);
        return Ok(result);
    }

 
    [HttpGet("filter")]
    public ActionResult<IReadOnlyList<SomeEntity>> GetByFilter(
        [FromQuery] string? nameContains,
        [FromQuery] EntityStatus? status)
    {
        var result = _service.GetByFilter(nameContains, status);
        return Ok(result);
    }

  
    [HttpDelete("delete/{id:int}")]
    public IActionResult Delete(int id)
    {
        var ok = _service.Delete(id);
        return ok ? NoContent() : NotFound();
    }


    [HttpPost("delete-many")]
    public ActionResult<int> DeleteMany([FromBody] List<int> ids)
    {
        var count = _service.DeleteMany(ids);
        return Ok(count);
    }

   
    [HttpGet("print/{id:int}")]
    public ActionResult<string> Print(int id)
    {
        var e = _service.GetOne(id);
        if (e == null) return NotFound();

        var s = $"Id={e.Id}, Name={e.Name}, Desc={e.Description}, Status={e.Status}";
        return Ok(s);
    }

    [HttpPost("print-many")]
    public ActionResult<IReadOnlyList<string>> PrintMany([FromBody] List<int> ids)
    {
        var entities = _service.GetMany(ids);
        var result = entities.Select(e =>
            $"Id={e.Id}, Name={e.Name}, Desc={e.Description}, Status={e.Status}")
            .ToList();

        return Ok(result);
    }


    [HttpPatch("status/{id:int}")]
    public IActionResult SetStatus(int id, [FromQuery] EntityStatus newStatus)
    {
        var ok = _service.SetStatus(id, newStatus);
        return ok ? NoContent() : NotFound();
    }


    [HttpPost("deactivate/{id:int}")]
    public IActionResult Deactivate(int id)
    {
        var ok = _service.Deactivate(id);
        return ok ? NoContent() : NotFound();
    }


    [HttpPost("activate/{id:int}")]
    public IActionResult Activate(int id)
    {
        var ok = _service.Activate(id);
        return ok ? NoContent() : NotFound();
    }
}
