namespace _01_Homework
{
    internal class Program
    {
        static void Fourth()
        {
            int max = 0, min = 0, a = 0, b = 1, temp = 0;
            Console.WriteLine("Enter min : ");
            min = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter max : ");
            max = Convert.ToInt32(Console.ReadLine());

            while (a <= max)
            {
                if (a >= min) { Console.WriteLine(a); }
                temp = a;
                a = b; 
                b = temp + b;
            }
        }
        static void Fifth()
        {
            int a = 0, b = 0;
            Console.WriteLine("Enter a : ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter b : ");
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");

            for (int i = a; i <= b; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i);
                }
                Console.Write("\n");
            }
        }
        static void Sixth()
        {
            char symbol = ' ';
            int count = 0, direction = 0;
            int vertical = 0, horizontal = 1;

            Console.WriteLine("Enter symbol : ");
            symbol = Convert.ToChar(Console.ReadLine());
            Console.WriteLine("Enter symbols count : ");
            count = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Choose line direction (0 for vertical, 1 for horizontal): ");
            direction = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");

            if (direction == 0)
            {
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine(symbol);
                }
            }
            else if (direction == 1)
            {
                for (int i = 0; i < count; i++)
                {
                    Console.Write(symbol);
                }
            }
            else
            {
                Console.WriteLine("Invalid direction choice.");
            }
        }
        static void Main(string[] args)
        {
            //4
            //Program.Fourth();

            //5
            //Program.Fifth();

            //6
            Program.Sixth();
        }
    }
}
