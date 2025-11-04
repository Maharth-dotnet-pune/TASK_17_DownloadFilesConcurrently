using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace TASK_17_DownloadFilesConcurrently
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            List<string> fileUrls = new List<string>
            {
                "https://dummyimage.com/5000x5000/cccccc/000000&text=Placeholder1",
                "https://dummyimage.com/5000x5000/cccccc/000000&text=Placeholder2",
                "https://dummyimage.com/5000x5000/cccccc/000000&text=Placeholder3",
                "https://dummyimage.com/5000x5000/cccccc/000000&text=Placeholder4"
            };

            Console.WriteLine("Starting downloads...\n");

            Stopwatch stopwatch = Stopwatch.StartNew();

            using (HttpClient httpClient = new HttpClient())
            {
                List<Task> downloadTasks = new List<Task>();

                int count = 1;
                foreach (string url in fileUrls)
                {
                    int fileNumber = count++;
                    downloadTasks.Add(Task.Run(() => DownloadFileAsync(httpClient, url, $"File{fileNumber}")));
                }

                await Task.WhenAll(downloadTasks);

                stopwatch.Stop();

                Console.WriteLine($"\nAll downloads completed in {stopwatch.ElapsedMilliseconds} ms");
            }

           
        }

        static async Task DownloadFileAsync(HttpClient httpClient, string url, string fileName)
        {
            try
            {
                Console.WriteLine($"Downloading from: {url}");

                var data = await httpClient.GetByteArrayAsync(url);

                string fileExtension = Path.GetExtension(url);
                if (string.IsNullOrWhiteSpace(fileExtension))
                    fileExtension = ".dat";

                string filePath = Path.Combine(Directory.GetCurrentDirectory(), $"{fileName}{fileExtension}");
                Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? Directory.GetCurrentDirectory());

                using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
                {
                    await fs.WriteAsync(data, 0, data.Length); 
                    await fs.FlushAsync();

                    Console.WriteLine($"Saved {fileName}{fileExtension}");
                }
                   
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading from {url}: {ex.Message}");
            }
        }

    }
}
