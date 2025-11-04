using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Tm
{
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

        public virtual decimal CalculateSalary()
        {
            return WorkedHours * SalaryRate + Bonus;
        }

        public void StartShift()
        {
            TimeRecords.Add(new TimeClock { Start = DateTime.Now });
            Console.WriteLine("Зміна розпочата.");
        }

        public void EndShift()
        {
            var lastRecord = TimeRecords.LastOrDefault();
            if (lastRecord != null)
            {
                lastRecord.End = DateTime.Now;
                CalculateWorkedHours(lastRecord);
                Console.WriteLine("Зміна завершена.");
            }
            Update(); // Оновление данных в базі
        }

        private void CalculateWorkedHours(TimeClock record)
        {
            var totalShift = (record.End - record.Start).TotalHours;
            var breakTime = (record.BreakEnd - record.BreakStart).TotalHours;
            WorkedHours += (int)(totalShift - breakTime);
        }

        public void Save()
        {
            using (var dbManager = new DatabaseManager())
            {
                dbManager.SaveEmployee(this);
            }
        }

        public void Update()
        {
            using (var dbManager = new DatabaseManager())
            {
                dbManager.UpdateEmployee(this);
            }
        }

        public static List<Employee> LoadAll()
        {
            using (var dbManager = new DatabaseManager())
            {
                return dbManager.LoadEmployees();
            }
        }
    }

}

