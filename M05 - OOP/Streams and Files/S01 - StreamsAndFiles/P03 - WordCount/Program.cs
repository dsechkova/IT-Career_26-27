using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;

namespace P03_WordCount
{
    public class Program
    {
        static void Main()
        {
            Dictionary<string, int> wordCounts = new Dictionary<string, int>();

            using (StreamReader reader = new StreamReader("words.txt"))
            {
                string word = reader.ReadLine();
                while (word != null)
                {
                    word = word.ToLower();
                    if (!wordCounts.ContainsKey(word))
                    {
                        wordCounts.Add(word, 0);

                    }
                    word = reader.ReadLine();
                }
            }

            using (StreamReader reader = new StreamReader("text.txt"))
            {
                string[] words = reader.ReadToEnd()
                    .ToLower()
                    .Split(new char[] { ' ', '-', ',', '.', '!', '?', '\r', '\n', '…' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string word in words)
                {
                    if (wordCounts.ContainsKey(word))
                    {
                        wordCounts[word]++;
                    }
                }

            }

            using (StreamWriter writer = new StreamWriter("result.txt"))
            {
                foreach (var kvp in wordCounts.OrderByDescending(x => x.Value))
                {
                    writer.WriteLine($"{kvp.Key} - {kvp.Value}");
                }
            }
        }
    }
}
