using PatternsApp.Api.Models;

namespace PatternsApp.Api.Services;

public interface ISomeEntityService
{
    SomeEntity Create(SomeEntity entity);
    SomeEntity? Update(SomeEntity entity);

    SomeEntity? GetOne(int id);
    IReadOnlyList<SomeEntity> GetMany(IEnumerable<int> ids);
    IReadOnlyList<SomeEntity> GetByFilter(string? nameContains, EntityStatus? status);

    bool Delete(int id);
    int DeleteMany(IEnumerable<int> ids);

    bool SetStatus(int id, EntityStatus newStatus);
    bool Activate(int id);
    bool Deactivate(int id);
}
