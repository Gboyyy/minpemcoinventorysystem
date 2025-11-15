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
    public partial class staffform : Form
    {
        public staffform()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

           storestaffform dash = new storestaffform();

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
            membersharedepositstaffform dash = new membersharedepositstaffform();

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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            memberdatastaff dash = new memberdatastaff();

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
    }
}
