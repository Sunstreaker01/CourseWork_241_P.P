using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SQLite;
using System.Runtime.InteropServices;
using System.Text;

namespace Tm
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            AllocConsole();
            Console.OutputEncoding = UTF8Encoding.UTF8;
            Console.WriteLine("Таблиці створюються...");

            // Ініціалізація бази даних
            using (var dbManager = new DatabaseManager())
            {
                dbManager.InitializeDatabase();
            }

            Console.WriteLine("База даних ініціалізована.");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Form1());
            Application.Run(new Form2());
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        private static extern bool AllocConsole(); // Відкриває консоль
    }
}


/*

// Базовий клас для всіх працівників
public class Employee
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Role { get; set; } 
    public int UniqueCode { get; set; } 
    public decimal SalaryRate { get; set; }
    public int WorkedHours { get; set; } = 0; 
    public decimal Bonus { get; set; } = 0; 
    public bool IsActive { get; set; } = true; 
    public List<TimeClock> TimeRecords { get; set; } = new List<TimeClock>();

    // Віртуальний метод для нарахування зарплати
    public virtual decimal CalculateSalary()
    {
        return WorkedHours * SalaryRate + Bonus;
    }

    public void StartShift()
    {
        TimeRecords.Add(new TimeClock { Start = DateTime.Now });
    }

    public void StartBreak()
    {
        TimeClock lastRecord = TimeRecords.Last();
        lastRecord.BreakStart = DateTime.Now;
    }

    public void EndBreak()
    {
        TimeClock lastRecord = TimeRecords.Last();
        lastRecord.BreakEnd = DateTime.Now;
    }

    public void EndShift()
    {
        TimeClock lastRecord = TimeRecords.Last();
        lastRecord.End = DateTime.Now;
        CalculateWorkedHours(lastRecord);
    }

    // Приватний метод для обчислення відпрацьованих годин
    private void CalculateWorkedHours(TimeClock record)
    {
        var totalShift = (record.End - record.Start).TotalHours;
        var breakTime = (record.BreakEnd - record.BreakStart).TotalHours;
        WorkedHours += (int)(totalShift - breakTime);
    }
}

// Клас керівника відділу, що успадковує клас Employee
public class Manager : Employee
{
    public Manager()
    {
        // Зарплата керівника може бути іншою (фіксована ставка)
        SalaryRate = 80; // Приклад фіксованої ставки
    }

    // Перевизначений метод для нарахування зарплати
    public override decimal CalculateSalary()
    {
        // Може враховувати додаткові бонуси для керівників
        return base.CalculateSalary() + 500; // Бонус за керівну посаду
    }
}

// Клас завідувача, що також успадковує Employee
public class DepartmentHead : Employee
{
    public DepartmentHead()
    {
        SalaryRate = 70; // Приклад іншої ставки
    }

    // Перевантажений метод CalculateSalary для різних умов
    public override decimal CalculateSalary()
    {
        return base.CalculateSalary() + 300; // Бонус за завідування
    }
}

// Клас для обліку часу
public class TimeClock
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public DateTime BreakStart { get; set; }
    public DateTime BreakEnd { get; set; }
}

// Клас відділу
public class Department
{
    public string DepartmentName { get; set; }
    public List<Employee> Employees { get; set; } = new List<Employee>();

    // Метод для додавання працівника
    public void AddEmployee(Employee employee)
    {
        Employees.Add(employee);
    }

    // Метод для нарахування зарплати працівникам у відділі
    public decimal CalculateDepartmentSalary()
    {
        decimal totalSalary = 0;
        foreach (var employee in Employees)
        {
            totalSalary += employee.CalculateSalary();
        }
        return totalSalary;
    }
}

// Клас магазину
public class Store
{
    public string StoreName { get; set; }
    public List<Department> Departments { get; set; } = new List<Department>();

    // Метод для додавання відділу
    public void AddDepartment(Department department)
    {
        Departments.Add(department);
    }

    // Метод для нарахування загальної зарплати по всьому магазину
    public decimal CalculateTotalSalary()
    {
        decimal totalSalary = 0;
        foreach (var department in Departments)
        {
            totalSalary += department.CalculateDepartmentSalary();
        }
        return totalSalary;
    }
}

*/