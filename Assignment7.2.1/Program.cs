/*
Implement merge sort on an unsorted array of numbers. 
Take the array input from user.
*/

using Assignment7._2._1;

MyArray myArray = new MyArray();
int[] myArr = myArray.CreateNumberArray();

MySort mySort = new MySort(myArr);
mySort.MyMergeSort(myArr, 0, myArr.Length - 1);
mySort.PrintArray(myArr);