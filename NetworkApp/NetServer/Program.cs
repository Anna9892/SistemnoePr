using System.Net;
using System.Net.Sockets;
using System.Text.Json;

// Обычный список для хранения товаров
List<Product> productsList = new List<Product>();

// Запускаем сервер на порту 8888
TcpListener server = new TcpListener(IPAddress.Any, 8888);
server.Start();
Console.WriteLine("[СЕРВЕР] Запущен и ожидает данные...");

while (true)
{
    // Ждем подключения клиента
    using TcpClient client = await server.AcceptTcpClientAsync();
    using NetworkStream stream = client.GetStream();

    // Читаем объект напрямую из сети одной строчкой
    Product? product = await JsonSerializer.DeserializeAsync<Product>(stream);

    if (product != null)
    {
        productsList.Add(product);
        Console.WriteLine($"[СЕРВЕР] Получен: {product.Name} (ID: {product.Id}) | В списке: {productsList.Count}");
    }
}
