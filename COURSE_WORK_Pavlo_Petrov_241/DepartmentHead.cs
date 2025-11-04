using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Tm
{// Клас завідувача, що також успадковує Employee
    public class DepartmentHead : Employee
    {
        public DepartmentHead()
        {
            SalaryRate = 150; // Приклад іншої ставки
        }
        // Перевантажений метод CalculateSalary для різних умов
        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + 300; // Бонус за завідування
        }
    }

}
