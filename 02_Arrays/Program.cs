//main

#region One Demention Array
//int[] = Array;

/*
int[] arr = new int[5];
arr[0] = 0;
arr[1] = 1;
arr[2] = 2;
arr[3] = 3;
arr[4] = 4;
Console.WriteLine(arr[0]);
Console.WriteLine(arr[1]);
Console.WriteLine(arr[2]);
Console.WriteLine(arr[3]);
Console.WriteLine(arr[4]);

//---------------------2-------------------------
int[] arr2 = new int[5];
//numbers ------> 0   bool ------> false  string ----> null

for (int i = 0; i < arr2.Length; i++)
{
    Console.Write(arr2[i] + " ");
}
Console.WriteLine();

for (int i = 0; i < arr2.Length; i++)
{
    arr2[i] = i*2;
    Console.Write(arr2[i]+" ");
}
Console.WriteLine();

//---------------------3-------------------------
//int[] arr3 = new int[5] { 1, 2, 3, 4, 5 };
int[] arr3 = [1, 2, 3, 4, 5];
for (int i = 0; i < arr3.Length; i++)
{
    Console.Write(arr3[i] + " ");
}
Console.WriteLine();

//---------------------4-------------------------
//int[] arr4 = new int[] { 11, 12, 13, 14, 15 };
int[] arr4 = [11, 12, 13, 14, 15];
for (int i = 0; i < arr4.Length; i++)
{
    Console.Write(arr4[i] + " ");
}
Console.WriteLine();

//---------------------5-------------------------
int[] arr5 = new int[5];
for (int i = 0; i < arr5.Length; i++)
{
    Console.Write(arr5[i] + " ");
}
Console.WriteLine();

arr5.SetValue(55, 2);
arr5.SetValue(77, 4);
foreach (var elem in arr5)
{
    //read only
    Console.Write(elem + " ");
}
Console.WriteLine();


*/
#endregion
#region Two Demention Array
/*
int[,] tableau = new int[3, 3];
Console.WriteLine($"Length: {tableau.Length}");

for (int i = 0; i < tableau.GetLength(0); i++)//GetLength(0) - rows 3
{
    for (int j = 0; j < tableau.GetLength(1); j++)//GetLength(1) - columns 3
    {
        tableau[i, j] = i * j + 1;
    }
}
for (int i = 0; i <= tableau.GetUpperBound(0); i++)//2
{
    for (int j = 0; j <= tableau.GetUpperBound(1); j++)//2
    {
        Console.Write(tableau[i, j] + " ");
    }
    Console.WriteLine();
}

int[,,] arr7 = new int[3, 3, 3];
int[,,,] arr8 = new int[3, 3, 3, 3];
*/
#endregion

#region Methods Array
int[] arr1 = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
PrintArray("Original array : ", arr1);

int[] temp = (int[])arr1.Clone();
PrintArray("Cloned array : ", temp);

//Array.Reverse(arr1);
Array.Reverse(arr1, 5, 3);
PrintArray("Reversed array : ", arr1);

arr1 = temp;
PrintArray("Original array : ", arr1);

int[] copy = new int[20];
arr1.CopyTo(copy, 9);
PrintArray("Copied array : ", copy);

//Array.Clear(arr1);
Array.Clear(arr1, 5, 3);
PrintArray("Cleared array : ", arr1);

Array.Resize(ref arr1, 30);
PrintArray("Resized array : ", arr1);

Array.Sort(arr1);
PrintArray("Sorted array : ", arr1);

Console.WriteLine($"Find 5 ---> {Array.IndexOf(arr1, 5)}");
Console.WriteLine($"Find 67 ---> {Array.IndexOf(arr1, 67)}");
Console.WriteLine($"Max element ---> {arr1.Max()}");
Console.WriteLine($"Min element ---> {arr1.Min()}");
Console.WriteLine($"Average of elements ---> {arr1.Average()}");
Console.WriteLine($"Summ of elements ---> {arr1.Sum()}");
Console.WriteLine($"Rank arr1 ---> {arr1.Rank}");

int[,] arr2 = new int[3, 3];
Console.WriteLine($"Rank arr2 ---> {arr2.Rank}");

PrintArray("Original array : ", arr1);
ModifyArr(arr1, 5);
PrintArray("Modified array : ", arr1);

int[] arr_new = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
ShowArray("Array : ", arr_new);
ShowArray("Array : ", new int[] { 111,222,333,444,555});
ShowArray("Array : ", [100,200,300,400,500]);
ShowArray("Array : ", 10, 20, 30, 40, 50);

int[] array = new int[15];
Random random = new Random();

for (int i = 0; i < array.Length; i++)
{
    array[i] = random.Next(100);
}
ShowArray("Generated array : ", array);
#endregion


//function
//class
static void PrintArray(string text, int[] arr) 
{
    Console.Write(text + " ");
    foreach (var item in arr)
    {
        Console.Write(item + " ");
    }
    Console.WriteLine();
}
void ModifyArr(int[] arr, int modifyer)
{
    for (int i = 0; i < arr.Length; i++)
    {
        arr[i] *= modifyer;
    }
}
void ShowArray(string text, params int[] arr)
{
    Console.Write(text + " ");
    foreach (var item in arr)
    {
        Console.Write(item + " ");
    }
    Console.WriteLine();
}