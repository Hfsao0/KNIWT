using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CrochetBusinessApp
{
    public class ExpenseManagementForm : Form
    {
        private readonly Database database = new Database();
        private DataGridView expenseGrid;
        private TextBox searchBox;
        private Label summaryLabel;

        public ExpenseManagementForm()
        {
            Text = "KNIWT | Expense Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1000, 650);
            MinimumSize = new Size(800, 500);
            BackColor = Color.FromArgb(250, 246, 252);
            Font = new Font("Segoe UI", 9F);

            Label heading = new Label();
            heading.Text = "Expense Management";
            heading.Font = new Font("Georgia", 21F, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(79, 40, 94);
            heading.Location = new Point(25, 20);
            heading.AutoSize = true;
            Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Record and track your KNIWT business expenses";
            subtitle.ForeColor = Color.FromArgb(120, 103, 126);
            subtitle.Location = new Point(28, 60);
            subtitle.AutoSize = true;
            Controls.Add(subtitle);

            searchBox = new TextBox();
            searchBox.Location = new Point(28, 105);
            searchBox.Size = new Size(300, 30);
            searchBox.Font = new Font("Segoe UI", 10F);
            searchBox.TextChanged += delegate { LoadExpenses(); };
            Controls.Add(searchBox);

            Label searchLabel = new Label();
            searchLabel.Text = "Search expense or category";
            searchLabel.Location = new Point(340, 110);
            searchLabel.AutoSize = true;
            searchLabel.ForeColor = Color.FromArgb(91, 63, 105);
            Controls.Add(searchLabel);

            summaryLabel = new Label();
            summaryLabel.Location = new Point(28, 150);
            summaryLabel.AutoSize = true;
            summaryLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            summaryLabel.ForeColor = Color.FromArgb(91, 63, 105);
            Controls.Add(summaryLabel);

            expenseGrid = new DataGridView();
            expenseGrid.Location = new Point(28, 180);
            expenseGrid.Size = new Size(925, 350);
            expenseGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            expenseGrid.ReadOnly = true;
            expenseGrid.AllowUserToAddRows = false;
            expenseGrid.AllowUserToDeleteRows = false;
            expenseGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            expenseGrid.MultiSelect = false;
            expenseGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            expenseGrid.BackgroundColor = Color.White;
            expenseGrid.BorderStyle = BorderStyle.None;
            expenseGrid.RowHeadersVisible = false;
            expenseGrid.EnableHeadersVisualStyles = false;
            expenseGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(91, 63, 105);
            expenseGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            expenseGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            expenseGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 211, 239);
            expenseGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(55, 38, 64);
            expenseGrid.RowTemplate.Height = 31;
            Controls.Add(expenseGrid);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Location = new Point(28, 545);
            buttons.AutoSize = true;
            buttons.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(buttons);

            AddButton(buttons, "Refresh", delegate { LoadExpenses(); });
            AddButton(buttons, "Add Expense", delegate { OpenEditor(null); });
            AddButton(buttons, "Edit Expense", delegate { EditSelected(); });
            AddButton(buttons, "Delete Expense", delegate { DeleteSelected(); });

            LoadExpenses();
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

        private void LoadExpenses()
        {
            try
            {
                using (SqlConnection connection = database.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT ExpenseID, ExpenseName, Category, Amount, ExpenseDate FROM Expense " +
                    "WHERE ExpenseName LIKE @search OR Category LIKE @search " +
                    "ORDER BY ExpenseDate DESC, ExpenseID DESC", connection))
                {
                    adapter.SelectCommand.Parameters.Add("@search", SqlDbType.VarChar, 255).Value =
                        "%" + searchBox.Text.Trim() + "%";
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    expenseGrid.DataSource = table;
                    if (expenseGrid.Columns["Amount"] != null)
                        expenseGrid.Columns["Amount"].DefaultCellStyle.Format = "N2";
                    if (expenseGrid.Columns["ExpenseDate"] != null)
                        expenseGrid.Columns["ExpenseDate"].DefaultCellStyle.Format = "dd-MMM-yyyy";

                    decimal total = 0;
                    foreach (DataRow row in table.Rows)
                        total += Convert.ToDecimal(row["Amount"]);
                    summaryLabel.Text = "Expenses displayed: " + table.Rows.Count +
                        "     |     Total shown: Rs. " + total.ToString("N2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load expenses.\n\n" + ex.Message, "KNIWT",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int SelectedExpenseId()
        {
            if (expenseGrid.CurrentRow == null || expenseGrid.CurrentRow.Cells["ExpenseID"].Value == null)
                return -1;
            return Convert.ToInt32(expenseGrid.CurrentRow.Cells["ExpenseID"].Value);
        }

        private void OpenEditor(int? id)
        {
            using (ExpenseEditorForm form = new ExpenseEditorForm(database, id))
            {
                if (form.ShowDialog(this) == DialogResult.OK) LoadExpenses();
            }
        }

        private void EditSelected()
        {
            int id = SelectedExpenseId();
            if (id == -1) { MessageBox.Show("Please select an expense first."); return; }
            OpenEditor(id);
        }

        private void DeleteSelected()
        {
            int id = SelectedExpenseId();
            if (id == -1) { MessageBox.Show("Please select an expense first."); return; }
            if (MessageBox.Show("Are you sure you want to delete this expense?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = database.GetConnection())
                using (SqlCommand command = new SqlCommand("DELETE FROM Expense WHERE ExpenseID=@id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                LoadExpenses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete this expense.\n\n" + ex.Message, "KNIWT",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal class ExpenseEditorForm : Form
    {
        private readonly Database database;
        private readonly int? expenseId;
        private TextBox nameBox, categoryBox, amountBox;
        private DateTimePicker datePicker;

        public ExpenseEditorForm(Database db, int? id)
        {
            database = db;
            expenseId = id;
            Text = id.HasValue ? "Edit Expense" : "Add Expense";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ClientSize = new Size(460, 310);
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(250, 246, 252);
            Font = new Font("Segoe UI", 9F);

            nameBox = AddTextField("Expense name", 25, 25);
            categoryBox = AddTextField("Category (optional)", 25, 82);
            amountBox = AddTextField("Amount (Rs.)", 25, 139);

            Label dateLabel = new Label();
            dateLabel.Text = "Expense date";
            dateLabel.SetBounds(25, 196, 160, 24);
            Controls.Add(dateLabel);

            datePicker = new DateTimePicker();
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.SetBounds(190, 194, 240, 27);
            Controls.Add(datePicker);

            Button save = new Button();
            save.Text = "Save";
            save.SetBounds(260, 250, 80, 32);
            save.BackColor = Color.FromArgb(111, 76, 130);
            save.ForeColor = Color.White;
            save.FlatStyle = FlatStyle.Flat;
            save.Click += SaveExpense;
            Controls.Add(save);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.SetBounds(350, 250, 80, 32);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = save;
            CancelButton = cancel;

            if (expenseId.HasValue) LoadExpense();
        }

        private TextBox AddTextField(string caption, int x, int y)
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

        private void LoadExpense()
        {
            try
            {
                using (SqlConnection connection = database.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT ExpenseName, Category, Amount, ExpenseDate FROM Expense WHERE ExpenseID=@id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = expenseId.Value;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nameBox.Text = Convert.ToString(reader["ExpenseName"]);
                            categoryBox.Text = reader["Category"] == DBNull.Value ? "" : Convert.ToString(reader["Category"]);
                            amountBox.Text = Convert.ToString(reader["Amount"]);
                            datePicker.Value = Convert.ToDateTime(reader["ExpenseDate"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load expense.\n\n" + ex.Message);
            }
        }

        private void SaveExpense(object sender, EventArgs e)
        {
            decimal amount;
            if (String.IsNullOrWhiteSpace(nameBox.Text) ||
                !Decimal.TryParse(amountBox.Text, out amount) || amount < 0)
            {
                MessageBox.Show("Enter an expense name and a valid non-negative amount.");
                return;
            }

            try
            {
                string sql = expenseId.HasValue
                    ? "UPDATE Expense SET ExpenseName=@name, Category=@category, Amount=@amount, ExpenseDate=@date WHERE ExpenseID=@id"
                    : "INSERT INTO Expense (ExpenseName, Category, Amount, ExpenseDate) VALUES (@name, @category, @amount, @date)";

                using (SqlConnection connection = database.GetConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@name", SqlDbType.VarChar, 255).Value = nameBox.Text.Trim();
                    command.Parameters.Add("@category", SqlDbType.VarChar, 255).Value =
                        String.IsNullOrWhiteSpace(categoryBox.Text) ? (object)DBNull.Value : categoryBox.Text.Trim();
                    command.Parameters.Add("@amount", SqlDbType.Decimal).Value = amount;
                    command.Parameters.Add("@date", SqlDbType.Date).Value = datePicker.Value.Date;
                    if (expenseId.HasValue)
                        command.Parameters.Add("@id", SqlDbType.Int).Value = expenseId.Value;

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save expense.\n\n" + ex.Message, "KNIWT",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
