using System.Drawing;
using System.Globalization;

namespace _04_Prac
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            Freezer[] freezers = new Freezer[5];
            Console.WriteLine();
            for (int i = 0; i < freezers.Length; i++)
            {
                freezers[i] = new Freezer();
                Console.Write($"Enter freezer {i+1} price ($) >> ");
                freezers[i].Price = Convert.ToInt32(Console.ReadLine());
                Console.Write($"Enter freezer {i+1} height (cm) >> ");
                freezers[i].Height = Convert.ToInt32(Console.ReadLine());
                Console.Write($"Enter freezer {i+1} width (cm) >> ");
                freezers[i].Width = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();
            }

            Console.WriteLine("-----------------------Freezers-----------------------");
            for (int i = 0; i < freezers.Length; i++)
            {
                Console.WriteLine($"Freezer {i+1} stats");
                Console.WriteLine(freezers[i] + "\n");
            }
        }
    }
}
