namespace PatternsApp.Client.Models;


public class SomeEntityDto
{
    public int Id { get; set; }              
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public EntityStatus Status { get; set; } = EntityStatus.Active;

    public override string ToString()
        => $"Id={Id}, Name={Name}, Desc={Description}, Status={Status}";
}
