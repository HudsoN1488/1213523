using System;
using System.Windows.Forms;

namespace DeliveryServiceApp
{
    public partial class AddEmployeeForm : Form
    {
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private ComboBox cmbPosition;

        public AddEmployeeForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Добавление сотрудника";
            this.Size = new System.Drawing.Size(320, 280);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            // Фамилия
            Label lblLastName = new Label();
            lblLastName.Text = "Фамилия:";
            lblLastName.Location = new System.Drawing.Point(20, 20);

            txtLastName = new TextBox();
            txtLastName.Location = new System.Drawing.Point(120, 17);
            txtLastName.Size = new System.Drawing.Size(150, 20);

            // Имя
            Label lblFirstName = new Label();
            lblFirstName.Text = "Имя:";
            lblFirstName.Location = new System.Drawing.Point(20, 50);

            txtFirstName = new TextBox();
            txtFirstName.Location = new System.Drawing.Point(120, 47);
            txtFirstName.Size = new System.Drawing.Size(150, 20);

            // Отчество
            Label lblMiddleName = new Label();
            lblMiddleName.Text = "Отчество:";
            lblMiddleName.Location = new System.Drawing.Point(20, 80);

            txtMiddleName = new TextBox();
            txtMiddleName.Location = new System.Drawing.Point(120, 77);
            txtMiddleName.Size = new System.Drawing.Size(150, 20);

            // Логин
            Label lblLogin = new Label();
            lblLogin.Text = "Логин:";
            lblLogin.Location = new System.Drawing.Point(20, 110);

            txtLogin = new TextBox();
            txtLogin.Location = new System.Drawing.Point(120, 107);
            txtLogin.Size = new System.Drawing.Size(150, 20);

            // Пароль
            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Location = new System.Drawing.Point(20, 140);

            txtPassword = new TextBox();
            txtPassword.Location = new System.Drawing.Point(120, 137);
            txtPassword.Size = new System.Drawing.Size(150, 20);
            txtPassword.PasswordChar = '*';

            // Должность
            Label lblPosition = new Label();
            lblPosition.Text = "Должность:";
            lblPosition.Location = new System.Drawing.Point(20, 170);

            cmbPosition = new ComboBox();
            cmbPosition.Location = new System.Drawing.Point(120, 167);
            cmbPosition.Size = new System.Drawing.Size(150, 21);
            cmbPosition.Items.AddRange(new string[] { "Администратор", "Менеджер", "Курьер" });
            cmbPosition.SelectedIndex = 0;

            // Кнопка
            Button btnAdd = new Button();
            btnAdd.Text = "Добавить";
            btnAdd.Location = new System.Drawing.Point(120, 200);
            btnAdd.Size = new System.Drawing.Size(100, 30);
            btnAdd.Click += BtnAdd_Click;

            this.Controls.Add(lblLastName);
            this.Controls.Add(txtLastName);
            this.Controls.Add(lblFirstName);
            this.Controls.Add(txtFirstName);
            this.Controls.Add(lblMiddleName);
            this.Controls.Add(txtMiddleName);
            this.Controls.Add(lblLogin);
            this.Controls.Add(txtLogin);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblPosition);
            this.Controls.Add(cmbPosition);
            this.Controls.Add(btnAdd);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!");
                return;
            }

            Program.DB.Employees.Add(new EmployeeData
            {
                Id = Program.DB.GetNextEmployeeId(),
                LastName = txtLastName.Text,
                FirstName = txtFirstName.Text,
                MiddleName = txtMiddleName.Text,
                Login = txtLogin.Text,
                Password = txtPassword.Text,
                Position = cmbPosition.SelectedItem.ToString(),
                Status = "Активен"
            });

            MessageBox.Show("Сотрудник добавлен!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}