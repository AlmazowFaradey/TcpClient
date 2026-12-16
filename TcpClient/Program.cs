using System.Net.Sockets;
using System.Text;

class Program
{
    static async Task Main()
    {
        const string Host = "192.168.88.153";
        const int Port = 8000;
        const string Path = "/index.html";

        string request =
            $"GET {Path} HTTP/1.1\r\n" +
            $"Host: {Host}:{Port}\r\n" +
            "Connection: close\r\n" +
            "\r\n";

        using (var client = new TcpClient())
        {
            await client.ConnectAsync(Host, Port);
            Console.WriteLine("Подключение установлено.");

            using (NetworkStream stream = client.GetStream())
            {
                byte[] bytes = Encoding.ASCII.GetBytes(request);
                await stream.WriteAsync(bytes, 0, bytes.Length);
                await stream.FlushAsync();
                Console.WriteLine("Запрос отправлен.\n");

                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string response = await reader.ReadToEndAsync();

                    if (string.IsNullOrEmpty(response))
                    {
                        Console.WriteLine("Ошибка: пустой ответ от сервера.");
                        return;
                    }

                    if (!response.StartsWith("HTTP/1.1 2", StringComparison.Ordinal))
                    {
                        Console.WriteLine("Ошибка: сервер вернул не 2xx. Ответ:");
                        Console.WriteLine(response);
                        return;
                    }

                    Console.WriteLine(response);
                    Console.WriteLine();

                    int sep = response.IndexOf("\r\n\r\n", StringComparison.Ordinal);
                    if (sep < 0)
                    {
                        Console.WriteLine("Ошибка: не найден разделитель \\r\\n\\r\\n.");
                        return;
                    }
                    string body = response.Substring(sep + 4);

                    string filePath = System.IO.Path.GetFullPath("index.html");
                    File.WriteAllText(filePath, body, new UTF8Encoding(false));

                    long size = new FileInfo(filePath).Length;
                    Console.WriteLine($"Страница сохранена: {filePath}");
                    Console.WriteLine($"Размер: {size} байт");
                }
            }
        }
    }
}