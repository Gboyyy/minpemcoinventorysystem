
namespace minpemcoinventorysystem
{
    partial class storestaffform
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
            this.sellbtn = new System.Windows.Forms.Button();
            this.prodname = new System.Windows.Forms.ComboBox();
            this.serialnum = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.price = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.quantitytxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.addtocart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // sellbtn
            // 
            this.sellbtn.Font = new System.Drawing.Font("Cascadia Code", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sellbtn.Location = new System.Drawing.Point(279, 424);
            this.sellbtn.Name = "sellbtn";
            this.sellbtn.Size = new System.Drawing.Size(534, 65);
            this.sellbtn.TabIndex = 129;
            this.sellbtn.Text = "Sell";
            this.sellbtn.UseVisualStyleBackColor = true;
            this.sellbtn.Click += new System.EventHandler(this.sellbtn_Click);
            // 
            // prodname
            // 
            this.prodname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.prodname.Font = new System.Drawing.Font("Cascadia Code", 12F);
            this.prodname.FormattingEnabled = true;
            this.prodname.Location = new System.Drawing.Point(232, 189);
            this.prodname.Name = "prodname";
            this.prodname.Size = new System.Drawing.Size(602, 35);
            this.prodname.TabIndex = 128;
            this.prodname.SelectedIndexChanged += new System.EventHandler(this.prodname_SelectedIndexChanged);
            // 
            // serialnum
            // 
            this.serialnum.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.serialnum.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.serialnum.Location = new System.Drawing.Point(232, 300);
            this.serialnum.Name = "serialnum";
            this.serialnum.Size = new System.Drawing.Size(602, 31);
            this.serialnum.TabIndex = 126;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(58, 304);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 27);
            this.label4.TabIndex = 127;
            this.label4.Text = "Serial Number";
            // 
            // price
            // 
            this.price.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.price.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price.Location = new System.Drawing.Point(232, 245);
            this.price.Name = "price";
            this.price.Size = new System.Drawing.Size(602, 31);
            this.price.TabIndex = 122;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(130, 249);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 27);
            this.label2.TabIndex = 123;
            this.label2.Text = "Price";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(70, 197);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(156, 27);
            this.label8.TabIndex = 121;
            this.label8.Text = "Product Name";
            // 
            // quantitytxt
            // 
            this.quantitytxt.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.quantitytxt.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quantitytxt.Location = new System.Drawing.Point(232, 353);
            this.quantitytxt.Name = "quantitytxt";
            this.quantitytxt.Size = new System.Drawing.Size(602, 31);
            this.quantitytxt.TabIndex = 130;
            this.quantitytxt.TextChanged += new System.EventHandler(this.quantitytxt_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(85, 357);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 27);
            this.label1.TabIndex = 131;
            this.label1.Text = "Quantity";
            // 
            // addtocart
            // 
            this.addtocart.Font = new System.Drawing.Font("Cascadia Code", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addtocart.Location = new System.Drawing.Point(279, 520);
            this.addtocart.Name = "addtocart";
            this.addtocart.Size = new System.Drawing.Size(534, 65);
            this.addtocart.TabIndex = 132;
            this.addtocart.Text = "Add to Cart";
            this.addtocart.UseVisualStyleBackColor = true;
            this.addtocart.Click += new System.EventHandler(this.addtocart_Click);
            // 
            // storestaffform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.addtocart);
            this.Controls.Add(this.quantitytxt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.sellbtn);
            this.Controls.Add(this.prodname);
            this.Controls.Add(this.serialnum);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.price);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label8);
            this.Name = "storestaffform";
            this.Size = new System.Drawing.Size(994, 704);
            this.Load += new System.EventHandler(this.storestaffform_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button sellbtn;
        private System.Windows.Forms.ComboBox prodname;
        private System.Windows.Forms.TextBox serialnum;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox price;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox quantitytxt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button addtocart;
    }
}
