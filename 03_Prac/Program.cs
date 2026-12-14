using System.Text;

//1
//First();

//2
//Second();

//3
//Third();

//4
//Fourth();

//5
//Fifth();

//6
//Sixth();

//7
Seventh();










static void First()
{
    string s1 = "Hello world!";
    string input = null;
    int index = 0;
    Console.WriteLine($"Default text : {s1}");
    Console.WriteLine("Enter your text:");
    input = Console.ReadLine();
    Console.WriteLine("Enter index to insert your text:");
    index = Convert.ToInt32(Console.ReadLine());
    if(index >= 0 && index < s1.Length)
    {
        s1 = s1.Insert(index, input);
        Console.WriteLine($"Text after insert : {s1}");
    }
    else { Console.WriteLine("Index error"); }
}
static void Second()
{
    string input = null;
    Console.WriteLine("Enter your text:");
    input = Console.ReadLine();
    string inputReverse = string.Join("", input.Reverse());
    if (string.Compare(input, inputReverse) == 0)
    {
        Console.WriteLine("Your word is palindrome");
    }
    else
    {
        Console.WriteLine("Your word isn't palindrome");
    }
}
static void Third()
{
    string input = null;
    Console.WriteLine("Enter your text:");
    input = Console.ReadLine();
    int small_count = 0, bid_count = 0, letter_count = 0;

    foreach (var letter in input)
    {
        if ((char.IsLower(letter)) == true)
        {
            small_count++;
        }
        else if ((char.IsUpper(letter)) == true)
        {
            bid_count++;
        }

        if(char.IsLetter(letter))
        {
            letter_count++;
        }
    }
    Console.WriteLine($"Letters: {letter_count} - 100%");
    Console.WriteLine($"Small letters: {small_count} - {((double)small_count / letter_count * 100):f2}%");
    Console.WriteLine($"Big letters: {bid_count} - {((double)bid_count / letter_count * 100):f2}%");
}
static void Fourth()
{
    string[] array = { "apple", "javascript", "grape", "cat", "tiger", "ocean", "sky", "lemon", "programming", "house" };
    foreach (var item in array)
    {
        Console.Write(item + " ");
    }
    Console.WriteLine();
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i].Length == 5)
        {
            string subStr = array[i].Substring(0, 2);
            Console.Write(subStr + "$$$" + " ");
        }
    }
}
static void Fifth()
{
    string str = "Every morning I brush my teeth.";
    Console.WriteLine(str);
    Console.WriteLine("Enter number of word:");
    int wordNumber = Convert.ToInt32(Console.ReadLine());
    string[] strArr = str.Split(' ');
    if (wordNumber >= 1 && wordNumber <= strArr.Length)
    {
        for (int i = 0; i < strArr.Length; i++)
        {
            if (i == wordNumber - 1)
            {
                Console.WriteLine($"First letter of word number {wordNumber} is : {strArr[i][0]}");
                break;
            }
        }
    }
    else
    {
        Console.WriteLine("Invalid word number.");
    }
}
static void Sixth()
{
    string str = "            Every  morning I   brush   my teeth.           ";
    Console.WriteLine($"Original string: {str}");
    string[] splitLine = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    Console.Write("Changed string: ");
    foreach (var item in splitLine)
    {
        Console.Write(item + "*");
    }
}
static void Seventh()
{
    StringBuilder str = new StringBuilder();
    string input = null;
    do
    {
        Console.WriteLine("Enter your text:");
        input = Console.ReadLine();
        str = str.Append(input);
        Console.WriteLine($"\nYour text: {str}");
    } while (input.Contains('.') != true);
}