using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7._1._2
{
    public class StringMerger
    {
        public string AlternatingMerger(string word1, string word2)
        {
            ArgumentNullException.ThrowIfNull(word1);
            ArgumentNullException.ThrowIfNull(word2);

            var strBlder = new StringBuilder(word1.Length + word2.Length);
            int maxLength = Math.Max(word1.Length, word2.Length);

            for (int i = 0; i < maxLength; i++)
            {
                if (i < word1.Length)
                {
                    strBlder.Append(word1[i]);
                }
                if (i < word2.Length)
                {
                    strBlder.Append(word2[i]);
                }
            }

            return strBlder.ToString();
        }

        public void DisplayResult(string mergedWord)
        {
            Console.Write("Merged : ");
            foreach (char c in mergedWord)
            {
                Console.Write($"{c} ");
            }
            Console.WriteLine();
        }
    }
}
