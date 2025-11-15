using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;

namespace minpemcoinventorysystem
{
    public partial class Loandata : UserControl
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;Integrated Security=True";
        private Dictionary<string, string> memberMap = new Dictionary<string, string>();

        public Loandata()
        {
            InitializeComponent();
        }

        private void Loandata_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();
            GenerateLoanId();

            interest.Text = "6.0"; // Fixed monthly interest
            interest.Enabled = false;
        }

        private void LoadComboBoxData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT memberid, fullname FROM Tblmember ORDER BY fullname";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        memberid.Items.Clear();
                        fullname.Items.Clear();
                        memberMap.Clear();

                        while (reader.Read())
                        {
                            string id = reader["memberid"].ToString();
                            string name = reader["fullname"].ToString();

                            memberid.Items.Add(id);
                            fullname.Items.Add(name);
                            memberMap[id] = name;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading member data: " + ex.Message);
            }
        }

        private void GenerateLoanId()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT TOP 1 LoanID FROM TblLoanDetails ORDER BY LoanID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        string newId;

                        if (result != null)
                        {
                            string lastId = result.ToString();
                            int number = int.Parse(lastId.Substring(2));
                            newId = "LN" + (number + 1).ToString("D4");
                        }
                        else
                        {
                            newId = "LN0001";
                        }

                        loanid.Text = newId;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating Loan ID: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            memberid.SelectedIndex = -1;
            fullname.SelectedIndex = -1;
            memstatus.Text = "";
            contact.Text = "";
            email.Text = "";
            Loantype.Text = "";
            loanamount.Text = "";
            interest.Text = "6.0";
            tduration.Text = "";
            montlyamor.Text = "";
            sdate.Text = "";
            balance.Text = "0.00"; // Reset remaining balance
        }

        // Auto-sync fullname when memberid is selected
        private void memberid_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedId = memberid.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedId) && memberMap.ContainsKey(selectedId))
            {
                fullname.SelectedItem = memberMap[selectedId];
                LoadMemberDetails(selectedId); // Auto-load contact, email, address, status
            }
        }

        // Auto-sync memberid when fullname is selected
        private void fullname_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedName = fullname.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedName))
            {
                foreach (var pair in memberMap)
                {
                    if (pair.Value == selectedName)
                    {
                        memberid.SelectedItem = pair.Key;
                        LoadMemberDetails(pair.Key); // Auto-load contact, email, address, status
                        break;
                    }
                }
            }
        }

        // Fetch full member details (auto-sync contact, email, address, status)
        private void LoadMemberDetails(string memberId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT fullname, contact, email, addresss FROM Tblmember WHERE memberid = @memberid";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@memberid", memberId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                fullname.Text = reader["fullname"].ToString();
                                contact.Text = reader["contact"].ToString();
                                email.Text = reader["email"].ToString();
                                address.Text = reader["addresss"].ToString();
                              
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading member details: " + ex.Message);
            }
        }

        // SIMPLE INTEREST monthly amortization + remaining balance
        private void ComputeMonthlyAmortization()
        {
            try
            {
                if (decimal.TryParse(loanamount.Text, out decimal principal) &&
                    int.TryParse(tduration.Text, out int months))
                {
                    if (principal > 0 && months > 0)
                    {
                        // Fixed annual interest rate of 6%
                        decimal annualRate = 0.06m;

                        // Convert annual rate to monthly rate
                        decimal monthlyRate = annualRate / 12;

                        // Compound interest formula: A = P(1 + r)^n
                        // where A = final amount, P = principal, r = monthly rate, n = number of months
                        decimal totalAmount = principal * (decimal)Math.Pow((double)(1 + monthlyRate), months);

                        // Calculate monthly payment (amortization)
                        // Formula: M = P * [r(1+r)^n] / [(1+r)^n - 1]
                        decimal numerator = monthlyRate * (decimal)Math.Pow((double)(1 + monthlyRate), months);
                        decimal denominator = (decimal)Math.Pow((double)(1 + monthlyRate), months) - 1;
                        decimal monthlyPayment = principal * (numerator / denominator);

                        montlyamor.Text = monthlyPayment.ToString("N2");

                        // For a new loan, remaining balance = total amount (principal + compound interest)
                        balance.Text = totalAmount.ToString("N2");
                    }
                    else
                    {
                        montlyamor.Text = "0.00";
                        balance.Text = "0.00";
                    }
                }
                else
                {
                    montlyamor.Text = "0.00";
                    balance.Text = "0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error computing compound interest: " + ex.Message);
            }
        }

        // Button clicks to save, navigate, etc.
        private void button1_Click(object sender, EventArgs e)
        {
            string query = @"INSERT INTO TblLoanDetails 
                 (MemberID, Full_Name, Member_Status, Address, Contact_Number, Email, LoanID, Loan_Type, Loan_Amount, Interest, Term_Duration, Start_Date, Montly_Amortization, Remaining_Balance)
                 VALUES (@MemberID, @Full_Name, @Member_Status, @Address, @Contact_Number, @Email, @LoanID, @Loan_Type, @Loan_Amount, @Interest, @Term_Duration, @Start_Date, @Monthly_Amortization, @Remaining_Balance)";

            try
            {
                if (!decimal.TryParse(loanamount.Text.Trim(), out decimal loanAmount) ||
                    !decimal.TryParse(interest.Text.Trim(), out decimal interestRate) ||
                    !int.TryParse(tduration.Text.Trim(), out int termDuration) ||
                    !decimal.TryParse(balance.Text.Trim(), out decimal bal) ||
                    !decimal.TryParse(montlyamor.Text.Trim(), out decimal monthlyAmortization))
                {
                    MessageBox.Show("Please enter valid numeric values for Loan Amount, Interest, Term Duration, and Monthly Amortization.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // 🔍 Check if member already has a loan
                    string checkLoanQuery = "SELECT COUNT(*) FROM TblLoanDetails WHERE MemberID = @MemberID";
                    using (SqlCommand checkCommand = new SqlCommand(checkLoanQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@MemberID", memberid.Text.Trim());
                        int loanCount = (int)checkCommand.ExecuteScalar();

                        if (loanCount > 0)
                        {
                            MessageBox.Show("This member already has an existing loan.", "Loan Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // ✅ Proceed with loan registration
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberID", memberid.Text.Trim());
                        command.Parameters.AddWithValue("@Full_Name", fullname.Text.Trim());
                        command.Parameters.AddWithValue("@Member_Status", memstatus.Text.Trim());
                        command.Parameters.AddWithValue("@Address", address.Text.Trim());
                        command.Parameters.AddWithValue("@Contact_Number", contact.Text.Trim());
                        command.Parameters.AddWithValue("@Email", email.Text.Trim());
                        command.Parameters.AddWithValue("@LoanID", loanid.Text.Trim());
                        command.Parameters.AddWithValue("@Loan_Type", Loantype.Text.Trim());
                        command.Parameters.AddWithValue("@Loan_Amount", loanAmount);
                        command.Parameters.AddWithValue("@Interest", interestRate);
                        command.Parameters.AddWithValue("@Term_Duration", termDuration);
                        command.Parameters.AddWithValue("@Start_Date", DateTime.Today);
                        command.Parameters.AddWithValue("@Monthly_Amortization", monthlyAmortization);
                        command.Parameters.AddWithValue("@Remaining_Balance", bal);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Loan Registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            GenerateLoanId();
                        }
                        else
                        {
                            MessageBox.Show("No data was inserted.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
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

        private void button3_Click(object sender, EventArgs e)
        {
            var parent = this.Parent;
            if (parent != null)
            {
                var computedUC = new loandash();
                computedUC.Size = new System.Drawing.Size(1596, 1061);
                computedUC.Location = new System.Drawing.Point(407, 12);
                computedUC.BorderStyle = BorderStyle.None;
                parent.Controls.Add(computedUC);
                computedUC.BringToFront();
            }
        }

        // Auto-compute on loan amount or duration changes
        private void loanamount_TextChanged(object sender, EventArgs e) => ComputeMonthlyAmortization();
        private void tduration_TextChanged(object sender, EventArgs e) => ComputeMonthlyAmortization();
        private void tduration_SelectedIndexChanged(object sender, EventArgs e) => ComputeMonthlyAmortization();

        // Empty event handlers (kept as requested)
        private void pfreq_SelectedIndexChanged(object sender, EventArgs e) { }
        private void montlyamor_TextChanged(object sender, EventArgs e) { }
        private void interest_SelectedIndexChanged(object sender, EventArgs e) { }
        private void loanid_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label18_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void panel2_Paint_1(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void loandatapanel_Paint(object sender, PaintEventArgs e) { }
        private void address_TextChanged(object sender, EventArgs e) { }
    }
}
