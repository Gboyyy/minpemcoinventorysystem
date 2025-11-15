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
    public partial class StaffLogin : Form
    {

        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\USERS\KENSHIII\SOURCE\REPOS\COOP\COOP\MINPEMCODB.MDF;Integrated Security=True");
        public StaffLogin()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (userstaff.Text == "" || passstaff.Text == "")
            {
                MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string username = userstaff.Text;
                string password = passstaff.Text;



                try
                {
                    string query = "SELECT * FROM stafftbl WHERE username = @username AND password = @password ";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.SelectCommand.Parameters.AddWithValue("@username", username);
                    sda.SelectCommand.Parameters.AddWithValue("@password", password);


                    DataTable dtb = new DataTable();
                    sda.Fill(dtb);

                    if (dtb.Rows.Count > 0)
                    {
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        staffform dd = new staffform();
                        dd.Show();
                        this.Hide();

                    }
                    else
                    {
                        MessageBox.Show("Incorrect username, password, or security code.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            passstaff.UseSystemPasswordChar = !checkBox1.Checked;
        }
    }
}
