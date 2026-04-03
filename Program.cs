using System.Text.Json;
using System.Text;
namespace Async_SystemProgramming;

class ProductsList
{
    public List<Product> products { get; set; }
}

class Product
{
    public int id { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public decimal price { get; set; }
    public decimal? rating { get; set; }
    public override string ToString()
    {
        return $"-------------------------------------------------------\n{id} - {title} \nDescription: {description} \nPrice: {price} \nRating: {rating}\n-------------------------------------------------------\n";
    }
}

internal class Program
{

  
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        await WorkWithApi.Run();
    }
}
