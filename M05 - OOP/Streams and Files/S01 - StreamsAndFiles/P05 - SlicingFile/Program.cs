using System;
using System.Collections.Generic;
using System.Linq;
using System.IO.Compression;
using System.IO;


namespace P06_ZippingSlicedFiles
{
    public class Program
    {
        static void Main()
        {
            string sourceFile = "text.txt";
            string destinationDirectory = "./";
            int parts = 5;

            Slice(sourceFile, destinationDirectory, parts);

            List<string> files = Directory.GetFiles(destinationDirectory)
                .Where(f => f.EndsWith(".gz"))
                .ToList();

            Assemble(files, destinationDirectory);
        }

        static void Slice(string sourceFile, string destinationDirectory, int parts)
        {
            using (FileStream reader = new FileStream(sourceFile, FileMode.Open))
            {
                long partSize = (long)Math.Ceiling((double)reader.Length / parts);

                byte[] buffer = new byte[4096];
                for (int i = 0; i < parts; i++)
                {
                    string partPath = $"{destinationDirectory}/Part-{i}.gz";
                    using (FileStream writer = new FileStream(partPath, FileMode.Create))
                    {
                        using (GZipStream zipStream = new GZipStream(writer, CompressionMode.Compress, false))
                        {
                            long currentPartBytes = 0;
                            while (currentPartBytes < partSize)
                            {
                                int bytesToRead = (int)Math.Min(buffer.Length, partSize - currentPartBytes);
                                int readBytes = reader.Read(buffer, 0, bytesToRead);
                                if (readBytes == 0)
                                {
                                    break;
                                }

                                zipStream.Write(buffer, 0, readBytes);
                                currentPartBytes += readBytes;
                            }
                        }
                    }
                }
            }
        }

        static void Assemble(List<string> files, string destinationDirectory)
        {
            using (FileStream writer = new FileStream($"{destinationDirectory}/assembled.txt", FileMode.Create))
            {
                foreach (string file in files)
                {
                    if (!file.EndsWith(".gz"))
                    {
                        continue;
                    }

                    using (FileStream reader = new FileStream(file, FileMode.Open))
                    {
                        using (GZipStream zipStream = new GZipStream(reader, CompressionMode.Decompress, false))
                        {
                            byte[] buffer = new byte[4096];

                            while (true)
                            {
                                int readBytes = zipStream.Read(buffer, 0, buffer.Length);
                                if (readBytes == 0)
                                {
                                    break;
                                }
                                writer.Write(buffer, 0, readBytes);
                            }
                        }
                    }
                }
            }
        }
    }
}
