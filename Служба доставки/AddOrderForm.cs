using System;
using System.Windows.Forms;

namespace DeliveryServiceApp
{
    public partial class AddOrderForm : Form
    {
        private TextBox txtAddress;
        private TextBox txtAmount;
        private Button btnAdd;

        public AddOrderForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Новый заказ";
            this.Size = new System.Drawing.Size(300, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label lblAddress = new Label();
            lblAddress.Text = "Адрес:";
            lblAddress.Location = new System.Drawing.Point(20, 30);
            lblAddress.Size = new System.Drawing.Size(50, 20);

            txtAddress = new TextBox();
            txtAddress.Location = new System.Drawing.Point(80, 27);
            txtAddress.Size = new System.Drawing.Size(180, 20);
            txtAddress.Text = "ул. Примерная, 1";

            Label lblAmount = new Label();
            lblAmount.Text = "Сумма:";
            lblAmount.Location = new System.Drawing.Point(20, 70);
            lblAmount.Size = new System.Drawing.Size(50, 20);

            txtAmount = new TextBox();
            txtAmount.Location = new System.Drawing.Point(80, 67);
            txtAmount.Size = new System.Drawing.Size(180, 20);
            txtAmount.Text = "5000";

            btnAdd = new Button();
            btnAdd.Text = "Добавить";
            btnAdd.Location = new System.Drawing.Point(100, 110);
            btnAdd.Size = new System.Drawing.Size(80, 30);
            btnAdd.Click += BtnAdd_Click;

            this.Controls.Add(lblAddress);
            this.Controls.Add(txtAddress);
            this.Controls.Add(lblAmount);
            this.Controls.Add(txtAmount);
            this.Controls.Add(btnAdd);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                Program.DB.Orders.Add(new OrderData
                {
                    OrderNumber = Program.DB.GetNextOrderNumber(),
                    OrderDate = DateTime.Now,
                    Address = txtAddress.Text,
                    Amount = amount,
                    Status = "Готовится"
                });

                MessageBox.Show("Заказ добавлен!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму!");
            }
        }
    }
}