using PatternsApp.Client.Models;

namespace PatternsApp.Client.ApiClients;

public interface ICrudApiClient
{
    Task<SomeEntityDto?> CreateAsync(string name, string description);
    Task<SomeEntityDto?> GetAsync(int id);
    Task<SomeEntityDto?> UpdateNameAsync(int id, string newName);
    Task<bool> DeleteAsync(int id);
}
