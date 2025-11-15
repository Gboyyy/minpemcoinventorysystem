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
namespace minpemcoinventorysystem
{
    public partial class memberdatastaff : UserControl
    {

        public memberdatastaff()
        {
            InitializeComponent();
        }
        private readonly string connectionString =
         @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;
              Integrated Security=True";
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

        private void memid_TextChanged(object sender, EventArgs e)
        {

        }

        private void memberdatastaff_Load(object sender, EventArgs e)
        {
            GenerateMemberID();
            ClearFields();
        }
    }
    }

