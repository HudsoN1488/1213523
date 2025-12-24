using System;
using System.Linq;
using System.Windows.Forms;

namespace DeliveryServiceApp
{
    public partial class CourierForm : Form
    {
        private TabControl tabControl;
        private DataGridView dgvMyOrders;
        private DataGridView dgvAvailableOrders;
        private Button btnTakeOrder;
        private TabPage tabMyOrders;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private TabPage tabAvailable;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private Button btnCompleteOrder;

        public CourierForm()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabMyOrders = new System.Windows.Forms.TabPage();
            this.dgvMyOrders = new System.Windows.Forms.DataGridView();
            this.btnCompleteOrder = new System.Windows.Forms.Button();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabAvailable = new System.Windows.Forms.TabPage();
            this.dgvAvailableOrders = new System.Windows.Forms.DataGridView();
            this.btnTakeOrder = new System.Windows.Forms.Button();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl.SuspendLayout();
            this.tabMyOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyOrders)).BeginInit();
            this.tabAvailable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabMyOrders);
            this.tabControl.Controls.Add(this.tabAvailable);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(604, 326);
            this.tabControl.TabIndex = 0;
            // 
            // tabMyOrders
            // 
            this.tabMyOrders.Controls.Add(this.dgvMyOrders);
            this.tabMyOrders.Controls.Add(this.btnCompleteOrder);
            this.tabMyOrders.Location = new System.Drawing.Point(4, 22);
            this.tabMyOrders.Name = "tabMyOrders";
            this.tabMyOrders.Size = new System.Drawing.Size(596, 300);
            this.tabMyOrders.TabIndex = 0;
            this.tabMyOrders.Text = "Мои заказы";
            // 
            // dgvMyOrders
            // 
            this.dgvMyOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.dgvMyOrders.Location = new System.Drawing.Point(10, 10);
            this.dgvMyOrders.Name = "dgvMyOrders";
            this.dgvMyOrders.ReadOnly = true;
            this.dgvMyOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyOrders.Size = new System.Drawing.Size(547, 179);
            this.dgvMyOrders.TabIndex = 0;
            // 
            // btnCompleteOrder
            // 
            this.btnCompleteOrder.Location = new System.Drawing.Point(8, 225);
            this.btnCompleteOrder.Name = "btnCompleteOrder";
            this.btnCompleteOrder.Size = new System.Drawing.Size(150, 40);
            this.btnCompleteOrder.TabIndex = 1;
            this.btnCompleteOrder.Text = "Завершить доставку";
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Номер";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Дата";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Адрес";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Сумма";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Статус";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // tabAvailable
            // 
            this.tabAvailable.Controls.Add(this.dgvAvailableOrders);
            this.tabAvailable.Controls.Add(this.btnTakeOrder);
            this.tabAvailable.Location = new System.Drawing.Point(4, 22);
            this.tabAvailable.Name = "tabAvailable";
            this.tabAvailable.Size = new System.Drawing.Size(596, 300);
            this.tabAvailable.TabIndex = 1;
            this.tabAvailable.Text = "Доступные заказы";
            // 
            // dgvAvailableOrders
            // 
            this.dgvAvailableOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9});
            this.dgvAvailableOrders.Location = new System.Drawing.Point(10, 10);
            this.dgvAvailableOrders.Name = "dgvAvailableOrders";
            this.dgvAvailableOrders.ReadOnly = true;
            this.dgvAvailableOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAvailableOrders.Size = new System.Drawing.Size(444, 167);
            this.dgvAvailableOrders.TabIndex = 0;
            // 
            // btnTakeOrder
            // 
            this.btnTakeOrder.Location = new System.Drawing.Point(10, 241);
            this.btnTakeOrder.Name = "btnTakeOrder";
            this.btnTakeOrder.Size = new System.Drawing.Size(150, 40);
            this.btnTakeOrder.TabIndex = 1;
            this.btnTakeOrder.Text = "Взять заказ";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "Номер";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.HeaderText = "Дата";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.HeaderText = "Адрес";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.HeaderText = "Сумма";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // CourierForm
            // 
            this.ClientSize = new System.Drawing.Size(604, 326);
            this.Controls.Add(this.tabControl);
            this.Name = "CourierForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Панель курьера";
            this.tabControl.ResumeLayout(false);
            this.tabMyOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyOrders)).EndInit();
            this.tabAvailable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableOrders)).EndInit();
            this.ResumeLayout(false);

        }

        private void LoadOrders()
        {
            // Мои заказы (В пути)
            dgvMyOrders.Rows.Clear();
            var myOrders = Program.DB.Orders.Where(o => o.Status == "В пути").ToList();
            foreach (var order in myOrders)
            {
                dgvMyOrders.Rows.Add(
                    order.OrderNumber,
                    order.OrderDate.ToString("dd.MM.yyyy"),
                    order.Address,
                    order.Amount.ToString("N0") + " руб",
                    order.Status
                );
            }

            // Доступные заказы (Готовится)
            dgvAvailableOrders.Rows.Clear();
            var availableOrders = Program.DB.Orders.Where(o => o.Status == "Готовится").ToList();
            foreach (var order in availableOrders)
            {
                dgvAvailableOrders.Rows.Add(
                    order.OrderNumber,
                    order.OrderDate.ToString("dd.MM.yyyy"),
                    order.Address,
                    order.Amount.ToString("N0") + " руб"
                );
            }
        }

        private void BtnTakeOrder_Click(object sender, EventArgs e)
        {
            if (dgvAvailableOrders.SelectedRows.Count > 0)
            {
                int orderNum = (int)dgvAvailableOrders.SelectedRows[0].Cells[0].Value;
                var order = Program.DB.Orders.FirstOrDefault(o => o.OrderNumber == orderNum);

                if (order != null && order.Status == "Готовится")
                {
                    order.Status = "В пути";
                    order.Courier = "Курьер";
                    LoadOrders();
                    MessageBox.Show($"Заказ №{orderNum} взят в доставку!");
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ");
            }
        }

        private void BtnCompleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvMyOrders.SelectedRows.Count > 0)
            {
                int orderNum = (int)dgvMyOrders.SelectedRows[0].Cells[0].Value;
                var order = Program.DB.Orders.FirstOrDefault(o => o.OrderNumber == orderNum);

                if (order != null && order.Status == "В пути")
                {
                    order.Status = "Доставлен";
                    LoadOrders();
                    MessageBox.Show($"Заказ №{orderNum} доставлен!");
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ");
            }
        }
    }
}