using System.Net.Http.Json;
using PatternsApp.Client.Models;

namespace PatternsApp.Client.ApiClients;


public class CrudApiClient : ICrudApiClient
{
    private readonly HttpClient _http;

    public CrudApiClient(HttpClient http)
    {
        _http = http;
    }


    public async Task<SomeEntityDto?> CreateAsync(string name, string description)
    {
        var newEntity = new SomeEntityDto
        {
            Name = name,
            Description = description,
            Status = EntityStatus.Active
        };
        
        var relativeUrl = "api/SomeEntities/create";
        Console.WriteLine($"[CrudApiClient] POST {new Uri(_http.BaseAddress!, relativeUrl)}");
        
        var response = await _http.PostAsJsonAsync("api/SomeEntities/create", newEntity);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"[CrudApiClient] CreateAsync failed: {response.StatusCode}");
            return null;
        }

        var created = await response.Content.ReadFromJsonAsync<SomeEntityDto>();
        return created;
    }

    public async Task<SomeEntityDto?> GetAsync(int id)
    {
        var response = await _http.GetAsync($"api/SomeEntities/one/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine($"[CrudApiClient] GetAsync: entity {id} not found.");
            return null;
        }

        response.EnsureSuccessStatusCode();

        var entity = await response.Content.ReadFromJsonAsync<SomeEntityDto>();
        return entity;
    }

    public async Task<SomeEntityDto?> UpdateNameAsync(int id, string newName)
    {
        
        var existing = await GetAsync(id);
        if (existing == null) return null;

        existing.Name = newName;

        var response = await _http.PutAsJsonAsync($"api/SomeEntities/update/{id}", existing);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"[CrudApiClient] UpdateNameAsync failed: {response.StatusCode}");
            return null;
        }

        var updated = await response.Content.ReadFromJsonAsync<SomeEntityDto>();
        return updated;
    }


    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/SomeEntities/delete/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine($"[CrudApiClient] DeleteAsync: entity {id} not found.");
            return false;
        }

        return response.IsSuccessStatusCode;
    }
}
