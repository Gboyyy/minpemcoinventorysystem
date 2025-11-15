
namespace minpemcoinventorysystem
{
    partial class computeddata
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
            this.label16 = new System.Windows.Forms.Label();
            this.amounttopay = new System.Windows.Forms.TextBox();
            this.LoanID = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.FullName = new System.Windows.Forms.ComboBox();
            this.ClientID = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.datetrans = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.TransID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dlmoa = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.paybtn = new System.Windows.Forms.Button();
            this.montlyamor = new System.Windows.Forms.TextBox();
            this.dlreceipt = new System.Windows.Forms.Button();
            this.balance = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.penalty = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.penaltychk = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(508, 412);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(168, 27);
            this.label16.TabIndex = 62;
            this.label16.Text = "Amount to Pay";
            // 
            // amounttopay
            // 
            this.amounttopay.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.amounttopay.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amounttopay.Location = new System.Drawing.Point(682, 409);
            this.amounttopay.Name = "amounttopay";
            this.amounttopay.Size = new System.Drawing.Size(328, 31);
            this.amounttopay.TabIndex = 61;
            this.amounttopay.TextChanged += new System.EventHandler(this.amounttopay_TextChanged);
            // 
            // LoanID
            // 
            this.LoanID.Font = new System.Drawing.Font("Cascadia Code", 12F);
            this.LoanID.FormattingEnabled = true;
            this.LoanID.Location = new System.Drawing.Point(633, 203);
            this.LoanID.Name = "LoanID";
            this.LoanID.Size = new System.Drawing.Size(377, 35);
            this.LoanID.TabIndex = 87;
            this.LoanID.SelectedIndexChanged += new System.EventHandler(this.LoanID_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(507, 206);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 27);
            this.label4.TabIndex = 86;
            this.label4.Text = "Loan ID";
            // 
            // FullName
            // 
            this.FullName.Font = new System.Drawing.Font("Cascadia Code", 12F);
            this.FullName.FormattingEnabled = true;
            this.FullName.Location = new System.Drawing.Point(633, 254);
            this.FullName.Name = "FullName";
            this.FullName.Size = new System.Drawing.Size(377, 35);
            this.FullName.TabIndex = 85;
            this.FullName.SelectedIndexChanged += new System.EventHandler(this.FullName_SelectedIndexChanged);
            // 
            // ClientID
            // 
            this.ClientID.Font = new System.Drawing.Font("Cascadia Code", 12F);
            this.ClientID.FormattingEnabled = true;
            this.ClientID.Location = new System.Drawing.Point(633, 152);
            this.ClientID.Name = "ClientID";
            this.ClientID.Size = new System.Drawing.Size(377, 35);
            this.ClientID.TabIndex = 84;
            this.ClientID.SelectedIndexChanged += new System.EventHandler(this.ClientID_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(507, 254);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 27);
            this.label5.TabIndex = 83;
            this.label5.Text = "Full Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(507, 152);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 27);
            this.label6.TabIndex = 82;
            this.label6.Text = "Client ID";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Cascadia Code", 11F);
            this.label12.Location = new System.Drawing.Point(488, 511);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(188, 25);
            this.label12.TabIndex = 98;
            this.label12.Text = "Date Transaction";
            // 
            // datetrans
            // 
            this.datetrans.Font = new System.Drawing.Font("Cascadia Code", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datetrans.Location = new System.Drawing.Point(682, 511);
            this.datetrans.Name = "datetrans";
            this.datetrans.Size = new System.Drawing.Size(305, 28);
            this.datetrans.TabIndex = 97;
            this.datetrans.ValueChanged += new System.EventHandler(this.datetrans_ValueChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(485, 107);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(180, 27);
            this.label11.TabIndex = 96;
            this.label11.Text = "Transaction ID";
            // 
            // TransID
            // 
            this.TransID.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.TransID.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TransID.Location = new System.Drawing.Point(678, 104);
            this.TransID.Name = "TransID";
            this.TransID.Size = new System.Drawing.Size(332, 31);
            this.TransID.TabIndex = 95;
            this.TransID.TextChanged += new System.EventHandler(this.TransID_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(672, 57);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 27);
            this.label7.TabIndex = 94;
            this.label7.Text = "Loan Form";
            // 
            // dlmoa
            // 
            this.dlmoa.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dlmoa.Location = new System.Drawing.Point(587, 668);
            this.dlmoa.Name = "dlmoa";
            this.dlmoa.Size = new System.Drawing.Size(307, 35);
            this.dlmoa.TabIndex = 93;
            this.dlmoa.Text = "Download MOA";
            this.dlmoa.UseVisualStyleBackColor = true;
            this.dlmoa.Click += new System.EventHandler(this.moabtn_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(483, 363);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(252, 27);
            this.label9.TabIndex = 92;
            this.label9.Text = "Monthly Amortization";
            // 
            // paybtn
            // 
            this.paybtn.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.paybtn.Location = new System.Drawing.Point(587, 581);
            this.paybtn.Name = "paybtn";
            this.paybtn.Size = new System.Drawing.Size(307, 35);
            this.paybtn.TabIndex = 92;
            this.paybtn.Text = "Pay";
            this.paybtn.UseVisualStyleBackColor = true;
            this.paybtn.Click += new System.EventHandler(this.paybtn_Click);
            // 
            // montlyamor
            // 
            this.montlyamor.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.montlyamor.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.montlyamor.Location = new System.Drawing.Point(741, 360);
            this.montlyamor.Name = "montlyamor";
            this.montlyamor.Size = new System.Drawing.Size(269, 31);
            this.montlyamor.TabIndex = 91;
            this.montlyamor.TextChanged += new System.EventHandler(this.montlyamor_TextChanged);
            // 
            // dlreceipt
            // 
            this.dlreceipt.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dlreceipt.Location = new System.Drawing.Point(587, 627);
            this.dlreceipt.Name = "dlreceipt";
            this.dlreceipt.Size = new System.Drawing.Size(307, 35);
            this.dlreceipt.TabIndex = 89;
            this.dlreceipt.Text = "Download Receipt";
            this.dlreceipt.UseVisualStyleBackColor = true;
            this.dlreceipt.Click += new System.EventHandler(this.button2_Click);
            // 
            // balance
            // 
            this.balance.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.balance.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.balance.Location = new System.Drawing.Point(666, 307);
            this.balance.Name = "balance";
            this.balance.Size = new System.Drawing.Size(344, 31);
            this.balance.TabIndex = 90;
            this.balance.TextChanged += new System.EventHandler(this.balance_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(531, 311);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 27);
            this.label10.TabIndex = 89;
            this.label10.Text = "Balance";
            // 
            // penalty
            // 
            this.penalty.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.penalty.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.penalty.Location = new System.Drawing.Point(678, 454);
            this.penalty.Name = "penalty";
            this.penalty.Size = new System.Drawing.Size(332, 31);
            this.penalty.TabIndex = 91;
            this.penalty.TextChanged += new System.EventHandler(this.penalty_TextChanged);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(587, 709);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(307, 35);
            this.button1.TabIndex = 99;
            this.button1.Text = "Back";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // penaltychk
            // 
            this.penaltychk.AutoSize = true;
            this.penaltychk.Font = new System.Drawing.Font("Cascadia Code", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.penaltychk.Location = new System.Drawing.Point(488, 464);
            this.penaltychk.Name = "penaltychk";
            this.penaltychk.Size = new System.Drawing.Size(182, 26);
            this.penaltychk.TabIndex = 100;
            this.penaltychk.Text = "Penalty if late";
            this.penaltychk.UseVisualStyleBackColor = true;
            this.penaltychk.CheckedChanged += new System.EventHandler(this.penaltychk_CheckedChanged);
            // 
            // computeddata
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.penaltychk);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.datetrans);
            this.Controls.Add(this.FullName);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.amounttopay);
            this.Controls.Add(this.TransID);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.ClientID);
            this.Controls.Add(this.dlmoa);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.paybtn);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.montlyamor);
            this.Controls.Add(this.LoanID);
            this.Controls.Add(this.dlreceipt);
            this.Controls.Add(this.balance);
            this.Controls.Add(this.penalty);
            this.Controls.Add(this.label10);
            this.Name = "computeddata";
            this.Size = new System.Drawing.Size(1814, 901);
            this.Load += new System.EventHandler(this.computeddata_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox amounttopay;
        private System.Windows.Forms.ComboBox LoanID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox FullName;
        private System.Windows.Forms.ComboBox ClientID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button paybtn;
        private System.Windows.Forms.TextBox montlyamor;
        private System.Windows.Forms.Button dlreceipt;
        private System.Windows.Forms.TextBox balance;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox penalty;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button dlmoa;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker datetrans;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox TransID;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox penaltychk;
    }
}
