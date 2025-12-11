using System.Net.Http.Json;
using System.Text;
using PatternsApp.Client.Filters;
using PatternsApp.Client.Models;

namespace PatternsApp.Client.ApiClients;

public class FlexibleApiClient : IFlexibleApiClient
{
    private readonly HttpClient _http;

    public FlexibleApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IReadOnlyList<SomeEntityDto>> GetByFilterAsync(IEntityFilter filter)
    {
        
        var (nameContains, status) = ExtractSimpleFilter(filter);

        var urlBuilder = new StringBuilder("api/SomeEntities/filter");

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


        var fromApi = await response.Content.ReadFromJsonAsync<List<SomeEntityDto>>()
                      ?? new List<SomeEntityDto>();

    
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
