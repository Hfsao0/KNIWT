using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CrochetBusinessApp
{
    public class ReportsForm : Form
    {
        private readonly Database database = new Database();
        private ComboBox reportChoice;
        private DateTimePicker startDate;
        private DateTimePicker endDate;
        private DataGridView reportGrid;
        private Label titleLabel;
        private Label infoLabel;
        private Button loadButton;
        private Button printButton;
        private PrintDocument printDocument;
        private int printRowIndex = 0;

        private readonly Color plum = Color.FromArgb(75, 43, 82);
        private readonly Color purple = Color.FromArgb(119, 82, 145);
        private readonly Color pale = Color.FromArgb(248, 243, 250);
        private readonly Color pink = Color.FromArgb(239, 213, 229);

        public ReportsForm()
        {
            Text = "KNIWT | Reports";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1100, 700);
            MinimumSize = new Size(900, 600);
            BackColor = pale;
            Font = new Font("Segoe UI", 9F);

            BuildInterface();
            LoadReport();
        }

        private void BuildInterface()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 95;
            header.BackColor = plum;
            Controls.Add(header);

            titleLabel = new Label();
            titleLabel.Text = "Business Reports";
            titleLabel.Font = new Font("Georgia", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(25, 15);
            header.Controls.Add(titleLabel);

            Label subtitle = new Label();
            subtitle.Text = "KNIWT  |  Sales, expenses, products and inventory";
            subtitle.Font = new Font("Segoe UI", 9F);
            subtitle.ForeColor = Color.FromArgb(235, 220, 240);
            subtitle.AutoSize = true;
            subtitle.Location = new Point(28, 58);
            header.Controls.Add(subtitle);

            Panel filters = new Panel();
            filters.Dock = DockStyle.Top;
            filters.Height = 105;
            filters.BackColor = Color.White;
            filters.Padding = new Padding(20, 12, 20, 10);
            Controls.Add(filters);

            Label reportLabel = MakeLabel("Report", 20, 13);
            filters.Controls.Add(reportLabel);

            reportChoice = new ComboBox();
            reportChoice.DropDownStyle = ComboBoxStyle.DropDownList;
            reportChoice.Font = new Font("Segoe UI", 10F);
            reportChoice.Items.AddRange(new object[]
            {
                "Sales Summary",
                "Expense Report",
                "Profit Overview",
                "Best-Selling Products",
                "Customer Order History",
                "Low Stock Materials"
            });
            reportChoice.SelectedIndex = 0;
            reportChoice.Location = new Point(20, 38);
            reportChoice.Size = new Size(245, 30);
            filters.Controls.Add(reportChoice);

            Label fromLabel = MakeLabel("From", 290, 13);
            filters.Controls.Add(fromLabel);

            startDate = new DateTimePicker();
            startDate.Format = DateTimePickerFormat.Short;
            startDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            startDate.Location = new Point(290, 38);
            startDate.Size = new Size(125, 28);
            filters.Controls.Add(startDate);

            Label toLabel = MakeLabel("To", 435, 13);
            filters.Controls.Add(toLabel);

            endDate = new DateTimePicker();
            endDate.Format = DateTimePickerFormat.Short;
            endDate.Value = DateTime.Today;
            endDate.Location = new Point(435, 38);
            endDate.Size = new Size(125, 28);
            filters.Controls.Add(endDate);

            loadButton = new Button();
            loadButton.Text = "Load Report";
            loadButton.BackColor = purple;
            loadButton.ForeColor = Color.White;
            loadButton.FlatStyle = FlatStyle.Flat;
            loadButton.FlatAppearance.BorderSize = 0;
            loadButton.Location = new Point(585, 36);
            loadButton.Size = new Size(125, 34);
            loadButton.Click += delegate { LoadReport(); };
            filters.Controls.Add(loadButton);

            printButton = new Button();
            printButton.Text = "Print";
            printButton.BackColor = pink;
            printButton.ForeColor = plum;
            printButton.FlatStyle = FlatStyle.Flat;
            printButton.FlatAppearance.BorderSize = 0;
            printButton.Location = new Point(720, 36);
            printButton.Size = new Size(95, 34);
            printButton.Click += PrintReport;
            filters.Controls.Add(printButton);

            infoLabel = new Label();
            infoLabel.Dock = DockStyle.Top;
            infoLabel.Height = 42;
            infoLabel.Padding = new Padding(22, 12, 10, 5);
            infoLabel.ForeColor = plum;
            infoLabel.BackColor = pale;
            infoLabel.Text = "Select a report and date range, then click Load Report.";
            Controls.Add(infoLabel);

            reportGrid = new DataGridView();
            reportGrid.Dock = DockStyle.Fill;
            reportGrid.BackgroundColor = Color.White;
            reportGrid.BorderStyle = BorderStyle.None;
            reportGrid.AllowUserToAddRows = false;
            reportGrid.AllowUserToDeleteRows = false;
            reportGrid.ReadOnly = true;
            reportGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reportGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            reportGrid.MultiSelect = false;
            reportGrid.RowHeadersVisible = false;
            reportGrid.EnableHeadersVisualStyles = false;
            reportGrid.ColumnHeadersDefaultCellStyle.BackColor = plum;
            reportGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            reportGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            reportGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(229, 211, 237);
            reportGrid.DefaultCellStyle.SelectionForeColor = plum;
            reportGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 247, 251);
            reportGrid.RowTemplate.Height = 30;
            Controls.Add(reportGrid);

            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        private Label MakeLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.ForeColor = plum;
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            return label;
        }

        private void LoadReport()
        {
            if (startDate.Value.Date > endDate.Value.Date)
            {
                MessageBox.Show("The From date cannot be after the To date.", "Check dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string report = reportChoice.SelectedItem == null ? "Sales Summary" : reportChoice.SelectedItem.ToString();
            DateTime from = startDate.Value.Date;
            DateTime toExclusive = endDate.Value.Date.AddDays(1);

            try
            {
                DataTable table = new DataTable();
                using (SqlConnection connection = database.GetConnection())
                using (SqlCommand command = connection.CreateCommand())
                {
                    if (report == "Sales Summary")
                    {
                        command.CommandText =
                            "SELECT " +
                            "COUNT(*) AS CompletedOrders, " +
                            "ISNULL(SUM(TotalAmount), 0) AS CompletedSales, " +
                            "(SELECT COUNT(*) FROM CustomerOrder WHERE OrderStatus = 'Processing' AND OrderDate >= @FromDate AND OrderDate < @ToDate) AS ProcessingOrders, " +
                            "(SELECT COUNT(*) FROM CustomerOrder WHERE OrderStatus = 'Cancelled' AND OrderDate >= @FromDate AND OrderDate < @ToDate) AS CancelledOrders " +
                            "FROM CustomerOrder WHERE OrderStatus = 'Completed' AND OrderDate >= @FromDate AND OrderDate < @ToDate;";
                    }
                    else if (report == "Expense Report")
                    {
                        command.CommandText =
                            "SELECT ExpenseID, ExpenseName, Category, Amount, ExpenseDate " +
                            "FROM Expense WHERE ExpenseDate >= @FromDate AND ExpenseDate < @ToDate " +
                            "ORDER BY ExpenseDate DESC, ExpenseID DESC;";
                    }
                    else if (report == "Profit Overview")
                    {
                        command.CommandText =
                            "SELECT " +
                            "ISNULL((SELECT SUM(TotalAmount) FROM CustomerOrder WHERE OrderStatus = 'Completed' AND OrderDate >= @FromDate AND OrderDate < @ToDate), 0) AS CompletedSales, " +
                            "ISNULL((SELECT SUM(Amount) FROM Expense WHERE ExpenseDate >= @FromDate AND ExpenseDate < @ToDate), 0) AS Expenses, " +
                            "ISNULL((SELECT SUM(TotalAmount) FROM CustomerOrder WHERE OrderStatus = 'Completed' AND OrderDate >= @FromDate AND OrderDate < @ToDate), 0) - " +
                            "ISNULL((SELECT SUM(Amount) FROM Expense WHERE ExpenseDate >= @FromDate AND ExpenseDate < @ToDate), 0) AS EstimatedProfit;";
                    }
                    else if (report == "Best-Selling Products")
                    {
                        command.CommandText =
                            "SELECT TOP 10 p.ProductID, p.ProductName, SUM(od.Quantity) AS QuantitySold, " +
                            "SUM(od.Quantity * od.UnitPrice) AS SalesAmount " +
                            "FROM OrderDetail od INNER JOIN CustomerOrder co ON od.OrderID = co.OrderID " +
                            "INNER JOIN Product p ON od.ProductID = p.ProductID " +
                            "WHERE co.OrderStatus = 'Completed' AND co.OrderDate >= @FromDate AND co.OrderDate < @ToDate " +
                            "GROUP BY p.ProductID, p.ProductName ORDER BY QuantitySold DESC;";
                    }
                    else if (report == "Customer Order History")
                    {
                        command.CommandText =
                            "SELECT c.CustomerID, c.CustomerName, co.OrderID, co.OrderDate, co.OrderStatus, " +
                            "co.TotalAmount, co.Discount, co.DeliveryCharges " +
                            "FROM CustomerOrder co INNER JOIN Customer c ON co.CustomerID = c.CustomerID " +
                            "WHERE co.OrderDate >= @FromDate AND co.OrderDate < @ToDate " +
                            "ORDER BY co.OrderDate DESC, co.OrderID DESC;";
                    }
                    else
                    {
                        command.CommandText =
                            "SELECT MaterialID, MaterialName, Category, Colour, Unit, StockQuantity, ReorderLevel " +
                            "FROM Material WHERE StockQuantity <= ReorderLevel " +
                            "ORDER BY MaterialName;";
                    }

                    if (report != "Low Stock Materials")
                    {
                        command.Parameters.Add("@FromDate", SqlDbType.Date).Value = from;
                        command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toExclusive;
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }

                reportGrid.DataSource = table;
                infoLabel.Text = report + "   |   " + table.Rows.Count.ToString() + " row(s)";
                if (report == "Profit Overview")
                {
                    infoLabel.Text += "   |   Estimated profit does not subtract material/production costs.";
                }
                else if (report == "Sales Summary")
                {
                    infoLabel.Text += "   |   Only Completed orders count as sales.";
                }
                else if (report == "Low Stock Materials")
                {
                    infoLabel.Text += "   |   Date filters do not apply to current stock levels.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load this report.\n\n" + ex.Message,
                    "KNIWT Reports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintReport(object sender, EventArgs e)
        {
            if (reportGrid.DataSource == null || reportGrid.Rows.Count == 0)
            {
                MessageBox.Show("There is no report data to print.", "KNIWT Reports",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (PrintDialog dialog = new PrintDialog())
            {
                dialog.Document = printDocument;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    printRowIndex = 0;
                    printDocument.Print();
                }
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int y = top;

            using (Font headingFont = new Font("Georgia", 16F, FontStyle.Bold))
            using (Font normalFont = new Font("Arial", 8F))
            using (Font boldFont = new Font("Arial", 8F, FontStyle.Bold))
            using (Pen linePen = new Pen(Color.Gray))
            {
                string heading = "KNIWT - " + reportChoice.SelectedItem.ToString();
                e.Graphics.DrawString(heading, headingFont, Brushes.Black, left, y);
                y += 32;
                e.Graphics.DrawString("Date range: " + startDate.Value.ToShortDateString() +
                    " to " + endDate.Value.ToShortDateString(), normalFont, Brushes.Black, left, y);
                y += 24;

                DataTable table = reportGrid.DataSource as DataTable;
                if (table == null)
                {
                    e.HasMorePages = false;
                    return;
                }

                int columnCount = table.Columns.Count;
                int columnWidth = Math.Max(65, e.MarginBounds.Width / Math.Max(1, columnCount));
                int rowHeight = 22;

                for (int col = 0; col < columnCount; col++)
                {
                    string header = table.Columns[col].ColumnName;
                    e.Graphics.DrawString(header, boldFont, Brushes.Black,
                        left + col * columnWidth, y);
                }
                y += rowHeight;
                e.Graphics.DrawLine(linePen, left, y, e.MarginBounds.Right, y);
                y += 5;

                while (printRowIndex < table.Rows.Count)
                {
                    if (y + rowHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    for (int col = 0; col < columnCount; col++)
                    {
                        string value = Convert.ToString(table.Rows[printRowIndex][col]);
                        if (value.Length > 22) value = value.Substring(0, 22);
                        e.Graphics.DrawString(value, normalFont, Brushes.Black,
                            left + col * columnWidth, y);
                    }

                    y += rowHeight;
                    printRowIndex++;
                }
            }

            e.HasMorePages = false;
        }
    }
}
