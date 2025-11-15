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
    public partial class storestaffform : UserControl
    {
        private DataTable productTable;
        private DataTable cartTable;
        private string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Kenshiii\source\repos\minpemcoinventorysystem\minpemcoinventorysystem\minpemcodb.mdf;Integrated Security=True";

        public storestaffform()
        {
            InitializeComponent();
            this.Load += storestaffform_Load;

            cartTable = new DataTable();
            cartTable.Columns.Add("ProductID", typeof(int));
            cartTable.Columns.Add("ProductName", typeof(string));
            cartTable.Columns.Add("Quantity", typeof(int));
            cartTable.Columns.Add("Price", typeof(decimal));
            cartTable.Columns.Add("Total", typeof(decimal));
        }

        private void storestaffform_Load(object sender, EventArgs e)
        {
            LoadProductNames();
        }

        private void LoadProductNames()
        {
            string query = "SELECT ProductID, Product_Name, Price, Serial_Number, Quantity FROM TblProductListing";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    productTable = new DataTable();
                    adapter.Fill(productTable);

                    prodname.DisplayMember = "Product_Name";
                    prodname.ValueMember = "ProductID";
                    prodname.DataSource = productTable;

                    prodname.SelectedIndexChanged += prodname_SelectedIndexChanged;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading product names: " + ex.Message);
                }
            }
        }

        private void prodname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (prodname.SelectedItem is DataRowView row)
            {
                price.Text = row["Price"].ToString();
                serialnum.Text = row["Serial_Number"].ToString();
            }
        }

        private void quantitytxt_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(price.Text, out decimal p) &&
                int.TryParse(quantitytxt.Text, out int q))
            {
                decimal total = p * q;
            }
        }

        private string GenerateTransactionID()
        {
            string transactionID = "TRX001"; // Default starting ID
            string query = @"
        SELECT TOP 1 TransactionID 
        FROM TblTransactionproduct 
        WHERE ISNUMERIC(SUBSTRING(TransactionID, 4, LEN(TransactionID))) = 1
        ORDER BY CAST(SUBSTRING(TransactionID, 4, LEN(TransactionID)) AS INT) DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string lastID = result.ToString();
                        if (lastID.StartsWith("TRX") && int.TryParse(lastID.Substring(3), out int number))
                        {
                            transactionID = "TRX" + (number + 1).ToString("D3");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating transaction ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return transactionID;
        }
        private void addtocart_Click(object sender, EventArgs e)
        {
            if (prodname.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (!int.TryParse(quantitytxt.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            DataRowView row = (DataRowView)prodname.SelectedItem;
            int productID = (int)row["ProductID"];
            string productName = row["Product_Name"].ToString();
            decimal priceValue = (decimal)row["Price"];
            int available = (int)row["Quantity"];

            if (qty > available)
            {
                MessageBox.Show($"Insufficient stock! Available: {available}");
                return;
            }

            decimal total = priceValue * qty;

            cartTable.Rows.Add(productID, productName, qty, priceValue, total);

            MessageBox.Show($"{productName} added to cart!");

            quantitytxt.Clear();
        }

        private void sellbtn_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            string transactionID = GenerateTransactionID();
            decimal grandTotal = cartTable.AsEnumerable().Sum(r => r.Field<decimal>("Total"));

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction t = conn.BeginTransaction();

                try
                {
                    foreach (DataRow item in cartTable.Rows)
                    {
                        int productID = (int)item["ProductID"];
                        string productName = item["ProductName"].ToString();
                        int qty = (int)item["Quantity"];
                        decimal price = (decimal)item["Price"];
                        decimal total = (decimal)item["Total"];

                        string insert = @"INSERT INTO TblTransactionproduct
                            (TransactionID, ProductID, Product_Name, Quantity_Sold, Total_Sales, Transaction_Date)
                            VALUES (@TransactionID,@ProductID,@Product_Name,@Quantity_Sold,@Total_Sales,@Transaction_Date)";

                        using (SqlCommand cmd = new SqlCommand(insert, conn, t))
                        {
                            cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                            cmd.Parameters.AddWithValue("@ProductID", productID);
                            cmd.Parameters.AddWithValue("@Product_Name", productName);
                            cmd.Parameters.AddWithValue("@Quantity_Sold", qty);
                            cmd.Parameters.AddWithValue("@Total_Sales", total);
                            cmd.Parameters.AddWithValue("@Transaction_Date", DateTime.Now);

                            cmd.ExecuteNonQuery();
                        }

                        string update = "UPDATE TblProductListing SET Quantity = Quantity - @Quantity WHERE ProductID = @ProductID";

                        using (SqlCommand cmd = new SqlCommand(update, conn, t))
                        {
                            cmd.Parameters.AddWithValue("@Quantity", qty);
                            cmd.Parameters.AddWithValue("@ProductID", productID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    t.Commit();

                    ExportMultiItemReceipt(transactionID, grandTotal);

                    MessageBox.Show($"Transaction Completed!\nTransaction ID: {transactionID}",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cartTable.Rows.Clear();
                    LoadProductNames();
                }
                catch (Exception ex)
                {
                    t.Rollback();
                    MessageBox.Show("Transaction Failed: " + ex.Message);
                }
            }
        }

        // ==========================
        // PDF RECEIPT EXPORT
        // ==========================
        // ==========================
        // TEXT RECEIPT EXPORT (SAVE AS .TXT)
        // ==========================
        private void ExportMultiItemReceipt(string transactionID, decimal grandTotal)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Text File (*.txt)|*.txt";
            save.FileName = $"Receipt_{transactionID}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine("=======================================");
                    sb.AppendLine("       MINPEMCO INVENTORY SYSTEM");
                    sb.AppendLine("             SALES RECEIPT");
                    sb.AppendLine("=======================================\n");

                    sb.AppendLine($"Transaction ID : {transactionID}");
                    sb.AppendLine($"Date           : {DateTime.Now}");
                    sb.AppendLine("---------------------------------------\n");

                    sb.AppendLine("Product                 Qty    Price    Total");
                    sb.AppendLine("---------------------------------------");

                    foreach (DataRow row in cartTable.Rows)
                    {
                        string name = row["ProductName"].ToString();
                        string qty = row["Quantity"].ToString();
                        string price = row["Price"].ToString();
                        string total = row["Total"].ToString();

                        sb.AppendLine($"{name,-20} {qty,3}   ₱{price,7}   ₱{total,7}");
                    }

                    sb.AppendLine("---------------------------------------");
                    sb.AppendLine($"GRAND TOTAL:                 ₱{grandTotal:N2}");
                    sb.AppendLine("=======================================\n");
                    sb.AppendLine("       THANK YOU FOR YOUR PURCHASE!");
                    sb.AppendLine("=======================================\n");

                    // Save file
                    File.WriteAllText(save.FileName, sb.ToString());

                    // Message box confirmation
                    MessageBox.Show("Receipt successfully saved as text file!",
                                    "Receipt Saved",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    // Auto open file
                    System.Diagnostics.Process.Start(save.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving receipt: " + ex.Message,
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
        }

    }
}
