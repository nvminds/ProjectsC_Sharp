

/*
    private (default for all fields)
    public
    protected
    internal
    protected internal
*/

Point point = new Point(6, 7);
point.Print();
Console.WriteLine(point.ToString());
point.setX(8);
Console.WriteLine(point.getX());
Console.WriteLine(point);
point.X = 100;
Console.WriteLine(point);
point.Salary = 6767;
Console.WriteLine(point.Salary);
//point.Type = "3D Point";
Console.WriteLine(point.Type);

Point[] points = new Point[5];
for (int i = 0; i < points.Length; i++)
{
    points[i] = new Point();
    Random rand = new Random();
    points[i].X = rand.Next(1, 21);
    points[i].Y = rand.Next(1, 21);
}
class Myclass
{
    private int number;
    private string name;
    private const float p = 3.14f;
    private readonly int id = 10;

    public Myclass()
        {
            id = 100;     
        }
    //void setId()
    //{
    //    this.id = 5; error cuz id readonly
    //}
}

class Point
{
    private int x;
    //Properties
    public int X//(value = newX)
    {
        get { return this.x; }
        set
        {
            if (value >= 0)
            {
                this.x = value;
            }
            else
            {
                this.x = 0;
            }
        }
    }
    private int y;
    public int Y
    {
        get { return this.y; }
        set
        {
            if (value >= 0)
            {
                this.y = value;
            }
            else
            {
                this.y = 0;
            }
        }
    }
    //Full property = propfull + TAB
    /*
    private string name;
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    */

    //Auto property = prop + TAB
    public string Name { get; set; }

    private decimal salary;

    public decimal Salary
    {
        get { return salary; }
        set 
        { 
            if (value > 0) { salary = value; }
            else { salary = 0; }
        }
    }

    public string Type { get; } = "2D Point";//readonly

    static int count;
    static Point()
    {
        count = 0;
    }
    public Point() : this(0, 0) { }
    public Point(int x, int y)
        {
            X = x;//setX(x);
            Y = y;//setY(y);
        count++;
        }
    public void setX(int newX)
    {
        if (newX >= 0)
        {
            this.x = newX;
        }
        else
        {
            this.x = 0;
        }
    }
    public void setY(int newY)
    {
        if (newY >= 0)
        {
            this.y = newY;
        }
        else
        {
            this.y = 0;
        }
    }
    public int getX() { return this.x; }
    public int getY() { return this.y; }
    
    public void Print() 
    {
        Console.WriteLine($"X: {x}  Y : {y}");
        Console.WriteLine($"Count : {count}");
    }
    public override string ToString()
    {
        return $"X: {x}  Y : {y}";
    }
    
}
