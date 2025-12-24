using System;
using System.Linq;
using System.Windows.Forms;

namespace DeliveryServiceApp
{
    public class ManagerForm : Form
    {
        private DataGridView dgvOrders;
        private Button btnAddOrder;
        private Button btnChangeStatus;

        public ManagerForm()
        {
            CreateForm();
            LoadOrders();
        }

        private void CreateForm()
        {
            this.Text = "Менеджер - Заказы";
            this.Size = new System.Drawing.Size(700, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Таблица
            dgvOrders = new DataGridView();
            dgvOrders.Location = new System.Drawing.Point(20, 20);
            dgvOrders.Size = new System.Drawing.Size(650, 250);
            dgvOrders.ReadOnly = true;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvOrders.Columns.Add("colNumber", "Номер");
            dgvOrders.Columns.Add("colDate", "Дата заказа");
            dgvOrders.Columns.Add("colAddress", "Адрес");
            dgvOrders.Columns.Add("colAmount", "Сумма");
            dgvOrders.Columns.Add("colStatus", "Статус");

            // Кнопки
            btnAddOrder = new Button();
            btnAddOrder.Text = "Добавить заказ";
            btnAddOrder.Location = new System.Drawing.Point(20, 290);
            btnAddOrder.Size = new System.Drawing.Size(120, 40);
            btnAddOrder.Click += BtnAddOrder_Click;

            btnChangeStatus = new Button();
            btnChangeStatus.Text = "Изменить статус";
            btnChangeStatus.Location = new System.Drawing.Point(150, 290);
            btnChangeStatus.Size = new System.Drawing.Size(120, 40);
            btnChangeStatus.Click += BtnChangeStatus_Click;

            this.Controls.Add(dgvOrders);
            this.Controls.Add(btnAddOrder);
            this.Controls.Add(btnChangeStatus);
        }

        private void LoadOrders()
        {
            dgvOrders.Rows.Clear();
            foreach (var order in Program.DB.Orders)
            {
                dgvOrders.Rows.Add(
                    order.OrderNumber,
                    order.OrderDate.ToString("dd.MM.yyyy"),
                    order.Address,
                    order.Amount.ToString("N0") + " руб",
                    order.Status
                );
            }
        }

        private void BtnAddOrder_Click(object sender, EventArgs e)
        {
            using (AddOrderForm form = new AddOrderForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void BtnChangeStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                int orderNum = (int)dgvOrders.SelectedRows[0].Cells[0].Value;
                var order = Program.DB.Orders.FirstOrDefault(o => o.OrderNumber == orderNum);

                if (order != null)
                {
                    using (Form statusForm = new Form())
                    {
                        statusForm.Text = "Изменить статус";
                        statusForm.Size = new System.Drawing.Size(200, 130);
                        statusForm.StartPosition = FormStartPosition.CenterParent;

                        ComboBox cmb = new ComboBox();
                        cmb.Items.AddRange(new string[] { "Готовится", "В пути", "Доставлен", "Отменен" });
                        cmb.SelectedItem = order.Status;
                        cmb.Location = new System.Drawing.Point(20, 20);
                        cmb.Size = new System.Drawing.Size(150, 21);

                        Button btnOk = new Button();
                        btnOk.Text = "OK";
                        btnOk.DialogResult = DialogResult.OK;
                        btnOk.Location = new System.Drawing.Point(40, 60);
                        btnOk.Size = new System.Drawing.Size(50, 25);

                        Button btnCancel = new Button();
                        btnCancel.Text = "Отмена";
                        btnCancel.DialogResult = DialogResult.Cancel;
                        btnCancel.Location = new System.Drawing.Point(100, 60);
                        btnCancel.Size = new System.Drawing.Size(50, 25);

                        statusForm.Controls.Add(cmb);
                        statusForm.Controls.Add(btnOk);
                        statusForm.Controls.Add(btnCancel);

                        if (statusForm.ShowDialog() == DialogResult.OK)
                        {
                            order.Status = cmb.SelectedItem.ToString();
                            LoadOrders();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ");
            }
        }
    }
}