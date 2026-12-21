using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CrochetBusinessApp
{
    public class ProductManagementForm : Form
    {
        private readonly Database database = new Database();
        private DataGridView grid;
        private TextBox searchBox;

        private readonly Color purple = Color.FromArgb(91, 65, 145);
        private readonly Color darkPurple = Color.FromArgb(56, 39, 91);
        private readonly Color lightBackground = Color.FromArgb(247, 244, 251);
        private readonly Color pink = Color.FromArgb(226, 164, 190);

        public ProductManagementForm()
        {
            Text = "KNIWT | Product Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1120, 700);
            MinimumSize = new Size(900, 580);
            BackColor = lightBackground;
            Font = new Font("Segoe UI", 9F);

            BuildInterface();
            LoadProducts();
        }

        private void BuildInterface()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 105;
            header.BackColor = darkPurple;
            Controls.Add(header);

            Label title = new Label();
            title.Text = "Product Management";
            title.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Location = new Point(28, 18);
            title.AutoSize = true;
            header.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Manage KNIWT products, prices and stock";
            subtitle.Font = new Font("Segoe UI", 10F);
            subtitle.ForeColor = Color.FromArgb(225, 215, 238);
            subtitle.Location = new Point(32, 62);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(24);
            Controls.Add(content);
            content.BringToFront();

            Panel toolbar = new Panel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 62;
            toolbar.BackColor = lightBackground;
            content.Controls.Add(toolbar);

            searchBox = new TextBox();
            searchBox.Font = new Font("Segoe UI", 10F);
            searchBox.Location = new Point(0, 13);
            searchBox.Size = new Size(270, 30);
            searchBox.BorderStyle = BorderStyle.FixedSingle;
            searchBox.TextChanged += delegate { LoadProducts(); };
            toolbar.Controls.Add(searchBox);

            Button addButton = MakeButton("+ Add Product", purple, Color.White);
            addButton.Location = new Point(290, 8);
            addButton.Size = new Size(135, 38);
            addButton.Click += delegate { OpenProductEditor(false); };
            toolbar.Controls.Add(addButton);

            Button editButton = MakeButton("Edit Selected", Color.FromArgb(119, 91, 169), Color.White);
            editButton.Location = new Point(435, 8);
            editButton.Size = new Size(130, 38);
            editButton.Click += delegate { OpenProductEditor(true); };
            toolbar.Controls.Add(editButton);

            Button deleteButton = MakeButton("Delete", Color.FromArgb(184, 75, 105), Color.White);
            deleteButton.Location = new Point(575, 8);
            deleteButton.Size = new Size(95, 38);
            deleteButton.Click += delegate { DeleteSelectedProduct(); };
            toolbar.Controls.Add(deleteButton);

            Button refreshButton = MakeButton("Refresh", Color.FromArgb(232, 222, 241), darkPurple);
            refreshButton.Location = new Point(680, 8);
            refreshButton.Size = new Size(95, 38);
            refreshButton.Click += delegate { searchBox.Clear(); LoadProducts(); };
            toolbar.Controls.Add(refreshButton);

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
            grid.ColumnHeadersHeight = 42;
            grid.RowTemplate.Height = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = darkPurple;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 218, 244);
            grid.DefaultCellStyle.SelectionForeColor = darkPurple;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 252);
            grid.GridColor = Color.FromArgb(235, 230, 241);
            content.Controls.Add(grid);
            grid.BringToFront();
        }

        private Button MakeButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection con = database.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT ProductID, ProductName, Description, Category,
                                            ProductType, SellingPrice, StockQuantity
                                     FROM dbo.Product
                                     WHERE ProductName LIKE @search
                                        OR ISNULL(Category, '') LIKE @search
                                        OR ProductType LIKE @search
                                     ORDER BY ProductID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        string search = searchBox == null ? "" : searchBox.Text.Trim();
                        cmd.Parameters.Add("@search", SqlDbType.VarChar, 200).Value = "%" + search + "%";

                        DataTable table = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(table);
                        }

                        grid.DataSource = table;
                        if (grid.Columns.Contains("ProductID"))
                            grid.Columns["ProductID"].HeaderText = "ID";
                        if (grid.Columns.Contains("ProductName"))
                            grid.Columns["ProductName"].HeaderText = "Product Name";
                        if (grid.Columns.Contains("Description"))
                            grid.Columns["Description"].HeaderText = "Description";
                        if (grid.Columns.Contains("ProductType"))
                            grid.Columns["ProductType"].HeaderText = "Type";
                        if (grid.Columns.Contains("SellingPrice"))
                        {
                            grid.Columns["SellingPrice"].HeaderText = "Selling Price (Rs.)";
                            grid.Columns["SellingPrice"].DefaultCellStyle.Format = "N2";
                        }
                        if (grid.Columns.Contains("StockQuantity"))
                            grid.Columns["StockQuantity"].HeaderText = "Stock";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedProductID()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Cells["ProductID"].Value == null)
            {
                MessageBox.Show("Please select a product first.");
                return null;
            }

            return Convert.ToInt32(grid.CurrentRow.Cells["ProductID"].Value);
        }

        private void OpenProductEditor(bool edit)
        {
            int? productID = null;
            if (edit)
            {
                productID = GetSelectedProductID();
                if (!productID.HasValue) return;
            }

            using (ProductEntryForm form = new ProductEntryForm(database, productID))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadProducts();
            }
        }

        private void DeleteSelectedProduct()
        {
            int? productID = GetSelectedProductID();
            if (!productID.HasValue) return;

            string productName = Convert.ToString(grid.CurrentRow.Cells["ProductName"].Value);
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete \"" + productName + "\"?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = database.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM dbo.Product WHERE ProductID = @id", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = productID.Value;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product deleted successfully.");
                LoadProducts();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "This product is linked to existing records, so it cannot be deleted.\n" +
                    "You can keep the product in the database instead.",
                    "Product Cannot Be Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete product.\n\n" + ex.Message);
            }
        }
    }

    public class ProductEntryForm : Form
    {
        private readonly Database database;
        private readonly int? productID;

        private TextBox nameBox;
        private TextBox descriptionBox;
        private TextBox categoryBox;
        private ComboBox typeBox;
        private NumericUpDown priceBox;
        private NumericUpDown stockBox;

        private readonly Color purple = Color.FromArgb(91, 65, 145);
        private readonly Color darkPurple = Color.FromArgb(56, 39, 91);

        public ProductEntryForm(Database database, int? productID)
        {
            this.database = database;
            this.productID = productID;

            Text = productID.HasValue ? "Edit Product" : "Add Product";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Size = new Size(520, 570);
            BackColor = Color.FromArgb(247, 244, 251);
            Font = new Font("Segoe UI", 9F);

            BuildInterface();

            if (productID.HasValue)
                LoadProduct();
        }

        private void BuildInterface()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 78;
            header.BackColor = darkPurple;
            Controls.Add(header);

            Label title = new Label();
            title.Text = productID.HasValue ? "Edit Product" : "Add New Product";
            title.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Location = new Point(24, 20);
            title.AutoSize = true;
            header.Controls.Add(title);

            int y = 100;
            nameBox = AddTextField("Product Name *", ref y);
            descriptionBox = AddTextField("Description", ref y);
            categoryBox = AddTextField("Category", ref y);

            AddLabel("Product Type *", y);
            typeBox = new ComboBox();
            typeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeBox.Items.Add("Ready-made");
            typeBox.Items.Add("Custom");
            typeBox.Location = new Point(175, y - 2);
            typeBox.Size = new Size(285, 28);
            Controls.Add(typeBox);
            y += 58;

            AddLabel("Selling Price (Rs.) *", y);
            priceBox = new NumericUpDown();
            priceBox.DecimalPlaces = 2;
            priceBox.Maximum = 100000000;
            priceBox.Minimum = 0;
            priceBox.ThousandsSeparator = true;
            priceBox.Location = new Point(175, y - 2);
            priceBox.Size = new Size(285, 28);
            Controls.Add(priceBox);
            y += 58;

            AddLabel("Stock Quantity *", y);
            stockBox = new NumericUpDown();
            stockBox.Maximum = 1000000;
            stockBox.Minimum = 0;
            stockBox.Location = new Point(175, y - 2);
            stockBox.Size = new Size(285, 28);
            Controls.Add(stockBox);

            Button saveButton = new Button();
            saveButton.Text = "Save Product";
            saveButton.BackColor = purple;
            saveButton.ForeColor = Color.White;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveButton.Location = new Point(175, 475);
            saveButton.Size = new Size(135, 38);
            saveButton.Click += delegate { SaveProduct(); };
            Controls.Add(saveButton);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.BackColor = Color.FromArgb(232, 222, 241);
            cancelButton.ForeColor = darkPurple;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.Location = new Point(320, 475);
            cancelButton.Size = new Size(140, 38);
            cancelButton.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancelButton);
        }

        private TextBox AddTextField(string label, ref int y)
        {
            AddLabel(label, y);
            TextBox box = new TextBox();
            box.Location = new Point(175, y - 2);
            box.Size = new Size(285, 28);
            box.Font = new Font("Segoe UI", 9F);
            Controls.Add(box);
            y += 58;
            return box;
        }

        private void AddLabel(string text, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(25, y + 2);
            label.Size = new Size(145, 25);
            label.ForeColor = Color.FromArgb(65, 53, 82);
            Controls.Add(label);
        }

        private void LoadProduct()
        {
            try
            {
                using (SqlConnection con = database.GetConnection())
                {
                    con.Open();
                    string query = @"SELECT ProductName, Description, Category,
                                            ProductType, SellingPrice, StockQuantity
                                     FROM dbo.Product WHERE ProductID = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = productID.Value;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nameBox.Text = Convert.ToString(reader["ProductName"]);
                                descriptionBox.Text = reader["Description"] == DBNull.Value ? "" : Convert.ToString(reader["Description"]);
                                categoryBox.Text = reader["Category"] == DBNull.Value ? "" : Convert.ToString(reader["Category"]);
                                typeBox.SelectedItem = Convert.ToString(reader["ProductType"]);
                                priceBox.Value = Convert.ToDecimal(reader["SellingPrice"]);
                                stockBox.Value = Convert.ToDecimal(reader["StockQuantity"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load product details.\n\n" + ex.Message);
                Close();
            }
        }

        private void SaveProduct()
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Please enter the product name.");
                nameBox.Focus();
                return;
            }

            if (typeBox.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a product type.");
                typeBox.Focus();
                return;
            }

            try
            {
                using (SqlConnection con = database.GetConnection())
                {
                    con.Open();

                    string query;
                    if (productID.HasValue)
                    {
                        query = @"UPDATE dbo.Product
                                  SET ProductName = @name,
                                      Description = @description,
                                      Category = @category,
                                      ProductType = @type,
                                      SellingPrice = @price,
                                      StockQuantity = @stock
                                  WHERE ProductID = @id";
                    }
                    else
                    {
                        query = @"INSERT INTO dbo.Product
                                  (ProductName, Description, Category, ProductType, SellingPrice, StockQuantity)
                                  VALUES
                                  (@name, @description, @category, @type, @price, @stock)";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@name", SqlDbType.VarChar, 150).Value = nameBox.Text.Trim();
                        cmd.Parameters.Add("@description", SqlDbType.VarChar, -1).Value =
                            string.IsNullOrWhiteSpace(descriptionBox.Text) ? (object)DBNull.Value : descriptionBox.Text.Trim();
                        cmd.Parameters.Add("@category", SqlDbType.VarChar, 100).Value =
                            string.IsNullOrWhiteSpace(categoryBox.Text) ? (object)DBNull.Value : categoryBox.Text.Trim();
                        cmd.Parameters.Add("@type", SqlDbType.VarChar, 30).Value = typeBox.SelectedItem.ToString();

                        SqlParameter priceParameter = cmd.Parameters.Add("@price", SqlDbType.Decimal);
                        priceParameter.Precision = 18;
                        priceParameter.Scale = 2;
                        priceParameter.Value = priceBox.Value;

                        cmd.Parameters.Add("@stock", SqlDbType.Int).Value = Decimal.ToInt32(stockBox.Value);

                        if (productID.HasValue)
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = productID.Value;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(productID.HasValue ? "Product updated successfully." : "Product added successfully.",
                    "KNIWT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save product.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
