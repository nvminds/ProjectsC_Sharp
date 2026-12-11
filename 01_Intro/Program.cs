using System.Data;
using System.Text;

namespace _01_Intro
{
    class Program
    {
        static void ConsoleMethods()
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.Black;

            string message = "fsufsdffsdjfskfhlsd fgdfg dfgf fgfdgfdgfdgfd dfgfdgdgd";
            int length = message.Length;
            Console.SetWindowSize(length + 5, 30);
            Console.WriteLine(message);

            Console.WriteLine($"Input stream: {Console.InputEncoding}");
            Console.WriteLine($"Output stream: {Console.OutputEncoding}");

            Console.WriteLine($"NumberLock : {Console.NumberLock}");
            Console.WriteLine($"CapsLock : {Console.CapsLock}");

            Console.WriteLine("Enter message : ");
            message = Console.ReadLine();
            Console.WriteLine($"You entered : {message}");

            Console.Beep(500, 500);
            Console.Clear();
            Console.WriteLine($"You entered : {message}");
        }
        static void Literals()
        {
            Console.WriteLine((10).GetType());//int
            Console.WriteLine((100l).GetType());//long
            Console.WriteLine((10.5f).GetType());//float
            Console.WriteLine((5.7777777777777777).GetType());//double
            Console.WriteLine((5.787m).GetType());//decimal
            Console.WriteLine((1111111111111UL).GetType());//unsignet long;
        } 
        static void FormatString()
        {
            Console.OutputEncoding = Encoding.Unicode;
            Console.WriteLine("Hello, World!\nHello, World!\nHello, World!Hello, World!");
            Console.WriteLine("Hello, World!" + "Hello, World!" + "Hello, World!" + "Hello, World!");
            Console.WriteLine(@"Hello, World! 
                                   Hello, World!
                                       Hello, World!
                                            Hello, World!");
            Console.WriteLine(@"D:\\Study\Project1\start.exe");//@ ignore \n \t 
            string name = "John";
            int day = 5;
            bool isValid = true;
            Console.WriteLine(name + " " + day + 5 + " " + isValid);
            Console.WriteLine(@$"Hello, {name}!\nToday is day {day+5}. Is it valid? {isValid}");
        }
        static void Main(string[] args)
        {
            FormatString();



            //Literals();
            //ConsoleMethods();

            //ConsoleKeyInfo key = Console.ReadKey();
            //if (key.Key == ConsoleKey.F12)
            //    Console.WriteLine("F12 was entered");

            //Console.WriteLine("KHFjkdshsj");
            //Console.WriteLine("KHFjkdshsj");
            //Console.ResetColor();
            //Console.WriteLine("KHFjkdshsj");
            //Console.WriteLine("KHFjkdshsj");

            /*
            Console.WriteLine("Hello, World!");
            //cw + TAB = Console.WriteLine();
            Console.WriteLine("Hello");
            Console.WriteLine("\tHello\nHello\nHello\nHello\n");
            Console.WriteLine("\t\tHello");
            Console.WriteLine("\t\t\tHello\n");
            Console.WriteLine("\t\t\t\tHello");

            object obj = new object();
            
            Console.WriteLine("Enter number : ");
            string str = Console.ReadLine();

            int number = int.Parse(str);
            float r = float.Parse(str);
            int num = 500;
            Console.WriteLine(str);
            Console.WriteLine(str + "!!!!");
            Console.WriteLine(str + 500);
            Console.WriteLine(number);
            Console.WriteLine("You entered: " + number + "!!!!");
            Console.WriteLine("You entered: " + number + num);
            Console.WriteLine("You entered: " + (number + num));
            Console.WriteLine("You entered: " + number.ToString() + num.ToString());
            Console.WriteLine($"You entered: {number + 500}");
            

            //Nullable --> null --> nullptr
            //int*ptr = nullptr;

            int a = 5;
            //int *b = null; //error
            //Nullable<int> b = null;
            int? b = null;

            DateTime now = DateTime.Now;
            Console.WriteLine(now);
            Console.WriteLine(now.ToLongDateString());
            Console.WriteLine(now.ToShortDateString());
            Console.WriteLine(now.ToLongTimeString());
            Console.WriteLine(now.ToShortTimeString());
            Console.WriteLine(now.ToString("yyyy-MM-dd"));

            bool my_bool = true;
            short my_short = 5;
            int my_int = 55;

            //int num = 6.35;
            int num = (int)6.35;
            float my_float = 1.25f;
            Console.WriteLine($"{my_bool} {my_short} {my_int} {num} {my_float}");

            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Українська вау!!");

            //null conditional operator
            string str = null;
            string str2 = null;
            //str.ToUpper(); //error

            if (str != null) { str.ToUpper(); }
            str?.ToUpper(); //ok

            //----------- 1 -----------

            str2 = (str==null) ? "Error" : str;
        
            //----------- 2 -----------

            if (str == null)
            {
                str2 = "Error";
            }
            else
            {
                str2 = str;
            }
            //----------- 3 ----------- null conditional operator
            str2 = str ?? "Error";


            Random random = new Random();
            Console.WriteLine(random.NextDouble());//0.....1
            Console.WriteLine(random.Next());//0.....MaxInt
            Console.WriteLine(random.Next(100));//0.....100-1
            Console.WriteLine(random.Next(100, 500));//100.....500-1

            if (3 > 8)
            {
                Console.WriteLine(">");
            }
            else if (true) { }
            else 
            {
                Console.WriteLine("<");
            }
            
            for (int i = 0; i < 10; i++)
            {
                
            }

            switch (switch_on)
            {
                default:
            }

            while (true) { }
            do
            {

            } while (true);

            foreach (var item in arr) 
            { 
            
            }
            */
        }
    }
}
