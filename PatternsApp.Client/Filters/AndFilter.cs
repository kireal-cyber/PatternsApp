using PatternsApp.Client.Models;

namespace PatternsApp.Client.Filters;

public class AndFilter : IEntityFilter
{
    public IEntityFilter Left { get; }
    public IEntityFilter Right { get; }

    public AndFilter(IEntityFilter left, IEntityFilter right)
    {
        Left = left;
        Right = right;
    }

    public bool IsMatch(SomeEntityDto entity)
        => Left.IsMatch(entity) && Right.IsMatch(entity);
}
