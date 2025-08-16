using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_21
{
    internal class Program
    {
        public string RemoveExtraSpaces(string text)
        {
            while (text.Contains("  "))
            {
                text = text.Replace("  ", " ");
            }
            return text;
        }
        public string ToTitleCase(string text)
        {
            string[] words = text.ToLower().Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
                }
            }
            return string.Join(" ", words);
        }
    }
    internal class prog
    {
        static bool IsStopWord(string word, string[] stopwords)
        {
            foreach (string s in stopwords)
            {
                if (word == s) return true;
            }
            return false;
        }

        static void Main()
        {
            Console.WriteLine("Enter your text (end with empty line):");

            string allText = "";
            string line;
            while (true)
            {
                line = Console.ReadLine();
                if (string.IsNullOrEmpty(line)) break;
                allText += line + " ";
            }

            TextCleaner cleaner = new TextCleaner();
            allText = cleaner.RemoveExtraSpaces(allText);
            allText = cleaner.TrimText(allText);
            allText = cleaner.ToTitleCase(allText);

            Console.WriteLine("\nCleaned Text ");
            Console.WriteLine(allText);

            string[] words = allText
                .ToLower()
                .Split(new char[] { ' ', '.', '!', '?', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("\nWord Count: " + words.Length);

            int sentenceCount = 0;
            foreach (char c in allText)
            {
                if (c == '.' || c == '!' || c == '?')
                    sentenceCount++;
            }
            Console.WriteLine("Sentence Count: " + sentenceCount);

            string[] stopwords = { "the", "is", "a", "an", "and", "of", "to", "it" };
            var wordCounts = new Dictionary<string, int>();

            foreach (string w in words)
            {
                if (!IsStopWord(w, stopwords))
                {
                    if (wordCounts.ContainsKey(w))
                        wordCounts[w]++;
                    else
                        wordCounts[w] = 1;
                }
            }
            string[] wordArray = new string[wordCounts.Count];
            int[] countArray = new int[wordCounts.Count];
            int index = 0;

            foreach (var pair in wordCounts)
            {
                wordArray[index] = pair.Key;
                countArray[index] = pair.Value;
                index++;
            }

            for (int i = 0; i < countArray.Length - 1; i++)
            {
                for (int j = 0; j < countArray.Length - i - 1; j++)
                {
                    if (countArray[j] < countArray[j + 1])
                    {
                        int tempCount = countArray[j];
                        countArray[j] = countArray[j + 1];
                        countArray[j + 1] = tempCount;

                        string tempWord = wordArray[j];
                        wordArray[j] = wordArray[j + 1];
                        wordArray[j + 1] = tempWord;
                    }
                }
            }
           Console.WriteLine("\nTop 5 Words:");
            for (int i = 0; i < 5 && i < wordArray.Length; i++)
            {
                Console.WriteLine(wordArray[i] + " - " + countArray[i]);
            }
        }
    }
}
