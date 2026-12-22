/* You are a student who has recently taken an exam with your classmates. 
 * However, the professor has not yet provided the students with a sorted list of exam scores. 
 * To make things easier, you write a program to sort exam scores in ascending order 
 * using the selection sort algorithm. 
 * This way, you can obtain the sorted list of scores 
 * and see how you performed compared to your classmates. 
 * Also, you choose selection sort since that is an easy way of implementation.*/

// 1.Find the smallest element in an array and replace it with the first element.
// 2.Find the smallest element in the unsorted part of an array and
// replace it with the second element.
// 3.Repeat this process until the array is sorted at the end.

// After every iteration, the sorted subarray size increases by one,
// and the unsorted subarray size decreases by one

int[] myArr = {98,55,66,69,58,88,77,76,0,25,15};
SelctionSort(myArr);
PrintArray(myArr);

void SelctionSort(int[] myArr)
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
void PrintArray(int[] myArr)
{
    Console.WriteLine($"sorted : {string.Join(" ", myArr)}");
}