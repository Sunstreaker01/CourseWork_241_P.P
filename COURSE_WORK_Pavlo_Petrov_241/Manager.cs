using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Tm
{
    public class Manager : Employee // Клас керівника відділу, що успадковує клас Employee
    {
        public Manager() // Зарплата керівника може бути іншою (фіксована ставка)
        {
            SalaryRate = 80; // Приклад фіксованої ставки
        }
        //  врахування додаткових бонусів для керівників
        //Знов перевизначений метод для нарахування зарплати
        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + 500; // Бонус за керівну посаду
        }
    }

}
