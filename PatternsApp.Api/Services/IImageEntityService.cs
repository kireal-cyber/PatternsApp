using PatternsApp.Api.Models;

namespace PatternsApp.Api.Services;

public interface IImageEntityService
{
    string? GetImage(int id);
    bool SetImage(int id, string imageUrl);
    IReadOnlyList<SomeImageEntity> GetEntitiesByFilter(string? nameContains, EntityStatus? status);
}
