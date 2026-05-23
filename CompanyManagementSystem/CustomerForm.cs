using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompanyManagementSystem
{
    public partial class CustomerForm : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-1AD4B3I;Initial " +
            "Catalog=CompanyDB;Integrated Security=True");

        public CustomerForm()
        {
            InitializeComponent();
        }

        private void lbl_PRD_ID_Click(object sender, EventArgs e)
        {

        }

        private void lbl_PRD_Title_Click(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Customer (CUST_ID,CUST_Name,CUST_Cell_Num,CUST_CNIC,CUST_Email_ID,CUST_Adrs) " +
            "VALUES(@id,@name,@cell,@cnic,@email,@adrs)", con);

            cmd.Parameters.AddWithValue("@id", txtCustID.Text);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@cell", txtCell.Text);
            cmd.Parameters.AddWithValue("@cnic", txtCNIC.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@adrs", txtAddress.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Customer Inserted");
            MessageBox.Show("All Forms Completed");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(
            "UPDATE Customer SET CUST_Name=@name, CUST_Cell_Num=@cell, CUST_CNIC=@cnic, CUST_Email_ID=@email, CUST_Adrs=@adrs WHERE CUST_ID=@id", con);

            cmd.Parameters.AddWithValue("@id", txtCustID.Text);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@cell", txtCell.Text);
            cmd.Parameters.AddWithValue("@cnic", txtCNIC.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@adrs", txtAddress.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Customer Updated");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Customer WHERE CUST_ID=@id", con);

            cmd.Parameters.AddWithValue("@id", txtCustID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Customer Deleted");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Customer WHERE CUST_ID=@id", con);
            da.SelectCommand.Parameters.AddWithValue("@id", txtCustID.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count == 1)
            {
                txtName.Text = dt.Rows[0]["CUST_Name"].ToString();
                txtCell.Text = dt.Rows[0]["CUST_Cell_Num"].ToString();
                txtCNIC.Text = dt.Rows[0]["CUST_CNIC"].ToString();
                txtEmail.Text = dt.Rows[0]["CUST_Email_ID"].ToString();
                txtAddress.Text = dt.Rows[0]["CUST_Adrs"].ToString();
            }
            else if (dt.Rows.Count > 1)
            {
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Customer Not Found");
            }
        }

        private void btnView_All_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Customer", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCustID.Clear();
            txtName.Clear();
            txtCell.Clear();
            txtCNIC.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }
    }
}
