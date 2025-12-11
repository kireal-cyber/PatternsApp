using PatternsApp.Api.Models;

namespace PatternsApp.Api.Services;


public class InMemorySomeEntityService : ISomeEntityService
{
    private readonly List<SomeEntity> _storage = new();
    private int _nextId = 1;

    public SomeEntity Create(SomeEntity entity)
    {
        entity.Id = _nextId++;
        _storage.Add(entity);
        return entity;
    }

    public SomeEntity? Update(SomeEntity entity)
    {
        var existing = _storage.FirstOrDefault(e => e.Id == entity.Id);
        if (existing == null) return null;

        existing.Name = entity.Name;
        existing.Description = entity.Description;
        existing.Status = entity.Status;

        return existing;
    }

    public SomeEntity? GetOne(int id)
        => _storage.FirstOrDefault(e => e.Id == id && e.Status != EntityStatus.Deleted);

    public IReadOnlyList<SomeEntity> GetMany(IEnumerable<int> ids)
    {
        var idSet = ids.ToHashSet();
        return _storage
            .Where(e => idSet.Contains(e.Id) && e.Status != EntityStatus.Deleted)
            .ToList();
    }

    public IReadOnlyList<SomeEntity> GetByFilter(string? nameContains, EntityStatus? status)
    {
        var query = _storage
            .Where(e => e.Status != EntityStatus.Deleted)
            .AsEnumerable();

        if (!string.IsNullOrWhiteSpace(nameContains))
        {
            query = query.Where(e => e.Name.Contains(nameContains, StringComparison.OrdinalIgnoreCase));
        }

        if (status.HasValue)
        {
            query = query.Where(e => e.Status == status.Value);
        }

        return query.ToList();
    }

    public bool Delete(int id)
    {
        var entity = _storage.FirstOrDefault(e => e.Id == id);
        if (entity == null) return false;
        entity.Status = EntityStatus.Deleted;
        return true;
    }

    public int DeleteMany(IEnumerable<int> ids)
    {
        int count = 0;
        foreach (var id in ids)
        {
            if (Delete(id)) count++;
        }
        return count;
    }

    public bool SetStatus(int id, EntityStatus newStatus)
    {
        var entity = _storage.FirstOrDefault(e => e.Id == id);
        if (entity == null) return false;
        entity.Status = newStatus;
        return true;
    }

    public bool Activate(int id) => SetStatus(id, EntityStatus.Active);
    public bool Deactivate(int id) => SetStatus(id, EntityStatus.Inactive);
}
