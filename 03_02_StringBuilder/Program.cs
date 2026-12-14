using System.Text;

string str = "Hello!";
Console.WriteLine($"Size : {str.Length}");

str += "bla";
Console.WriteLine($"Size : {str.Length}");
str += "bla";
Console.WriteLine($"Size : {str.Length}");
str += "bla";
Console.WriteLine($"Size : {str.Length}");
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
Console.WriteLine(str);

Console.WriteLine();

StringBuilder builder = new StringBuilder();
Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Size : {builder.Capacity}");

builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Size : {builder.Capacity}");
builder.Append("Hello");
builder.AppendLine("Hello");
builder.Append("Hello");

Console.WriteLine(builder);

builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Size : {builder.Capacity}");
builder.Append("Hello");
builder.AppendLine("Hello");
builder.Append("Hello");

Console.WriteLine(builder);

string s1 = "hello";
s1 = "hella";
