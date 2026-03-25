using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace lesson_2_DZ_Client
{
    public class ChatClient
    {
        private TcpClient client;
        private NetworkStream stream;

        public async Task Connect(string ip, int port, string login, string password)
        {
            client = new TcpClient();
            await client.ConnectAsync(ip, port);
            stream = client.GetStream();

            // авторизація
            string auth = $"{login}:{password}";
            byte[] authData = Encoding.UTF8.GetBytes(auth);
            await stream.WriteAsync(authData, 0, authData.Length);

            byte[] buffer = new byte[1024];
            int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);

            string response = Encoding.UTF8.GetString(buffer, 0, bytes);

            if (response != "OK")
            {
                throw new Exception("Auth failed");
            }
        }

        public async Task SendMessage(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            await stream.WriteAsync(data, 0, data.Length);
        }

        public async Task ReceiveMessages(Action<string> onMessage)
        {
            byte[] buffer = new byte[1024];

            while (true)
            {
                int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytes == 0) break;

                string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                onMessage?.Invoke(msg);
            }
        }

        public async Task SendFile(string path)
        {
            byte[] file = File.ReadAllBytes(path);

            string header = $"/file:{Path.GetFileName(path)}:{file.Length}";
            byte[] headerData = Encoding.UTF8.GetBytes(header);

            await stream.WriteAsync(headerData, 0, headerData.Length);
            await stream.WriteAsync(file, 0, file.Length);
        }

        public void Disconnect()
        {
            client.Close();
        }
    }
}
