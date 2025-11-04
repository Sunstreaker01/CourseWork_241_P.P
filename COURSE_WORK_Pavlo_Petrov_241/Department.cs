using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Tm
{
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

}
