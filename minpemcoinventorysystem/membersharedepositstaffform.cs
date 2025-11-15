using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace minpemcoinventorysystem
{
    public partial class membersharedepositstaffform : UserControl
    {
        SqlConnection con = new SqlConnection(
           @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;Integrated Security=True");

        public membersharedepositstaffform()
        {
            InitializeComponent();

            // ✔ ADDED: live typing update for MemberID & Deposit Amount
            this.clientiD.TextChanged += clientiD_TextChanged;
            this.depositamount.TextChanged += depositamount_TextChanged;
        }

        private void membersharedepositstaffform_Load(object sender, EventArgs e)
        {
            GenerateTransactionID();
            LoadClientIDs();
            RefreshForm();
        }

        // ---------------------------------------------------------
        // AUTO GENERATE TRANSACTION ID
        // ---------------------------------------------------------
        private void GenerateTransactionID()
        {
            string uniqueSuffix = DateTime.Now.Ticks.ToString().Substring(10) +
                                  Guid.NewGuid().ToString("N").Substring(4, 6).ToUpper();
            TtransactionID.Text = $"trn2025{uniqueSuffix}";
        }

        // ---------------------------------------------------------
        // LOAD CLIENT IDs
        // ---------------------------------------------------------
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

        // ---------------------------------------------------------
        // LOAD FULL NAME + CURRENT BALANCE + NEW BALANCE
        // ---------------------------------------------------------
        private void LoadMemberInfo(string memberID)
        {
            if (string.IsNullOrWhiteSpace(memberID))
            {
                fullname.Text = "";
                currentbal.Text = "";
                newbal.Text = "";
                return;
            }

            try
            {
                con.Open();

                // Load Full Name
                SqlCommand nameCmd = new SqlCommand(
                    "SELECT Full_name FROM TblLoanDetails WHERE MemberID=@MemberID", con);
                nameCmd.Parameters.AddWithValue("@MemberID", memberID);
                object nameResult = nameCmd.ExecuteScalar();
                fullname.Text = nameResult != null ? nameResult.ToString() : "";

                // Load Current Balance
                SqlCommand balanceCmd = new SqlCommand(
                    "SELECT shared FROM TblMember WHERE memberid=@memberid", con);
                balanceCmd.Parameters.AddWithValue("@memberid", memberID);
                object balanceResult = balanceCmd.ExecuteScalar();
                currentbal.Text = balanceResult != null ? Convert.ToDecimal(balanceResult).ToString("F2") : "0.00";

                // Update new balance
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

        // ---------------------------------------------------------
        // WHEN SELECTED FROM DROPDOWN
        // ---------------------------------------------------------
        private void clientiD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (clientiD.SelectedItem != null)
                LoadMemberInfo(clientiD.SelectedItem.ToString());
        }

        // ---------------------------------------------------------
        // WHEN TYPING MEMBER ID (live update)
        // ---------------------------------------------------------
        private void clientiD_TextChanged(object sender, EventArgs e)
        {
            LoadMemberInfo(clientiD.Text);
        }

        // ---------------------------------------------------------
        // AUTO CALCULATE NEW BALANCE
        // ---------------------------------------------------------
        private void UpdateNewBalance()
        {
            decimal current = 0;
            decimal deposit = 0;

            decimal.TryParse(currentbal.Text, out current);
            decimal.TryParse(depositamount.Text, out deposit);

            newbal.Text = (current + deposit).ToString("F2");
        }

        // ---------------------------------------------------------
        // WHEN TYPING DEPOSIT AMOUNT
        // ---------------------------------------------------------
        private void depositamount_TextChanged(object sender, EventArgs e)
        {
            UpdateNewBalance();
        }

        // ---------------------------------------------------------
        // DEPOSIT BUTTON
        // ---------------------------------------------------------
        private void depositbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(clientiD.Text) || string.IsNullOrWhiteSpace(depositamount.Text))
            {
                MessageBox.Show("Please select a client and enter a deposit amount.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                    // Insert into deposit table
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

                    // Update member shared balance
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

                    // Generate TXT receipt
                    GenerateReceiptTxt(
                        TtransactionID.Text,
                        clientiD.Text,
                        fullname.Text,
                        depositAmount,
                        prevBalance,
                        newBalance,
                        datedeposit.Value
                    );
                }

                MessageBox.Show("Deposit successful! Member share balance updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during deposit: " + ex.Message, "Deposit Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        // ---------------------------------------------------------
        // RESET FORM
        // ---------------------------------------------------------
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

        private void btndownloadreceipt_Click(object sender, EventArgs e) { }

        // ---------------------------------------------------------
        // GENERATE RECEIPT (TXT FILE)
        // ---------------------------------------------------------
        private void GenerateReceiptTxt(string transactionID, string clientID, string fullName,
            decimal depositAmount, decimal previousBalance, decimal newBalance, DateTime depositDate)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Save Receipt As";
                saveDialog.Filter = "Text Files (*.txt)|*.txt";
                saveDialog.FileName = $"Receipt_{transactionID}.txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter writer = new StreamWriter(saveDialog.FileName))
                    {
                        writer.WriteLine("MINPEMCO Inventory System");
                        writer.WriteLine("Share Deposit Receipt");
                        writer.WriteLine("----------------------------------------");
                        writer.WriteLine($"Transaction ID: {transactionID}");
                        writer.WriteLine($"Client ID: {clientID}");
                        writer.WriteLine($"Full Name: {fullName}");
                        writer.WriteLine($"Deposit Amount: ₱{depositAmount:F2}");
                        writer.WriteLine($"Previous Balance: ₱{previousBalance:F2}");
                        writer.WriteLine($"New Balance: ₱{newBalance:F2}");
                        writer.WriteLine($"Deposit Date: {depositDate:MMMM dd, yyyy}");
                        writer.WriteLine($"Status: Completed");
                        writer.WriteLine("----------------------------------------");
                        writer.WriteLine("Thank you for your transaction.");
                    }

                    MessageBox.Show("Receipt saved successfully!", "Receipt Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ---------------------------------------------------------
        // SHOW LAST 10 DEPOSITS
        // ---------------------------------------------------------
        private void deposithisbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(clientiD.Text))
            {
                MessageBox.Show("Please select a client to view deposit history.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StringBuilder historyBuilder = new StringBuilder();

            try
            {
                con.Open();
                string query = @"
                    SELECT TOP 10 TransactionID, Deposit_Amount, Previous_Balance, New_Balance, Deposit_Date 
                    FROM TblShareDeposit 
                    WHERE ClientID = @ClientID 
                    ORDER BY Deposit_Date DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientiD.Text);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            MessageBox.Show("No deposit history found for this client.",
                                "No History", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        historyBuilder.AppendLine("Recent Deposit History:");
                        historyBuilder.AppendLine("----------------------------------------");

                        while (reader.Read())
                        {
                            historyBuilder.AppendLine($"Transaction ID: {reader["TransactionID"]}");
                            historyBuilder.AppendLine($"Amount: ₱{Convert.ToDecimal(reader["Deposit_Amount"]):F2}");
                            historyBuilder.AppendLine($"Previous Balance: ₱{Convert.ToDecimal(reader["Previous_Balance"]):F2}");
                            historyBuilder.AppendLine($"New Balance: ₱{Convert.ToDecimal(reader["New_Balance"]):F2}");
                            historyBuilder.AppendLine($"Date: {Convert.ToDateTime(reader["Deposit_Date"]).ToString("MMMM dd, yyyy")}");
                            historyBuilder.AppendLine("----------------------------------------");
                        }
                    }
                }

                MessageBox.Show(historyBuilder.ToString(), "Deposit History",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving deposit history: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }
        private void SaveReceiptWithDialog(string transactionID, string clientID, string fullName,
    decimal depositAmount, decimal previousBalance, decimal newBalance, DateTime depositDate)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Save Receipt";
                saveDialog.Filter = "Text Files (*.txt)|*.txt";
                saveDialog.FileName = $"Receipt_{transactionID}.txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter writer = new StreamWriter(saveDialog.FileName))
                    {
                        writer.WriteLine("MINPEMCO Inventory System");
                        writer.WriteLine("Share Deposit Receipt");
                        writer.WriteLine("----------------------------------------");
                        writer.WriteLine($"Transaction ID: {transactionID}");
                        writer.WriteLine($"Client ID: {clientID}");
                        writer.WriteLine($"Full Name: {fullName}");
                        writer.WriteLine($"Deposit Amount: ₱{depositAmount:F2}");
                        writer.WriteLine($"Previous Balance: ₱{previousBalance:F2}");
                        writer.WriteLine($"New Balance: ₱{newBalance:F2}");
                        writer.WriteLine($"Deposit Date: {depositDate:MMMM dd, yyyy}");
                        writer.WriteLine($"Status: Completed");
                        writer.WriteLine("----------------------------------------");
                        writer.WriteLine("Thank you for your transaction.");
                    }

                    MessageBox.Show("Receipt saved successfully!",
                        "Receipt Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void depositbtn_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(clientiD.Text) || string.IsNullOrWhiteSpace(depositamount.Text))
            {
                MessageBox.Show("Please select a client and enter a deposit amount.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                    // ---------------------------------------------------------
                    // INSERT INTO TblShareDeposit
                    // ---------------------------------------------------------
                    string insertQuery = @"
                INSERT INTO TblShareDeposit
                (TransactionID, ClientID, Full_name, Deposit_Amount, Previous_Balance, 
                 New_Balance, Deposit_Date, Status) 
                VALUES 
                (@TransactionID, @ClientID, @Full_name, @Deposit_Amount, 
                 @Previous_Balance, @New_Balance, @Deposit_Date, @Status)";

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

                    // ---------------------------------------------------------
                    // UPDATE MEMBER BALANCE IN TblMember
                    // ---------------------------------------------------------
                    string updateQuery = @"
                UPDATE TblMember
                SET shared = @shared
                WHERE memberid = @memberid";

                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, con, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@shared", newBalance);
                        updateCmd.Parameters.AddWithValue("@memberid", clientiD.Text);
                        updateCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }

                // ---------------------------------------------------------
                // FIRST SHOW SUCCESS MESSAGE BEFORE THE SAVE DIALOG
                // ---------------------------------------------------------
                MessageBox.Show("Deposit successful! Please choose where to save the receipt.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ---------------------------------------------------------
                // THEN OPEN SAVE AS DIALOG TO SAVE RECEIPT
                // ---------------------------------------------------------
                SaveReceiptWithDialog(
                    TtransactionID.Text,
                    clientiD.Text,
                    fullname.Text,
                    decimal.Parse(depositamount.Text),
                    decimal.Parse(currentbal.Text),
                    decimal.Parse(newbal.Text),
                    datedeposit.Value
                );

                RefreshForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during deposit: " + ex.Message,
                    "Deposit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }


    }
}
