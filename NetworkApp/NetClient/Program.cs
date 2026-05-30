using System.Net.Sockets;
using System.Text;
using System.Text.Json;

while (true)
{
    Console.Write("\nВведите ID, Имя, Цену (через Enter):\n");
    int id = int.Parse(Console.ReadLine() ?? "0");
    string name = Console.ReadLine() ?? "";
    double price = double.Parse(Console.ReadLine()?.Replace('.', ',') ?? "0");

    //Создание объекта
    var product = new Product { Id = id, Name = name, Price = price };

    // Асинхронное подключение
    using TcpClient client = new TcpClient();
    await client.ConnectAsync("127.0.0.1", 8888);
    using NetworkStream stream = client.GetStream();

   
    await JsonSerializer.SerializeAsync(stream, product);

    Console.WriteLine("[Отправлено!]");
    
}
