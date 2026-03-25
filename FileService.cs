using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace lesson_2_DZ_Client
{
    internal class FileService
    {
        public async Task SendFile(string path, NetworkStream stream)
        {
            byte[] file = File.ReadAllBytes(path);

            string header = $"/file:{Path.GetFileName(path)}:{file.Length}";
            await stream.WriteAsync(Encoding.UTF8.GetBytes(header));

            await stream.WriteAsync(file);
        }
    }
}
