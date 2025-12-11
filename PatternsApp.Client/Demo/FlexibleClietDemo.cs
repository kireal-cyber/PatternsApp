using PatternsApp.Client.ApiClients;
using PatternsApp.Client.Filters;
using PatternsApp.Client.Models;

namespace PatternsApp.Client.Demo;

public static class FlexibleClientDemo
{
    public static async Task RunAsync()
    {
        using var http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5197/")
        };

        var crud = new CrudApiClient(http);
        var flex = new FlexibleApiClient(http);

        Console.WriteLine("=== FLEXIBLE API CLIENT  ===");

     
        var e1 = await crud.CreateAsync("Car Alpha", "First car");
        var e2 = await crud.CreateAsync("Car Beta", "Second car");
        var e3 = await crud.CreateAsync("Truck Gamma", "Big truck");

        Console.WriteLine("Созданные сущности:");
        Console.WriteLine(e1);
        Console.WriteLine(e2);
        Console.WriteLine(e3);

        
        IEntityFilter filter = new AndFilter(
            new StatusFilter(EntityStatus.Active),
            new NameContainsFilter("Car")
        );

        Console.WriteLine();
        Console.WriteLine("Фильтр: Active AND Name contains 'Car'");

        var result = await flex.GetByFilterAsync(filter);

        Console.WriteLine("Результаты:");
        foreach (var e in result)
        {
            Console.WriteLine(e);
        }
    }
}
