using PatternsApp.Client.Models;

namespace PatternsApp.Client.Filters;


public class StatusFilter : IEntityFilter
{
    public EntityStatus Status { get; }

    public StatusFilter(EntityStatus status)
    {
        Status = status;
    }

    public bool IsMatch(SomeEntityDto entity)
        => entity.Status == Status;
}
