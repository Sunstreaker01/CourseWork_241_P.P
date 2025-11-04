using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Data.Common;
using System.Windows.Media;


namespace Tm
{
    public class DatabaseManager : IDisposable
    {
        private readonly string connectionString = "Data Source=employees.db;Version=3;";
        private SQLiteConnection _connection;

        // Метод для підключення до бази даних
        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        // встановлення метода Dispose з інтерфейсу IDisposable
        public void Dispose()
        {
            if (_connection != null)
            {
                _connection.Close();
                _connection.Dispose();
                _connection = null;
            }
        }

        // Метод для створення таблиць Employees та TimeClock
        public void CreateTables()
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                string createEmployeesTable = @"
                CREATE TABLE IF NOT EXISTS Employees (
                    EmployeeId INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Role TEXT NOT NULL,
                    UniqueCode INTEGER NOT NULL,
                    SalaryRate DECIMAL(10, 2),
                    WorkedHours INTEGER DEFAULT 0,
                    Bonus DECIMAL(10, 2) DEFAULT 0,
                    IsActive BOOLEAN DEFAULT 1
                );";

                string createTimeClockTable = @"
                CREATE TABLE IF NOT EXISTS TimeClock (
                    TimeClockId INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL,
                    StartShift DATETIME,
                    EndShift DATETIME,
                    BreakStart DATETIME,
                    BreakEnd DATETIME,
                    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
                );";

                using (var command = new SQLiteCommand(createEmployeesTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SQLiteCommand(createTimeClockTable, connection))
                {
                    command.ExecuteNonQuery();
                }
                Console.WriteLine("Таблиці створено успішно.");
            }
        }

        public void InitializeDatabase()
        {
            CreateTables(); // Створюємо таблиці, якщо вони ще не існують.


            // Перевіряємо, чи є вже записи в таблиці Employees
            if (IsEmployeesTableEmpty())
            {   // Додаємо початкових працівників.
                Console.WriteLine("Таблиця порожня. Додаємо початкові записи.");

                AddEmployee("Іван", "Іванов", "Продавець", 1245, 100, 10, true);
                AddEmployee("Петро", "Петров", "Касир", 1246, 100, 0, true);
                AddEmployee("Олег", "Олегов", "Асистент", 1247, 100, 0, true);
                AddEmployee("Светлана", "Сергіївна", "Завідувач", 1248, 140, 0, true);
                AddEmployee("Анастасія", "Анатоліївна", "Пекар", 1249, 110, 0, true);
                AddEmployee("Марія", "Маріївна", "Старший зміни", 1250, 125, 0, true);
                AddEmployee("Тарас", "Тарасов", "Продавець", 1251, 100, 0, true);
                AddEmployee("Вікторія", "Вікторівна", "Завідувач", 1252, 140, 0, true);
                AddEmployee("Дмитро", "Дмитров", "Охоронець", 1253, 95, 0, true);
                AddEmployee("Олена", "Оленівна", "Старший охоронець", 1254, 115, 0, true);
                AddEmployee("Сергій", "Сергійов", "Старший зміни", 1255, 125, 0, true);
                AddEmployee("Катерина", "Олексіївна", "Адміністратор", 1256, 180, 0, true);
                AddEmployee("Андрій", "Петрович", "Управляючий магазину", 1257, 90, 0, true);
                AddEmployee("Марина", "Сергіївна", "Ст. HR", 1258, 160, 0, true);
                AddEmployee("Олексій", "Олександрович", "Мл.HR", 1259, 140, 0, true);

            }
            else
            {
                Console.WriteLine("Таблиця вже містить записи.");
            }



        }

        // Метод для збереження працівника у базу даних
        public void SaveEmployee(Employee employee)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(@"
                    INSERT INTO Employees (FirstName, LastName, Role, UniqueCode, SalaryRate, WorkedHours, Bonus, IsActive)
                    VALUES (@FirstName, @LastName, @Role, @UniqueCode, @SalaryRate, @WorkedHours, @Bonus, @IsActive)", connection);

                command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                command.Parameters.AddWithValue("@LastName", employee.LastName);
                command.Parameters.AddWithValue("@Role", employee.Role);
                command.Parameters.AddWithValue("@UniqueCode", employee.UniqueCode);
                command.Parameters.AddWithValue("@SalaryRate", employee.SalaryRate);
                command.Parameters.AddWithValue("@WorkedHours", employee.WorkedHours);
                command.Parameters.AddWithValue("@Bonus", employee.Bonus);
                command.Parameters.AddWithValue("@IsActive", employee.IsActive);

                command.ExecuteNonQuery();
            }
        }

        // Метод для оновлення інформації про працівника
        public void UpdateEmployee(Employee employee)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(@"
                    UPDATE Employees
                    SET SalaryRate = @SalaryRate, WorkedHours = @WorkedHours, Bonus = @Bonus, IsActive = @IsActive
                    WHERE UniqueCode = @UniqueCode", connection);

                command.Parameters.AddWithValue("@SalaryRate", employee.SalaryRate);
                command.Parameters.AddWithValue("@WorkedHours", employee.WorkedHours);
                command.Parameters.AddWithValue("@Bonus", employee.Bonus);
                command.Parameters.AddWithValue("@IsActive", employee.IsActive);
                command.Parameters.AddWithValue("@UniqueCode", employee.UniqueCode);

                command.ExecuteNonQuery();
            }
        }



        public List<Employee> LoadEmployees()
        {
            var employees = new List<Employee>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand("SELECT * FROM Employees", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // По полю Role знайдемо співробітника:
                        string role = reader["Role"].ToString();
                        Employee employee;

                        switch (role.ToLower())
                        {
                            case Roles.DepartmentHead:
                            case Roles.SeniorShift:
                            case Roles.Administrator:
                            case Roles.SeniorHR:
                                employee = new DepartmentHead();
                                break;
                            case Roles.Manager:
                                employee = new Manager();
                                break;
                            default:
                                employee = new Employee();
                                break;
                        }

                        // Заповнили дані співробітника  //Console.WriteLine($"Невідома роль: {role}. Додаємо як звичайного працівника.");
                        employee.FirstName = reader["FirstName"]?.ToString() ?? "Невідомо";
                        employee.LastName = reader["LastName"]?.ToString() ?? "Невідомо";
                        employee.Role = role;
                        employee.UniqueCode = reader["UniqueCode"] != DBNull.Value
                                              ? Convert.ToInt32(reader["UniqueCode"]) : 0;
                        employee.SalaryRate = reader["SalaryRate"] != DBNull.Value
                                              ? Convert.ToDecimal(reader["SalaryRate"]) : 0;
                        employee.WorkedHours = reader["WorkedHours"] != DBNull.Value
                                               ? Convert.ToInt32(reader["WorkedHours"]) : 0;
                        employee.Bonus = reader["Bonus"] != DBNull.Value
                                         ? Convert.ToDecimal(reader["Bonus"]) : 0;
                        employee.IsActive = reader["IsActive"] != DBNull.Value
                                            && Convert.ToBoolean(reader["IsActive"]);

                        employees.Add(employee);
                    }
                }
            }
            return employees;
        }

        public void AddEmployee(string firstName, string lastName, string role, int uniqueCode, decimal salaryRate, decimal bonus, bool isActive)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(@"
            INSERT INTO Employees (FirstName, LastName, Role, UniqueCode, SalaryRate, Bonus, IsActive)
            VALUES (@FirstName, @LastName, @Role, @UniqueCode, @SalaryRate, @Bonus, @IsActive)", connection);

                command.Parameters.AddWithValue("@FirstName", firstName);
                command.Parameters.AddWithValue("@LastName", lastName);
                command.Parameters.AddWithValue("@Role", role);
                command.Parameters.AddWithValue("@UniqueCode", uniqueCode);
                command.Parameters.AddWithValue("@SalaryRate", salaryRate);
                command.Parameters.AddWithValue("@Bonus", bonus);
                command.Parameters.AddWithValue("@IsActive", isActive);

                command.ExecuteNonQuery();
            }
        }

        public bool DeleteEmployee(int uniqueCode)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = "DELETE FROM Employees WHERE UniqueCode = @UniqueCode";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UniqueCode", uniqueCode);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        private bool IsEmployeesTableEmpty()
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand("SELECT COUNT(*) FROM Employees", connection);
                var count = Convert.ToInt32(command.ExecuteScalar());  // Повертає кількість записів
                return count == 0;  // Якщо записів немає, повертаємо true
            }
        }


    }
}


// Метод для завантаження працівників із бази даних
/*public List<Employee> LoadEmployees()
{
    var employees = new List<Employee>();

    using (var connection = GetConnection())
    {
        connection.Open();
        var command = new SQLiteCommand("SELECT * FROM Employees", connection);

        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                // Визначення типу працівника на основі поля Role
                string role = reader["Role"].ToString();
                Employee employee;

                if (role == "Manager")
                {
                    employee = new Manager();
                }
                else if (role == "DepartmentHead")
                {
                    employee = new DepartmentHead();
                }
                else
                {
                    employee = new Employee();
                }

                // Заповнення властивостей працівника
                employee.FirstName = reader["FirstName"].ToString();
                employee.LastName = reader["LastName"].ToString();
                employee.UniqueCode = Convert.ToInt32(reader["UniqueCode"]);
                employee.SalaryRate = Convert.ToDecimal(reader["SalaryRate"]);
                employee.WorkedHours = Convert.ToInt32(reader["WorkedHours"]);
                employee.Bonus = Convert.ToDecimal(reader["Bonus"]);
                employee.IsActive = Convert.ToBoolean(reader["IsActive"]);

                employees.Add(employee);
            }
        }
    }
    return employees;



-----


                        // Заповнили дані співробітника
                        employee.FirstName = reader["FirstName"].ToString();
                        employee.LastName = reader["LastName"].ToString();
                        employee.Role = role;
                        employee.UniqueCode = Convert.ToInt32(reader["UniqueCode"]);
                        employee.SalaryRate = Convert.ToDecimal(reader["SalaryRate"]);
                        employee.WorkedHours = Convert.ToInt32(reader["WorkedHours"]);
                        employee.Bonus = reader["Bonus"] != DBNull.Value
                                 ? Convert.ToDecimal(reader["Bonus"]) : 0;
                        employee.IsActive = Convert.ToBoolean(reader["IsActive"]);

                        employees.Add(employee);

   // Заповнення властивостей працівника з перевіркою
                employee.FirstName = reader["FirstName"]?.ToString() ?? "Невідомо";
                employee.LastName = reader["LastName"]?.ToString() ?? "Невідомо";
                employee.Role = role;
                employee.UniqueCode = reader["UniqueCode"] != DBNull.Value 
                                      ? Convert.ToInt32(reader["UniqueCode"]) : 0;
                employee.SalaryRate = reader["SalaryRate"] != DBNull.Value 
                                      ? Convert.ToDecimal(reader["SalaryRate"]) : 0;
                employee.WorkedHours = reader["WorkedHours"] != DBNull.Value 
                                       ? Convert.ToInt32(reader["WorkedHours"]) : 0;
                employee.Bonus = reader["Bonus"] != DBNull.Value 
                                 ? Convert.ToDecimal(reader["Bonus"]) : 0;
                employee.IsActive = reader["IsActive"] != DBNull.Value 
                                    && Convert.ToBoolean(reader["IsActive"]);

                employees.Add(employee);
            }
        }
    }

    return employees;
}
}



------



    // Перевіряємо, чи є вже записи в таблиці Employees
    if (IsEmployeesTableEmpty())
    {
        Console.WriteLine("Таблиця порожня. Додаємо початкові записи.");
        AddInitialEmployees();  // Заповнюємо таблицю працівниками лише при першому запуску
    }
    else
    {
        Console.WriteLine("Таблиця вже містить записи.");
    }
*/
