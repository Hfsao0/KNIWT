using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CrochetBusinessApp
{
    public class CustomerManagementForm : Form
    {
        private readonly Color plum = Color.FromArgb(74, 36, 110);
        private readonly Color purple = Color.FromArgb(132, 62, 186);
        private readonly Color pink = Color.FromArgb(240, 140, 195);
        private readonly Color pale = Color.FromArgb(250, 245, 255);
        private readonly Color lilac = Color.FromArgb(242, 232, 253);

        private DataGridView grid;
        private TextBox searchBox;
        private Label countLabel;

        public CustomerManagementForm()
        {
            Text = "KNIWT | Customer Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1050, 680);
            MinimumSize = new Size(850, 550);
            BackColor = pale;
            Font = new Font("Segoe UI", 9);

            BuildPage();
            LoadCustomers();
        }

        private void BuildPage()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 112;
            header.BackColor = Color.White;
            Controls.Add(header);

            Label title = new Label();
            title.Text = "Customer Management";
            title.Font = new Font("Georgia", 22, FontStyle.Bold);
            title.ForeColor = plum;
            title.Location = new Point(28, 18);
            title.AutoSize = true;
            header.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Manage your KNIWT customer records";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = Color.FromArgb(132, 116, 152);
            subtitle.Location = new Point(31, 62);
            subtitle.AutoSize = true;
            header.Controls.Add(subtitle);

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(25);
            content.BackColor = pale;
            Controls.Add(content);
            content.BringToFront();

            Panel toolbar = new Panel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 65;
            toolbar.BackColor = pale;
            content.Controls.Add(toolbar);

            searchBox = new TextBox();
            searchBox.Font = new Font("Segoe UI", 10);
            searchBox.Location = new Point(0, 12);
            searchBox.Size = new Size(300, 34);
       
            searchBox.TextChanged += (s, e) => LoadCustomers();
            toolbar.Controls.Add(searchBox);

            Button addButton = MakeButton("+ Add Customer", purple, Color.White);
            addButton.Location = new Point(320, 8);
            addButton.Size = new Size(145, 40);
            addButton.Click += AddCustomer;
            toolbar.Controls.Add(addButton);

            Button editButton = MakeButton("Edit Selected", Color.FromArgb(170, 115, 205), Color.White);
            editButton.Location = new Point(475, 8);
            editButton.Size = new Size(135, 40);
            editButton.Click += EditCustomer;
            toolbar.Controls.Add(editButton);

            Button deleteButton = MakeButton("Delete Selected", Color.FromArgb(218, 105, 155), Color.White);
            deleteButton.Location = new Point(620, 8);
            deleteButton.Size = new Size(145, 40);
            deleteButton.Click += DeleteCustomer;
            toolbar.Controls.Add(deleteButton);

            Button refreshButton = MakeButton("Refresh", lilac, plum);
            refreshButton.Location = new Point(775, 8);
            refreshButton.Size = new Size(100, 40);
            refreshButton.Click += (s, e) => LoadCustomers();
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
            grid.RowTemplate.Height = 38;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersDefaultCellStyle.BackColor = lilac;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = plum;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grid.DefaultCellStyle.ForeColor = plum;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 238, 254);
            grid.DefaultCellStyle.SelectionForeColor = plum;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 249, 255);
            content.Controls.Add(grid);

            Panel footer = new Panel();
            footer.Dock = DockStyle.Bottom;
            footer.Height = 35;
            footer.BackColor = pale;
            content.Controls.Add(footer);

            countLabel = new Label();
            countLabel.Dock = DockStyle.Left;
            countLabel.ForeColor = plum;
            countLabel.TextAlign = ContentAlignment.MiddleLeft;
            countLabel.AutoSize = false;
            countLabel.Width = 350;
            footer.Controls.Add(countLabel);

            grid.BringToFront();
        }

        private Button MakeButton(string text, Color back, Color fore)
        {
            Button button = new Button();
            button.Text = text;
            button.BackColor = back;
            button.ForeColor = fore;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection con = new Database().GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT CustomerID, CustomerName, Phone, Email, Address
                        FROM dbo.Customer
                        WHERE CustomerName LIKE @Search
                           OR ISNULL(Phone, '') LIKE @Search
                        ORDER BY CustomerID DESC;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        string search = searchBox == null ? "" : searchBox.Text.Trim();
                        cmd.Parameters.Add("@Search", SqlDbType.VarChar, 200).Value = "%" + search + "%";

                        DataTable table = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(table);
                        }

                        grid.DataSource = table;
                        countLabel.Text = "Customers displayed: " + table.Rows.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load customers.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddCustomer(object sender, EventArgs e)
        {
            using (CustomerEntryForm entry = new CustomerEntryForm())
            {
                if (entry.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (SqlConnection con = new Database().GetConnection())
                        {
                            con.Open();
                            string query = @"
                                INSERT INTO dbo.Customer (CustomerName, Phone, Email, Address)
                                VALUES (@Name, @Phone, @Email, @Address);";

                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                AddCustomerParameters(cmd, entry);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadCustomers();
                        MessageBox.Show("Customer added successfully.", "KNIWT",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not add customer.\n\n" + ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void EditCustomer(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            int id = Convert.ToInt32(grid.CurrentRow.Cells["CustomerID"].Value);

            using (CustomerEntryForm entry = new CustomerEntryForm())
            {
                entry.CustomerName = Convert.ToString(grid.CurrentRow.Cells["CustomerName"].Value);
                entry.Phone = Convert.ToString(grid.CurrentRow.Cells["Phone"].Value);
                entry.Email = Convert.ToString(grid.CurrentRow.Cells["Email"].Value);
                entry.Address = Convert.ToString(grid.CurrentRow.Cells["Address"].Value);

                if (entry.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        using (SqlConnection con = new Database().GetConnection())
                        {
                            con.Open();
                            string query = @"
                                UPDATE dbo.Customer
                                SET CustomerName = @Name,
                                    Phone = @Phone,
                                    Email = @Email,
                                    Address = @Address
                                WHERE CustomerID = @ID;";

                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                AddCustomerParameters(cmd, entry);
                                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadCustomers();
                        MessageBox.Show("Customer updated successfully.", "KNIWT",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not update customer.\n\n" + ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DeleteCustomer(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            int id = Convert.ToInt32(grid.CurrentRow.Cells["CustomerID"].Value);
            string name = Convert.ToString(grid.CurrentRow.Cells["CustomerName"].Value);

            DialogResult answer = MessageBox.Show(
                "Delete customer \"" + name + "\"?\n\nIf this customer has orders, SQL Server may prevent deletion to protect order history.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = new Database().GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM dbo.Customer WHERE CustomerID = @ID;", con))
                    {
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadCustomers();
                MessageBox.Show("Customer deleted successfully.", "KNIWT",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "This customer could not be deleted. They may have existing orders, and keeping their order history is important.\n\n" + ex.Message,
                    "Unable to Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AddCustomerParameters(SqlCommand cmd, CustomerEntryForm entry)
        {
            cmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = entry.CustomerName.Trim();
            cmd.Parameters.Add("@Phone", SqlDbType.VarChar, 30).Value =
                string.IsNullOrWhiteSpace(entry.Phone) ? (object)DBNull.Value : entry.Phone.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value =
                string.IsNullOrWhiteSpace(entry.Email) ? (object)DBNull.Value : entry.Email.Trim();
            cmd.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value =
                string.IsNullOrWhiteSpace(entry.Address) ? (object)DBNull.Value : entry.Address.Trim();
        }
    }

    internal class CustomerEntryForm : Form
    {
        private TextBox nameBox;
        private TextBox phoneBox;
        private TextBox emailBox;
        private TextBox addressBox;

        public string CustomerName { get { return nameBox.Text; } set { nameBox.Text = value ?? ""; } }
        public string Phone { get { return phoneBox.Text; } set { phoneBox.Text = value ?? ""; } }
        public string Email { get { return emailBox.Text; } set { emailBox.Text = value ?? ""; } }
        public string Address { get { return addressBox.Text; } set { addressBox.Text = value ?? ""; } }

        public CustomerEntryForm()
        {
            Text = "Customer Details";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Size = new Size(460, 390);
            BackColor = Color.FromArgb(250, 245, 255);
            Font = new Font("Segoe UI", 9);

            Label heading = new Label();
            heading.Text = "Customer Details";
            heading.Font = new Font("Georgia", 18, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(74, 36, 110);
            heading.Location = new Point(25, 18);
            heading.AutoSize = true;
            Controls.Add(heading);

            nameBox = AddField("Customer name *", 70);
            phoneBox = AddField("Phone", 125);
            emailBox = AddField("Email", 180);
            addressBox = AddField("Address", 235);

            Button save = new Button();
            save.Text = "Save";
            save.Location = new Point(245, 300);
            save.Size = new Size(85, 36);
            save.BackColor = Color.FromArgb(132, 62, 186);
            save.ForeColor = Color.White;
            save.FlatStyle = FlatStyle.Flat;
            save.FlatAppearance.BorderSize = 0;
            save.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    MessageBox.Show("Customer name is required.");
                    nameBox.Focus();
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(save);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.Location = new Point(340, 300);
            cancel.Size = new Size(85, 36);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = save;
            CancelButton = cancel;
        }

        private TextBox AddField(string caption, int y)
        {
            Label label = new Label();
            label.Text = caption;
            label.Location = new Point(27, y);
            label.Size = new Size(150, 20);
            label.ForeColor = Color.FromArgb(74, 36, 110);
            Controls.Add(label);

            TextBox box = new TextBox();
            box.Location = new Point(180, y - 3);
            box.Size = new Size(245, 25);
            box.Font = new Font("Segoe UI", 9);
            Controls.Add(box);
            return box;
        }
    }
}
