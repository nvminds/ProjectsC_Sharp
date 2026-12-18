namespace _05_Prac
{
    struct PIB
    {
        private string name;
        public string Name
        {
            get { return name; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value) || string.IsNullOrEmpty(value))
                {
                    throw new Exception("Name empty or have spaces!");
                }
                else
                {
                    name = value;
                }
            }
        }
        private string surname;
        public string Surname
        {
            get { return surname; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value) || string.IsNullOrEmpty(value))
                {
                    throw new Exception("Surname empty or have spaces!");
                }
                else
                {
                    surname = value;
                }
            }
        }
        private string lastname;
        public string Lastname
        {
            get { return lastname; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value) || string.IsNullOrEmpty(value))
                {
                    throw new Exception("Lastname empty or have spaces!");
                }
                else
                {
                    lastname = value;
                }
            }
        }
    }
    class Worker
    {
        private PIB pib;
        public PIB Pib
        {
            get { return pib; }
            set { pib = value; }
        }
        private int age;
        public int Age
        {
            get { return age; }
            set
            {
                if(value >= 18 && value <= 60)
                {
                    age = value;
                }
                else
                {
                    throw new Exception("Invalid age value");
                }
            }
        }
        private int salary;
        public int Salary
        {
            get { return salary; }
            set
            {
                if (value>=0)
                {
                    salary = value;
                }
                else
                {
                    throw new Exception("Invalid salary value");
                }
            }
        }
        private DateTime employDate;
        public DateTime EmployDate
        {
            get { return employDate; }
            set
            {
                if (value <= DateTime.Now)
                {
                    employDate = value;
                }
                else
                {
                    throw new Exception("Invalid date value");
                }
            }
        }
        public override string ToString()
        {
            return $"PIB : {pib.Name} {pib.Surname} {pib.Lastname}\nAge : {age}\nDate : {employDate:d}";
        }
        public void olderThan(int a)
        {
            if (a >= 0)
            {
                if (age > a)
                {
                    Console.WriteLine($"PIB : {pib.Name} {pib.Surname} {pib.Lastname}\nAge : {age}\nDate : {employDate:d}");
                }
            }
            else
            {
                throw new Exception("Invalid age value");
            }
        }
    
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Worker[] workers = new Worker[5];
            int inputAge = 0;
            try
            {
                for (int i = 0; i < workers.Length; i++)
                {
                    workers[i] = new Worker();
                    PIB p = new PIB();
                    Console.Write($"Enter worker {i + 1} name >> ");
                    p.Name = Console.ReadLine();
                    Console.Write($"Enter worker {i + 1} surname >> ");
                    p.Surname = Console.ReadLine();
                    Console.Write($"Enter worker {i + 1} lastname >> ");
                    p.Lastname = Console.ReadLine();
                    workers[i].Pib = p; 
                    Console.Write($"Enter worker {i + 1} age >> ");
                    workers[i].Age = Convert.ToInt32(Console.ReadLine());
                    Console.Write($"Enter worker {i + 1} employ date >> ");
                    workers[i].EmployDate = Convert.ToDateTime(Console.ReadLine());
                    Console.WriteLine();
                }
                Console.WriteLine("------------------------Workers------------------------");
                for (int i = 0; i < workers.Length; i++)
                {
                    Console.WriteLine($"Worker {i+1}");
                    Console.WriteLine(workers[i]);
                    Console.WriteLine();
                }
                Console.WriteLine();
                Console.Write("Enter age to compare >>");
                inputAge = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();
                Console.WriteLine($"----------------Workers older than {inputAge}-----------------");
                for (int i = 0; i < workers.Length; i++)
                {
                    workers[i].olderThan(inputAge);
                    Console.WriteLine();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
