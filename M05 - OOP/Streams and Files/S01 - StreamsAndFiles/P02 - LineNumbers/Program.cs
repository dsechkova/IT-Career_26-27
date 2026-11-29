using System;
using System.IO;
namespace P02___LineNumbers
{
    public class Program
    {
        static void Main()
        {
            using (StreamReader reader = new StreamReader("text.txt"))
            {
                using (StreamWriter writer = new StreamWriter("output.txt"))
                {
                    int lineNumber = 1;
                    string line = reader.ReadLine();

                    while (line != null)
                    {
                        writer.WriteLine($"Line {lineNumber}: {line}");
                        line = reader.ReadLine();
                        lineNumber++;
                    }

                }
            }
        }
    }
}
