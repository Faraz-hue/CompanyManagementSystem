using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CompanyManagementSystem
{
    public partial class ProductForm : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-1AD4B3I;Initial Catalog=CompanyDB;Integrated Security=True");

        public ProductForm()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Product (PRD_ID,PRD_Title,PRD_buying_price,PRD_selling_price,PRD_expiry,PRD_Menufacturer,PRD_stock) " +
            "VALUES(@id,@title,@buy,@sell,@exp,@man,@stock)", con);

            cmd.Parameters.AddWithValue("@id", txtPrdID.Text);
            cmd.Parameters.AddWithValue("@title", txtTitle.Text);
            cmd.Parameters.AddWithValue("@buy", txtBuyingPrice.Text);
            cmd.Parameters.AddWithValue("@sell", txtSellingPrice.Text);
            cmd.Parameters.AddWithValue("@exp", txtExpiry.Text);
            cmd.Parameters.AddWithValue("@man", txtManufacturer.Text);
            cmd.Parameters.AddWithValue("@stock", txtStock.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Product Inserted");
            CustomerForm cf = new CustomerForm();
            cf.Show();
            this.Hide();
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(
            "UPDATE Product SET PRD_Title=@title, PRD_buying_price=@buy, PRD_selling_price=@sell, PRD_expiry=@exp, PRD_Menufacturer=@man, PRD_stock=@stock WHERE PRD_ID=@id", con);

            cmd.Parameters.AddWithValue("@id", txtPrdID.Text);
            cmd.Parameters.AddWithValue("@title", txtTitle.Text);
            cmd.Parameters.AddWithValue("@buy", txtBuyingPrice.Text);
            cmd.Parameters.AddWithValue("@sell", txtSellingPrice.Text);
            cmd.Parameters.AddWithValue("@exp", txtExpiry.Text);
            cmd.Parameters.AddWithValue("@man", txtManufacturer.Text);
            cmd.Parameters.AddWithValue("@stock", txtStock.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Product Updated");
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Product WHERE PRD_ID=@id", con);

            cmd.Parameters.AddWithValue("@id", txtPrdID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Product Deleted");
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Product WHERE PRD_ID=@id", con);
            da.SelectCommand.Parameters.AddWithValue("@id", txtPrdID.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count == 1)
            {
                txtTitle.Text = dt.Rows[0]["PRD_Title"].ToString();
                txtBuyingPrice.Text = dt.Rows[0]["PRD_buying_price"].ToString();
                txtSellingPrice.Text = dt.Rows[0]["PRD_selling_price"].ToString();
                txtExpiry.Text = dt.Rows[0]["PRD_expiry"].ToString();
                txtManufacturer.Text = dt.Rows[0]["PRD_Menufacturer"].ToString();
                txtStock.Text = dt.Rows[0]["PRD_stock"].ToString();
            }
            else if (dt.Rows.Count > 1)
            {
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Product Not Found");
            }
        }

        private void btnView_All_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Product", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtPrdID.Clear();
            txtTitle.Clear();
            txtBuyingPrice.Clear();
            txtSellingPrice.Clear();
            txtExpiry.Clear();
            txtManufacturer.Clear();
            txtStock.Clear();
        }
    }
}