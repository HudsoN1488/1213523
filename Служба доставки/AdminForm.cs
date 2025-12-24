using System;
using System.Linq;
using System.Windows.Forms;

namespace DeliveryServiceApp
{
    public class AdminForm : Form
    {
        public AdminForm()
        {
            // Устанавливаем свойства формы
            this.Text = "Администратор";
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Создаем TabControl
            TabControl tabControl = new TabControl();
            tabControl.Location = new System.Drawing.Point(0, 0);
            tabControl.Size = new System.Drawing.Size(600, 400);

            // === ВКЛАДКА 1: СОТРУДНИКИ ===
            TabPage tabEmployees = new TabPage("Сотрудники");

            // DataGridView для сотрудников
            DataGridView dgvEmployees = new DataGridView();
            dgvEmployees.Location = new System.Drawing.Point(10, 10);
            dgvEmployees.Size = new System.Drawing.Size(560, 280);
            dgvEmployees.Columns.Add("Id", "ID");
            dgvEmployees.Columns.Add("Name", "ФИО");
            dgvEmployees.Columns.Add("Position", "Должность");

            // Заполняем данными
            foreach (var emp in Program.DB.Employees)
            {
                dgvEmployees.Rows.Add(emp.Id, emp.FullName, emp.Position);
            }

            // Кнопка добавления
            Button btnAddEmployee = new Button();
            btnAddEmployee.Text = "Добавить сотрудника";
            btnAddEmployee.Location = new System.Drawing.Point(10, 300);
            btnAddEmployee.Size = new System.Drawing.Size(150, 30);
            btnAddEmployee.Click += (s, e) =>
            {
                AddEmployeeForm addForm = new AddEmployeeForm();
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    // Обновляем таблицу
                    dgvEmployees.Rows.Clear();
                    foreach (var emp in Program.DB.Employees)
                    {
                        dgvEmployees.Rows.Add(emp.Id, emp.FullName, emp.Position);
                    }
                }
            };

            // Добавляем элементы на вкладку
            tabEmployees.Controls.Add(dgvEmployees);
            tabEmployees.Controls.Add(btnAddEmployee);

            // === ВКЛАДКА 2: СМЕНЫ ===
            TabPage tabShifts = new TabPage("Смены");

            // DataGridView для смен
            DataGridView dgvShifts = new DataGridView();
            dgvShifts.Location = new System.Drawing.Point(10, 10);
            dgvShifts.Size = new System.Drawing.Size(560, 320);
            dgvShifts.Columns.Add("Num", "Номер");
            dgvShifts.Columns.Add("Date", "Дата");
            dgvShifts.Columns.Add("Manager", "Менеджер");

            // Заполняем данными
            foreach (var shift in Program.DB.Shifts)
            {
                dgvShifts.Rows.Add(shift.ShiftNumber, shift.Date.ToString("dd.MM.yyyy"), shift.ManagerName);
            }

            tabShifts.Controls.Add(dgvShifts);

            // Добавляем вкладки в TabControl
            tabControl.TabPages.Add(tabEmployees);
            tabControl.TabPages.Add(tabShifts);

            // Добавляем TabControl на форму
            this.Controls.Add(tabControl);
        }
    }
}