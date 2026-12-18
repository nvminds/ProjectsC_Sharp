using _3D_objec;

namespace _05_StructClassRefOut
{
    partial struct MyStruct
    {
        public int MyProperty { get; set; }
    }
    partial struct MyStruct
    {
        public int MyProperty1 { get; set; }
    }

    //struct Point
    //{
    //    public int X { get; set; }
    //    public int Y { get; set; }
    //}
    internal class Program
    {
        static void MethodWithParams(string name,int count, params int[] marks)
        {
            Console.WriteLine($"Name : {name}");
            Console.WriteLine($"Count : {count}");
            Console.Write("Marks : ");
            foreach (var mark in marks)
            {
                Console.Write(mark + " ");
            }
            Console.WriteLine(); Console.WriteLine();
        }
        static void Modify(ref int num, ref string str, Point p)
        {
            num += 1;
            str += "!!!!";
            p.X++;
            p.Y++;
            p.Z--;
        }
        static void getCurrentTime(out int hour, out int minute, out int second)
        {
            hour = DateTime.Now.Hour;
            minute = DateTime.Now.Minute;
            second = DateTime.Now.Second;
        }
        static void Main(string[] args)
        {
            //Reference data types (Heap)
            Point newPoint = new Point() { X = 25, Y=45 };// new - create dynamic memory
            
            //Value data types (Stack)
            Time time = new Time() { Hour = 16, Minute = 53, Second = 59 };// new - invoke default constructor

            Point p;//null --> nullptr

            int a;//0
            Time t;//0 0 0

            //------------------------Out------------------------
            int h = 0, m = 0, s = 0;
            Console.WriteLine($"{h}:{m}:{s}");
            getCurrentTime(out h, out m, out s);
            Console.WriteLine($"{h}:{m}:{s}");

            //------------------------Ref------------------------
            /*
            int num = 10;
            string str = "Hello academy";
            Point point = new Point();
            Console.WriteLine($"Number : {num}");
            Console.WriteLine($"String : {str}");
            Console.WriteLine($"Point : X:{point.X} Y:{point.Y} Z:{point.Z}");
            
            Modify(ref num, ref str, point);
            
            Console.WriteLine($"Number : {num}");
            Console.WriteLine($"String : {str}");
            Console.WriteLine($"Point : X:{point.X} Y:{point.Y} Z:{point.Z}");
            */

            /*
            //------------------------Params------------------------
            int[] marks = new int[] { 1, 2, 3, 4, 5, 1, 4, 3, 2 };
            MethodWithParams("Oleg",9, marks);

            MethodWithParams("Vova",7, new int[] { 7, 5, 7, 8, 9, 6, 5 });

            MethodWithParams("Ira", 4, 7, 3, 4, 6, 3);
            MethodWithParams("Petruk", 1, 2, 3);
            MethodWithParams("Yosup", 2, 2, 8);
            */



            //Point point = new Point();
            //point.X = 10;
            //point.Y = 10;
            //point.Z = 10;

            //_3D_objec.Point p = new _3D_objec.Point();
            //Point p = new Point();
            //p.X = 10;
            //p.Y = 10;
            //p.Z = 10;
        }
    }
}


namespace _3D_objec
{
    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
    }
    struct Time
    {
        public int Hour { get; set; }
        public int Minute { get; set; }
        public int Second { get; set; }
    }
}
