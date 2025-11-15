using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace minpemcoinventorysystem
{
    public partial class computeddata : UserControl
    {
        private string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;Integrated Security=True";

        // Mappings for auto-sync
        private Dictionary<string, (string memberId, string fullName)> loanDetailsMap = new Dictionary<string, (string, string)>();
        private Dictionary<string, string> memberToLoanMap = new Dictionary<string, string>();
        private Dictionary<string, string> nameToMemberMap = new Dictionary<string, string>();

        private bool suppressEvents = false;

        // Penalty rate (5% of monthly amortization as default)
        private const decimal PENALTY_RATE = 0.05m;

        public computeddata()
        {
            InitializeComponent();

            // Bind DropDown and SelectionChangeCommitted events
            LoanID.DropDown += LoanID_DropDown;
            LoanID.SelectionChangeCommitted += LoanID_SelectionChangeCommitted;

            ClientID.DropDown += ClientID_DropDown;
            ClientID.SelectionChangeCommitted += ClientID_SelectionChangeCommitted;

            FullName.DropDown += FullName_DropDown;
            FullName.SelectionChangeCommitted += FullName_SelectionCommitted;

            // Initialize penalty field
            penalty.Text = "0.00";
            penalty.ReadOnly = true;
        }

        private void computeddata_Load(object sender, EventArgs e)
        {
            LoadLoanData();
            GenerateTransactionID();
        }

        // ✅ Load loan data and map IDs ↔ names ↔ loans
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

                    LoanID.Items.Clear();
                    ClientID.Items.Clear();
                    FullName.Items.Clear();

                    while (reader.Read())
                    {
                        string loanId = reader["LoanID"].ToString();
                        string memberId = reader["MemberID"].ToString();
                        string fullName = reader["Full_name"].ToString();

                        loanDetailsMap[loanId] = (memberId, fullName);
                        memberToLoanMap[memberId] = loanId;
                        nameToMemberMap[fullName] = memberId;

                        LoanID.Items.Add(loanId);
                        ClientID.Items.Add(memberId);
                        FullName.Items.Add(fullName);
                    }

                    reader.Close();
                }

                LoanID.SelectedIndex = -1;
                ClientID.SelectedIndex = -1;
                FullName.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading loan data: " + ex.Message);
            }
        }

        // ✅ Unique transaction ID generator
        private void GenerateTransactionID()
        {
            string unique = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            TransID.Text = $"TRN2025-{unique}";
        }

        // ✅ Load and DISPLAY remaining balance and monthly amortization
        private void LoadLoanAmounts(string loanId)
        {
            if (string.IsNullOrEmpty(loanId))
            {
                balance.Text = "0.00";
                montlyamor.Text = "0.00";
                penalty.Text = "0.00";
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT Remaining_Balance, Montly_Amortization
                        FROM TblLoanDetails
                        WHERE LoanID = @LoanID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@LoanID", loanId);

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

                                balance.Text = remainingBalance.ToString("N2");
                                montlyamor.Text = monthlyAmortization.ToString("N2");

                                // Calculate and update penalty if checkbox is checked
                                UpdatePenaltyAmount();
                            }
                            else
                            {
                                balance.Text = "0.00";
                                montlyamor.Text = "0.00";
                                penalty.Text = "0.00";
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
                MessageBox.Show($"Error loading loan amounts: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ Calculate penalty amount when checkbox is checked
        private void UpdatePenaltyAmount()
        {
            if (penaltychk.Checked)
            {
                try
                {
                    if (!string.IsNullOrEmpty(montlyamor.Text))
                    {
                        decimal monthlyAmortization = decimal.Parse(montlyamor.Text.Replace(",", ""));
                        decimal penaltyAmount = monthlyAmortization * PENALTY_RATE;
                        penalty.Text = penaltyAmount.ToString("N2");
                    }
                    else
                    {
                        penalty.Text = "0.00";
                    }
                }
                catch
                {
                    penalty.Text = "0.00";
                }
            }
            else
            {
                penalty.Text = "0.00";
            }
        }

        // ✅ Auto-sync methods
        private void LoanID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressEvents) return;
            suppressEvents = true;

            try
            {
                string selectedLoanId = LoanID.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedLoanId) && loanDetailsMap.ContainsKey(selectedLoanId))
                {
                    var details = loanDetailsMap[selectedLoanId];
                    ClientID.SelectedItem = details.memberId;
                    FullName.SelectedItem = details.fullName;

                    LoadLoanAmounts(selectedLoanId);
                }
                else
                {
                    ClientID.SelectedIndex = -1;
                    FullName.SelectedIndex = -1;
                    balance.Text = "";
                    montlyamor.Text = "";
                    penalty.Text = "0.00";
                }
            }
            finally
            {
                suppressEvents = false;
            }
        }

        private void ClientID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressEvents) return;
            suppressEvents = true;

            try
            {
                string selectedMemberId = ClientID.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedMemberId) && memberToLoanMap.ContainsKey(selectedMemberId))
                {
                    string loanId = memberToLoanMap[selectedMemberId];
                    LoanID.SelectedItem = loanId;

                    if (loanDetailsMap.ContainsKey(loanId))
                        FullName.SelectedItem = loanDetailsMap[loanId].fullName;

                    LoadLoanAmounts(loanId);
                }
                else
                {
                    LoanID.SelectedIndex = -1;
                    FullName.SelectedIndex = -1;
                    balance.Text = "";
                    montlyamor.Text = "";
                    penalty.Text = "0.00";
                }
            }
            finally
            {
                suppressEvents = false;
            }
        }

        private void FullName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressEvents) return;
            suppressEvents = true;

            try
            {
                string selectedName = FullName.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedName) && nameToMemberMap.ContainsKey(selectedName))
                {
                    string memberId = nameToMemberMap[selectedName];
                    ClientID.SelectedItem = memberId;

                    if (memberToLoanMap.ContainsKey(memberId))
                    {
                        string loanId = memberToLoanMap[memberId];
                        LoanID.SelectedItem = loanId;
                        LoadLoanAmounts(loanId);
                    }
                }
                else
                {
                    ClientID.SelectedIndex = -1;
                    LoanID.SelectedIndex = -1;
                    balance.Text = "";
                    montlyamor.Text = "";
                    penalty.Text = "0.00";
                }
            }
            finally
            {
                suppressEvents = false;
            }
        }

        // ✅ DropDown triggers reload
        private void LoanID_DropDown(object sender, EventArgs e) => LoadLoanData();
        private void ClientID_DropDown(object sender, EventArgs e) => LoadLoanData();
        private void FullName_DropDown(object sender, EventArgs e) => LoadLoanData();

        // ✅ SelectionChangeCommitted triggers auto-sync
        private void LoanID_SelectionChangeCommitted(object sender, EventArgs e) => LoanID_SelectedIndexChanged(sender, e);
        private void ClientID_SelectionChangeCommitted(object sender, EventArgs e) => ClientID_SelectedIndexChanged(sender, e);
        private void FullName_SelectionCommitted(object sender, EventArgs e) => FullName_SelectedIndexChanged(sender, e);

        // ✅ Penalty checkbox changed event
        private void penaltychk_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePenaltyAmount();
        }

        // ✅ Generate payment receipt
        private void GenerateReceipt(string transactionId, string loanId, string memberId, string fullName,
            decimal paymentAmount, decimal penaltyAmount, decimal totalPaid, decimal previousBalance,
            decimal newBalance, DateTime transactionDate)
        {
            try
            {
                string receiptContent = $@"
═══════════════════════════════════════════════════════════════
                    MINPEMCO INVENTORY SYSTEM
                   OFFICIAL PAYMENT RECEIPT
═══════════════════════════════════════════════════════════════

Receipt No:           {transactionId}
Date & Time:          {transactionDate:MMMM dd, yyyy hh:mm:ss tt}

───────────────────────────────────────────────────────────────
CLIENT INFORMATION
───────────────────────────────────────────────────────────────
Client Name:          {fullName}
Member ID:            {memberId}
Loan ID:              {loanId}

───────────────────────────────────────────────────────────────
PAYMENT DETAILS
───────────────────────────────────────────────────────────────
Monthly Amortization: ₱{paymentAmount:N2}
Penalty Fee:          ₱{penaltyAmount:N2}
                      ─────────────────
TOTAL PAYMENT:        ₱{totalPaid:N2}

───────────────────────────────────────────────────────────────
BALANCE INFORMATION
───────────────────────────────────────────────────────────────
Previous Balance:     ₱{previousBalance:N2}
Amount Paid:          ₱{totalPaid:N2}
Remaining Balance:    ₱{newBalance:N2}

Payment Status:       {(newBalance == 0 ? "FULLY PAID" : "ONGOING")}

───────────────────────────────────────────────────────────────

This serves as an official receipt of payment. Please keep 
this for your records.

Thank you for your payment!

═══════════════════════════════════════════════════════════════
              MinPemCo Inventory System
              Mogpog, Marinduque
═══════════════════════════════════════════════════════════════
";

                string fileName = $"RECEIPT_{transactionId}_{memberId}.txt";
                string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string receiptsFolder = Path.Combine(documentsPath, "MinPemCo_Receipts");

                // Create receipts folder if it doesn't exist
                if (!Directory.Exists(receiptsFolder))
                {
                    Directory.CreateDirectory(receiptsFolder);
                }

                string filePath = Path.Combine(receiptsFolder, fileName);
                File.WriteAllText(filePath, receiptContent);

                MessageBox.Show($"Receipt generated successfully!\n\nSaved to:\n{filePath}",
                    "Receipt Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Optional: Open the receipt file
                System.Diagnostics.Process.Start("notepad.exe", filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating receipt: {ex.Message}\n\nPayment was processed successfully, but receipt generation failed.",
                    "Receipt Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ✅ Generate MOA (Memorandum of Agreement) text file
        private void moabtn_Click(object sender, EventArgs e)
        {
            string selectedLoanId = LoanID.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedLoanId) || !loanDetailsMap.ContainsKey(selectedLoanId))
            {
                MessageBox.Show("Please select a valid Loan ID first.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var details = loanDetailsMap[selectedLoanId];
            string memberId = details.memberId;
            string fullName = details.fullName;

            string currentDate = DateTime.Now.ToString("MMMM dd, yyyy");
            string lenderName = "MinPemCo Inventory System";
            string lenderAddress = "Mogpog, Marinduque";
            string borrowerAddress = "Barangay Sample, Mogpog, Marinduque";
            string loanAmountWords = "Fifty Thousand Pesos";
            string loanAmountFigures = "₱50,000.00";
            string loanPurpose = "business expansion";
            string interestRate = "6%";
            string installmentCount = "12";
            string installmentAmount = "₱4,500.00";
            string startDate = DateTime.Now.AddDays(7).ToString("MMMM dd, yyyy");
            string collateral = "One unit motorcycle";

            string moaContent = $@"
MEMORANDUM OF AGREEMENT
Loan Agreement

This Memorandum of Agreement is made and entered into this {currentDate}, by and between:

{lenderName}, residing at {lenderAddress}, hereinafter referred to as the 'Lender',

and

{fullName}, residing at {borrowerAddress}, hereinafter referred to as the 'Borrower'.

1. Loan Amount: {loanAmountWords} ({loanAmountFigures})
2. Purpose: {loanPurpose}
3. Interest Rate: {interestRate}
4. Repayment: {installmentCount} installments of {installmentAmount}
5. Start Date: {startDate}
6. Collateral: {collateral}

IN WITNESS WHEREOF, both parties have set their hands this {currentDate}.

LENDER: {lenderName}
Signature: _______________________

BORROWER: {fullName}
Signature: _______________________
";

            string fileName = $"MOA_{selectedLoanId}_{memberId}.txt";
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), fileName);

            try
            {
                File.WriteAllText(filePath, moaContent);
                MessageBox.Show($"MOA file generated successfully:\n{filePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating MOA file: " + ex.Message);
            }
        }

        // ✅ Process payment with penalty and generate receipt
        private void paybtn_Click(object sender, EventArgs e)
        {
            // Validate required fields
            string selectedLoanId = LoanID.SelectedItem?.ToString();
            string selectedMemberId = ClientID.SelectedItem?.ToString();
            string selectedFullName = FullName.SelectedItem?.ToString();
            string transactionId = TransID.Text;

            if (string.IsNullOrEmpty(selectedLoanId) || string.IsNullOrEmpty(selectedMemberId))
            {
                MessageBox.Show("Please select a valid Loan ID and Client ID.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(balance.Text) || string.IsNullOrEmpty(montlyamor.Text))
            {
                MessageBox.Show("Please load loan details first by selecting a Loan ID.", "Missing Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal remainingBalance = decimal.Parse(balance.Text.Replace(",", ""));
                decimal monthlyAmortization = decimal.Parse(montlyamor.Text.Replace(",", ""));
                decimal penaltyAmount = decimal.Parse(penalty.Text.Replace(",", ""));

                // Total payment includes penalty if checkbox is checked
                decimal totalPayment = monthlyAmortization + penaltyAmount;
                decimal newBalance = remainingBalance - totalPayment;

                if (newBalance < 0)
                    newBalance = 0;

                // Confirm payment
                string penaltyInfo = penaltyAmount > 0 ? $"Penalty: ₱{penaltyAmount:N2}\n" : "";
                DialogResult result = MessageBox.Show(
                    $"Process payment for this loan?\n\n" +
                    $"Loan ID: {selectedLoanId}\n" +
                    $"Client: {selectedFullName}\n" +
                    $"Current Balance: ₱{remainingBalance:N2}\n" +
                    $"Monthly Payment: ₱{monthlyAmortization:N2}\n" +
                    penaltyInfo +
                    $"Total Payment: ₱{totalPayment:N2}\n" +
                    $"New Balance: ₱{newBalance:N2}",
                    "Confirm Payment",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    DateTime transactionDate = DateTime.Now;

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlTransaction transaction = conn.BeginTransaction();

                        try
                        {
                            // 1. Insert payment record into transaction table
                            string insertQuery = @"
                                INSERT INTO TblTransaction
                                (TransactionID, LoanID, MemberID, Full_Name, Payment_Amount, 
                                 Previous_Bal, New_Bal, Transaction_Date, Payment_Status, Penalty)
                                VALUES 
                                (@TransactionID, @LoanID, @MemberID, @Full_Name, @Payment_Amount, 
                                 @Previous_Bal, @New_Bal, @Transaction_Date, @Payment_Status, @Penalty)";

                            using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                            {
                                insertCmd.Parameters.AddWithValue("@TransactionID", transactionId);
                                insertCmd.Parameters.AddWithValue("@LoanID", selectedLoanId);
                                insertCmd.Parameters.AddWithValue("@MemberID", selectedMemberId);
                                insertCmd.Parameters.AddWithValue("@Full_Name", selectedFullName);
                                insertCmd.Parameters.AddWithValue("@Payment_Amount", totalPayment);
                                insertCmd.Parameters.AddWithValue("@Previous_Bal", remainingBalance);
                                insertCmd.Parameters.AddWithValue("@New_Bal", newBalance);
                                insertCmd.Parameters.AddWithValue("@Transaction_Date", transactionDate);
                                insertCmd.Parameters.AddWithValue("@Payment_Status", newBalance == 0 ? "Fully Paid" : "Ongoing");
                                insertCmd.Parameters.AddWithValue("@Penalty", penaltyAmount);

                                insertCmd.ExecuteNonQuery();
                            }

                            // 2. Update remaining balance in loan details table
                            string updateQuery = @"
                                UPDATE TblLoanDetails
                                SET Remaining_Balance = @NewBalance
                                WHERE LoanID = @LoanID";

                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@NewBalance", newBalance);
                                updateCmd.Parameters.AddWithValue("@LoanID", selectedLoanId);
                                updateCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            // Update UI
                            balance.Text = newBalance.ToString("N2");
                            penaltychk.Checked = false; // Reset penalty checkbox
                            penalty.Text = "0.00";

                            // Generate receipt
                            GenerateReceipt(transactionId, selectedLoanId, selectedMemberId, selectedFullName,
                                monthlyAmortization, penaltyAmount, totalPayment, remainingBalance, newBalance, transactionDate);

                            // Generate new transaction ID for next payment
                            GenerateTransactionID();

                            // Show success message
                            if (newBalance == 0)
                            {
                                MessageBox.Show("Payment processed successfully!\n\nLoan fully paid! Congratulations!",
                                    "Payment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show($"Payment processed successfully!\n\nTransaction ID: {transactionId}\nNew Balance: ₱{newBalance:N2}",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception("Transaction failed: " + ex.Message);
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid amount format. Please check the balance and monthly amortization values.",
                    "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database error: {sqlEx.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing payment: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Empty handlers
        private void loanid_TextChanged(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e)
        
        {
            
        }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void TransID_TextChanged(object sender, EventArgs e) { }
        private void montlyamor_TextChanged(object sender, EventArgs e) { }
        private void amounttopay_TextChanged(object sender, EventArgs e) { }
        private void penalty_TextChanged(object sender, EventArgs e) { }
        private void datetrans_ValueChanged(object sender, EventArgs e) { }
        private void balance_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            var parent = this.Parent;
            if (parent != null)
            {
                var computedUC = new Loandata();

                computedUC.Size = new System.Drawing.Size(1596, 1061);
                computedUC.Location = new System.Drawing.Point(407, 12);
                computedUC.BorderStyle = BorderStyle.None;

                parent.Controls.Add(computedUC);
                computedUC.BringToFront();
            }
        }
    }
}