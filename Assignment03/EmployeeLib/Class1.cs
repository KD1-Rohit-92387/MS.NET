using System;

namespace EmployeeLib
{
    public class Date
    {
        private int day;
        private int month;
        private int year;

        public int Day
        {
            get => day;
            set => day = value;
        }

        public int Month
        {
            get => month;
            set => month = value;
        }

        public int Year
        {
            get => year;
            set => year = value;
        }

        public Date()
        {
            day = 1;
            month = 1;
            year = 2000;
        }

        public Date(int day, int month, int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }

        public void AcceptDate()
        {
            Console.Write("Enter day (1-31): ");
            while (!int.TryParse(Console.ReadLine(), out day) || day < 1 || day > 31)
                Console.Write("Invalid. Enter day (1-31): ");

            Console.Write("Enter month (1-12): ");
            while (!int.TryParse(Console.ReadLine(), out month) || month < 1 || month > 12)
                Console.Write("Invalid. Enter month (1-12): ");

            Console.Write("Enter year (>0): ");
            while (!int.TryParse(Console.ReadLine(), out year) || year <= 0)
                Console.Write("Invalid. Enter year (>0): ");

            if (!IsValid())
            {
                Console.WriteLine("Entered date is invalid. Please re-enter:");
                AcceptDate();
            }
        }

        public void PrintDate()
        {
            Console.WriteLine(ToString());
        }

        public bool IsValid()
        {
            if (year <= 0 || month < 1 || month > 12 || day < 1) return false;

            int[] daysInMonth = { 0, 31, IsLeapYear(year) ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            return day <= daysInMonth[month];
        }

        private static bool IsLeapYear(int y)
        {
            return (y % 4 == 0 && y % 100 != 0) || (y % 400 == 0);
        }

        public override string ToString()
        {
            return $"{day:D2}/{month:D2}/{year:D4}";
        }

        public static int CalculateAge(Date birthDate)
        {
            if (birthDate == null) return 0;
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (today.Month < birthDate.Month || (today.Month == birthDate.Month && today.Day < birthDate.Day))
            {
                age--;
            }
            return age >= 0 ? age : 0;
        }
    }
}

namespace EmployeeLib
{
    public class Person
    {
        protected string name;
        protected bool gender; 
        protected Date birth;
        protected string address;

        public Person()
        {
            name = string.Empty;
            gender = true;
            birth = new Date();
            address = string.Empty;
        }

        public Person(string name, bool gender, Date birth, string address)
        {
            this.name = name;
            this.gender = gender;
            this.birth = birth ?? new Date();
            this.address = address;
        }

        public string Name
        {
            get => name;
            set => name = value;
        }

        public bool Gender
        {
            get => gender;
            set => gender = value;
        }

        public Date Birth
        {
            get => birth;
            set => birth = value;
        }

        public string Address
        {
            get => address;
            set => address = value;
        }

        public int Age => Date.CalculateAge(birth);

        public virtual void Accept()
        {
            Console.Write("Enter name: ");
            name = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Enter gender (M/F): ");
            string g = Console.ReadLine()?.Trim().ToUpper() ?? "M";
            while (g != "M" && g != "F")
            {
                Console.Write("Invalid. Enter gender (M/F): ");
                g = Console.ReadLine()?.Trim().ToUpper() ?? "M";
            }
            gender = (g == "M");

            Console.WriteLine("Enter birth date:");
            birth = new Date();
            birth.AcceptDate();

            Console.Write("Enter address: ");
            address = Console.ReadLine() ?? "";
        }

        public virtual void Print()
        {
            Console.WriteLine($"Name       : {Name}");
            Console.WriteLine($"Gender     : {(Gender ? "Male" : "Female")}");
            Console.WriteLine($"Birth Date : {Birth}");
            Console.WriteLine($"Age        : {Age}");
            Console.WriteLine($"Address    : {Address}");
        }

        public override string ToString()
        {
            return $"Name: {Name}, Gender: {(Gender ? "Male" : "Female")}, Birth: {Birth}, Age: {Age}, Address: {Address}";
        }
    }
}


namespace EmployeeLib
{
    public enum DepartmentType
    {
        HR,
        Finance,
        IT,
        Sales,
        Operations,
        Other
    }

    public class Employee : Person
    {
        private static int _count = 0;
        protected int id;
        protected double salary;
        protected string designation;
        protected DepartmentType dept;

        public Employee() : base()
        {
            id = ++_count;
            salary = 0.0;
            designation = "Employee";
            dept = DepartmentType.Other;
        }

        public Employee(string name, bool gender, Date birth, string address,
                        double salary, string designation, DepartmentType dept)
            : base(name, gender, birth, address)
        {
            id = ++_count;
            this.salary = salary;
            this.designation = designation ?? "Employee";
            this.dept = dept;
        }

        public int Id => id;

        public double Salary
        {
            get => salary;
            set => salary = value;
        }

        public string Designation
        {
            get => designation;
            set => designation = value ?? "";
        }

        public DepartmentType Dept
        {
            get => dept;
            set => dept = value;
        }
        public virtual void Accept()
        {
            base.Accept();

            Console.Write("Enter salary: ");
            while (!double.TryParse(Console.ReadLine(), out salary) || salary < 0)
                Console.Write("Invalid. Enter salary (non-negative number): ");

            if (string.IsNullOrWhiteSpace(designation))
            {
                Console.Write("Enter designation: ");
                designation = Console.ReadLine() ?? "Employee";
            }
            else
            {
            }

            Console.WriteLine("Select Department:");
            foreach (var val in Enum.GetValues(typeof(DepartmentType)))
            {
                Console.WriteLine($"{(int)val} - {val}");
            }
            Console.Write("Enter department number: ");
            int depNum;
            while (!int.TryParse(Console.ReadLine(), out depNum) || !Enum.IsDefined(typeof(DepartmentType), depNum))
                Console.Write("Invalid. Enter department number: ");
            dept = (DepartmentType)depNum;
        }

        public virtual void Print()
        {
            Console.WriteLine($"ID          : {Id}");
            base.Print();
            Console.WriteLine($"Salary      : {Salary}");
            Console.WriteLine($"Designation : {Designation}");
            Console.WriteLine($"Department  : {Dept}");
        }

        public override string ToString()
        {
            return $"ID:{Id}, {base.ToString()}, Salary:{Salary}, Designation:{Designation}, Dept:{Dept}";
        }
    }
}


namespace EmployeeLib
{
    public class Manager : Employee
    {
        private double bonus;

        public Manager() : base()
        {
            designation = "Manager";
            bonus = 0.0;
        }

        public Manager(string name, bool gender, Date birth, string address,
                       double salary, DepartmentType dept, double bonus)
            : base(name, gender, birth, address, salary, "Manager", dept)
        {
            this.bonus = bonus;
        }

        public double Bonus
        {
            get => bonus;
            set => bonus = value;
        }

        public override void Accept()
        {
            designation = "Manager";

            base.Accept();

            Console.Write("Enter bonus amount: ");
            while (!double.TryParse(Console.ReadLine(), out bonus) || bonus < 0)
                Console.Write("Invalid. Enter bonus (non-negative number): ");
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Bonus       : {Bonus}");
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Bonus:{Bonus}";
        }
    }
}

namespace EmployeeLib
{
    public class Supervisor : Employee
    {
        private int subbordinates; // number of assistants

        public Supervisor() : base()
        {
            designation = "Supervisor";
            subbordinates = 0;
        }

        public Supervisor(string name, bool gender, Date birth, string address,
                          double salary, DepartmentType dept, int subbordinates)
            : base(name, gender, birth, address, salary, "Supervisor", dept)
        {
            this.subbordinates = subbordinates;
        }

        public int Subbordinates
        {
            get => subbordinates;
            set => subbordinates = value;
        }

        public override void Accept()
        {
            designation = "Supervisor";
            base.Accept();

            Console.Write("Enter number of subbordinates: ");
            while (!int.TryParse(Console.ReadLine(), out subbordinates) || subbordinates < 0)
                Console.Write("Invalid. Enter non-negative integer: ");
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Subbordinates: {Subbordinates}");
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Subbordinates:{Subbordinates}";
        }
    }
}


namespace EmployeeLib
{
    public class WageEmp : Employee
    {
        private int hours;
        private int rate;

        public WageEmp() : base()
        {
            designation = "Wage";
            hours = 0;
            rate = 0;
        }

        public WageEmp(string name, bool gender, Date birth, string address,
                       int hours, int rate, DepartmentType dept)
            : base(name, gender, birth, address, hours * rate, "Wage", dept)
        {
            this.hours = hours;
            this.rate = rate;
        }

        public int Hours
        {
            get => hours;
            set => hours = value;
        }

        public int Rate
        {
            get => rate;
            set => rate = value;
        }

        public override void Accept()
        {
            designation = "Wage";
            base.Accept();

            Console.Write("Enter hours worked: ");
            while (!int.TryParse(Console.ReadLine(), out hours) || hours < 0)
                Console.Write("Invalid. Enter non-negative integer: ");

            Console.Write("Enter hourly rate: ");
            while (!int.TryParse(Console.ReadLine(), out rate) || rate < 0)
                Console.Write("Invalid. Enter non-negative integer: ");

            salary = hours * rate;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Hours       : {Hours}");
            Console.WriteLine($"Rate (per h): {Rate}");
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Hours:{Hours}, Rate:{Rate}";
        }
    }
}

