using System;
using System.Collections.Generic;
using EmployeeLib;

namespace HRMS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("HRMS Demo - testing EmployeeLib classes");
            var employees = new List<Employee>();

            while (true)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Add Manager");
                Console.WriteLine("3. Add Supervisor");
                Console.WriteLine("4. Add Wage Employee");
                Console.WriteLine("5. List All");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "0":
                        Console.WriteLine("Exiting. Goodbye!");
                        return;
                    case "1":
                        var emp = new Employee();
                        emp.Accept();
                        employees.Add(emp);
                        break;
                    case "2":
                        var mgr = new Manager();
                        mgr.Accept();
                        employees.Add(mgr);
                        break;
                    case "3":
                        var sup = new Supervisor();
                        sup.Accept();
                        employees.Add(sup);
                        break;
                    case "4":
                        var wage = new WageEmp();
                        wage.Accept();
                        employees.Add(wage);
                        break;
                    case "5":
                        Console.WriteLine("\n--- Employees ---");
                        foreach (var e in employees)
                        {
                            Console.WriteLine();
                            e.Print();
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
