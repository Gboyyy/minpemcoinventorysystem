using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Text;
using System.IO;

namespace minpemcoinventorysystem
{
    public partial class membersharedeposit : UserControl
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;Integrated Security=True");

        public membersharedeposit()
        {
            InitializeComponent();
        }

        private void membersharedeposit_Load(object sender, EventArgs e)
        {
            LoadClientIDs();
            GenerateTransactionID();
            datedeposit.Value = DateTime.Now;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void GenerateTransactionID()
        {
            string uniqueSuffix = DateTime.Now.Ticks.ToString().Substring(10) +
                                  Guid.NewGuid().ToString("N").Substring(4, 6).ToUpper();
            TtransactionID.Text = $"trn2025{uniqueSuffix}";
        }

        private void LoadClientIDs()
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MemberID FROM TblLoanDetails", con);
                SqlDataReader dr = cmd.ExecuteReader();

                clientiD.Items.Clear();
                while (dr.Read())
                {
                    clientiD.Items.Add(dr["MemberID"].ToString());
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading client IDs: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void clientiD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (clientiD.SelectedItem == null) return;

            string memberID = clientiD.SelectedItem.ToString();

            try
            {
                con.Open();

                // Get full name
                SqlCommand nameCmd = new SqlCommand("SELECT Full_name FROM TblLoanDetails WHERE MemberID=@MemberID", con);
                nameCmd.Parameters.AddWithValue("@MemberID", memberID);
                SqlDataReader nameReader = nameCmd.ExecuteReader();
                if (nameReader.Read())
                {
                    fullname.Text = nameReader["Full_name"].ToString();
                }
                nameReader.Close();

                // Get current balance from TblMember
                SqlCommand balanceCmd = new SqlCommand("SELECT shared FROM TblMember WHERE memberid=@memberid", con);
                balanceCmd.Parameters.AddWithValue("@memberid", memberID);
                object balanceResult = balanceCmd.ExecuteScalar();
                currentbal.Text = balanceResult != null ? balanceResult.ToString() : "0.00";

                UpdateNewBalance();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving client data: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void depositamount_TextChanged(object sender, EventArgs e)
        {
            UpdateNewBalance();
        }

        private void UpdateNewBalance()
        {
            if (decimal.TryParse(currentbal.Text, out decimal current) &&
                decimal.TryParse(depositamount.Text, out decimal deposit))
            {
                newbal.Text = (current + deposit).ToString("F2");
            }
            else
            {
                newbal.Text = "";
            }
        }

        private void depositbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(clientiD.Text) || string.IsNullOrWhiteSpace(depositamount.Text))
            {
                MessageBox.Show("Please select a client and enter a deposit amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    decimal depositAmount = decimal.Parse(depositamount.Text);
                    decimal prevBalance = decimal.Parse(currentbal.Text);
                    decimal newBalance = prevBalance + depositAmount;

                    // Insert record into TblShareDeposit
                    string insertQuery = @"
                        INSERT INTO TblShareDeposit
                        (TransactionID, ClientID, Full_name, Deposit_Amount, Previous_Balance, New_Balance, Deposit_Date, Status) 
                        VALUES (@TransactionID, @ClientID, @Full_name, @Deposit_Amount, @Previous_Balance, @New_Balance, @Deposit_Date, @Status)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, con, transaction))
                    {
                        insertCmd.Parameters.AddWithValue("@TransactionID", TtransactionID.Text);
                        insertCmd.Parameters.AddWithValue("@ClientID", clientiD.Text);
                        insertCmd.Parameters.AddWithValue("@Full_name", fullname.Text);
                        insertCmd.Parameters.AddWithValue("@Deposit_Amount", depositAmount);
                        insertCmd.Parameters.AddWithValue("@Previous_Balance", prevBalance);
                        insertCmd.Parameters.AddWithValue("@New_Balance", newBalance);
                        insertCmd.Parameters.AddWithValue("@Deposit_Date", datedeposit.Value);
                        insertCmd.Parameters.AddWithValue("@Status", "Completed");
                        insertCmd.ExecuteNonQuery();
                    }

                    // Update TblMember shared balance only for cash deposits
                    string updateMember = @"
                        UPDATE TblMember
                        SET shared = @shared
                        WHERE memberid = @memberid";

                    using (SqlCommand updateCmd = new SqlCommand(updateMember, con, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@shared", newBalance);
                        updateCmd.Parameters.AddWithValue("@memberid", clientiD.Text);
                        updateCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }

                MessageBox.Show("Deposit successful! Member share balance updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during deposit: " + ex.Message, "Deposit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        private void RefreshForm()
        {
            clientiD.SelectedIndex = -1;
            fullname.Text = "";
            currentbal.Text = "";
            depositamount.Text = "";
            newbal.Text = "";
            GenerateTransactionID();
            datedeposit.Value = DateTime.Now;
        }

        private void transactionID_TextChanged(object sender, EventArgs e)
        {
            // Optional: Validate format or uniqueness
        }

        private void fullname_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: Sync MemberID if Full Name dropdown is used
        }

        private void datedeposit_ValueChanged(object sender, EventArgs e)
        {
            // Optional: Validate or log date changes
        }

        private void currentbal_TextChanged(object sender, EventArgs e)
        {
            UpdateNewBalance();
        }

        private void newbal_TextChanged(object sender, EventArgs e)
        {
            // Optional: Format or validate new balance display
        }

        private void deposithisbtn_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "SELECT TransactionID, ClientID, Full_name, Deposit_Amount, Previous_Balance, New_Balance, Deposit_Date, Status FROM TblShareDeposit ORDER BY Deposit_Date DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading deposit history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Keep empty to preserve original object
        }

        private void btndownloadreceipt_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a deposit record first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    FileName = $"DepositReceipt_{selectedRow.Cells["TransactionID"].Value}.txt",
                    Filter = "Text Files (*.txt)|*.txt"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder receipt = new StringBuilder();
                    receipt.AppendLine("================================================");
                    receipt.AppendLine("           MINPEMCO COOPERATIVE");
                    receipt.AppendLine("              Deposit Receipt");
                    receipt.AppendLine("================================================");
                    receipt.AppendLine();
                    receipt.AppendLine($"Transaction ID:    {selectedRow.Cells["TransactionID"].Value}");
                    receipt.AppendLine($"Client ID:         {selectedRow.Cells["ClientID"].Value}");
                    receipt.AppendLine($"Full Name:         {selectedRow.Cells["Full_name"].Value}");
                    receipt.AppendLine();
                    receipt.AppendLine("------------------------------------------------");
                    receipt.AppendLine($"Deposit Amount:    ₱{Convert.ToDecimal(selectedRow.Cells["Deposit_Amount"].Value):N2}");
                    receipt.AppendLine($"Previous Balance:  ₱{Convert.ToDecimal(selectedRow.Cells["Previous_Balance"].Value):N2}");
                    receipt.AppendLine($"New Balance:       ₱{Convert.ToDecimal(selectedRow.Cells["New_Balance"].Value):N2}");
                    receipt.AppendLine("------------------------------------------------");
                    receipt.AppendLine();
                    receipt.AppendLine($"Deposit Date:      {Convert.ToDateTime(selectedRow.Cells["Deposit_Date"].Value).ToString("MMM dd, yyyy hh:mm tt")}");
                    receipt.AppendLine($"Status:            {selectedRow.Cells["Status"].Value}");
                    receipt.AppendLine();
                    receipt.AppendLine("================================================");

                    File.WriteAllText(saveFileDialog.FileName, receipt.ToString());
                    MessageBox.Show("Text receipt downloaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(saveFileDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error downloading text receipt: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dividendbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(clientiD.Text) || string.IsNullOrWhiteSpace(currentbal.Text))
            {
                MessageBox.Show("Please select a client first.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(currentbal.Text, out decimal currentBalance) || currentBalance <= 0)
            {
                MessageBox.Show("Member must have an active share balance to earn dividends.", "Invalid Balance", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔹 Rule: Minimum share to qualify for dividend
            decimal minimumShare = 50000m; // Change this as needed
            if (currentBalance < minimumShare)
            {
                MessageBox.Show(
                    $"Member must have at least ₱{minimumShare:N2} in share deposit to qualify for dividends.\n" +
                    $"Current balance: ₱{currentBalance:N2}",
                    "Minimum Share Requirement", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal dividendRate = 0.05m; // 5% per declared period
            decimal dividend = Math.Round(currentBalance * dividendRate, 2);
            decimal newBalance = currentBalance + dividend;

            string transactionID = $"DIV{DateTime.Now.Ticks.ToString().Substring(8)}";
            DateTime today = DateTime.Now;
            int currentYear = today.Year;

            try
            {
                con.Open();

                // 🔹 Rule: Only one dividend per year per member
                string checkQuery = @"SELECT COUNT(*) FROM TblDividend 
                              WHERE (MemberID = @MemberID OR Full_name = @Full_name)
                              AND YEAR(Date_Issued) = @Year";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@MemberID", clientiD.Text);
                    checkCmd.Parameters.AddWithValue("@Full_name", fullname.Text);
                    checkCmd.Parameters.AddWithValue("@Year", currentYear);

                    int existingRecords = (int)checkCmd.ExecuteScalar();

                    if (existingRecords > 0)
                    {
                        MessageBox.Show(
                            $"This member ({fullname.Text}) has already received a dividend for the year {currentYear}.",
                            "Duplicate Dividend", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    string insertDividend = @"
                INSERT INTO TblDividend
                (TransactionID, MemberID, Full_name, Dividend_Amount, Previous_Balance, New_Balance, Dividend_Rate, Date_Issued, Remarks, Status)
                VALUES
                (@TransactionID, @MemberID, @Full_name, @Dividend_Amount, @Previous_Balance, @New_Balance, @Dividend_Rate, @Date_Issued, @Remarks, @Status);
                SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(insertDividend, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                        cmd.Parameters.AddWithValue("@MemberID", clientiD.Text);
                        cmd.Parameters.AddWithValue("@Full_name", fullname.Text);
                        cmd.Parameters.AddWithValue("@Dividend_Amount", dividend);
                        cmd.Parameters.AddWithValue("@Previous_Balance", currentBalance);
                        cmd.Parameters.AddWithValue("@New_Balance", newBalance);
                        cmd.Parameters.AddWithValue("@Dividend_Rate", dividendRate * 100m);
                        cmd.Parameters.AddWithValue("@Date_Issued", today);
                        cmd.Parameters.AddWithValue("@Remarks", "Dividend Credited to Share Deposit");
                        cmd.Parameters.AddWithValue("@Status", "Completed");

                        object result = cmd.ExecuteScalar();
                        int dividendID = Convert.ToInt32(result);

                        transaction.Commit();

                        // ✅ Update UI
                        currentbal.Text = newBalance.ToString("F2");
                        newbal.Text = newBalance.ToString("F2");

                        MessageBox.Show(
                            $"Dividend of ₱{dividend:N2} credited successfully.\n" +
                            $"New Balance: ₱{newBalance:N2}\n" +
                            $"Dividend ID: {dividendID}\n" +
                            $"Rate: {dividendRate * 100}% for {currentYear}",
                            "Dividend Posted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding dividend: " + ex.Message, "Dividend Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }


        private void dividendhisbtn_Click(object sender, EventArgs e)
        {
            try
{
                con.Open();
                string query = @"
        SELECT DividendID, TransactionID, Full_name, Dividend_Amount, Previous_Balance, New_Balance, Dividend_Rate, Date_Issued, Remarks
        FROM TblDividend
        ORDER BY Date_Issued DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
catch (Exception ex)
            {
                MessageBox.Show("Error loading deposit history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }


        }

    }
}

