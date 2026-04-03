using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Async_SystemProgramming;

internal class WorkWithApi
{
    private static readonly string URL = "https://dummyjson.com/products"; //використала це посилання бо те що в завданні в мене не працює

    public static async Task Run()
    {
        while (true)
        {
            Console.WriteLine("0 - Вихід ");
            Console.WriteLine("1 - Показати весь список продуктів ");
            Console.WriteLine("2 - Показати продукт по id ");
            Console.Write("Введіть число: ");
            int choise = int.Parse(Console.ReadLine());
            switch (choise)
            {
                case 0:
                    return;
                case 1:
                    {
                        await ShowLoad();
                        var data = await WorkWithApi.GetProduct(URL);
                        if (data != null)
                        {
                            foreach (var item in data.products)
                            {
                                Console.WriteLine(item);
                            }

                        }
                        else
                        {
                            Console.WriteLine("Продуктів нема");
                        }
                    }
                    break;
                case 2:
                    {
                        Console.Write("Введіть id продукту: ");
                        int id = int.Parse(Console.ReadLine());
                        await ShowLoad();
                        var product = WorkWithApi.GetProductById(id, URL);
                        Console.WriteLine(product.Result);
                    }
                    break;
            }
        }

    }
    static async Task<ProductsList> GetProduct(string url)
    {

        using (HttpClient client = new HttpClient())
        {
            try
            {
                var response = await client.GetStringAsync(url);
                var obj = JsonSerializer.Deserialize<ProductsList>(response);
                if (obj != null)
                {
                    return obj;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return null;

        }

    }
    static async Task<Product> GetProductById(int id, string url)
    {
        var products = await GetProduct(url);
        if (products == null)
        {
            Console.WriteLine("Помилка завантаження");
            return null;
        }
        var product = products.products.FirstOrDefault(p => p.id == id);
        if (product == null)
        {
            Console.WriteLine("Такого товару не існує");
            return null;
        }
        return product;
    }

    static async Task ShowLoad()
    {
        for (int i = 0; i < 20; i++)
        {
            Console.Write("*");
            Thread.Sleep(200);
        }
        Console.WriteLine();
    }

}
