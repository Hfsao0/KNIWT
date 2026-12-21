using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CrochetBusinessApp
{
    public class SupplierManagementForm : Form
    {
        private readonly Database database = new Database();
        private DataGridView supplierGrid;
        private TextBox searchBox;
        private Label countLabel;

        public SupplierManagementForm()
        {
            Text = "KNIWT | Supplier Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1000, 650);
            MinimumSize = new Size(800, 500);
            BackColor = Color.FromArgb(250, 246, 252);
            Font = new Font("Segoe UI", 9F);

            Label heading = new Label();
            heading.Text = "Supplier Management";
            heading.Font = new Font("Georgia", 21F, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(79, 40, 94);
            heading.Location = new Point(25, 20);
            heading.AutoSize = true;
            Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Keep your supplier contact details organised";
            subtitle.ForeColor = Color.FromArgb(120, 103, 126);
            subtitle.Location = new Point(28, 60);
            subtitle.AutoSize = true;
            Controls.Add(subtitle);

            searchBox = new TextBox();
            searchBox.Location = new Point(28, 105);
            searchBox.Size = new Size(300, 30);
            searchBox.Font = new Font("Segoe UI", 10F);
            searchBox.TextChanged += delegate { LoadSuppliers(); };
            Controls.Add(searchBox);

            Button searchHint = new Button();
            searchHint.Text = "Search name, phone or email";
            searchHint.Location = new Point(338, 103);
            searchHint.Size = new Size(205, 32);
            searchHint.Enabled = false;
            searchHint.BackColor = Color.FromArgb(239, 228, 245);
            searchHint.ForeColor = Color.FromArgb(91, 63, 105);
            Controls.Add(searchHint);

            countLabel = new Label();
            countLabel.Location = new Point(28, 150);
            countLabel.AutoSize = true;
            countLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            countLabel.ForeColor = Color.FromArgb(91, 63, 105);
            Controls.Add(countLabel);

            supplierGrid = new DataGridView();
            supplierGrid.Location = new Point(28, 180);
            supplierGrid.Size = new Size(925, 350);
            supplierGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            supplierGrid.ReadOnly = true;
            supplierGrid.AllowUserToAddRows = false;
            supplierGrid.AllowUserToDeleteRows = false;
            supplierGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            supplierGrid.MultiSelect = false;
            supplierGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            supplierGrid.BackgroundColor = Color.White;
            supplierGrid.BorderStyle = BorderStyle.None;
            supplierGrid.RowHeadersVisible = false;
            supplierGrid.EnableHeadersVisualStyles = false;
            supplierGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(91, 63, 105);
            supplierGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            supplierGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            supplierGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 211, 239);
            supplierGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(55, 38, 64);
            supplierGrid.RowTemplate.Height = 31;
            Controls.Add(supplierGrid);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Location = new Point(28, 545);
            buttons.AutoSize = true;
            buttons.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(buttons);

            AddButton(buttons, "Refresh", delegate { LoadSuppliers(); });
            AddButton(buttons, "Add Supplier", delegate { OpenEditor(null); });
            AddButton(buttons, "Edit Supplier", delegate { EditSelected(); });
            AddButton(buttons, "Delete Supplier", delegate { DeleteSelected(); });

            LoadSuppliers();
        }

        private void AddButton(FlowLayoutPanel panel, string caption, Action action)
        {
            Button button = new Button();
            button.Text = caption;
            button.Width = 135;
            button.Height = 36;
            button.Margin = new Padding(0, 0, 10, 0);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(111, 76, 130);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Click += delegate { action(); };
            panel.Controls.Add(button);
        }

        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection connection = database.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT SupplierID, SupplierName, Phone, Email, Address FROM Supplier " +
                    "WHERE SupplierName LIKE @search OR Phone LIKE @search OR Email LIKE @search " +
                    "ORDER BY SupplierName", connection))
                {
                    adapter.SelectCommand.Parameters.Add("@search", SqlDbType.VarChar, 255).Value =
                        "%" + searchBox.Text.Trim() + "%";
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    supplierGrid.DataSource = table;
                    countLabel.Text = "Suppliers displayed: " + table.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load suppliers.\n\n" + ex.Message, "KNIWT",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int SelectedSupplierId()
        {
            if (supplierGrid.CurrentRow == null || supplierGrid.CurrentRow.Cells["SupplierID"].Value == null)
                return -1;
            return Convert.ToInt32(supplierGrid.CurrentRow.Cells["SupplierID"].Value);
        }

        private void OpenEditor(int? id)
        {
            using (SupplierEditorForm form = new SupplierEditorForm(database, id))
            {
                if (form.ShowDialog(this) == DialogResult.OK) LoadSuppliers();
            }
        }

        private void EditSelected()
        {
            int id = SelectedSupplierId();
            if (id == -1) { MessageBox.Show("Please select a supplier first."); return; }
            OpenEditor(id);
        }

        private void DeleteSelected()
        {
            int id = SelectedSupplierId();
            if (id == -1) { MessageBox.Show("Please select a supplier first."); return; }
            if (MessageBox.Show("Are you sure you want to delete this supplier?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = database.GetConnection())
                using (SqlCommand command = new SqlCommand("DELETE FROM Supplier WHERE SupplierID=@id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("This supplier may be linked to purchase records and cannot be deleted.\n\n" + ex.Message,
                    "KNIWT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    internal class SupplierEditorForm : Form
    {
        private readonly Database database;
        private readonly int? supplierId;
        private TextBox nameBox, phoneBox, emailBox, addressBox;

        public SupplierEditorForm(Database db, int? id)
        {
            database = db;
            supplierId = id;
            Text = id.HasValue ? "Edit Supplier" : "Add Supplier";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ClientSize = new Size(460, 330);
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(250, 246, 252);
            Font = new Font("Segoe UI", 9F);

            nameBox = AddField("Supplier name", 25, 25);
            phoneBox = AddField("Phone (optional)", 25, 82);
            emailBox = AddField("Email (optional)", 25, 139);
            addressBox = AddField("Address (optional)", 25, 196);

            Button save = new Button();
            save.Text = "Save";
            save.SetBounds(260, 260, 80, 32);
            save.BackColor = Color.FromArgb(111, 76, 130);
            save.ForeColor = Color.White;
            save.FlatStyle = FlatStyle.Flat;
            save.Click += SaveSupplier;
            Controls.Add(save);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.SetBounds(350, 260, 80, 32);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = save;
            CancelButton = cancel;

            if (supplierId.HasValue) LoadSupplier();
        }

        private TextBox AddField(string caption, int x, int y)
        {
            Label label = new Label();
            label.Text = caption;
            label.SetBounds(x, y, 160, 24);
            TextBox box = new TextBox();
            box.SetBounds(x + 165, y - 2, 240, 25);
            Controls.Add(label);
            Controls.Add(box);
            return box;
        }

        private void LoadSupplier()
        {
            try
            {
                using (SqlConnection connection = database.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT SupplierName, Phone, Email, Address FROM Supplier WHERE SupplierID=@id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = supplierId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nameBox.Text = Convert.ToString(reader["SupplierName"]);
                            phoneBox.Text = reader["Phone"] == DBNull.Value ? "" : Convert.ToString(reader["Phone"]);
                            emailBox.Text = reader["Email"] == DBNull.Value ? "" : Convert.ToString(reader["Email"]);
                            addressBox.Text = reader["Address"] == DBNull.Value ? "" : Convert.ToString(reader["Address"]);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Could not load supplier.\n\n" + ex.Message); }
        }

        private void SaveSupplier(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Supplier name is required.");
                nameBox.Focus();
                return;
            }

            try
            {
                string sql = supplierId.HasValue
                    ? "UPDATE Supplier SET SupplierName=@name, Phone=@phone, Email=@email, Address=@address WHERE SupplierID=@id"
                    : "INSERT INTO Supplier (SupplierName, Phone, Email, Address) VALUES (@name, @phone, @email, @address)";

                using (SqlConnection connection = database.GetConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@name", SqlDbType.VarChar, 255).Value = nameBox.Text.Trim();
                    AddOptional(command, "@phone", phoneBox.Text);
                    AddOptional(command, "@email", emailBox.Text);
                    AddOptional(command, "@address", addressBox.Text);
                    if (supplierId.HasValue)
                        command.Parameters.Add("@id", SqlDbType.Int).Value = supplierId.Value;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save supplier.\n\n" + ex.Message, "KNIWT",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddOptional(SqlCommand command, string parameter, string value)
        {
            command.Parameters.Add(parameter, SqlDbType.VarChar, 255).Value =
                String.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }
    }
}
