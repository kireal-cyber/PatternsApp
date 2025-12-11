using PatternsApp.Client.Models;

namespace PatternsApp.Client.Filters;

public class NameContainsFilter : IEntityFilter
{
    public string Substring { get; }

    public NameContainsFilter(string substring)
    {
        Substring = substring;
    }

    public bool IsMatch(SomeEntityDto entity)
        => entity.Name.Contains(Substring, StringComparison.OrdinalIgnoreCase);
}
