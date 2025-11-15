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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;Integrated Security=True");


            {
                if (user.Text == "" || pass.Text == "" || secpass.Text == "")
                {
                    MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    string username = user.Text;
                    string password = pass.Text;
                    int securitycode;

                    if (!int.TryParse(secpass.Text, out securitycode))
                    {
                        MessageBox.Show("Security code must be a number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    try
                    {
                        string query = "SELECT * FROM Tbladmin WHERE username = @username AND password = @password AND security_key = @security_key";
                        SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                        sda.SelectCommand.Parameters.AddWithValue("@username", username);
                        sda.SelectCommand.Parameters.AddWithValue("@password", password);
                        sda.SelectCommand.Parameters.AddWithValue("@security_key", securitycode);

                        DataTable dtb = new DataTable();
                        sda.Fill(dtb);

                        if (dtb.Rows.Count > 0)
                        {
                            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Form1 form1 = new Form1();
                            form1.Show();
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
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            pass.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            secpass.UseSystemPasswordChar = !checkBox2.Checked;
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
