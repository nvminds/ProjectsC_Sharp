using System.Threading.Channels;

namespace _01_Prac
{
    internal class Program
    {
        static void First()
        {
            Console.WriteLine("It's easy to win forgiveness for being wrong;\nbeing right is what gets you into real trouble.\nBjarne Stroustrup");
        }
        static void Second()
        {
            int n1 = 0, n2 = 0, n3 = 0, n4 = 0, n5 = 0;
            int max = 0, min = 0, summ = 0, multy=1;

            Console.WriteLine("Enter 5 numbers : ");
            n1 = Convert.ToInt32(Console.ReadLine()); 
            n2 = Convert.ToInt32(Console.ReadLine());
            n3 = Convert.ToInt32(Console.ReadLine());
            n4 = Convert.ToInt32(Console.ReadLine());
            n5 = Convert.ToInt32(Console.ReadLine());

            summ = n1 + n2 + n3 + n4 + n5;
            multy = n1 * n2 * n3 * n4 * n5;
            if (n1 > n2 && n1 > n3 && n1 > n4 && n1 > n5)
            {
                max = n1;

            }
            else if (n2 > n1 && n2 > n3 && n2 > n4 && n2 > n5)
            {
                max = n2;
            }
            else if (n3 > n1 && n3 > n2 && n3 > n4 && n3 > n5)
            {
                max = n3;
            }
            else if (n4 > n1 && n4 > n2 && n4 > n3 && n4 > n5)
            {
                max = n4;
            }
            else
            {
                max = n5;
            }

            if (n1 < n2 && n1 < n3 && n1 < n4 && n1 < n5)
            {
                min = n1;
            }
            else if (n2 < n1 && n2 < n3 && n2 < n4 && n2 < n5)
            {
                min = n2;
            }
            else if (n3 < n1 && n3 < n2 && n3 < n4 && n3 < n5)
            {
                min = n3;
            }
            else if (n4 < n1 && n4 < n2 && n4 < n3 && n4 < n5)
            {
                min = n4;
            }
            else
            {
                min = n5;
            }

            Console.WriteLine($"Sum: {summ}, Multiply: {multy}, Max: {max}, Min: {min}");
        }
        static void Third()
        {
            Console.WriteLine("Enter 6 numbers:");
            string text = Console.ReadLine();
            Console.WriteLine($"Your numbers: {text}");
            Console.WriteLine($"Your numbers (reversed): {string.Join("", text.Reverse())}");
        }
        static void Main(string[] args)
        {
            //1
            Program.First();

            //2
            Program.Second();

            //3
            Program.Third();
        }
    }
}
