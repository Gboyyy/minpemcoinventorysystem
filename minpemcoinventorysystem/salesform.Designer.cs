
namespace minpemcoinventorysystem
{
    partial class salesform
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.DATEPICK = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.targettxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dldatabtn = new System.Windows.Forms.Button();
            this.changebtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // chart1
            // 
            chartArea2.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart1.Legends.Add(legend2);
            this.chart1.Location = new System.Drawing.Point(49, 134);
            this.chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chart1.Series.Add(series2);
            this.chart1.Size = new System.Drawing.Size(638, 376);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            this.chart1.Click += new System.EventHandler(this.chart1_Click);
            // 
            // DATEPICK
            // 
            this.DATEPICK.Font = new System.Drawing.Font("Cascadia Code", 12F);
            this.DATEPICK.FormattingEnabled = true;
            this.DATEPICK.Location = new System.Drawing.Point(1184, 234);
            this.DATEPICK.Name = "DATEPICK";
            this.DATEPICK.Size = new System.Drawing.Size(257, 35);
            this.DATEPICK.TabIndex = 110;
            this.DATEPICK.SelectedIndexChanged += new System.EventHandler(this.DATEPICK_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cascadia Code", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(166, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(351, 32);
            this.label2.TabIndex = 112;
            this.label2.Text = "TOP BEST SELLING PRODUCT";
            // 
            // targettxt
            // 
            this.targettxt.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.targettxt.Font = new System.Drawing.Font("Cascadia Code", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.targettxt.Location = new System.Drawing.Point(1184, 372);
            this.targettxt.Name = "targettxt";
            this.targettxt.Size = new System.Drawing.Size(257, 31);
            this.targettxt.TabIndex = 113;
            this.targettxt.TextChanged += new System.EventHandler(this.targettxt_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cascadia Code", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1205, 325);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 32);
            this.label1.TabIndex = 114;
            this.label1.Text = "Target Sales";
            // 
            // dldatabtn
            // 
            this.dldatabtn.Font = new System.Drawing.Font("Cascadia Code", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dldatabtn.Location = new System.Drawing.Point(1202, 547);
            this.dldatabtn.Name = "dldatabtn";
            this.dldatabtn.Size = new System.Drawing.Size(224, 64);
            this.dldatabtn.TabIndex = 115;
            this.dldatabtn.Text = "Download Data";
            this.dldatabtn.UseVisualStyleBackColor = true;
            this.dldatabtn.Click += new System.EventHandler(this.dldatabtn_Click);
            // 
            // changebtn
            // 
            this.changebtn.Font = new System.Drawing.Font("Cascadia Code", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changebtn.Location = new System.Drawing.Point(1202, 448);
            this.changebtn.Name = "changebtn";
            this.changebtn.Size = new System.Drawing.Size(224, 64);
            this.changebtn.TabIndex = 116;
            this.changebtn.Text = "Change";
            this.changebtn.UseVisualStyleBackColor = true;
            this.changebtn.Click += new System.EventHandler(this.changebtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cascadia Code", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1214, 182);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 32);
            this.label3.TabIndex = 117;
            this.label3.Text = "Date Filter";
            // 
            // salesform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label3);
            this.Controls.Add(this.changebtn);
            this.Controls.Add(this.dldatabtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.targettxt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DATEPICK);
            this.Controls.Add(this.chart1);
            this.Name = "salesform";
            this.Size = new System.Drawing.Size(1505, 849);
            this.Load += new System.EventHandler(this.salesform_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.ComboBox DATEPICK;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox targettxt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button dldatabtn;
        private System.Windows.Forms.Button changebtn;
        private System.Windows.Forms.Label label3;
    }
}
