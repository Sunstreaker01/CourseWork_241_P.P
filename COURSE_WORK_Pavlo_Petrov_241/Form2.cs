using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Tm
{
    public partial class Form2 : Form
    {

        [DllImport("kernel32.dll")]
        private static extern bool FreeConsole();
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
        public Form2()
        {
            TestDatabaseConnection();
            InitializeComponent();
            // Ініціалізація бази даних та створення таблиць
        }

        private void Form2_Load_1(object sender, EventArgs e)
        {
            LoadEmployees(); // Завантаження працівників під час завантаження форми
        }
        private void TestDatabaseConnection()
        {
            try
            {
                using (var connection = new SQLiteConnection("Data Source=employees.db;Version=3;"))
                {
                    connection.Open();
                    MessageBox.Show("З'єднання з базою встановлено.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка підключення: {ex.Message}");
            }
        }

        private void LoadEmployees()
        {
            try
            {
                var employees = Employee.LoadAll(); // Виклик методу для завантаження працівників

                // Встановлення джерела даних для DataGridView
                dataGridView1.DataSource = employees;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження даних: {ex.Message}");
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem is Employee employee)
                {
                    employee.Update(); // Зберігаємо зміни у базі
                }
            }
            LoadEmployees();
            MessageBox.Show("Зміни збережено.");

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            // Перевіряємо, так би мовити, чи вибрано рядок у DataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Отримуємо вибраного працівника з DataGridView(таблиці)
                var selectedEmployee = (Employee)dataGridView1.SelectedRows[0].DataBoundItem;

                // перевірка на роль керуючого
                if (selectedEmployee is Manager)
                {
                    MessageBox.Show("Неможливо видалити працівника з роллю 'Manager'.");
                    return; // тут виходимо з методу, якщо роль керуючого
                }

                // Підтвердження видалення
                var confirmResult = MessageBox.Show(
                    $"Ви впевнені, що хочете видалити працівника {selectedEmployee.FirstName} {selectedEmployee.LastName}?",
                    "Підтвердження видалення",
                    MessageBoxButtons.YesNo);

                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        // Викликаємо наш метод для видалення з бази даних
                        using (var dbManager = new DatabaseManager())
                        {
                            bool isDeleted = dbManager.DeleteEmployee(selectedEmployee.UniqueCode);

                            if (isDeleted)
                            {
                                // Видаляємо працівника з DataGridView
                                /*dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                                MessageBox.Show("Працівника видалено.");*/
                                // Після видалення працівника з бази оновлюємо джерело даних DataGridView
                                // Видаляємо працівника з DataGridView
                                dataGridView1.DataSource = null;  // Спершу скидаємо джерело даних
                                var employees = Employee.LoadAll(); // Завантажуємо оновлений список працівників
                                dataGridView1.DataSource = employees; // Встановлюємо новий список як джерело 
                                MessageBox.Show("Працівника видалено.");
                            }
                            else
                            {
                                MessageBox.Show("Не вдалося видалити працівника.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Помилка видалення: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть працівника для видалення.");
            }
        }

        private void ЗакритиКонсольToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FreeConsole();
        }

        private void ВідкритиКонсольToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllocConsole();
        }

       
    }
}
//readonly