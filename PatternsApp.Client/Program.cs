using PatternsApp.Client.Demo;

namespace PatternsApp.Client;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        await CrudClientDemo.RunAsync();
        await FlexibleClientDemo.RunAsync();
        await ImageApiClientDemo.RunAsync();
    }
}
