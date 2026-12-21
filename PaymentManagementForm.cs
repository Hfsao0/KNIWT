using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CrochetBusinessApp
{
    public class PaymentManagementForm : Form
    {
        private readonly Database db = new Database();
        private DataGridView grid;
        private TextBox search;
        private Label count, total;
        private readonly Color purple = Color.FromArgb(91, 63, 145);
        private readonly Color dark = Color.FromArgb(55, 39, 92);
        private readonly Color bg = Color.FromArgb(247, 244, 251);

        public PaymentManagementForm()
        {
            Text = "KNIWT | Payment Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1050, 650);
            MinimumSize = new Size(850, 520);
            BackColor = bg;
            BuildUI();
            LoadPayments();
        }

        private void BuildUI()
        {
            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = dark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.RowTemplate.Height = 32;
            Panel host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22, 12, 22, 20), BackColor = bg };
            host.Controls.Add(grid);
            Controls.Add(host);

            Panel summary = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.White };
            count = new Label { Text = "Payments: 0", Location = new Point(25, 17), AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = dark };
            total = new Label { Text = "Total received: Rs. 0.00", Location = new Point(180, 17), AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = purple };
            summary.Controls.Add(count); summary.Controls.Add(total); Controls.Add(summary);

            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = bg };
            Button add = MakeButton("+ Record Payment", purple, Color.White, 150);
            add.Location = new Point(22, 15); add.Click += AddPayment; toolbar.Controls.Add(add);
            Button refresh = MakeButton("Refresh", Color.White, dark, 95);
            refresh.Location = new Point(182, 15); refresh.FlatAppearance.BorderSize = 1;
            refresh.FlatAppearance.BorderColor = Color.FromArgb(210, 200, 225);
            refresh.Click += delegate { LoadPayments(); }; toolbar.Controls.Add(refresh);
            search = new TextBox { Location = new Point(300, 18), Size = new Size(260, 28), Font = new Font("Segoe UI", 10F) };
            search.TextChanged += delegate { LoadPayments(); }; toolbar.Controls.Add(search);
            Label hint = new Label { Text = "Search customer, order ID or method", Location = new Point(570, 21),
                AutoSize = true, ForeColor = Color.Gray }; toolbar.Controls.Add(hint);
            Controls.Add(toolbar);

            Panel header = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = dark };
            Label title = new Label { Text = "Payment Management", Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White, Location = new Point(28, 18), AutoSize = true };
            Label sub = new Label { Text = "Record payments and review payment history",
                ForeColor = Color.FromArgb(225, 216, 239), Location = new Point(32, 62), AutoSize = true };
            header.Controls.Add(title); header.Controls.Add(sub); Controls.Add(header);
        }

        private Button MakeButton(string text, Color back, Color fore, int width)
        {
            return new Button { Text = text, Width = width, Height = 36, FlatStyle = FlatStyle.Flat,
                BackColor = back, ForeColor = fore, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
        }

        private void LoadPayments()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT p.PaymentID, p.OrderID, c.CustomerName, p.PaymentDate, p.Amount, p.PaymentMethod
                      FROM dbo.Payment p
                      INNER JOIN dbo.CustomerOrder o ON p.OrderID = o.OrderID
                      INNER JOIN dbo.Customer c ON o.CustomerID = c.CustomerID
                      WHERE c.CustomerName LIKE @s OR CAST(p.OrderID AS varchar(20)) LIKE @s
                         OR p.PaymentMethod LIKE @s
                      ORDER BY p.PaymentDate DESC, p.PaymentID DESC;", con))
                {
                    cmd.Parameters.AddWithValue("@s", "%" + search.Text.Trim() + "%");
                    DataTable t = new DataTable(); con.Open();
                    using (SqlDataAdapter a = new SqlDataAdapter(cmd)) a.Fill(t);
                    grid.DataSource = t;
                }
                if (grid.Columns["PaymentID"] != null) grid.Columns["PaymentID"].HeaderText = "Payment ID";
                if (grid.Columns["OrderID"] != null) grid.Columns["OrderID"].HeaderText = "Order ID";
                if (grid.Columns["CustomerName"] != null) grid.Columns["CustomerName"].HeaderText = "Customer";
                if (grid.Columns["PaymentDate"] != null) grid.Columns["PaymentDate"].HeaderText = "Date";
                if (grid.Columns["PaymentMethod"] != null) grid.Columns["PaymentMethod"].HeaderText = "Method";
                decimal sum = 0;
                foreach (DataGridViewRow r in grid.Rows) sum += Convert.ToDecimal(r.Cells["Amount"].Value);
                count.Text = "Payments: " + grid.Rows.Count;
                total.Text = "Total received: Rs. " + sum.ToString("N2");
            }
            catch (Exception ex) { MessageBox.Show("Could not load payments.\n" + ex.Message); }
        }

        private void AddPayment(object sender, EventArgs e)
        {
            using (RecordPaymentForm f = new RecordPaymentForm())
                if (f.ShowDialog(this) == DialogResult.OK) LoadPayments();
        }
    }

    public class RecordPaymentForm : Form
    {
        private readonly Database db = new Database();
        private ComboBox orderCombo, methodCombo;
        private DateTimePicker datePicker;
        private TextBox amountBox;
        private Label balanceLabel;
        private readonly Color purple = Color.FromArgb(91, 63, 145);
        private readonly Color dark = Color.FromArgb(55, 39, 92);
        private readonly Color bg = Color.FromArgb(247, 244, 251);

        public RecordPaymentForm()
        {
            Text = "KNIWT | Record Payment";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(500, 440);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; BackColor = bg;
            BuildUI(); LoadOrders();
        }

        private void BuildUI()
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 75, BackColor = dark };
            header.Controls.Add(new Label { Text = "Record Payment", Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.White, Location = new Point(22, 17), AutoSize = true });
            Controls.Add(header);
            AddLabel("Select order", 28, 100);
            orderCombo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(28, 125), Size = new Size(425, 30) };
            orderCombo.SelectedIndexChanged += delegate { UpdateBalance(); }; Controls.Add(orderCombo);
            balanceLabel = new Label { Text = "Remaining balance: Rs. 0.00", Location = new Point(28, 165),
                AutoSize = true, ForeColor = purple, Font = new Font("Segoe UI", 10F, FontStyle.Bold) }; Controls.Add(balanceLabel);
            AddLabel("Payment date", 28, 205);
            datePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(28, 230), Size = new Size(190, 30), Value = DateTime.Today };
            Controls.Add(datePicker);
            AddLabel("Amount (Rs.)", 250, 205);
            amountBox = new TextBox { Location = new Point(250, 230), Size = new Size(203, 30) }; Controls.Add(amountBox);
            AddLabel("Payment method", 28, 275);
            methodCombo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, Location = new Point(28, 300), Size = new Size(425, 30), Text = "Cash" };
            methodCombo.Items.AddRange(new object[] { "Cash", "Bank Transfer", "EasyPaisa", "JazzCash", "Card", "Other" }); Controls.Add(methodCombo);
            Button close = MakeButton("Close", Color.White, dark, 90); close.Location = new Point(218, 350);
            close.Click += delegate { DialogResult = DialogResult.Cancel; Close(); }; Controls.Add(close);
            Button save = MakeButton("Save Payment", purple, Color.White, 135); save.Location = new Point(318, 350);
            save.Click += SavePayment; Controls.Add(save);
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true,
                ForeColor = dark, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
        }

        private Button MakeButton(string text, Color back, Color fore, int width)
        {
            return new Button { Text = text, Width = width, Height = 36, FlatStyle = FlatStyle.Flat,
                BackColor = back, ForeColor = fore, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection con = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT o.OrderID,
                        'Order #' + CAST(o.OrderID AS varchar(20)) + ' | ' + c.CustomerName AS OrderDisplay,
                        o.TotalAmount,
                        ISNULL((SELECT SUM(p.Amount) FROM dbo.Payment p WHERE p.OrderID=o.OrderID),0) AS PaidAmount
                      FROM dbo.CustomerOrder o
                      INNER JOIN dbo.Customer c ON o.CustomerID=c.CustomerID
                      WHERE ISNULL(o.OrderStatus,'') <> 'Cancelled'
                      ORDER BY o.OrderID DESC;", con))
                {
                    DataTable t = new DataTable(); con.Open();
                    using (SqlDataAdapter a = new SqlDataAdapter(cmd)) a.Fill(t);
                    orderCombo.DataSource = t; orderCombo.DisplayMember = "OrderDisplay"; orderCombo.ValueMember = "OrderID";
                }
                UpdateBalance();
            }
            catch (Exception ex) { MessageBox.Show("Could not load orders.\n" + ex.Message); }
        }

        private decimal GetBalance()
        {
            DataRowView r = orderCombo.SelectedItem as DataRowView;
            if (r == null) return 0;
            return Math.Max(0, Convert.ToDecimal(r["TotalAmount"]) - Convert.ToDecimal(r["PaidAmount"]));
        }

        private void UpdateBalance()
        {
            if (balanceLabel != null) balanceLabel.Text = "Remaining balance: Rs. " + GetBalance().ToString("N2");
        }

        private void SavePayment(object sender, EventArgs e)
        {
            if (orderCombo.SelectedValue == null) { MessageBox.Show("Please select an order."); return; }
            decimal amount;
            if (!decimal.TryParse(amountBox.Text.Trim(), out amount) || amount <= 0)
            { MessageBox.Show("Enter a valid payment amount greater than zero."); return; }
            string method = methodCombo.Text.Trim();
            if (method.Length == 0) { MessageBox.Show("Please enter a payment method."); return; }
            decimal balance = GetBalance();
            if (amount > balance)
            { MessageBox.Show("Amount is greater than the remaining balance of Rs. " + balance.ToString("N2") + "."); return; }

            try
            {
                using (SqlConnection con = db.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO dbo.Payment (OrderID, PaymentDate, Amount, PaymentMethod)
                      VALUES (@OrderID, @PaymentDate, @Amount, @PaymentMethod);", con))
                {
                    cmd.Parameters.AddWithValue("@OrderID", Convert.ToInt32(orderCombo.SelectedValue));
                    cmd.Parameters.AddWithValue("@PaymentDate", datePicker.Value.Date);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@PaymentMethod", method);
                    con.Open(); cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Payment recorded successfully.", "KNIWT");
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Could not record payment.\n" + ex.Message); }
        }
    }
}
