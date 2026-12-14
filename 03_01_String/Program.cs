

using System.Globalization;

string name;// references ---> null;
name = "Vasya";

name = "Kolya";
string lastname = "Vpiska";


string fullname = name + " " + lastname;//concatenation
Console.WriteLine($"Full name: {fullname}");

char[] letters = { 'H', 'e', 'l', 'l', 'o', '!' };
//string greatings = new string(letters);
string greatings = new string(letters, 3, 3);
Console.WriteLine($"Greeting: {greatings}");

string[] words = {"Hello", "my", "dear", "friend", "!" };
for (int i = 0; i < words.Length; i++)
{
    Console.Write(words[i] + " ");
}
Console.WriteLine("\n---------------------------");
foreach (var word in words)
{
    Console.Write(word + " ");
}
Console.WriteLine("\n---------------------------");
string message = string.Join(" - ", words);
Console.WriteLine($"Message: {message}");

string[] splitMessage = message.Split(" - ");
foreach (var word in splitMessage)
{
    Console.WriteLine(word);
}

string line = "Lorem Ipsum is simply dummy text of the printing and typesetting industry. " +
    "Lorem Ipsum has been the industry's standard dummy text ever since 1966, when designers at Letraset and James Mosley," +
    " the librarian at St Bride Printing Library in London, took a 1914 Cicero translation and scrambled it to make dummy text for Letraset's" +
    " Body Type sheets.";

string[] splitLine = line.Split(new char[] { ' ', '.', '\n', ',', '!' }, StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine($"Size array: {splitLine.Length}");
foreach (var word in splitLine)
{
    Console.WriteLine($"|{word}|");
}

DateTime dateNow = DateTime.Now;
Console.WriteLine(dateNow.ToShortDateString());
Console.WriteLine(dateNow.ToShortTimeString());
Console.WriteLine(dateNow.ToLongDateString());
Console.WriteLine(dateNow.ToLongTimeString());
Console.WriteLine(dateNow.ToString("hh:mm:ss"));
Console.WriteLine(dateNow.ToString("dd/MM/yyyy"));

DateTime vacation = new DateTime(2026, 12, 18);

TimeSpan difference = vacation - dateNow;
Console.WriteLine(difference);
Console.WriteLine($"Milliseconds: {difference.Milliseconds}");
Console.WriteLine($"Seconds: {difference.Seconds}");
Console.WriteLine($"Minutes: {difference.Minutes}");
Console.WriteLine($"Hours: {difference.Hours}");
Console.WriteLine($"Days: {difference.Days}");

Console.WriteLine($"Total milliseconds: {difference.TotalMilliseconds}");
Console.WriteLine($"Total seconds: {difference.TotalSeconds}");
Console.WriteLine($"Total minutes: {difference.TotalMinutes}");
Console.WriteLine($"Total hours: {difference.TotalHours}");
Console.WriteLine($"Total days: {difference.TotalDays}");

dateNow = dateNow.AddDays(17);
dateNow = dateNow.AddHours(7);
dateNow = dateNow.AddMinutes(55);
dateNow = dateNow.AddSeconds(4);
Console.WriteLine(dateNow);

decimal money = 35.0853525m;
Console.WriteLine($"Price of product: {money}$");

CultureInfo culture = new CultureInfo("ja-JP");
Console.WriteLine(money);
Console.WriteLine($"{money:f4}");
Console.WriteLine($"{money:c2}");
Console.WriteLine(Math.Round(money, 5));

Console.OutputEncoding = System.Text.Encoding.Unicode;

Console.WriteLine($"Price of product in germany: {money.ToString("C2", culture)}");

//--------------------Methods--------------------

string nullString = null;

if (nullString != null)
{
    nullString.ToLower();
}
nullString?.ToLower();

string emptyString = "";
if (string.IsNullOrEmpty(emptyString) && string.IsNullOrEmpty(nullString))
{
    Console.WriteLine("String is null or empty!!!!");
}

string str = "                   ";
if (string.IsNullOrWhiteSpace(str))
{
    Console.WriteLine("String is null or whitespace!!!!");
}

string str1 = "This is text";
string str2 = "This is tex1t";

if(string.Compare(str1, str2) == 0)
{
    Console.WriteLine("Strings are same");
}
else
{
    Console.WriteLine("Strings are different");
}

string str3 = "This is tes_ting";
if (str3.Contains("test"))
{
    Console.WriteLine("Is test in line");
}
else
{
    Console.WriteLine("Is no test in line");
}

string str4 = "Every morning I'm brush my teeth.";
string subStr = str4.Substring(6, 7);
Console.WriteLine(subStr);

//C / c
//Задаємо грошові одиниці , вказуючи кількість цифр після коми
//
//D / d
//Цілочисельний формат, де ми вказуємо максимальну кількість цифр (5)
//
//  00015
//  00155
//  01478
//  00587
//
//E / e
//Кількість цифр після коми
//
//F / f
//Кількість цифр після коми
//
//G / g
//Вибирає більш короткий варіант : F або E
//
//
//P / p
//Задає відображення знаку відсотків поряд з числом
//

int number = 23;
string result = String.Format("Number : {0:d5}", number);
Console.WriteLine(result);
Console.WriteLine($"Number: {number:d5}");

double number2 = 25.67;
Console.WriteLine($"Number 2: {number2}");
Console.WriteLine($"Number 2: {number2:f3}");

long phone = 380501234567;
string p1 = String.Format("{0: +# (###) ###-##-## }", phone);
Console.WriteLine(p1);

Console.WriteLine($"Name : {"Ivan", -20}, Age : {23, 15}");
Console.WriteLine($"Name : {"Veronika", -20}, Age : {23, 15}");

string s1 = "Hello";
string s2 = "world";
string s3 = s1 + " " + s2;
string s4 = string.Concat(s3 + "!!!");
Console.WriteLine(s4);

string linee = "Hello world!";
Console.WriteLine(linee.IndexOf("o"));
Console.WriteLine(linee.IndexOf("wor"));
Console.WriteLine(linee.IndexOf("F"));

string str6 = " ?    ME tendo to be honest!!     !!";

//str6 = str6.Trim(new char[] {'?',' ', '!'});
//Console.WriteLine($"Line after triming : /{str6}/");

//str6 = str6.TrimStart(new char[] { '?', ' ', '!' });
//Console.WriteLine($"Line after triming : /{str6}/");

str6 = str6.TrimEnd(new char[] { '?', ' ', '!' });
Console.WriteLine($"Line after triming : /{str6}/");





