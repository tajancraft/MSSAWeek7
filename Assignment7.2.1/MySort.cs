using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7._2._1
{
    public class MySort
    {
        public int[] MyArr { get; set; }
        public MySort(int[] myArr)
        {
            MyArr = myArr;
        }
        public void SelctionSort(int[] myArr)
        {
            for (int i = 0; i < myArr.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < myArr.Length; j++)
                {
                    if (myArr[j] < myArr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                int temp = myArr[minIndex];
                myArr[minIndex] = myArr[i];
                myArr[i] = temp;
            }
        }

        public void MyMergeSort(int[] myArr, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;
                MyMergeSort(myArr, left, mid);
                MyMergeSort(myArr, mid + 1, right);
                Merge(myArr, left, mid, right);
            }
        }

        public void Merge(int[] myArr, int left, int mid, int right)
        {
            int[] temp = new int[right - left + 1];
            int i = left, j = mid + 1, k = 0;

            while (i <= mid && j <= right)
            {
                if (myArr[i] <= myArr[j])
                {
                    temp[k++] = myArr[i++];
                }
                else
                {
                    temp[k++] = myArr[j++];
                }
            }

            while (i <= mid)
            {
                temp[k++] = myArr[i++];
            }
            
            while (j <= right)
            {
                temp[k++] = myArr[j++];
            }

            for (i = left; i<= right; i++)
            {
                myArr[i] = temp[i - left];
            }
        }

        public void PrintArray(int[] myArr)
        {
            foreach (int element in myArr)
            {
                Console.Write($"{element} ");
            }
            Console.WriteLine();
        }
    }
}
