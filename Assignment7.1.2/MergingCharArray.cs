using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7._1._2
{
    public class MergingCharArray
    {
        public string MergeWithCharArray(string word1, string word2)
        {
            char[] merged = new char[word1.Length + word2.Length];
            int i = 0, j = 0, k = 0;

            while (i < word1.Length || j < word2.Length)
            {
                if (i < word1.Length)
                {
                    merged[k] = word1[i];
                    k++; i++;
                }
                    
                if (j < word2.Length) 
                    merged[k++] = word2[j++];   // shorthand for above expression
            }

            return new string(merged);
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
