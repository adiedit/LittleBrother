using System.Net.Sockets;
using System.Reflection;

namespace Network
{
    public class NetworkLibrary
    {
        public static async Task DownloadAsync(NetworkStream stream, string saveDirectory, string fileName, int fileSize)
        {
            Directory.CreateDirectory(saveDirectory);
            var savePath = Path.Combine(saveDirectory, fileName);

            using var file = File.Create(savePath);

            var buffer = new byte[81920];
            int bytesRead;
            int totalRead = 0;

            while (totalRead < fileSize &&
                  (bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                await file.WriteAsync(buffer, 0, bytesRead);
                totalRead += bytesRead;
                Console.WriteLine($"Progress: {totalRead}/{fileSize}");
            }

            Console.WriteLine($"File saved: {savePath}");
        }
    }
}
