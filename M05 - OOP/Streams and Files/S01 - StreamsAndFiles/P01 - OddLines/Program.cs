using System.IO;

namespace P01___OddLines
{
    public class Program
    {
        static void Main()
        {
            using (StreamReader reader = new StreamReader("text.txt"))
            {
                int lineNumber = 0;
                string line = reader.ReadLine();

                while (line != null)
                {
                    if (lineNumber % 2 == 1)
                    {
                        Console.WriteLine(line);
                    }

                    lineNumber++;
                    line = reader.ReadLine();
                }
            }
        }
    }
}