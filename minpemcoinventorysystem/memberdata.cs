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
    public partial class memberdata : UserControl
    {
        public memberdata()
        {
            InitializeComponent();
            // Initialize ComboBox items
            InitializeSearchComboBox();
        }

        private readonly string connectionString =
          @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;
              Integrated Security=True";

        private void InitializeSearchComboBox()
        {
            // Add items to the search filter combobox
            comboBox1.Items.Clear();
            comboBox1.Items.Add("All");
            comboBox1.Items.Add("Member ID");
            comboBox1.Items.Add("Full Name");
            comboBox1.Items.Add("Address");
            comboBox1.Items.Add("Email");
            comboBox1.Items.Add("Contact");
            comboBox1.Items.Add("Shared Capital");
            comboBox1.SelectedIndex = 0; // Set default to "All"
        }

        private void memberdata_Load(object sender, EventArgs e)
        {
            GenerateMemberID();
            LoadMemberData();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            string fullName = $"{fname.Text.Trim()} {mname.Text.Trim()} {lname.Text.Trim()}";

            if (!decimal.TryParse(sc.Text, out decimal sharedCapital))
            {
                MessageBox.Show("Shared capital must be a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Check for duplicate full name
                    string checkQuery = "SELECT COUNT(*) FROM Tblmember WHERE fullname = @fullname";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@fullname", fullName);
                        int existingCount = (int)checkCommand.ExecuteScalar();

                        if (existingCount > 0)
                        {
                            MessageBox.Show("A member with this full name already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Insert new member
                    string query = @"INSERT INTO Tblmember 
                         (memberid, lastname, firstname, middlename, fullname, addresss, contact, shared, email)
                         VALUES (@memberid, @lastname, @firstname, @middlename, @fullname, @addresss, @contact, @shared, @email)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@memberid", memid.Text.Trim());
                        command.Parameters.AddWithValue("@lastname", lname.Text.Trim());
                        command.Parameters.AddWithValue("@firstname", fname.Text.Trim());
                        command.Parameters.AddWithValue("@middlename", mname.Text.Trim());
                        command.Parameters.AddWithValue("@fullname", fullName);
                        command.Parameters.AddWithValue("@addresss", Address.Text.Trim());
                        command.Parameters.AddWithValue("@contact", contact.Text.Trim());
                        command.Parameters.AddWithValue("@shared", sharedCapital);
                        command.Parameters.AddWithValue("@email", emmail.Text.Trim());

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Member added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            GenerateMemberID();
                            LoadMemberData();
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
                MessageBox.Show("Error adding member: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(memid.Text))
            {
                MessageBox.Show("Please select a member to update.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullName = $"{fname.Text.Trim()} {mname.Text.Trim()} {lname.Text.Trim()}";

            string query = @"UPDATE Tblmember 
                             SET lastname=@lastname, firstname=@firstname, middlename=@middlename,
                                 fullname=@fullname, addresss=@addresss, email=@email,
                                 contact=@contact, shared=@shared
                             WHERE memberid=@memberid";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@memberid", memid.Text);
                    command.Parameters.AddWithValue("@lastname", lname.Text);
                    command.Parameters.AddWithValue("@firstname", fname.Text);
                    command.Parameters.AddWithValue("@middlename", mname.Text);
                    command.Parameters.AddWithValue("@fullname", fullName);
                    command.Parameters.AddWithValue("@addresss", Address.Text);
                    command.Parameters.AddWithValue("@email", emmail.Text);
                    command.Parameters.AddWithValue("@contact", contact.Text);
                    command.Parameters.AddWithValue("@shared", sc.Text);

                    connection.Open();
                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Member updated successfully.", "Update Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        GenerateMemberID();
                        LoadMemberData();
                    }
                    else
                    {
                        MessageBox.Show("Update failed. Please check the data and try again.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(memid.Text))
            {
                MessageBox.Show("Please select a member to delete.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this member?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("DELETE FROM Tblmember WHERE memberid=@memberid", connection))
                    {
                        command.Parameters.AddWithValue("@memberid", memid.Text);

                        connection.Open();
                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Member deleted successfully.", "Delete Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            GenerateMemberID();
                            LoadMemberData();
                        }
                        else
                        {
                            MessageBox.Show("Delete failed. Member may not exist.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting member: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void download_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }

        private void GenerateMemberID()
        {
            try
            {
                string currentYear = DateTime.Now.Year.ToString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT TOP 1 memberid FROM Tblmember WHERE memberid LIKE @yearPrefix ORDER BY memberid DESC";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@yearPrefix", $"MIN-{currentYear}-%");

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        string lastID = result.ToString();
                        int numberPart = int.Parse(lastID.Substring(lastID.LastIndexOf('-') + 1));
                        memid.Text = $"MIN-{currentYear}-{(numberPart + 1).ToString("D4")}";
                    }
                    else
                    {
                        memid.Text = $"MIN-{currentYear}-0001";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating Member ID: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadMemberData(string searchTerm = "", string searchField = "All")
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Tblmember";

                    // Add WHERE clause if search term is provided
                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        // Filter by specific field if selected
                        if (searchField == "Member ID")
                        {
                            query += " WHERE memberid LIKE @search";
                        }
                        else if (searchField == "Last Name")
                        {
                            query += " WHERE lastname LIKE @search";
                        }
                        else if (searchField == "First Name")
                        {
                            query += " WHERE firstname LIKE @search";
                        }
                        else if (searchField == "Middle Name")
                        {
                            query += " WHERE middlename LIKE @search";
                        }
                        else if (searchField == "Full Name")
                        {
                            query += " WHERE fullname LIKE @search";
                        }
                        else if (searchField == "Address")
                        {
                            query += " WHERE addresss LIKE @search";
                        }
                        else if (searchField == "Email")
                        {
                            query += " WHERE email LIKE @search";
                        }
                        else if (searchField == "Contact")
                        {
                            query += " WHERE CAST(contact AS VARCHAR) LIKE @search";
                        }
                        else if (searchField == "Shared Capital")
                        {
                            query += " WHERE CAST(shared AS VARCHAR) LIKE @search";
                        }
                        else // "All" or default
                        {
                            query += @" WHERE 
                                memberid LIKE @search OR 
                                lastname LIKE @search OR 
                                firstname LIKE @search OR 
                                middlename LIKE @search OR 
                                fullname LIKE @search OR 
                                addresss LIKE @search OR 
                                email LIKE @search OR 
                                CAST(contact AS VARCHAR) LIKE @search OR 
                                CAST(shared AS VARCHAR) LIKE @search";
                        }
                    }

                    SqlCommand command = new SqlCommand(query, connection);

                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        // Use parameterized query to prevent SQL injection
                        command.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Assuming you have a DataGridView named 'dataGridView1'
                    dataGridView1.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading member data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            // Get the selected search field from combobox
            string searchField = comboBox1.SelectedItem?.ToString() ?? "All";
            // Trigger search with current text and selected field
            LoadMemberData(search.Text, searchField);
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
            // Trigger search when combobox selection changes
            string searchField = comboBox1.SelectedItem?.ToString() ?? "All";
            LoadMemberData(search.Text, searchField);
        }

        private void ClearFields()
        {
            lname.Clear();
            fname.Clear();
            mname.Clear();
            Address.Clear();
            contact.Clear();
            sc.Clear();
            emmail.Clear();
        }

        private void ExportToExcel()
        {
            // Check if DataGridView has data
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create SaveFileDialog
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
            saveFileDialog.Title = "Save Member Data";
            saveFileDialog.FileName = $"MemberData_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder csvContent = new StringBuilder();

                    // Add headers
                    List<string> headers = new List<string>();
                    foreach (DataGridViewColumn column in dataGridView1.Columns)
                    {
                        headers.Add(EscapeCsvValue(column.HeaderText));
                    }
                    csvContent.AppendLine(string.Join(",", headers));

                    // Add data rows
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow) // Skip the new row placeholder
                        {
                            List<string> cells = new List<string>();
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                string value = cell.Value?.ToString() ?? string.Empty;
                                cells.Add(EscapeCsvValue(value));
                            }
                            csvContent.AppendLine(string.Join(",", cells));
                        }
                    }

                    // Write to file
                    File.WriteAllText(saveFileDialog.FileName, csvContent.ToString(), Encoding.UTF8);

                    MessageBox.Show("Data exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ask if user wants to open the file
                    if (MessageBox.Show("Do you want to open the exported file?", "Open File", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(saveFileDialog.FileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting to CSV: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Helper method to properly escape CSV values
        private string EscapeCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            // If value contains comma, quotes, or newlines, wrap it in quotes
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                // Escape existing quotes by doubling them
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }

            return value;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                memid.Text = row.Cells["memberid"].Value?.ToString();
                lname.Text = row.Cells["lastname"].Value?.ToString();
                fname.Text = row.Cells["firstname"].Value?.ToString();
                mname.Text = row.Cells["middlename"].Value?.ToString();
                Address.Text = row.Cells["addresss"].Value?.ToString();
                emmail.Text = row.Cells["email"].Value?.ToString();
                contact.Text = row.Cells["contact"].Value?.ToString();
                sc.Text = row.Cells["shared"].Value?.ToString();
            }

        }

        private void minpemcodbDataSetBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void sc_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void contact_TextChanged(object sender, EventArgs e)
        {

        }

        private void emmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void Address_TextChanged(object sender, EventArgs e)
        {

        }

        private void mname_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void fname_TextChanged(object sender, EventArgs e)
        {

        }

        private void lname_TextChanged(object sender, EventArgs e)
        {

        }

        private void memid_TextChanged(object sender, EventArgs e)
        {

        }
    }
}