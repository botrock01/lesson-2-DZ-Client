using System.IO;
using System.Net.Sockets;
using System.Text;

namespace lesson_2_DZ_Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();

            Console.Write("Password: ");
            string pass = Console.ReadLine();

            using TcpClient client = new TcpClient("localhost", 12345);
            using NetworkStream stream = client.GetStream();

            await stream.WriteAsync(Encoding.UTF8.GetBytes($"{login}:{pass}"));

            byte[] buffer = new byte[1024];
            int bytes = await stream.ReadAsync(buffer);

            if (Encoding.UTF8.GetString(buffer, 0, bytes) != "OK")
            {
                Console.WriteLine("Auth failed");
                return;
            }
        }
    }
}
