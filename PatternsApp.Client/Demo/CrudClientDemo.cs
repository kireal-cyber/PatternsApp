using PatternsApp.Client.ApiClients;
using PatternsApp.Client.Models;

namespace PatternsApp.Client.Demo;

public static class CrudClientDemo
{
    public static async Task RunAsync()
    {
       
        using var http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5197/") 
        };

        ICrudApiClient client = new CrudApiClient(http);

        Console.WriteLine("=== CRUD API CLIENT  ===");

        var e1 = await client.CreateAsync("Car A", "First car");
        var e2 = await client.CreateAsync("Car B", "Second car");

        Console.WriteLine("После создания:");
        Console.WriteLine(e1);
        Console.WriteLine(e2);

        if (e1 == null || e2 == null)
        {
            Console.WriteLine("Создание не удалось, прерываем .");
            return;
        }

        
        Console.WriteLine();
        Console.WriteLine("Чтение e1 по Id:");
        var read = await client.GetAsync(e1.Id);
        Console.WriteLine(read);

        
        Console.WriteLine();
        Console.WriteLine("Обновление имени e1:");
        var updated = await client.UpdateNameAsync(e1.Id, "Car A (updated)");
        Console.WriteLine(updated);

        
        Console.WriteLine();
        Console.WriteLine("Удаление e2:");
        var deleted = await client.DeleteAsync(e2.Id);
        Console.WriteLine($"Delete result: {deleted}");

        Console.WriteLine("Попытка прочитать удалённый e2:");
        var readDeleted = await client.GetAsync(e2.Id);
        Console.WriteLine(readDeleted == null ? "Не найден " : readDeleted.ToString());
    }
}
