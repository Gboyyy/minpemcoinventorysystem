
namespace minpemcoinventorysystem
{
    partial class loandash
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.loanID = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.fullname = new System.Windows.Forms.ComboBox();
            this.memberid = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.penalty = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.nextpaydate = new System.Windows.Forms.DateTimePicker();
            this.label22 = new System.Windows.Forms.Label();
            this.historybtn = new System.Windows.Forms.Button();
            this.label21 = new System.Windows.Forms.Label();
            this.pstable = new System.Windows.Forms.DataGridView();
            this.label20 = new System.Windows.Forms.Label();
            this.lfees = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.pp = new System.Windows.Forms.Label();
            this.monthlyin = new System.Windows.Forms.TextBox();
            this.totalpay = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pstable)).BeginInit();
            this.SuspendLayout();
            // 
            // loanID
            // 
            this.loanID.Font = new System.Drawing.Font("Cascadia Code", 12F);
            this.loanID.FormattingEnabled = true;
            this.loanID.Location = new System.Drawing.Point(337, 79);
            this.loanID.Name = "loanID";
            this.loanID.Size = new System.Drawing.Size(548, 35);
            this.loanID.TabIndex = 101;
            this.loanID.SelectedIndexChanged += new System.EventHandler(this.loanID_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(211, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 27);
            this.label2.TabIndex = 100;
            this.label2.Text = "Loan ID";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // fullname
            // 
            this.fullname.Font = new System.Drawing.Font("Cascadia Code", 12F);
            this.fullname.FormattingEnabled = true;
            this.fullname.Location = new System.Drawing.Point(337, 130);
            this.fullname.Name = "fullname";
            this.fullname.Size = new System.Drawing.Size(548, 35);
            this.fullname.TabIndex = 99;
            this.fullname.SelectedIndexChanged += new System.EventHandler(this.fullname_SelectedIndexChanged);
            // 
            // memberid
            // 
            this.memberid.Font = new System.Drawing.Font("Cascadia Code", 12F);
            this.memberid.FormattingEnabled = true;
            this.memberid.Location = new System.Drawing.Point(337, 28);
            this.memberid.Name = "memberid";
            this.memberid.Size = new System.Drawing.Size(548, 35);
            this.memberid.TabIndex = 98;
            this.memberid.SelectedIndexChanged += new System.EventHandler(this.memberid_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(211, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 27);
            this.label1.TabIndex = 97;
            this.label1.Text = "Full Name";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(211, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 27);
            this.label3.TabIndex = 96;
            this.label3.Text = "Client ID";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(373, 344);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(307, 35);
            this.button1.TabIndex = 95;
            this.button1.Text = "Pay Loan";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // penalty
            // 
            this.penalty.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.penalty.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.penalty.Location = new System.Drawing.Point(309, 758);
            this.penalty.Name = "penalty";
            this.penalty.Size = new System.Drawing.Size(419, 31);
            this.penalty.TabIndex = 94;
            this.penalty.TextChanged += new System.EventHandler(this.penalty_TextChanged);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(207, 758);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(96, 27);
            this.label23.TabIndex = 93;
            this.label23.Text = "Penalty";
            this.label23.Click += new System.EventHandler(this.label23_Click);
            // 
            // nextpaydate
            // 
            this.nextpaydate.Font = new System.Drawing.Font("Cascadia Code", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nextpaydate.Location = new System.Drawing.Point(369, 716);
            this.nextpaydate.MaxDate = new System.DateTime(2025, 11, 7, 18, 33, 49, 0);
            this.nextpaydate.MinDate = new System.DateTime(2025, 11, 7, 0, 0, 0, 0);
            this.nextpaydate.Name = "nextpaydate";
            this.nextpaydate.Size = new System.Drawing.Size(359, 27);
            this.nextpaydate.TabIndex = 92;
            this.nextpaydate.Value = new System.DateTime(2025, 11, 7, 0, 0, 0, 0);
            this.nextpaydate.ValueChanged += new System.EventHandler(this.nextpaydate_ValueChanged);
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(207, 716);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(156, 27);
            this.label22.TabIndex = 91;
            this.label22.Text = "Next Payment";
            this.label22.Click += new System.EventHandler(this.label22_Click);
            // 
            // historybtn
            // 
            this.historybtn.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.historybtn.Location = new System.Drawing.Point(307, 663);
            this.historybtn.Name = "historybtn";
            this.historybtn.Size = new System.Drawing.Size(307, 35);
            this.historybtn.TabIndex = 90;
            this.historybtn.Text = "Payment History";
            this.historybtn.UseVisualStyleBackColor = true;
            this.historybtn.Click += new System.EventHandler(this.historybtn_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(220, 470);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(276, 27);
            this.label21.TabIndex = 89;
            this.label21.Text = "Payment Schedule Table";
            this.label21.Click += new System.EventHandler(this.label21_Click);
            // 
            // pstable
            // 
            this.pstable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.pstable.Location = new System.Drawing.Point(266, 512);
            this.pstable.Name = "pstable";
            this.pstable.RowHeadersWidth = 51;
            this.pstable.RowTemplate.Height = 24;
            this.pstable.Size = new System.Drawing.Size(507, 124);
            this.pstable.TabIndex = 88;
            this.pstable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.pstable_CellContentClick);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(391, 409);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(204, 27);
            this.label20.TabIndex = 87;
            this.label20.Text = "Payment Tracking";
            this.label20.Click += new System.EventHandler(this.label20_Click);
            // 
            // lfees
            // 
            this.lfees.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lfees.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lfees.Location = new System.Drawing.Point(373, 291);
            this.lfees.Name = "lfees";
            this.lfees.Size = new System.Drawing.Size(359, 31);
            this.lfees.TabIndex = 86;
            this.lfees.TextChanged += new System.EventHandler(this.lfees_TextChanged);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(237, 291);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(120, 27);
            this.label19.TabIndex = 85;
            this.label19.Text = "Penalties";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // pp
            // 
            this.pp.AutoSize = true;
            this.pp.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pp.Location = new System.Drawing.Point(178, 234);
            this.pp.Name = "pp";
            this.pp.Size = new System.Drawing.Size(252, 27);
            this.pp.TabIndex = 84;
            this.pp.Text = "Monthly Amortization";
            this.pp.Click += new System.EventHandler(this.pp_Click);
            // 
            // monthlyin
            // 
            this.monthlyin.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.monthlyin.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.monthlyin.Location = new System.Drawing.Point(436, 230);
            this.monthlyin.Name = "monthlyin";
            this.monthlyin.Size = new System.Drawing.Size(296, 31);
            this.monthlyin.TabIndex = 83;
            this.monthlyin.TextChanged += new System.EventHandler(this.monthlyin_TextChanged);
            // 
            // totalpay
            // 
            this.totalpay.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.totalpay.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalpay.Location = new System.Drawing.Point(373, 177);
            this.totalpay.Name = "totalpay";
            this.totalpay.Size = new System.Drawing.Size(359, 31);
            this.totalpay.TabIndex = 82;
            this.totalpay.TextChanged += new System.EventHandler(this.totalpay_TextChanged);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(151, 180);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(216, 27);
            this.label18.TabIndex = 81;
            this.label18.Text = "Remaining Balance";
            this.label18.Click += new System.EventHandler(this.label18_Click);
            // 
            // loandash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.loanID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.fullname);
            this.Controls.Add(this.memberid);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.penalty);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.nextpaydate);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.historybtn);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.pstable);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.lfees);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.pp);
            this.Controls.Add(this.monthlyin);
            this.Controls.Add(this.totalpay);
            this.Controls.Add(this.label18);
            this.Name = "loandash";
            this.Size = new System.Drawing.Size(1269, 817);
            this.Load += new System.EventHandler(this.loandash_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pstable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox loanID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox fullname;
        private System.Windows.Forms.ComboBox memberid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox penalty;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.DateTimePicker nextpaydate;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Button historybtn;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.DataGridView pstable;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox lfees;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label pp;
        private System.Windows.Forms.TextBox monthlyin;
        private System.Windows.Forms.TextBox totalpay;
        private System.Windows.Forms.Label label18;
    }
}
