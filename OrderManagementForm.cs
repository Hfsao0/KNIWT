using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CrochetBusinessApp
{
    public class OrderManagementForm : Form
    {
        private readonly Database database = new Database();
        private DataGridView ordersGrid;
        private DataGridView detailsGrid;
        private Label countLabel;
        private Label totalLabel;
        private TextBox searchBox;

        private readonly Color purple = Color.FromArgb(91, 63, 145);
        private readonly Color darkPurple = Color.FromArgb(55, 39, 92);
        private readonly Color pink = Color.FromArgb(238, 174, 202);
        private readonly Color background = Color.FromArgb(247, 244, 251);

        public OrderManagementForm()
        {
            Text = "KNIWT | Order Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1120, 720);
            MinimumSize = new Size(950, 620);
            BackColor = background;
            Font = new Font("Segoe UI", 9F);

            BuildInterface();
            LoadOrders();
        }

        private void BuildInterface()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 100;
            header.BackColor = darkPurple;
            Controls.Add(header);

            Label heading = new Label();
            heading.Text = "Order Management";
            heading.ForeColor = Color.White;
            heading.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            heading.Location = new Point(28, 18);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Create, view and manage customer orders";
            subtitle.ForeColor = Color.FromArgb(225, 216, 239);
            subtitle.Location = new Point(32, 62);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            Panel toolbar = new Panel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 66;
            toolbar.Padding = new Padding(22, 13, 22, 10);
            toolbar.BackColor = background;
            Controls.Add(toolbar);

            Button addButton = MakeButton("+ New Order", purple, Color.White, 125);
            addButton.Location = new Point(22, 13);
            addButton.Click += AddOrder_Click;
            toolbar.Controls.Add(addButton);

            Button refreshButton = MakeButton("Refresh", Color.White, darkPurple, 95);
            refreshButton.Location = new Point(158, 13);
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(210, 200, 225);
            refreshButton.Click += delegate { LoadOrders(); };
            toolbar.Controls.Add(refreshButton);

            searchBox = new TextBox();
            searchBox.Location = new Point(275, 17);
            searchBox.Size = new Size(250, 28);
            searchBox.Font = new Font("Segoe UI", 10F);
            searchBox.TextChanged += delegate { LoadOrders(); };
            toolbar.Controls.Add(searchBox);

            Label searchLabel = new Label();
            searchLabel.Text = "Search customer or order ID";
            searchLabel.ForeColor = Color.Gray;
            searchLabel.Location = new Point(535, 19);
            searchLabel.AutoSize = true;
            toolbar.Controls.Add(searchLabel);

            Panel summary = new Panel();
            summary.Dock = DockStyle.Top;
            summary.Height = 54;
            summary.Padding = new Padding(25, 8, 20, 5);
            summary.BackColor = Color.White;
            Controls.Add(summary);

            countLabel = new Label();
            countLabel.Text = "Orders: 0";
            countLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            countLabel.ForeColor = darkPurple;
            countLabel.Location = new Point(25, 15);
            countLabel.AutoSize = true;
            summary.Controls.Add(countLabel);

            totalLabel = new Label();
            totalLabel.Text = "Selected order total: Rs. 0";
            totalLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            totalLabel.ForeColor = purple;
            totalLabel.Location = new Point(180, 16);
            totalLabel.AutoSize = true;
            summary.Controls.Add(totalLabel);

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Horizontal;
            split.SplitterDistance = 315;
            split.BackColor = background;
            split.Panel1.Padding = new Padding(20, 14, 20, 8);
            split.Panel2.Padding = new Padding(20, 8, 20, 18);
            Controls.Add(split);

            Label ordersTitle = new Label();
            ordersTitle.Text = "CUSTOMER ORDERS";
            ordersTitle.Dock = DockStyle.Top;
            ordersTitle.Height = 28;
            ordersTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ordersTitle.ForeColor = darkPurple;
            split.Panel1.Controls.Add(ordersTitle);

            ordersGrid = MakeGrid();
            ordersGrid.Dock = DockStyle.Fill;
            ordersGrid.SelectionChanged += OrdersGrid_SelectionChanged;
            split.Panel1.Controls.Add(ordersGrid);

            Panel detailHeader = new Panel();
            detailHeader.Dock = DockStyle.Top;
            detailHeader.Height = 30;
            split.Panel2.Controls.Add(detailHeader);

            Label detailTitle = new Label();
            detailTitle.Text = "ORDER ITEMS";
            detailTitle.Dock = DockStyle.Left;
            detailTitle.Width = 180;
            detailTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            detailTitle.ForeColor = darkPurple;
            detailHeader.Controls.Add(detailTitle);

            Button cancelButton = MakeButton("Cancel Selected Order", Color.FromArgb(190, 65, 91), Color.White, 170);
            cancelButton.Dock = DockStyle.Right;
            cancelButton.Height = 28;
            cancelButton.Click += CancelOrder_Click;
            detailHeader.Controls.Add(cancelButton);

            detailsGrid = MakeGrid();
            detailsGrid.Dock = DockStyle.Fill;
            split.Panel2.Controls.Add(detailsGrid);
        }

        private Button MakeButton(string text, Color back, Color fore, int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = width;
            button.Height = 36;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = back == Color.White ? 1 : 0;
            button.BackColor = back;
            button.ForeColor = fore;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private DataGridView MakeGrid()
        {
            DataGridView grid = new DataGridView();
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
            grid.ColumnHeadersDefaultCellStyle.BackColor = darkPurple;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 211, 241);
            grid.DefaultCellStyle.SelectionForeColor = darkPurple;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.RowTemplate.Height = 30;
            return grid;
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection con = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT o.OrderID, c.CustomerName, o.OrderDate, o.OrderStatus,
                             o.TotalAmount, o.Discount, o.DeliveryCharges
                      FROM dbo.CustomerOrder o
                      INNER JOIN dbo.Customer c ON o.CustomerID = c.CustomerID
                      WHERE c.CustomerName LIKE @search
                         OR CAST(o.OrderID AS varchar(20)) LIKE @search
                      ORDER BY o.OrderID DESC;", con))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchBox.Text.Trim() + "%");
                    DataTable table = new DataTable();
                    con.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                    ordersGrid.DataSource = table;
                }

                countLabel.Text = "Orders: " + ordersGrid.Rows.Count;
                FormatOrderColumns();
                if (ordersGrid.Rows.Count > 0)
                {
                    ordersGrid.Rows[0].Selected = true;
                    LoadOrderDetails(Convert.ToInt32(ordersGrid.Rows[0].Cells["OrderID"].Value));
                }
                else
                {
                    detailsGrid.DataSource = null;
                    totalLabel.Text = "Selected order total: Rs. 0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load orders.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatOrderColumns()
        {
            if (ordersGrid.Columns["OrderID"] != null) ordersGrid.Columns["OrderID"].HeaderText = "Order ID";
            if (ordersGrid.Columns["CustomerName"] != null) ordersGrid.Columns["CustomerName"].HeaderText = "Customer";
            if (ordersGrid.Columns["OrderDate"] != null) ordersGrid.Columns["OrderDate"].HeaderText = "Date";
            if (ordersGrid.Columns["OrderStatus"] != null) ordersGrid.Columns["OrderStatus"].HeaderText = "Status";
            if (ordersGrid.Columns["TotalAmount"] != null) ordersGrid.Columns["TotalAmount"].HeaderText = "Total (Rs.)";
            if (ordersGrid.Columns["Discount"] != null) ordersGrid.Columns["Discount"].HeaderText = "Discount";
            if (ordersGrid.Columns["DeliveryCharges"] != null) ordersGrid.Columns["DeliveryCharges"].HeaderText = "Delivery";
        }

        private void OrdersGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (ordersGrid.CurrentRow == null || ordersGrid.CurrentRow.Cells["OrderID"].Value == null)
                return;

            int orderId = Convert.ToInt32(ordersGrid.CurrentRow.Cells["OrderID"].Value);
            LoadOrderDetails(orderId);

            object total = ordersGrid.CurrentRow.Cells["TotalAmount"].Value;
            totalLabel.Text = "Selected order total: Rs. " + Convert.ToDecimal(total).ToString("N2");
        }

        private void LoadOrderDetails(int orderId)
        {
            try
            {
                using (SqlConnection con = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT d.OrderDetailID, p.ProductName, p.ProductType,
                             d.Quantity, d.UnitPrice,
                             (d.Quantity * d.UnitPrice) AS LineTotal
                      FROM dbo.OrderDetail d
                      INNER JOIN dbo.Product p ON d.ProductID = p.ProductID
                      WHERE d.OrderID = @OrderID
                      ORDER BY d.OrderDetailID;", con))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    DataTable table = new DataTable();
                    con.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                    detailsGrid.DataSource = table;
                }

                if (detailsGrid.Columns["OrderDetailID"] != null)
                    detailsGrid.Columns["OrderDetailID"].HeaderText = "Item ID";
                if (detailsGrid.Columns["ProductName"] != null)
                    detailsGrid.Columns["ProductName"].HeaderText = "Product";
                if (detailsGrid.Columns["ProductType"] != null)
                    detailsGrid.Columns["ProductType"].HeaderText = "Type";
                if (detailsGrid.Columns["UnitPrice"] != null)
                    detailsGrid.Columns["UnitPrice"].HeaderText = "Unit Price";
                if (detailsGrid.Columns["LineTotal"] != null)
                    detailsGrid.Columns["LineTotal"].HeaderText = "Line Total";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load order items.\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddOrder_Click(object sender, EventArgs e)
        {
            using (NewOrderForm form = new NewOrderForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadOrders();
            }
        }

        private void CancelOrder_Click(object sender, EventArgs e)
        {
            if (ordersGrid.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            int orderId = Convert.ToInt32(ordersGrid.CurrentRow.Cells["OrderID"].Value);
            string status = Convert.ToString(ordersGrid.CurrentRow.Cells["OrderStatus"].Value);

            if (string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This order is already cancelled.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Cancel order #" + orderId + "?\nThe order and its items will remain in the database history.",
                "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE dbo.CustomerOrder SET OrderStatus = @Status WHERE OrderID = @OrderID;", con))
                {
                    cmd.Parameters.AddWithValue("@Status", "Cancelled");
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadOrders();
                MessageBox.Show("Order cancelled. Its history has been preserved.",
                    "KNIWT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not cancel this order.\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class NewOrderForm : Form
    {
        private readonly Database database = new Database();
        private ComboBox customerCombo;
        private ComboBox productCombo;
        private NumericUpDown quantityInput;
        private TextBox priceInput;
        private TextBox discountInput;
        private TextBox deliveryInput;
        private DataGridView cartGrid;
        private DataTable cartTable;
        private Label totalLabel;

        private readonly Color purple = Color.FromArgb(91, 63, 145);
        private readonly Color darkPurple = Color.FromArgb(55, 39, 92);
        private readonly Color background = Color.FromArgb(247, 244, 251);

        public NewOrderForm()
        {
            Text = "KNIWT | Create New Order";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(850, 620);
            MinimumSize = new Size(760, 550);
            BackColor = background;
            Font = new Font("Segoe UI", 9F);
            BuildInterface();
            LoadCustomers();
            LoadProducts();
        }

        private void BuildInterface()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 75;
            header.BackColor = darkPurple;
            Controls.Add(header);

            Label heading = new Label();
            heading.Text = "Create New Order";
            heading.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            heading.ForeColor = Color.White;
            heading.Location = new Point(24, 18);
            heading.AutoSize = true;
            header.Controls.Add(heading);

            Label customerLabel = MakeLabel("Customer", 25, 95);
            Controls.Add(customerLabel);
            customerCombo = new ComboBox();
            customerCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            customerCombo.Location = new Point(25, 120);
            customerCombo.Size = new Size(330, 30);
            Controls.Add(customerCombo);

            Label productLabel = MakeLabel("Product", 25, 165);
            Controls.Add(productLabel);
            productCombo = new ComboBox();
            productCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            productCombo.Location = new Point(25, 190);
            productCombo.Size = new Size(330, 30);
            productCombo.SelectedIndexChanged += ProductCombo_SelectedIndexChanged;
            Controls.Add(productCombo);

            Label quantityLabel = MakeLabel("Quantity", 380, 165);
            Controls.Add(quantityLabel);
            quantityInput = new NumericUpDown();
            quantityInput.Minimum = 1;
            quantityInput.Maximum = 10000;
            quantityInput.Value = 1;
            quantityInput.Location = new Point(380, 190);
            quantityInput.Size = new Size(90, 30);
            Controls.Add(quantityInput);

            Label priceLabel = MakeLabel("Unit price (Rs.)", 490, 165);
            Controls.Add(priceLabel);
            priceInput = new TextBox();
            priceInput.Location = new Point(490, 190);
            priceInput.Size = new Size(120, 30);
            Controls.Add(priceInput);

            Button addItemButton = MakeButton("Add Item", purple, Color.White, 110);
            addItemButton.Location = new Point(635, 187);
            addItemButton.Click += AddItem_Click;
            Controls.Add(addItemButton);

            cartGrid = new DataGridView();
            cartGrid.Location = new Point(25, 245);
            cartGrid.Size = new Size(780, 205);
            cartGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cartGrid.BackgroundColor = Color.White;
            cartGrid.BorderStyle = BorderStyle.None;
            cartGrid.AllowUserToAddRows = false;
            cartGrid.AllowUserToDeleteRows = false;
            cartGrid.ReadOnly = true;
            cartGrid.RowHeadersVisible = false;
            cartGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cartGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            cartGrid.EnableHeadersVisualStyles = false;
            cartGrid.ColumnHeadersDefaultCellStyle.BackColor = darkPurple;
            cartGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            cartGrid.RowTemplate.Height = 28;
            Controls.Add(cartGrid);

            cartTable = new DataTable();
            cartTable.Columns.Add("ProductID", typeof(int));
            cartTable.Columns.Add("Product", typeof(string));
            cartTable.Columns.Add("Quantity", typeof(int));
            cartTable.Columns.Add("UnitPrice", typeof(decimal));
            cartTable.Columns.Add("LineTotal", typeof(decimal));
            cartGrid.DataSource = cartTable;
            cartGrid.Columns["ProductID"].Visible = false;
            cartGrid.Columns["UnitPrice"].HeaderText = "Unit Price";
            cartGrid.Columns["LineTotal"].HeaderText = "Line Total";

            Button removeButton = MakeButton("Remove Selected Item", Color.White, darkPurple, 165);
            removeButton.FlatAppearance.BorderSize = 1;
            removeButton.FlatAppearance.BorderColor = Color.FromArgb(210, 200, 225);
            removeButton.Location = new Point(25, 465);
            removeButton.Click += RemoveItem_Click;
            Controls.Add(removeButton);

            Label discountLabel = MakeLabel("Discount (Rs.)", 380, 465);
            Controls.Add(discountLabel);
            discountInput = new TextBox();
            discountInput.Text = "0";
            discountInput.Location = new Point(380, 490);
            discountInput.Size = new Size(95, 28);
            discountInput.TextChanged += delegate { UpdateTotal(); };
            Controls.Add(discountInput);

            Label deliveryLabel = MakeLabel("Delivery (Rs.)", 495, 465);
            Controls.Add(deliveryLabel);
            deliveryInput = new TextBox();
            deliveryInput.Text = "0";
            deliveryInput.Location = new Point(495, 490);
            deliveryInput.Size = new Size(95, 28);
            deliveryInput.TextChanged += delegate { UpdateTotal(); };
            Controls.Add(deliveryInput);

            totalLabel = new Label();
            totalLabel.Text = "Total: Rs. 0.00";
            totalLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            totalLabel.ForeColor = darkPurple;
            totalLabel.Location = new Point(610, 490);
            totalLabel.AutoSize = true;
            Controls.Add(totalLabel);

            Button saveButton = MakeButton("Save Order", purple, Color.White, 130);
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveButton.Location = new Point(675, 535);
            saveButton.Click += SaveOrder_Click;
            Controls.Add(saveButton);

            Button closeButton = MakeButton("Close", Color.White, darkPurple, 90);
            closeButton.FlatAppearance.BorderSize = 1;
            closeButton.FlatAppearance.BorderColor = Color.FromArgb(210, 200, 225);
            closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            closeButton.Location = new Point(570, 535);
            closeButton.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(closeButton);
        }

        private Label MakeLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.ForeColor = darkPurple;
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            return label;
        }

        private Button MakeButton(string text, Color back, Color fore, int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = width;
            button.Height = 34;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = back == Color.White ? 1 : 0;
            button.BackColor = back;
            button.ForeColor = fore;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void LoadCustomers()
        {
            using (SqlConnection con = database.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT CustomerID, CustomerName FROM dbo.Customer ORDER BY CustomerName;", con))
            {
                DataTable table = new DataTable();
                con.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd)) adapter.Fill(table);
                customerCombo.DataSource = table;
                customerCombo.DisplayMember = "CustomerName";
                customerCombo.ValueMember = "CustomerID";
            }
        }

        private void LoadProducts()
        {
            using (SqlConnection con = database.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT ProductID, ProductName, SellingPrice, StockQuantity FROM dbo.Product ORDER BY ProductName;", con))
            {
                DataTable table = new DataTable();
                con.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd)) adapter.Fill(table);
                productCombo.DataSource = table;
                productCombo.DisplayMember = "ProductName";
                productCombo.ValueMember = "ProductID";
            }
        }

        private void ProductCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView selected = productCombo.SelectedItem as DataRowView;
            if (selected != null)
                priceInput.Text = Convert.ToDecimal(selected["SellingPrice"]).ToString("0.00");
        }

        private void AddItem_Click(object sender, EventArgs e)
        {
            if (productCombo.SelectedItem == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            decimal price;
            if (!decimal.TryParse(priceInput.Text, out price) || price < 0)
            {
                MessageBox.Show("Enter a valid unit price.");
                return;
            }

            DataRowView product = productCombo.SelectedItem as DataRowView;
            int productId = Convert.ToInt32(product["ProductID"]);
            string productName = Convert.ToString(product["ProductName"]);
            int quantity = Convert.ToInt32(quantityInput.Value);

            foreach (DataRow row in cartTable.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) == productId)
                {
                    row["Quantity"] = Convert.ToInt32(row["Quantity"]) + quantity;
                    row["UnitPrice"] = price;
                    row["LineTotal"] = Convert.ToInt32(row["Quantity"]) * price;
                    UpdateTotal();
                    return;
                }
            }

            cartTable.Rows.Add(productId, productName, quantity, price, quantity * price);
            UpdateTotal();
        }

        private void RemoveItem_Click(object sender, EventArgs e)
        {
            if (cartGrid.CurrentRow == null) return;
            int index = cartGrid.CurrentRow.Index;
            if (index >= 0 && index < cartTable.Rows.Count)
                cartTable.Rows.RemoveAt(index);
            UpdateTotal();
        }

        private decimal ReadAmount(TextBox box, string fieldName)
        {
            decimal value;
            if (!decimal.TryParse(box.Text, out value) || value < 0)
                throw new Exception(fieldName + " must be a valid non-negative amount.");
            return value;
        }

        private void UpdateTotal()
        {
            decimal subtotal = 0;
            foreach (DataRow row in cartTable.Rows)
                subtotal += Convert.ToDecimal(row["LineTotal"]);

            decimal discount = 0;
            decimal delivery = 0;
            decimal.TryParse(discountInput.Text, out discount);
            decimal.TryParse(deliveryInput.Text, out delivery);
            totalLabel.Text = "Total: Rs. " + (subtotal - discount + delivery).ToString("N2");
        }

        private void SaveOrder_Click(object sender, EventArgs e)
        {
            if (customerCombo.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one product to the order.");
                return;
            }

            decimal discount;
            decimal delivery;
            try
            {
                discount = ReadAmount(discountInput, "Discount");
                delivery = ReadAmount(deliveryInput, "Delivery charges");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            decimal subtotal = 0;
            foreach (DataRow row in cartTable.Rows)
                subtotal += Convert.ToDecimal(row["LineTotal"]);

            if (discount > subtotal)
            {
                MessageBox.Show("Discount cannot be greater than the items subtotal.");
                return;
            }

            decimal total = subtotal - discount + delivery;
            SqlTransaction transaction = null;
            int orderId = 0;

            try
            {
                using (SqlConnection con = database.GetConnection())
                {
                    con.Open();
                    transaction = con.BeginTransaction();

                   
                    using (SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO dbo.CustomerOrder
                          (CustomerID, OrderDate, OrderStatus, TotalAmount, Discount, DeliveryCharges)
                          VALUES (@CustomerID, @OrderDate, @OrderStatus, @TotalAmount, @Discount, @DeliveryCharges);
                          SELECT CAST(SCOPE_IDENTITY() AS int);", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(customerCombo.SelectedValue));
                        cmd.Parameters.AddWithValue("@OrderDate", DateTime.Today);
                        cmd.Parameters.AddWithValue("@OrderStatus", "Pending");
                        cmd.Parameters.AddWithValue("@TotalAmount", total);
                        cmd.Parameters.AddWithValue("@Discount", discount);
                        cmd.Parameters.AddWithValue("@DeliveryCharges", delivery);
                        orderId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    foreach (DataRow row in cartTable.Rows)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO dbo.OrderDetail (OrderID, ProductID, Quantity, UnitPrice)
                              VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice);", con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OrderID", orderId);
                            cmd.Parameters.AddWithValue("@ProductID", Convert.ToInt32(row["ProductID"]));
                            cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(row["Quantity"]));
                            cmd.Parameters.AddWithValue("@UnitPrice", Convert.ToDecimal(row["UnitPrice"]));
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    transaction = null;
                }

                MessageBox.Show("Order #" + orderId + " has been saved successfully.",
                    "KNIWT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try { transaction.Rollback(); }
                    catch { }
                }
                MessageBox.Show("Could not save the order.\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
