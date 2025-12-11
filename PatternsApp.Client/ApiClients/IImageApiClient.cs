using PatternsApp.Client.Filters;
using PatternsApp.Client.Models;

namespace PatternsApp.Client.ApiClients;


public interface IImageApiClient
{
 
    Task<string?> GetImageAsync(int id);
    Task<bool> SetImageAsync(int id, string imageUrl);
    Task<IReadOnlyList<SomeImageEntityDto>> GetByFilterAsync(IEntityFilter filter);
}
