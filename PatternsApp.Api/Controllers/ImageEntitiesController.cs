using Microsoft.AspNetCore.Mvc;
using PatternsApp.Api.Models;
using PatternsApp.Api.Services;

namespace PatternsApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImageEntitiesController : ControllerBase
{
    private readonly IImageEntityService _imageService;

    public ImageEntitiesController(IImageEntityService imageService)
    {
        _imageService = imageService;
    }

    
    [HttpGet("{id:int}/image")]
    public ActionResult<string> GetImage(int id)
    {
        var url = _imageService.GetImage(id);
        if (url == null) return NotFound();
        return Ok(url);
    }

   
    [HttpPost("{id:int}/image")]
    public IActionResult SetImage(int id, [FromBody] string imageUrl)
    {
        var ok = _imageService.SetImage(id, imageUrl);
        return ok ? NoContent() : NotFound();
    }

  
    [HttpGet("filter")]
    public ActionResult<IReadOnlyList<SomeImageEntity>> GetEntitiesByFilter(
        [FromQuery] string? nameContains,
        [FromQuery] EntityStatus? status)
    {
        var result = _imageService.GetEntitiesByFilter(nameContains, status);
        return Ok(result);
    }
}
