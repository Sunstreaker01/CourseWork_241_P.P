using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Tm
{// Клас магазину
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

}
