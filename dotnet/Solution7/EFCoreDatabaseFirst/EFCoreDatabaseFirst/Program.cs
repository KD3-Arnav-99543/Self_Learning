
using System;
using System.Linq;
using EFCoreDatabaseFirst.Models;

namespace EFCoreDatabaseFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== EMPLOYEE MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. View Employees");
                Console.WriteLine("3. Update Employee");
                Console.WriteLine("4. Delete Employee");
                Console.WriteLine("5. Exit");

                Console.Write("Enter choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddEmployee();
                        break;
                    case 2:
                        ViewEmployees();
                        break;
                    case 3:
                        UpdateEmployee();
                        break;
                    case 4:
                        DeleteEmployee();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        static void AddEmployee()
        {
            using (MyDbContext db = new MyDbContext())
            {
                Employee emp = new Employee();

                Console.Write("Enter Name: ");
                emp.Name = Console.ReadLine();

                Console.Write("Enter Address: ");
                emp.Address = Console.ReadLine();

                Console.Write("Enter Salary: ");
                emp.Salary = Convert.ToDecimal(Console.ReadLine());

                db.Employees.Add(emp);
                db.SaveChanges();

                Console.WriteLine("Employee Added Successfully!");
            }
        }

        static void ViewEmployees()
        {
            using (MyDbContext db = new MyDbContext())
            {
                var employees = db.Employees.ToList();

                foreach (var emp in employees)
                {
                    Console.WriteLine(
                        $"{emp.Id} | {emp.Name} | {emp.Address} | {emp.Salary}");
                }
            }
        }

        static void UpdateEmployee()
        {
            using (MyDbContext db = new MyDbContext())
            {
                Console.Write("Enter Employee ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Employee emp = db.Employees.Find(id);

                if (emp != null)
                {
                    Console.Write("New Name: ");
                    emp.Name = Console.ReadLine();

                    Console.Write("New Address: ");
                    emp.Address = Console.ReadLine();

                    Console.Write("New Salary: ");
                    emp.Salary = Convert.ToDecimal(Console.ReadLine());

                    db.SaveChanges();
                    Console.WriteLine("Employee Updated Successfully!");
                }
                else
                {
                    Console.WriteLine("Employee Not Found!");
                }
            }
        }

        static void DeleteEmployee()
        {
            using (MyDbContext db = new MyDbContext())
            {
                Console.Write("Enter Employee ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Employee emp = db.Employees.Find(id);

                if (emp != null)
                {
                    db.Employees.Remove(emp);
                    db.SaveChanges();

                    Console.WriteLine("Employee Deleted Successfully!");
                }
                else
                {
                    Console.WriteLine("Employee Not Found!");
                }
            }
        }
    }
}
