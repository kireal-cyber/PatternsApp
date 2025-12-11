using System.Net.Http.Json;
using System.Text;
using PatternsApp.Client.Filters;
using PatternsApp.Client.Models;

namespace PatternsApp.Client.ApiClients;


public class ImageApiClient : IImageApiClient
{
    private readonly HttpClient _http;

    public ImageApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<string?> GetImageAsync(int id)
    {
        var response = await _http.GetAsync($"api/ImageEntities/{id}/image");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var url = await response.Content.ReadAsStringAsync();

        url = url.Trim();
        if (url.StartsWith("\"") && url.EndsWith("\"") && url.Length >= 2)
        {
            url = url[1..^1];
        }

        return url;
    }

    public async Task<bool> SetImageAsync(int id, string imageUrl)
    {
    
        var response = await _http.PostAsJsonAsync($"api/ImageEntities/{id}/image", imageUrl);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
          
            return false;
        }

        return response.IsSuccessStatusCode;
    }


    public async Task<IReadOnlyList<SomeImageEntityDto>> GetByFilterAsync(IEntityFilter filter)
    {
        var (nameContains, status) = ExtractSimpleFilter(filter);

        
        var urlBuilder = new StringBuilder("api/ImageEntities/filter");

        var hasQuery = false;
        if (!string.IsNullOrWhiteSpace(nameContains))
        {
            urlBuilder.Append(hasQuery ? '&' : '?');
            urlBuilder.Append("nameContains=");
            urlBuilder.Append(Uri.EscapeDataString(nameContains));
            hasQuery = true;
        }

        if (status.HasValue)
        {
            urlBuilder.Append(hasQuery ? '&' : '?');
            urlBuilder.Append("status=");
            urlBuilder.Append(Uri.EscapeDataString(status.Value.ToString()));
            hasQuery = true;
        }

        var url = urlBuilder.ToString();

        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        
        var fromApi = await response.Content.ReadFromJsonAsync<List<SomeImageEntityDto>>()
                      ?? new List<SomeImageEntityDto>();

        
        var result = fromApi.Where(e => filter.IsMatch(e)).ToList();

        return result;
    }


    private (string? nameContains, EntityStatus? status) ExtractSimpleFilter(IEntityFilter filter)
    {
        string? nameContains = null;
        EntityStatus? status = null;

        void Traverse(IEntityFilter f)
        {
            switch (f)
            {
                case NameContainsFilter n:
                    nameContains ??= n.Substring;
                    break;

                case StatusFilter s:
                    status ??= s.Status;
                    break;

                case AndFilter and:
                    Traverse(and.Left);
                    Traverse(and.Right);
                    break;
                
            }
        }

        Traverse(filter);
        return (nameContains, status);
    }
}
