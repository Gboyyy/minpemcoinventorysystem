using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace minpemcoinventorysystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void memberuserform1_Load(object sender, EventArgs e)
        {
           
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void memberuserform1_Load_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

            Loandata dash = new Loandata();

            // Set size and location manually
            dash.Size = new Size(1596, 1061);
            dash.Location = new Point(407, 12);

            // Ensure visibility
            dash.Visible = true;

            // Add to form BEFORE bringing to front
            this.Controls.Add(dash);

            // Bring to front AFTER adding
            dash.BringToFront();


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            memberdata dash = new memberdata();

            // Set size and location manually
            dash.Size = new Size(1596, 1061);
            dash.Location = new Point(407, 12);

            // Ensure it's visible
            dash.Visible = true;

            // Add to form
            this.Controls.Add(dash);

            // Bring to front AFTER adding
            dash.BringToFront();
        }

        private void loandata1_Load(object sender, EventArgs e)
        {
            
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            storeinventory dash = new storeinventory();

            // Set size and location manually
            dash.Size = new Size(1596, 1061);
            dash.Location = new Point(407, 12);

            // Ensure visibility
            dash.Visible = true;

            // Add to form BEFORE bringing to front
            this.Controls.Add(dash);

            // Bring to front AFTER adding
            dash.BringToFront();

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            membersharedeposit dash = new membersharedeposit();

            // Set size and location manually
            dash.Size = new Size(1596, 1061);
            dash.Location = new Point(407, 12);

            // Ensure visibility
            dash.Visible = true;

            // Add to form BEFORE bringing to front
            this.Controls.Add(dash);

            // Bring to front AFTER adding
            dash.BringToFront();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

            salesform dash = new salesform();

            // Set size and location manually
            dash.Size = new Size(1596, 1061);
            dash.Location = new Point(407, 12);

            // Ensure visibility
            dash.Visible = true;

            // Add to form BEFORE bringing to front
            this.Controls.Add(dash);

            // Bring to front AFTER adding
            dash.BringToFront();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            
        }
    }
}

