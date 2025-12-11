using PatternsApp.Client.ApiClients;
using PatternsApp.Client.Filters;
using PatternsApp.Client.Models;

namespace PatternsApp.Client.Demo;

public static class ImageApiClientDemo
{
    public static async Task RunAsync()
    {
        using var http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5197/") 
        };

        var crud = new CrudApiClient(http);
        var imageClient = new ImageApiClient(http);

        Console.WriteLine("=== IMAGE API CLIENT   ===");

        
        var e1 = await crud.CreateAsync("Car X", "Fast car");
        var e2 = await crud.CreateAsync("Truck Y", "Heavy truck");
        var e3 = await crud.CreateAsync("Car Z", "Electric car");

        Console.WriteLine("Созданные сущности:");
        Console.WriteLine(e1);
        Console.WriteLine(e2);
        Console.WriteLine(e3);

        if (e1 == null || e2 == null || e3 == null)
        {
            Console.WriteLine("Создание не удалось, прерываем демо.");
            return;
        }

        
        Console.WriteLine();
        Console.WriteLine("Назначаем картинки e1 и e2...");
        await imageClient.SetImageAsync(e1.Id, "https://site.com/carX.png");
        await imageClient.SetImageAsync(e2.Id, "https://site.com/truckY.png");
      

  
        Console.WriteLine();
        Console.WriteLine("Картинки по Id:");
        Console.WriteLine($"Image for {e1.Id}: {await imageClient.GetImageAsync(e1.Id)}");
        Console.WriteLine($"Image for {e2.Id}: {await imageClient.GetImageAsync(e2.Id)}");
        Console.WriteLine($"Image for {e3.Id}: {await imageClient.GetImageAsync(e3.Id)}"); 

        
        IEntityFilter filter = new NameContainsFilter("Car");

        Console.WriteLine();
        Console.WriteLine("Entities with images by filter (Name contains 'Car'):");
        var imageEntities = await imageClient.GetByFilterAsync(filter);

        foreach (var x in imageEntities)
        {
            Console.WriteLine(x); 
        }
    }
}
