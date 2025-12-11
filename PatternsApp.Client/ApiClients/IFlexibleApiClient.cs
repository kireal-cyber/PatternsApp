using PatternsApp.Client.Filters;
using PatternsApp.Client.Models;

namespace PatternsApp.Client.ApiClients;

public interface IFlexibleApiClient
{
    Task<IReadOnlyList<SomeEntityDto>> GetByFilterAsync(IEntityFilter filter);
}
