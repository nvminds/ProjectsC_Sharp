using System.Globalization;

namespace _04_Prac
{
    internal partial class Program
    {
        partial class Freezer
        {
            static string color;
            static string brand;
            private decimal price;
            public decimal Price
            {
                get { return price; }
                set
                {
                    if (value > 0)
                    {
                        price = value;
                    }
                    else
                    {
                        price = 0;
                    }
                }
            }
            private int height;
            public int Height
            {
                get { return height; }
                set
                {
                    if (value > 0)
                    {
                        height = value;
                    }
                    else
                    {
                        height = 0;
                    }
                }
            }
            private int width;
            public int Width
            {
                get { return width; }
                set
                {
                    if (value > 0)
                    {
                        width = value;
                    }
                    else
                    {
                        width = 0;
                    }
                }
            }
        }
        partial class Freezer
        {
            static Freezer()
            {
                color = "White";
                brand = "Samsung";
            }
            public Freezer() : this(0) { }
            public Freezer(decimal price) : this(0, 0, 0)
            {
                Price = price;
            }
            public Freezer(decimal price, int height, int width)
            {
                Price = price;
                Height = height;
                Width = width;
            }
        }
        partial class Freezer
        {
            public override string ToString()
            {
                CultureInfo culture = new CultureInfo("en-US");
                return @$"Brand : {brand}
Color : {color}
Size : {height}h {width}w
Price : {price.ToString("C2", culture)}";
            }
        }
    }
}
