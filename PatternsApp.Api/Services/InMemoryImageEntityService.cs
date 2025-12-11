using PatternsApp.Api.Models;

namespace PatternsApp.Api.Services;

public class InMemoryImageEntityService : IImageEntityService
{
    private readonly ISomeEntityService _someEntityService;

    
    private readonly Dictionary<int, string> _imageStore = new();

    public InMemoryImageEntityService(ISomeEntityService someEntityService)
    {
        _someEntityService = someEntityService;
    }

    public string? GetImage(int id)
    {
        var entity = _someEntityService.GetOne(id);
        if (entity == null) return null;

        return _imageStore.TryGetValue(id, out var url) ? url : null;
    }

    public bool SetImage(int id, string imageUrl)
    {
        var entity = _someEntityService.GetOne(id);
        if (entity == null) return false;

        _imageStore[id] = imageUrl;
        return true;
    }

    public IReadOnlyList<SomeImageEntity> GetEntitiesByFilter(string? nameContains, EntityStatus? status)
    {
        var baseEntities = _someEntityService.GetByFilter(nameContains, status);

        var result = new List<SomeImageEntity>();
        foreach (var e in baseEntities)
        {
            _imageStore.TryGetValue(e.Id, out var url);

            result.Add(new SomeImageEntity
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Status = e.Status,
                ImageUrl = url ?? ""
            });
        }

        return result;
    }
}
