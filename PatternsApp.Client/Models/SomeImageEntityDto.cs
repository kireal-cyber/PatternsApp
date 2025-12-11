namespace PatternsApp.Client.Models;

public class SomeImageEntityDto : SomeEntityDto
{
    public string ImageUrl { get; set; } = "";

    public override string ToString()
        => base.ToString() + $", ImageUrl={ImageUrl}";
}
