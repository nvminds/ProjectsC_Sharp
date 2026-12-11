//1
//First();

//2
//Second();

//3
//Third();

//4
//Fourth();

//5
Fifth();


static void First()
{
    int[] arr = InitArray(10, 1, 100);
    int evenCount = 0, oddCount = 0, uniqueCount = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] % 2 == 0)
        {
            evenCount++;
        }
        else
        {
            oddCount++;
        }
    }
    for (int i = 0; i < arr.Length; i++)
    {
        bool isUnique = true;
        for (int j = 0; j < arr.Length; j++)
        {
            if (i != j && arr[i] == arr[j])
            {
                isUnique = false;
                break;
            }
        }
        if (isUnique)
        {
            uniqueCount++;
        }
    }
    PrintArray("Array:", arr);
    Console.WriteLine($"Even numbers: {evenCount}");
    Console.WriteLine($"Odd numbers: {oddCount}");
    Console.WriteLine($"Unique numbers: {uniqueCount}");
}
static void Second()
{
    int[] arr = InitArray(10, 1, 100);
    PrintArray("Array:", arr);
    Console.WriteLine("Enter number:");
    int number = int.Parse(Console.ReadLine());
    int count = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] < number)
        {
            count++;
        }
    }
    Console.WriteLine($"Count of numbers are less than {number}: {count}");
}
static void Third()
{
    int[] arr = InitArray(5, 1, 30);
    double[,] matrix = InitFloatMatrix(3, 4, 1, 30);
    double max = arr.Max(), min = arr.Min(), sum = 0, multy = 1, evenArrSumm = 0, oddMatrixColsSumm = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        sum += arr[i];
        multy *= arr[i];
        if (arr[i] % 2 == 0)
        {
            evenArrSumm += arr[i];
        }
    }
    for (int i = 0; i < matrix.GetLength(0); i++) 
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            sum += matrix[i, j];
            multy *= matrix[i, j];
            if (j % 2 != 0)
            {
                oddMatrixColsSumm += matrix[i, j];
            }
            if (matrix[i, j] > max)
            {
                max = matrix[i, j];
            }
            if (matrix[i, j] < min)
            {
                min = matrix[i, j];
            }
        }
    }
    PrintArray("Array:", arr);
    PrintFloatMatrix("Matrix:", matrix);
    Console.WriteLine();
    Console.WriteLine($"Max: {max}, Min: {min}");
    Console.WriteLine($"Sum: {sum}, Multiply: {multy}");
    Console.WriteLine($"Even array sum: {evenArrSumm}");
    Console.WriteLine($"Sum of odd matrix columns: {oddMatrixColsSumm}");
}
static void Fourth()
{
    int[,] matrix = InitIntMatrix(5, 5, -100, 101);
    int max = matrix[0, 0], min = matrix[0, 0], sum = 0, start = 0, end = 0, max_index = 0, min_index = 0, pointer = 0;
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if (matrix[i, j] > max)
            {
                max = matrix[i, j];
                max_index = pointer;
            }
            if (matrix[i, j] < min)
            {
                min = matrix[i, j];
                min_index = pointer;
            }
            pointer++;
        }
    }
    if(max_index < min_index)
    {
        start = max_index;
        end = min_index;
    }
    else
    {
        start = min_index;
        end = max_index;
    }
    pointer = 0;
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if(pointer < end && pointer > start)
            {
                sum += matrix[i, j];
            }
            pointer++;
        }
    }
    PrintMatrix("Matrix:", matrix);
    Console.WriteLine($"Sum of elements between max and min: {sum}");
}
static void Fifth()
{
    int[] arr = InitArray(10, 1, 10);
    int min = arr.Min(), count = 0;
    foreach (var item in arr)
    {
        if (item == min+5)
        {
            count++;
        }
    }
    PrintArray("Array:", arr);
    Console.WriteLine($"Count: {count}");
}
static void PrintArray(string text, int[] arr)
{
    Console.Write(text + " ");
    foreach (var item in arr)
    {
        Console.Write(item + " ");
    }
    Console.WriteLine();
}
static int[] InitArray(int elemCount, int min, int max)
{
    int[] arr = new int[elemCount];
    Random random = new Random();
    for (int i = 0; i < arr.Length; i++)
    {
        arr[i] = random.Next(min, max);
    }
    return arr;
}
static int[,] InitIntMatrix(int rowCount, int colCount, int min, int max)
{
    int[,] matrix = new int[rowCount, colCount];
    Random random = new Random();
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            matrix[i, j] = random.Next(min, max);
        }
    }
    return matrix;
}
static double[,] InitFloatMatrix(int rowCount, int colCount, int min, int max)
{
    double[,] matrix = new double[rowCount, colCount];
    Random random = new Random();
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            matrix[i, j] = Math.Round(random.Next(min, max) + random.NextDouble(), 2);
        }
    }
    return matrix;
}
static void PrintMatrix(string text, int[,] matrix)
{
    Console.WriteLine(text);
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            Console.Write(matrix[i, j] + " ");
        }
        Console.WriteLine();
    }
}
static void PrintFloatMatrix(string text, double[,] matrix)
{
    Console.WriteLine(text);
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            Console.Write(matrix[i, j] + " ");
        }
        Console.WriteLine();
    }
}

