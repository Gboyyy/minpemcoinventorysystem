using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace minpemcoinventorysystem
{
    public partial class loandash : UserControl
    {
        private string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;Integrated Security=True";

        // Mappings for auto-sync
        private Dictionary<string, (string memberId, string fullName)> loanDetailsMap = new Dictionary<string, (string, string)>();
        private Dictionary<string, string> memberToLoanMap = new Dictionary<string, string>();
        private Dictionary<string, string> nameToMemberMap = new Dictionary<string, string>();

        private bool suppressEvents = false;

        public loandash()
        {
            InitializeComponent();

            // Setup DataGridView columns for payment schedule
            SetupPaymentScheduleTable();

            // Bind events for dropdowns
            loanID.DropDown += LoanID_DropDown;
            loanID.SelectionChangeCommitted += LoanID_SelectionChangeCommitted;

            memberid.DropDown += MemberID_DropDown;
            memberid.SelectionChangeCommitted += MemberID_SelectionChangeCommitted;

            fullname.DropDown += FullName_DropDown;
            fullname.SelectionChangeCommitted += FullName_SelectionChangeCommitted;
        }

        private void loandash_Load(object sender, EventArgs e)
        {
            LoadLoanData();
        }

        // ✅ Setup Payment Schedule Table columns
        private void SetupPaymentScheduleTable()
        {
            pstable.Columns.Clear();
            pstable.AutoGenerateColumns = false;
            pstable.AllowUserToAddRows = false;
            pstable.ReadOnly = true;

            pstable.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Payment #",
                Name = "PaymentNumber",
                Width = 100
            });

            pstable.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Due Date",
                Name = "DueDate",
                Width = 150
            });

            pstable.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Amount Due",
                Name = "AmountDue",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            pstable.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Status",
                Name = "Status",
                Width = 100
            });

            pstable.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Remaining Balance",
                Name = "RemainingBalance",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
        }

        // ✅ Load loan data and populate dropdowns
        private void LoadLoanData()
        {
            loanDetailsMap.Clear();
            memberToLoanMap.Clear();
            nameToMemberMap.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT LoanID, MemberID, Full_name FROM TblLoanDetails";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    loanID.Items.Clear();
                    memberid.Items.Clear();
                    fullname.Items.Clear();

                    while (reader.Read())
                    {
                        string loanId = reader["LoanID"].ToString();
                        string memberId = reader["MemberID"].ToString();
                        string fullName = reader["Full_name"].ToString();

                        loanDetailsMap[loanId] = (memberId, fullName);
                        memberToLoanMap[memberId] = loanId;
                        nameToMemberMap[fullName] = memberId;

                        loanID.Items.Add(loanId);
                        memberid.Items.Add(memberId);
                        fullname.Items.Add(fullName);
                    }

                    reader.Close();
                }

                loanID.SelectedIndex = -1;
                memberid.SelectedIndex = -1;
                fullname.SelectedIndex = -1;
            }
            catch (Exception)
            {
                
            }
        }

        // ✅ Load loan details and populate dashboard
        private void LoadLoanDetails(string selectedLoanId)
        {
            if (string.IsNullOrEmpty(selectedLoanId))
            {
                ClearDashboard();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            Remaining_Balance, 
                            Montly_Amortization,
                            Term_Duration,
                            Loan_Amount,
                            Interest,
                            Start_Date
                        FROM TblLoanDetails
                        WHERE LoanID = @LoanID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LoanID", selectedLoanId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal remainingBalance = reader["Remaining_Balance"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["Remaining_Balance"])
                                    : 0;

                                decimal monthlyAmortization = reader["Montly_Amortization"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["Montly_Amortization"])
                                    : 0;

                                int loanTermMonths = reader["Term_Duration"] != DBNull.Value
                                    ? Convert.ToInt32(reader["Term_Duration"])
                                    : 0;

                                decimal loanAmount = reader["Loan_Amount"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["Loan_Amount"])
                                    : 0;

                                DateTime loanDate = reader["Start_Date"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["Start_Date"])
                                    : DateTime.Now;

                                // Display loan details
                                totalpay.Text = remainingBalance.ToString("N2");
                                monthlyin.Text = monthlyAmortization.ToString("N2");

                                // Calculate penalty (5% of monthly amortization as example)
                                decimal penaltyAmount = monthlyAmortization * 0.05m;
                                penalty.Text = penaltyAmount.ToString("N2");

                                // Generate payment schedule
                                GeneratePaymentSchedule(loanAmount, monthlyAmortization, loanTermMonths,
                                    remainingBalance, loanDate, selectedLoanId);

                                // Calculate and display next payment date
                                CalculateNextPaymentDate(selectedLoanId, loanDate, loanTermMonths);
                            }
                            else
                            {
                                ClearDashboard();
                                MessageBox.Show("No loan details found for the selected loan.", "Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database error: {sqlEx.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading loan details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ Generate payment schedule table
        private void GeneratePaymentSchedule(decimal loanAmount, decimal monthlyAmortization,
            int loanTermMonths, decimal currentRemainingBalance, DateTime loanStartDate, string loanId)
        {
            pstable.Rows.Clear();

            // Get payment history to mark paid installments
            HashSet<int> paidPayments = GetPaidPaymentNumbers(loanId);

            // Calculate how many payments have been made
            decimal totalPaid = loanAmount - currentRemainingBalance;
            int paymentsMade = totalPaid > 0 ? (int)(totalPaid / monthlyAmortization) : 0;

            decimal runningBalance = loanAmount;

            for (int i = 1; i <= loanTermMonths; i++)
            {
                DateTime dueDate = loanStartDate.AddMonths(i);

                // Determine status
                string status;
                if (paidPayments.Contains(i) || i <= paymentsMade)
                {
                    status = "Paid";
                }
                else if (i == paymentsMade + 1)
                {
                    status = "Due";
                }
                else if (dueDate < DateTime.Now && i > paymentsMade)
                {
                    status = "Overdue";
                }
                else
                {
                    status = "Pending";
                }

                // Calculate remaining balance after this payment
                runningBalance -= monthlyAmortization;
                if (runningBalance < 0) runningBalance = 0;

                // Add row to table
                pstable.Rows.Add(
                    i,
                    dueDate.ToString("MMM dd, yyyy"),
                    monthlyAmortization,
                    status,
                    runningBalance
                );

                // Color code rows based on status
                DataGridViewRow row = pstable.Rows[pstable.Rows.Count - 1];
                switch (status)
                {
                    case "Paid":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                        break;
                    case "Due":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                        break;
                    case "Overdue":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                        break;
                    default:
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                        break;
                }
            }
        }

        // ✅ Get paid payment numbers from transaction history
        private HashSet<int> GetPaidPaymentNumbers(string loanId)
        {
            HashSet<int> paidPayments = new HashSet<int>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT COUNT(*) as PaymentCount
                        FROM TblTransaction
                        WHERE LoanID = @LoanID AND Payment_Status IN ('Paid', 'Ongoing', 'Fully Paid')
                        ORDER BY Transaction_Date";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LoanID", loanId);

                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            int paymentCount = Convert.ToInt32(result);
                            for (int i = 1; i <= paymentCount; i++)
                            {
                                paidPayments.Add(i);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                
            }

            return paidPayments;
        }

        // ✅ Calculate next payment date
        private void CalculateNextPaymentDate(string loanId, DateTime loanStartDate, int loanTermMonths)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get the count of payments made
                    string query = @"
                        SELECT COUNT(*) as PaymentCount
                        FROM TblTransaction
                        WHERE LoanID = @LoanID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LoanID", loanId);

                        object result = cmd.ExecuteScalar();
                        int paymentCount = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;

                        // Calculate next payment date
                        if (paymentCount < loanTermMonths)
                        {
                            DateTime nextPayment = loanStartDate.AddMonths(paymentCount + 1);
                            nextpaydate.Value = nextPayment;

                            // Check if payment is overdue
                            if (nextPayment < DateTime.Now)
                            {
                                nextpaydate.CustomFormat = "OVERDUE - MMM dd, yyyy";
                            }
                            else
                            {
                                nextpaydate.CustomFormat = "dddd, dd MMMM yyyy";
                            }
                        }
                        else
                        {
                            // Loan is fully paid
                            nextpaydate.Value = DateTime.Now;
                            nextpaydate.CustomFormat = "'Loan Fully Paid'";
                        }
                    }
                }
            }
            catch (Exception)
            {
               
            }
        }

        // ✅ Clear dashboard
        private void ClearDashboard()
        {
            totalpay.Text = "0.00";
            monthlyin.Text = "0.00";
            penalty.Text = "0.00";
            pstable.Rows.Clear();
            nextpaydate.Value = DateTime.Now;
        }

        // ✅ Auto-sync selection methods
        private void loanID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressEvents) return;
            suppressEvents = true;

            try
            {
                string selectedLoanId = loanID.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedLoanId) && loanDetailsMap.ContainsKey(selectedLoanId))
                {
                    var details = loanDetailsMap[selectedLoanId];
                    memberid.SelectedItem = details.memberId;
                    fullname.SelectedItem = details.fullName;

                    // Load loan details and schedule
                    LoadLoanDetails(selectedLoanId);
                }
                else
                {
                    memberid.SelectedIndex = -1;
                    fullname.SelectedIndex = -1;
                    ClearDashboard();
                }
            }
            finally
            {
                suppressEvents = false;
            }
        }

        private void memberid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressEvents) return;
            suppressEvents = true;

            try
            {
                string selectedMemberId = memberid.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedMemberId) && memberToLoanMap.ContainsKey(selectedMemberId))
                {
                    string selectedLoanId = memberToLoanMap[selectedMemberId];
                    loanID.SelectedItem = selectedLoanId;

                    if (loanDetailsMap.ContainsKey(selectedLoanId))
                        fullname.SelectedItem = loanDetailsMap[selectedLoanId].fullName;

                    LoadLoanDetails(selectedLoanId);
                }
                else
                {
                    loanID.SelectedIndex = -1;
                    fullname.SelectedIndex = -1;
                    ClearDashboard();
                }
            }
            finally
            {
                suppressEvents = false;
            }
        }

        private void fullname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressEvents) return;
            suppressEvents = true;

            try
            {
                string selectedName = fullname.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedName) && nameToMemberMap.ContainsKey(selectedName))
                {
                    string memberId = nameToMemberMap[selectedName];
                    memberid.SelectedItem = memberId;

                    if (memberToLoanMap.ContainsKey(memberId))
                    {
                        string selectedLoanId = memberToLoanMap[memberId];
                        loanID.SelectedItem = selectedLoanId;
                        LoadLoanDetails(selectedLoanId);
                    }
                }
                else
                {
                    memberid.SelectedIndex = -1;
                    loanID.SelectedIndex = -1;
                    ClearDashboard();
                }
            }
            finally
            {
                suppressEvents = false;
            }
        }

        // ✅ DropDown triggers reload
        private void LoanID_DropDown(object sender, EventArgs e) => LoadLoanData();
        private void MemberID_DropDown(object sender, EventArgs e) => LoadLoanData();
        private void FullName_DropDown(object sender, EventArgs e) => LoadLoanData();

        // ✅ SelectionChangeCommitted triggers auto-sync
        private void LoanID_SelectionChangeCommitted(object sender, EventArgs e) => loanID_SelectedIndexChanged(sender, e);
        private void MemberID_SelectionChangeCommitted(object sender, EventArgs e) => memberid_SelectedIndexChanged(sender, e);
        private void FullName_SelectionChangeCommitted(object sender, EventArgs e) => fullname_SelectedIndexChanged(sender, e);

        // ✅ Payment History button - navigate to transaction history
        private void historybtn_Click(object sender, EventArgs e)
        {
            string selectedLoanId = loanID.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedLoanId))
            {
                MessageBox.Show("Please select a loan first.", "No Loan Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Show payment history in a message box or navigate to history page
            ShowPaymentHistory(selectedLoanId);
        }

        // ✅ Show payment history
        private void ShowPaymentHistory(string loanId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            TransactionID,
                            Transaction_Date,
                            Payment_Amount,
                            Penalty,
                            Previous_Bal,
                            New_Bal,
                            Payment_Status
                        FROM TblTransaction
                        WHERE LoanID = @LoanID
                        ORDER BY Transaction_Date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LoanID", loanId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            string historyText = $"Payment History for Loan: {loanId}\n";
                            historyText += "=".PadRight(60, '=') + "\n\n";

                            bool hasRecords = false;

                            while (reader.Read())
                            {
                                hasRecords = true;
                                DateTime transDate = Convert.ToDateTime(reader["Transaction_Date"]);
                                decimal paymentAmount = Convert.ToDecimal(reader["Payment_Amount"]);
                                decimal penaltyAmount = reader["Penalty"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["Penalty"]) : 0;
                                decimal newBalance = Convert.ToDecimal(reader["New_Bal"]);
                                string status = reader["Payment_Status"].ToString();

                                historyText += $"Date: {transDate:MMM dd, yyyy hh:mm tt}\n";
                                historyText += $"Payment: ₱{paymentAmount:N2}";
                                if (penaltyAmount > 0)
                                    historyText += $" (Penalty: ₱{penaltyAmount:N2})";
                                historyText += $"\nRemaining Balance: ₱{newBalance:N2}\n";
                                historyText += $"Status: {status}\n\n";
                            }

                            if (!hasRecords)
                            {
                                historyText += "No payment history found for this loan.";
                            }

                            MessageBox.Show(historyText, "Payment History",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading payment history: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ Pay Loan button - navigate to payment page
        private void pp_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e); // Navigate to computeddata page
        }

        // Navigate to payment page
        private void button1_Click(object sender, EventArgs e)
        {
            var parent = this.Parent;
            if (parent != null)
            {
                var computedUC = new computeddata();
                computedUC.Size = new System.Drawing.Size(1596, 1061);
                computedUC.Location = new System.Drawing.Point(407, 12);
                computedUC.BorderStyle = BorderStyle.None;

                parent.Controls.Add(computedUC);
                computedUC.BringToFront();
            }
        }

        // Empty event handlers
        private void label2_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void penalty_TextChanged(object sender, EventArgs e) { }
        private void label23_Click(object sender, EventArgs e) { }
        private void nextpaydate_ValueChanged(object sender, EventArgs e) { }
        private void label22_Click(object sender, EventArgs e) { }
        private void label21_Click(object sender, EventArgs e) { }
        private void pstable_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label20_Click(object sender, EventArgs e) { }
        private void lfees_TextChanged(object sender, EventArgs e) { }
        private void label19_Click(object sender, EventArgs e) { }
        private void monthlyin_TextChanged(object sender, EventArgs e) { }
        private void totalpay_TextChanged(object sender, EventArgs e) { }
        private void label18_Click(object sender, EventArgs e) { }

        private void loandash_Load_1(object sender, EventArgs e)
        {

        }
    }
}