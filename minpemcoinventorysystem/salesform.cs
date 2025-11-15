using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;
using ClosedXML.Excel; // Add NuGet package: ClosedXML

namespace minpemcoinventorysystem
{
    public partial class salesform : UserControl
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;Integrated Security=True");

        private Label lblDashboardExplanation;
        private Button btnToggleDashboard;
        private bool isDashboardVisible = false;
        private Chart monthlyChart;
        private decimal monthlyTarget = 100000m;
        private Timer autoRefreshTimer;
        private ToolTip progressTooltip;

        public salesform()
        {
            InitializeComponent();
            InitializeDashboardExplanation();
            InitializeToggleButton();
            InitializeMonthlyChart();
            InitializeAutoRefreshTimer();
            InitializeProgressTooltip();
            this.Load += salesform_Load;
        }

        // ---------------- Tooltip ----------------
        private void InitializeProgressTooltip()
        {
            progressTooltip = new ToolTip();
            progressTooltip.AutoPopDelay = 15000;
            progressTooltip.InitialDelay = 500;
            progressTooltip.ReshowDelay = 200;
            progressTooltip.ShowAlways = true;

            progressTooltip.SetToolTip(monthlyChart,
                "📘 Progress Calculation:\n\n" +
                "   Progress = (Current Month Total Sales ÷ Monthly Target) × 100%\n\n" +
                "Example:\n" +
                "   If sales = ₱50,000 and target = ₱100,000 → Progress = 50%");
        }

        private void InitializeAutoRefreshTimer()
        {
            autoRefreshTimer = new Timer();
            autoRefreshTimer.Interval = 10 * 60 * 60 * 1000;
            autoRefreshTimer.Tick += AutoRefreshTimer_Tick;
            autoRefreshTimer.Start();
        }

        private void AutoRefreshTimer_Tick(object sender, EventArgs e)
        {
            string selectedFilter = DATEPICK.SelectedItem?.ToString() ?? "Daily";
            LoadSalesBarChart(selectedFilter);
            LoadMonthlyLineChart(selectedFilter);
        }

        private void InitializeMonthlyChart()
        {
            monthlyChart = new Chart();
            monthlyChart.Name = "monthlyChart";
            monthlyChart.Size = new Size(800, 400);
            monthlyChart.Location = new Point(20, 450);
            monthlyChart.BackColor = Color.White;
            monthlyChart.BorderlineColor = Color.LightGray;
            monthlyChart.BorderlineWidth = 2;
            monthlyChart.BorderlineDashStyle = ChartDashStyle.Solid;
            monthlyChart.Visible = true;

            this.Controls.Add(monthlyChart);
            monthlyChart.BringToFront();
        }

        private void InitializeToggleButton()
        {
            btnToggleDashboard = new Button();
            btnToggleDashboard.Name = "btnToggleDashboard";
            btnToggleDashboard.Text = "📊 Show Dashboard";
            btnToggleDashboard.Size = new Size(180, 40);
            btnToggleDashboard.Location = new Point(500, 70);
            btnToggleDashboard.BackColor = Color.FromArgb(70, 130, 180);
            btnToggleDashboard.ForeColor = Color.White;
            btnToggleDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggleDashboard.FlatStyle = FlatStyle.Flat;
            btnToggleDashboard.FlatAppearance.BorderSize = 0;
            btnToggleDashboard.Cursor = Cursors.Hand;
            btnToggleDashboard.Click += BtnToggleDashboard_Click;
            btnToggleDashboard.TabStop = false;

            btnToggleDashboard.Visible = true;
            this.Controls.Add(btnToggleDashboard);
            btnToggleDashboard.BringToFront();
        }

        private void InitializeDashboardExplanation()
        {
            lblDashboardExplanation = new Label();
            lblDashboardExplanation.Name = "lblDashboardExplanation";
            lblDashboardExplanation.AutoSize = false;
            lblDashboardExplanation.Size = new Size(300, 300);
            lblDashboardExplanation.Location = new Point(525, 118);
            lblDashboardExplanation.BorderStyle = BorderStyle.FixedSingle;
            lblDashboardExplanation.BackColor = Color.FromArgb(240, 248, 255);
            lblDashboardExplanation.ForeColor = Color.FromArgb(47, 79, 79);
            lblDashboardExplanation.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDashboardExplanation.Padding = new Padding(15);
            lblDashboardExplanation.Text = "Loading dashboard data...";
            lblDashboardExplanation.Visible = false;

            this.Controls.Add(lblDashboardExplanation);
            lblDashboardExplanation.BringToFront();
        }

        private void BtnToggleDashboard_Click(object sender, EventArgs e)
        {
            isDashboardVisible = !isDashboardVisible;
            lblDashboardExplanation.Visible = isDashboardVisible;

            if (isDashboardVisible)
            {
                btnToggleDashboard.Text = "📊 Hide Dashboard";
                btnToggleDashboard.BackColor = Color.FromArgb(178, 34, 34);

                lblDashboardExplanation.Location = new Point(520, 68);
                Timer animationTimer = new Timer();
                int targetY = 118;
                int currentY = 68;
                animationTimer.Interval = 10;
                animationTimer.Tick += (s, args) =>
                {
                    if (currentY < targetY)
                    {
                        currentY += 5;
                        lblDashboardExplanation.Location = new Point(520, currentY);
                    }
                    else
                    {
                        animationTimer.Stop();
                        animationTimer.Dispose();
                    }
                };
                animationTimer.Start();
            }
            else
            {
                btnToggleDashboard.Text = "📊 Show Dashboard";
                btnToggleDashboard.BackColor = Color.FromArgb(70, 130, 180);
            }
        }

        private void salesform_Load(object sender, EventArgs e)
        {
            DATEPICK.DropDownStyle = ComboBoxStyle.DropDownList;
            DATEPICK.Items.Clear();
            DATEPICK.Items.AddRange(new string[] { "Daily", "Weekly", "Monthly", "Yearly" });
            DATEPICK.SelectedIndex = 0;
            DATEPICK.SelectedIndexChanged += DATEPICK_SelectedIndexChanged;

            LoadSalesBarChart("Daily");
            LoadMonthlyLineChart("Daily");
        }

        private void DATEPICK_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedFilter = DATEPICK.SelectedItem.ToString();
            LoadSalesBarChart(selectedFilter);
            LoadMonthlyLineChart(selectedFilter);
        }

        // ---------------- Monthly Chart with Date Filter -------------------

        private void LoadMonthlyLineChart(string filter)
        {
            DateTime today = DateTime.Today;
            DateTime startDate, endDate, prevPeriodStart, prevPeriodEnd;
            string periodLabel = "";

            // Calculate date ranges based on filter
            switch (filter)
            {
                case "Weekly":
                    int diff = (int)today.DayOfWeek;
                    startDate = today.AddDays(-diff);
                    endDate = startDate.AddDays(7);
                    prevPeriodStart = startDate.AddDays(-7);
                    prevPeriodEnd = startDate;
                    periodLabel = $"Week of {startDate:MMM dd, yyyy}";
                    break;

                case "Monthly":
                    startDate = new DateTime(today.Year, today.Month, 1);
                    endDate = startDate.AddMonths(1);
                    prevPeriodStart = startDate.AddMonths(-1);
                    prevPeriodEnd = startDate;
                    periodLabel = startDate.ToString("MMMM yyyy");
                    break;

                case "Yearly":
                    startDate = new DateTime(today.Year, 1, 1);
                    endDate = startDate.AddYears(1);
                    prevPeriodStart = startDate.AddYears(-1);
                    prevPeriodEnd = startDate;
                    periodLabel = today.Year.ToString();
                    break;

                default: // Daily
                    startDate = today;
                    endDate = today.AddDays(1);
                    prevPeriodStart = today.AddDays(-1);
                    prevPeriodEnd = today;
                    periodLabel = today.ToString("MMM dd, yyyy");
                    break;
            }

            try
            {
                con.Open();

                string query = @"
                    SELECT CAST(Transaction_Date AS DATE) AS SaleDate, 
                           SUM(Total_Sales) AS DailySales
                    FROM TblTransactionproduct
                    WHERE Transaction_Date >= @StartDate AND Transaction_Date < @EndDate
                    GROUP BY CAST(Transaction_Date AS DATE)
                    ORDER BY SaleDate";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                string prevQuery = @"
                    SELECT SUM(Total_Sales) AS PrevTotal
                    FROM TblTransactionproduct
                    WHERE Transaction_Date >= @PrevStart AND Transaction_Date < @PrevEnd";

                SqlCommand prevCmd = new SqlCommand(prevQuery, con);
                prevCmd.Parameters.AddWithValue("@PrevStart", prevPeriodStart);
                prevCmd.Parameters.AddWithValue("@PrevEnd", prevPeriodEnd);

                decimal prevTotal = 0;
                object result = prevCmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    prevTotal = Convert.ToDecimal(result);

                con.Close();

                monthlyChart.Series.Clear();
                monthlyChart.ChartAreas.Clear();
                monthlyChart.Titles.Clear();
                monthlyChart.Legends.Clear();

                ChartArea chartArea = new ChartArea("TrendArea");
                chartArea.AxisX.Title = GetXAxisLabel(filter);
                chartArea.AxisY.Title = "Sales (₱)";
                chartArea.AxisY.LabelStyle.Format = "₱#,##0";
                chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
                chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
                chartArea.BackColor = Color.WhiteSmoke;
                monthlyChart.ChartAreas.Add(chartArea);

                Series dailySeries = new Series("Daily Sales");
                dailySeries.ChartType = SeriesChartType.Column;
                dailySeries.Color = Color.FromArgb(100, 70, 130, 180);
                dailySeries.BorderColor = Color.FromArgb(70, 130, 180);
                dailySeries.BorderWidth = 2;

                Series cumulativeSeries = new Series("Cumulative Sales");
                cumulativeSeries.ChartType = SeriesChartType.Line;
                cumulativeSeries.Color = Color.FromArgb(34, 139, 34);
                cumulativeSeries.BorderWidth = 3;
                cumulativeSeries.MarkerStyle = MarkerStyle.Circle;
                cumulativeSeries.MarkerSize = 6;
                cumulativeSeries.MarkerColor = Color.ForestGreen;

                Series targetSeries = new Series("Target");
                targetSeries.ChartType = SeriesChartType.Line;
                targetSeries.Color = Color.Red;
                targetSeries.BorderWidth = 2;
                targetSeries.BorderDashStyle = ChartDashStyle.Dash;

                decimal cumulativeTotal = 0;
                decimal currentTotal = 0;
                int totalDays = (int)(endDate - startDate).TotalDays;

                for (int i = 0; i < totalDays; i++)
                {
                    DateTime currentDate = startDate.AddDays(i);

                    decimal dailySales = 0;
                    DataRow[] rows = dt.Select($"SaleDate = '{currentDate:yyyy-MM-dd}'");
                    if (rows.Length > 0)
                        dailySales = Convert.ToDecimal(rows[0]["DailySales"]);

                    if (currentDate <= today)
                    {
                        cumulativeTotal += dailySales;
                        currentTotal += dailySales;

                        dailySeries.Points.AddXY(i + 1, dailySales);
                        cumulativeSeries.Points.AddXY(i + 1, cumulativeTotal);
                    }

                    decimal dailyTarget = monthlyTarget / totalDays;
                    targetSeries.Points.AddXY(i + 1, dailyTarget * (i + 1));
                }

                monthlyChart.Series.Add(dailySeries);
                monthlyChart.Series.Add(cumulativeSeries);
                monthlyChart.Series.Add(targetSeries);

                decimal periodChange = prevTotal > 0
                    ? ((currentTotal - prevTotal) / prevTotal * 100)
                    : 0;

                Title title = new Title();
                title.Text = $"Sales Trend - {periodLabel}";
                title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                title.ForeColor = Color.DarkSlateGray;
                monthlyChart.Titles.Add(title);

                Title subtitle = new Title();
                subtitle.Text =
                    $"Period Change: {(periodChange >= 0 ? "↑" : "↓")} {Math.Abs(periodChange):F1}%   |   " +
                    $"Target: ₱{monthlyTarget:N0}   |   " +
                    $"Progress: {(currentTotal / monthlyTarget * 100):F1}%";
                subtitle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                subtitle.ForeColor = periodChange >= 0 ? Color.Green : Color.Red;
                subtitle.Docking = Docking.Bottom;
                monthlyChart.Titles.Add(subtitle);

                Legend legend = new Legend();
                legend.Docking = Docking.Top;
                legend.Alignment = StringAlignment.Center;
                legend.Font = new Font("Segoe UI", 9);
                monthlyChart.Legends.Add(legend);

                UpdateMonthlyDashboard(currentTotal, periodChange, prevTotal);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading trend chart: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private string GetXAxisLabel(string filter)
        {
            switch (filter)
            {
                case "Weekly":
                    return "Day of Week";
                case "Monthly":
                    return "Day of Month";
                case "Yearly":
                    return "Day of Year";
                default:
                    return "Hour";
            }
        }

        // ---------------- Sales Chart -------------------

        private void LoadSalesBarChart(string filter)
        {
            DateTime today = DateTime.Today;
            DateTime startDate = today;
            DateTime endDate = today.AddDays(1);

            switch (filter)
            {
                case "Weekly":
                    int diff = (int)today.DayOfWeek;
                    startDate = today.AddDays(-diff);
                    endDate = startDate.AddDays(7);
                    break;

                case "Monthly":
                    startDate = new DateTime(today.Year, today.Month, 1);
                    endDate = startDate.AddMonths(1);
                    break;

                case "Yearly":
                    startDate = new DateTime(today.Year, 1, 1);
                    endDate = startDate.AddYears(1);
                    break;

                default:
                    startDate = today;
                    endDate = today.AddDays(1);
                    break;
            }

            try
            {
                con.Open();
                string query = @"
                    SELECT Product_Name, SUM(Total_Sales) AS TotalSales
                    FROM TblTransactionproduct
                    WHERE Transaction_Date >= @StartDate AND Transaction_Date < @EndDate
                    GROUP BY Product_Name
                    ORDER BY TotalSales DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                SqlDataReader reader = cmd.ExecuteReader();

                chart1.Series.Clear();
                chart1.ChartAreas.Clear();
                chart1.Titles.Clear();

                ChartArea chartArea = new ChartArea("SalesArea");
                chart1.ChartAreas.Add(chartArea);

                Series series = new Series("Sales");
                series.ChartType = SeriesChartType.Column;
                series.IsValueShownAsLabel = true;
                series.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                series.LabelForeColor = Color.DarkBlue;

                decimal totalSales = 0;
                int productCount = 0;
                string topProduct = "";
                decimal topProductSales = 0;

                while (reader.Read())
                {
                    string productName = reader["Product_Name"].ToString();
                    decimal sales = Convert.ToDecimal(reader["TotalSales"]);
                    totalSales += sales;
                    productCount++;

                    if (sales > topProductSales)
                    {
                        topProduct = productName;
                        topProductSales = sales;
                    }

                    series.Points.AddXY(productName, sales);
                }

                reader.Close();

                chart1.Series.Add(series);
                chart1.Titles.Add($"Product Sales ({filter})");
                chart1.Legends.Clear();

                Control lbl = this.Controls.Find("lblTotalSales", true).FirstOrDefault();
                if (lbl != null)
                {
                    lbl.Text = $"₱ {totalSales:N2}";
                }

                UpdateDashboardExplanation(filter, totalSales, productCount, topProduct, topProductSales);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales chart: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        //--------------------------------------------------

        private void UpdateDashboardExplanation(string filter, decimal totalSales, int productCount, string topProduct, decimal topProductSales)
        {
            if (lblDashboardExplanation != null)
            {
                string explanation = $"📊 SALES DASHBOARD\n";
                explanation += $"━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n";
                explanation += $"Period: {filter.ToUpper()}\n\n";
                explanation += $"💰 Total Revenue\n";
                explanation += $"   ₱{totalSales:N2}\n\n";
                explanation += $"📦 Products Sold\n";
                explanation += $"   {productCount} items\n\n";

                if (!string.IsNullOrEmpty(topProduct))
                {
                    explanation += $"🏆 Top Selling Product\n";
                    explanation += $"   {topProduct}\n";
                    explanation += $"   ₱{topProductSales:N2}\n\n";

                    decimal percentage = totalSales > 0 ? (topProductSales / totalSales * 100) : 0;
                    explanation += $"📈 Market Share\n";
                    explanation += $"   {percentage:F1}%\n\n";
                }

                if (totalSales == 0)
                {
                    explanation += "⚠️ No sales recorded\n";
                    explanation += "   for this period.";
                }
                else
                {
                    decimal avgSales = productCount > 0 ? totalSales / productCount : 0;
                    explanation += $"📊 Average per Product\n";
                    explanation += $"   ₱{avgSales:N2}";
                }

                lblDashboardExplanation.Text = explanation;
            }
        }

        private void UpdateMonthlyDashboard(decimal currentTotal, decimal periodChange, decimal prevTotal)
        {
            // Reserved for future dashboard updates
        }

        // ---------------- Change Target Button -------------------

        private void changebtn_Click(object sender, EventArgs e)
        {
            // Find the targettxt TextBox control
            Control targetControl = this.Controls.Find("targettxt", true).FirstOrDefault();

            if (targetControl is TextBox targetTxt)
            {
                if (string.IsNullOrWhiteSpace(targetTxt.Text))
                {
                    MessageBox.Show("Please enter a target amount.", "Input Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (decimal.TryParse(targetTxt.Text, out decimal newTarget))
                {
                    if (newTarget <= 0)
                    {
                        MessageBox.Show("Target must be greater than zero.", "Invalid Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    decimal oldTarget = monthlyTarget;
                    monthlyTarget = newTarget;

                    MessageBox.Show(
                        $"Sales target updated!\n\n" +
                        $"Previous Target: ₱{oldTarget:N2}\n" +
                        $"New Target: ₱{monthlyTarget:N2}\n\n" +
                        $"The trend chart will now reflect the new target line.",
                        "Target Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh both charts with the new target
                    string selectedFilter = DATEPICK.SelectedItem?.ToString() ?? "Daily";
                    LoadSalesBarChart(selectedFilter);
                    LoadMonthlyLineChart(selectedFilter);

                    // Clear the textbox after successful update
                    targetTxt.Clear();
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric value.", "Invalid Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Target textbox not found on the form.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Download Data Button -------------------

        private void dldatabtn_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedFilter = DATEPICK.SelectedItem?.ToString() ?? "Daily";
                DateTime today = DateTime.Today;
                DateTime startDate, endDate;

                // Calculate date range based on filter
                switch (selectedFilter)
                {
                    case "Weekly":
                        int diff = (int)today.DayOfWeek;
                        startDate = today.AddDays(-diff);
                        endDate = startDate.AddDays(7);
                        break;
                    case "Monthly":
                        startDate = new DateTime(today.Year, today.Month, 1);
                        endDate = startDate.AddMonths(1);
                        break;
                    case "Yearly":
                        startDate = new DateTime(today.Year, 1, 1);
                        endDate = startDate.AddYears(1);
                        break;
                    default:
                        startDate = today;
                        endDate = today.AddDays(1);
                        break;
                }

                // Fetch data
                con.Open();
                string query = @"
                    SELECT 
                        Product_Name,
                        Transaction_Date,
                        Total_Sales,
                        CAST(Transaction_Date AS DATE) AS SaleDate
                    FROM TblTransactionproduct
                    WHERE Transaction_Date >= @StartDate AND Transaction_Date < @EndDate
                    ORDER BY Transaction_Date DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                con.Close();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No data available for the selected period.", "No Data",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Create Excel file
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel Files|*.xlsx";
                saveDialog.Title = "Save Sales Data";
                saveDialog.FileName = $"SalesData_{selectedFilter}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Sales Data");

                        // Add headers
                        worksheet.Cell(1, 1).Value = "Product Name";
                        worksheet.Cell(1, 2).Value = "Transaction Date";
                        worksheet.Cell(1, 3).Value = "Sale Date";
                        worksheet.Cell(1, 4).Value = "Total Sales";

                        // Style headers
                        var headerRange = worksheet.Range(1, 1, 1, 4);
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                        headerRange.Style.Font.FontColor = XLColor.White;
                        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // Add data
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            worksheet.Cell(i + 2, 1).Value = dt.Rows[i]["Product_Name"].ToString();
                            worksheet.Cell(i + 2, 2).Value = Convert.ToDateTime(dt.Rows[i]["Transaction_Date"]);
                            worksheet.Cell(i + 2, 3).Value = Convert.ToDateTime(dt.Rows[i]["SaleDate"]);
                            worksheet.Cell(i + 2, 4).Value = Convert.ToDecimal(dt.Rows[i]["Total_Sales"]);
                        }

                        // Format sales column as currency
                        worksheet.Column(4).Style.NumberFormat.Format = "₱#,##0.00";

                        // Auto-fit columns
                        worksheet.Columns().AdjustToContents();

                        // Add summary section
                        int summaryRow = dt.Rows.Count + 4;
                        worksheet.Cell(summaryRow, 1).Value = "Summary";
                        worksheet.Cell(summaryRow, 1).Style.Font.Bold = true;

                        worksheet.Cell(summaryRow + 1, 1).Value = "Total Sales:";
                        worksheet.Cell(summaryRow + 1, 2).FormulaA1 = $"=SUM(D2:D{dt.Rows.Count + 1})";
                        worksheet.Cell(summaryRow + 1, 2).Style.NumberFormat.Format = "₱#,##0.00";

                        worksheet.Cell(summaryRow + 2, 1).Value = "Total Transactions:";
                        worksheet.Cell(summaryRow + 2, 2).Value = dt.Rows.Count;

                        worksheet.Cell(summaryRow + 3, 1).Value = "Period:";
                        worksheet.Cell(summaryRow + 3, 2).Value = selectedFilter;

                        worksheet.Cell(summaryRow + 4, 1).Value = "Target:";
                        worksheet.Cell(summaryRow + 4, 2).Value = monthlyTarget;
                        worksheet.Cell(summaryRow + 4, 2).Style.NumberFormat.Format = "₱#,##0.00";

                        workbook.SaveAs(saveDialog.FileName);
                    }

                    MessageBox.Show($"Data exported successfully to:\n{saveDialog.FileName}", "Export Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ask if user wants to open the file
                    if (MessageBox.Show("Do you want to open the file?", "Open File",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(saveDialog.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting data: " + ex.Message, "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ---------------- EMPTY HANDLERS (kept as-is) -------------------

        private void colorDialog1_HelpRequest(object sender, EventArgs e) { }
        private void pieChart1_DataClick(object sender, EventArgs e) { }
        private void pieChart1_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e) { }
        private void cartesianChart1_DataClick(object sender, EventArgs e) { }
        private void chart1_Click(object sender, EventArgs e) { }
        private void salesform_Load_1(object sender, EventArgs e) { }
        private void targettxt_TextChanged(object sender, EventArgs e) { }
    }
}