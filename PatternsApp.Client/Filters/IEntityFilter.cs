using PatternsApp.Client.Models;

namespace PatternsApp.Client.Filters;

public interface IEntityFilter
{
    bool IsMatch(SomeEntityDto entity);
}
