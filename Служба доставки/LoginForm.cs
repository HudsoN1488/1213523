using System;
using System.Windows.Forms;

namespace DeliveryServiceApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Авторизация - Служба доставки";
            this.Size = new System.Drawing.Size(350, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblRole = new Label();
            lblRole.Text = "Выбор роли:";
            lblRole.Location = new System.Drawing.Point(50, 30);
            lblRole.Size = new System.Drawing.Size(69, 13);

            ComboBox cmbRole = new ComboBox();
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Location = new System.Drawing.Point(125, 27);
            cmbRole.Size = new System.Drawing.Size(150, 21);
            cmbRole.Items.AddRange(new string[] { "Администратор", "Менеджер", "Курьер" });
            cmbRole.SelectedIndex = 0;

            Label lblLogin = new Label();
            lblLogin.Text = "Логин:";
            lblLogin.Location = new System.Drawing.Point(78, 70);
            lblLogin.Size = new System.Drawing.Size(41, 13);

            TextBox txtLogin = new TextBox();
            txtLogin.Location = new System.Drawing.Point(125, 67);
            txtLogin.Size = new System.Drawing.Size(150, 20);
            txtLogin.Text = "admin";

            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Location = new System.Drawing.Point(71, 110);
            lblPassword.Size = new System.Drawing.Size(48, 13);

            TextBox txtPassword = new TextBox();
            txtPassword.Location = new System.Drawing.Point(125, 107);
            txtPassword.Size = new System.Drawing.Size(150, 20);
            txtPassword.PasswordChar = '*';
            txtPassword.Text = "admin123";

            Button btnLogin = new Button();
            btnLogin.Text = "Вход";
            btnLogin.Location = new System.Drawing.Point(75, 150);
            btnLogin.Size = new System.Drawing.Size(100, 30);
            btnLogin.Click += (s, e) =>
            {
                string role = cmbRole.SelectedItem.ToString();
                string login = txtLogin.Text;
                string password = txtPassword.Text;

                var employee = Program.DB.Authenticate(login, password, role);

                if (employee != null)
                {
                    MessageBox.Show($"Добро пожаловать, {employee.FullName}!", "Успешный вход");

                    this.Hide();

                    if (role == "Администратор")
                    {
                        AdminForm adminForm = new AdminForm();
                        adminForm.Show();
                    }
                    else if (role == "Менеджер")
                    {
                        ManagerForm managerForm = new ManagerForm();
                        managerForm.Show();
                    }
                    else if (role == "Курьер")
                    {
                        CourierForm courierForm = new CourierForm();
                        courierForm.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин, пароль или роль!", "Ошибка");
                }
            };

            Button btnRegister = new Button();
            btnRegister.Text = "Регистрация";
            btnRegister.Location = new System.Drawing.Point(185, 150);
            btnRegister.Size = new System.Drawing.Size(100, 30);
            btnRegister.Click += (s, e) =>
            {
                if (cmbRole.SelectedItem.ToString() == "Администратор")
                {
                    AddEmployeeForm form = new AddEmployeeForm();
                    form.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Регистрация доступна только администраторам", "Информация");
                }
            };

            this.Controls.Add(lblRole);
            this.Controls.Add(cmbRole);
            this.Controls.Add(lblLogin);
            this.Controls.Add(txtLogin);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);
        }
    }
}