using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CrochetBusinessApp
{
    public class InventoryManagementForm : Form
    {
        private readonly Database database = new Database();
        private DataGridView materialGrid;
        private DataGridView productGrid;
        private Label materialSummary;
        private Label productSummary;
        private TabControl tabs;

        public InventoryManagementForm()
        {
            Text = "KNIWT | Inventory Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1100, 680);
            MinimumSize = new Size(850, 550);
            BackColor = Color.FromArgb(250, 246, 252);
            Font = new Font("Segoe UI", 9F);

            Label heading = new Label();
            heading.Text = "Inventory Management";
            heading.Font = new Font("Georgia", 21F, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(79, 40, 94);
            heading.Location = new Point(24, 18);
            heading.AutoSize = true;
            Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Manage materials and finished crochet products";
            subtitle.ForeColor = Color.FromArgb(120, 103, 126);
            subtitle.Location = new Point(27, 57);
            subtitle.AutoSize = true;
            Controls.Add(subtitle);

            tabs = new TabControl();
            tabs.Location = new Point(22, 92);
            tabs.Size = new Size(1040, 525);
            tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabs.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Controls.Add(tabs);

            TabPage materialTab = new TabPage("Material Stock");
            materialTab.BackColor = Color.FromArgb(250, 246, 252);
            TabPage productTab = new TabPage("Finished Products");
            productTab.BackColor = Color.FromArgb(250, 246, 252);
            tabs.TabPages.Add(materialTab);
            tabs.TabPages.Add(productTab);

            materialSummary = CreateSummaryLabel();
            materialSummary.Location = new Point(18, 15);
            materialTab.Controls.Add(materialSummary);

            materialGrid = CreateGrid();
            materialGrid.Location = new Point(18, 48);
            materialGrid.Size = new Size(985, 365);
            materialGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            materialTab.Controls.Add(materialGrid);

            FlowLayoutPanel materialButtons = CreateButtonPanel();
            materialButtons.Location = new Point(18, 425);
            materialButtons.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            materialTab.Controls.Add(materialButtons);
            AddButton(materialButtons, "Refresh", delegate { LoadMaterials(); });
            AddButton(materialButtons, "Add Material", delegate { OpenMaterialEditor(null); });
            AddButton(materialButtons, "Edit Material", delegate { EditSelectedMaterial(); });
            AddButton(materialButtons, "Update Stock", delegate { UpdateMaterialStock(); });
            AddButton(materialButtons, "Delete Material", delegate { DeleteSelectedMaterial(); });

            productSummary = CreateSummaryLabel();
            productSummary.Location = new Point(18, 15);
            productTab.Controls.Add(productSummary);

            productGrid = CreateGrid();
            productGrid.Location = new Point(18, 48);
            productGrid.Size = new Size(985, 365);
            productGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            productTab.Controls.Add(productGrid);

            FlowLayoutPanel productButtons = CreateButtonPanel();
            productButtons.Location = new Point(18, 425);
            productButtons.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            productTab.Controls.Add(productButtons);
            AddButton(productButtons, "Refresh", delegate { LoadProducts(); });
            AddButton(productButtons, "Add Product", delegate { OpenProductEditor(null); });
            AddButton(productButtons, "Edit Product", delegate { EditSelectedProduct(); });
            AddButton(productButtons, "Update Stock", delegate { UpdateProductStock(); });
            AddButton(productButtons, "Delete Product", delegate { DeleteSelectedProduct(); });

            LoadMaterials();
            LoadProducts();
        }

        private Label CreateSummaryLabel()
        {
            Label label = new Label();
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(91, 63, 105);
            return label;
        }

        private DataGridView CreateGrid()
        {
            DataGridView grid = new DataGridView();
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(91, 63, 105);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 211, 239);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(55, 38, 64);
            grid.RowTemplate.Height = 30;
            return grid;
        }

        private FlowLayoutPanel CreateButtonPanel()
        {
            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.AutoSize = true;
            panel.WrapContents = true;
            panel.FlowDirection = FlowDirection.LeftToRight;
            return panel;
        }

        private void AddButton(FlowLayoutPanel panel, string caption, Action action)
        {
            Button button = new Button();
            button.Text = caption;
            button.Width = 135;
            button.Height = 36;
            button.Margin = new Padding(0, 0, 9, 0);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(111, 76, 130);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Click += delegate { action(); };
            panel.Controls.Add(button);
        }

        private void LoadMaterials()
        {
            try
            {
                using (SqlConnection connection = database.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT MaterialID, MaterialName, Category, Colour, Unit, StockQuantity, ReorderLevel, " +
                    "CASE WHEN StockQuantity <= ReorderLevel THEN 'LOW STOCK' ELSE 'In Stock' END AS StockStatus " +
                    "FROM Material ORDER BY MaterialName", connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    materialGrid.DataSource = table;
                    int low = 0;
                    foreach (DataRow row in table.Rows)
                    {
                        if (Convert.ToString(row["StockStatus"]) == "LOW STOCK") low++;
                    }
                    materialSummary.Text = "Materials: " + table.Rows.Count + "     |     Low-stock materials: " + low;
                    if (materialGrid.Columns["StockStatus"] != null)
                        materialGrid.Columns["StockStatus"].HeaderText = "Stock Status";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load materials.\n\n" + ex.Message, "KNIWT", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection = database.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT ProductID, ProductName, Description, Category, ProductType, SellingPrice, StockQuantity " +
                    "FROM Product ORDER BY ProductName", connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    productGrid.DataSource = table;
                    int total = 0;
                    foreach (DataRow row in table.Rows) total += Convert.ToInt32(row["StockQuantity"]);
                    productSummary.Text = "Products: " + table.Rows.Count + "     |     Total finished-product units: " + total;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products.\n\n" + ex.Message, "KNIWT", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int SelectedId(DataGridView grid, string column)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Cells[column].Value == null)
                return -1;
            return Convert.ToInt32(grid.CurrentRow.Cells[column].Value);
        }

        private void OpenMaterialEditor(int? id)
        {
            using (MaterialEditorForm form = new MaterialEditorForm(database, id))
            {
                if (form.ShowDialog(this) == DialogResult.OK) LoadMaterials();
            }
        }

        private void EditSelectedMaterial()
        {
            int id = SelectedId(materialGrid, "MaterialID");
            if (id == -1) { MessageBox.Show("Please select a material first."); return; }
            OpenMaterialEditor(id);
        }

        private void UpdateMaterialStock()
        {
            int id = SelectedId(materialGrid, "MaterialID");
            if (id == -1) { MessageBox.Show("Please select a material first."); return; }
            decimal current = Convert.ToDecimal(materialGrid.CurrentRow.Cells["StockQuantity"].Value);
            decimal change;
            if (!AskDecimal("Enter the quantity to add or remove. Use a negative number to remove stock.", current, out change)) return;
            if (current + change < 0) { MessageBox.Show("Stock cannot become negative."); return; }
            ExecuteStockUpdate("UPDATE Material SET StockQuantity = StockQuantity + @change WHERE MaterialID = @id", id, change);
            LoadMaterials();
        }

        private void DeleteSelectedMaterial()
        {
            int id = SelectedId(materialGrid, "MaterialID");
            if (id == -1) { MessageBox.Show("Please select a material first."); return; }
            if (MessageBox.Show("Delete this material?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection c = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Material WHERE MaterialID=@id", c))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    c.Open(); cmd.ExecuteNonQuery();
                }
                LoadMaterials();
            }
            catch (Exception ex) { MessageBox.Show("This material may be linked to other records and cannot be deleted.\n\n" + ex.Message); }
        }

        private void OpenProductEditor(int? id)
        {
            using (ProductEditorForm form = new ProductEditorForm(database, id))
            {
                if (form.ShowDialog(this) == DialogResult.OK) LoadProducts();
            }
        }

        private void EditSelectedProduct()
        {
            int id = SelectedId(productGrid, "ProductID");
            if (id == -1) { MessageBox.Show("Please select a product first."); return; }
            OpenProductEditor(id);
        }

        private void UpdateProductStock()
        {
            int id = SelectedId(productGrid, "ProductID");
            if (id == -1) { MessageBox.Show("Please select a product first."); return; }
            int current = Convert.ToInt32(productGrid.CurrentRow.Cells["StockQuantity"].Value);
            decimal changeValue;
            if (!AskDecimal("Enter the number of units to add or remove. Use a negative number to remove stock.", current, out changeValue)) return;
            if (changeValue != Decimal.Truncate(changeValue)) { MessageBox.Show("Product stock must be a whole number."); return; }
            int change = Decimal.ToInt32(changeValue);
            if (current + change < 0) { MessageBox.Show("Stock cannot become negative."); return; }
            ExecuteStockUpdate("UPDATE Product SET StockQuantity = StockQuantity + @change WHERE ProductID = @id", id, change);
            LoadProducts();
        }

        private void DeleteSelectedProduct()
        {
            int id = SelectedId(productGrid, "ProductID");
            if (id == -1) { MessageBox.Show("Please select a product first."); return; }
            if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection c = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Product WHERE ProductID=@id", c))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    c.Open(); cmd.ExecuteNonQuery();
                }
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show("This product may be linked to orders or other records and cannot be deleted.\n\n" + ex.Message); }
        }

        private void ExecuteStockUpdate(string sql, int id, object change)
        {
            try
            {
                using (SqlConnection c = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, c))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@change", SqlDbType.Decimal).Value = change;
                    c.Open(); cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { MessageBox.Show("Could not update stock.\n\n" + ex.Message); }
        }

        private bool AskDecimal(string prompt, decimal current, out decimal value)
        {
            value = 0;
            using (Form dialog = new Form())
            {
                dialog.Text = "Update Stock";
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.ClientSize = new Size(390, 155);
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                Label label = new Label();
                label.Text = prompt + "\nCurrent stock: " + current;
                label.SetBounds(15, 12, 360, 45);
                TextBox input = new TextBox();
                input.SetBounds(18, 65, 350, 25);
                Button ok = new Button();
                ok.Text = "Save"; ok.DialogResult = DialogResult.OK;
                ok.SetBounds(205, 108, 75, 30);
                Button cancel = new Button();
                cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel;
                cancel.SetBounds(290, 108, 78, 30);
                dialog.Controls.AddRange(new Control[] { label, input, ok, cancel });
                dialog.AcceptButton = ok; dialog.CancelButton = cancel;
                if (dialog.ShowDialog(this) != DialogResult.OK) return false;
                if (!Decimal.TryParse(input.Text, out value))
                {
                    MessageBox.Show("Please enter a valid number.");
                    return false;
                }
                return true;
            }
        }
    }

    internal class MaterialEditorForm : Form
    {
        private readonly Database database;
        private readonly int? materialId;
        private TextBox nameBox, categoryBox, colourBox, unitBox, stockBox, reorderBox;

        public MaterialEditorForm(Database db, int? id)
        {
            database = db; materialId = id;
            Text = id.HasValue ? "Edit Material" : "Add Material";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ClientSize = new Size(420, 390);
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Color.FromArgb(250, 246, 252);
            nameBox = AddField("Material name", 20, 20);
            categoryBox = AddField("Category (optional)", 20, 78);
            colourBox = AddField("Colour (optional)", 20, 136);
            unitBox = AddField("Unit", 20, 194);
            stockBox = AddField("Stock quantity", 20, 252);
            reorderBox = AddField("Reorder level", 20, 310);
            Button save = new Button();
            save.Text = "Save"; save.SetBounds(225, 350, 80, 30);
            save.BackColor = Color.FromArgb(111, 76, 130); save.ForeColor = Color.White;
            save.Click += SaveMaterial;
            Button cancel = new Button(); cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel;
            cancel.SetBounds(315, 350, 80, 30);
            Controls.Add(save); Controls.Add(cancel);
            if (id.HasValue) LoadMaterial();
        }

        private TextBox AddField(string caption, int x, int y)
        {
            Label label = new Label(); label.Text = caption; label.SetBounds(x, y, 175, 22);
            TextBox box = new TextBox(); box.SetBounds(x + 180, y - 2, 205, 25);
            Controls.Add(label); Controls.Add(box); return box;
        }

        private void LoadMaterial()
        {
            try
            {
                using (SqlConnection c = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT MaterialName, Category, Colour, Unit, StockQuantity, ReorderLevel FROM Material WHERE MaterialID=@id", c))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = materialId.Value;
                    c.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            nameBox.Text = Convert.ToString(r["MaterialName"]);
                            categoryBox.Text = Convert.ToString(r["Category"]);
                            colourBox.Text = Convert.ToString(r["Colour"]);
                            unitBox.Text = Convert.ToString(r["Unit"]);
                            stockBox.Text = Convert.ToString(r["StockQuantity"]);
                            reorderBox.Text = Convert.ToString(r["ReorderLevel"]);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void SaveMaterial(object sender, EventArgs e)
        {
            decimal stock, reorder;
            if (String.IsNullOrWhiteSpace(nameBox.Text) || String.IsNullOrWhiteSpace(unitBox.Text) ||
                !Decimal.TryParse(stockBox.Text, out stock) || !Decimal.TryParse(reorderBox.Text, out reorder) ||
                stock < 0 || reorder < 0)
            {
                MessageBox.Show("Enter a material name, unit, and valid non-negative stock and reorder values.");
                return;
            }
            try
            {
                string sql = materialId.HasValue
                    ? "UPDATE Material SET MaterialName=@name, Category=@category, Colour=@colour, Unit=@unit, StockQuantity=@stock, ReorderLevel=@reorder WHERE MaterialID=@id"
                    : "INSERT INTO Material (MaterialName, Category, Colour, Unit, StockQuantity, ReorderLevel) VALUES (@name, @category, @colour, @unit, @stock, @reorder)";
                using (SqlConnection c = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, c))
                {
                    AddText(cmd, "@name", nameBox.Text, false);
                    AddText(cmd, "@category", categoryBox.Text, true);
                    AddText(cmd, "@colour", colourBox.Text, true);
                    AddText(cmd, "@unit", unitBox.Text, false);
                    cmd.Parameters.Add("@stock", SqlDbType.Decimal).Value = stock;
                    cmd.Parameters.Add("@reorder", SqlDbType.Decimal).Value = reorder;
                    if (materialId.HasValue) cmd.Parameters.Add("@id", SqlDbType.Int).Value = materialId.Value;
                    c.Open(); cmd.ExecuteNonQuery();
                }
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Could not save material.\n\n" + ex.Message); }
        }

        private void AddText(SqlCommand cmd, string parameter, string value, bool nullable)
        {
            cmd.Parameters.Add(parameter, SqlDbType.VarChar).Value =
                nullable && String.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }
    }

    internal class ProductEditorForm : Form
    {
        private readonly Database database;
        private readonly int? productId;
        private TextBox nameBox, descriptionBox, categoryBox, typeBox, priceBox, stockBox;

        public ProductEditorForm(Database db, int? id)
        {
            database = db; productId = id;
            Text = id.HasValue ? "Edit Product" : "Add Product";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ClientSize = new Size(440, 390);
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Color.FromArgb(250, 246, 252);
            nameBox = AddField("Product name", 20, 20);
            descriptionBox = AddField("Description (optional)", 20, 76);
            categoryBox = AddField("Category (optional)", 20, 132);
            typeBox = AddField("Product type", 20, 188);
            priceBox = AddField("Selling price", 20, 244);
            stockBox = AddField("Stock quantity", 20, 300);
            Button save = new Button(); save.Text = "Save"; save.SetBounds(245, 350, 80, 30);
            save.BackColor = Color.FromArgb(111, 76, 130); save.ForeColor = Color.White;
            save.Click += SaveProduct;
            Button cancel = new Button(); cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel;
            cancel.SetBounds(335, 350, 80, 30);
            Controls.Add(save); Controls.Add(cancel);
            if (id.HasValue) LoadProduct();
        }

        private TextBox AddField(string caption, int x, int y)
        {
            Label label = new Label(); label.Text = caption; label.SetBounds(x, y, 180, 22);
            TextBox box = new TextBox(); box.SetBounds(x + 185, y - 2, 220, 25);
            Controls.Add(label); Controls.Add(box); return box;
        }

        private void LoadProduct()
        {
            try
            {
                using (SqlConnection c = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT ProductName, Description, Category, ProductType, SellingPrice, StockQuantity FROM Product WHERE ProductID=@id", c))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = productId.Value;
                    c.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            nameBox.Text = Convert.ToString(r["ProductName"]);
                            descriptionBox.Text = Convert.ToString(r["Description"]);
                            categoryBox.Text = Convert.ToString(r["Category"]);
                            typeBox.Text = Convert.ToString(r["ProductType"]);
                            priceBox.Text = Convert.ToString(r["SellingPrice"]);
                            stockBox.Text = Convert.ToString(r["StockQuantity"]);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void SaveProduct(object sender, EventArgs e)
        {
            decimal price; int stock;
            if (String.IsNullOrWhiteSpace(nameBox.Text) || String.IsNullOrWhiteSpace(typeBox.Text) ||
                !Decimal.TryParse(priceBox.Text, out price) || !Int32.TryParse(stockBox.Text, out stock) ||
                price < 0 || stock < 0)
            {
                MessageBox.Show("Enter a product name, product type, valid selling price, and whole-number stock quantity.");
                return;
            }
            try
            {
                string sql = productId.HasValue
                    ? "UPDATE Product SET ProductName=@name, Description=@description, Category=@category, ProductType=@type, SellingPrice=@price, StockQuantity=@stock WHERE ProductID=@id"
                    : "INSERT INTO Product (ProductName, Description, Category, ProductType, SellingPrice, StockQuantity) VALUES (@name, @description, @category, @type, @price, @stock)";
                using (SqlConnection c = database.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, c))
                {
                    AddText(cmd, "@name", nameBox.Text, false);
                    AddText(cmd, "@description", descriptionBox.Text, true);
                    AddText(cmd, "@category", categoryBox.Text, true);
                    AddText(cmd, "@type", typeBox.Text, false);
                    cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = price;
                    cmd.Parameters.Add("@stock", SqlDbType.Int).Value = stock;
                    if (productId.HasValue) cmd.Parameters.Add("@id", SqlDbType.Int).Value = productId.Value;
                    c.Open(); cmd.ExecuteNonQuery();
                }
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Could not save product.\n\n" + ex.Message); }
        }

        private void AddText(SqlCommand cmd, string parameter, string value, bool nullable)
        {
            cmd.Parameters.Add(parameter, SqlDbType.VarChar).Value =
                nullable && String.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }
    }
}
