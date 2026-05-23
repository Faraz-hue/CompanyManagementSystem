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

namespace CompanyManagementSystem

{
    public partial class EmployeeForm : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-1AD4B3I;Initial Catalog=CompanyDB;" +
            "Integrated Security=True");
        public EmployeeForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtEmpID.Text == "")
            {
                MessageBox.Show("Please enter Employee ID");
                return;
            }

            con.Open();
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Employee (EMP_ID,EMP_First_Name,EMP_Last_Name,EMP_Cell,EMP_Dept,EMP_Designation,EMP_DoJ,EMP_Adrs) " +
            "VALUES(@id,@fn,@ln,@cell,@dept,@desg,@doj,@adrs)", con);

            cmd.Parameters.AddWithValue("@id", txtEmpID.Text);
            cmd.Parameters.AddWithValue("@fn", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@ln", txtLastName.Text);
            cmd.Parameters.AddWithValue("@cell", txtCell.Text);
            cmd.Parameters.AddWithValue("@dept", txtDept.Text);
            cmd.Parameters.AddWithValue("@desg", txtDesignation.Text);
            cmd.Parameters.AddWithValue("@doj", txtDoJ.Text);
            cmd.Parameters.AddWithValue("@adrs", txtAddress.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Record Inserted");
            ProductForm pf = new ProductForm();
            pf.Show();
            this.Hide();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Employee SET EMP_First_Name=@fn, EMP_Last_Name=@ln, EMP_Cell=@cell, EMP_Dept=@dept, EMP_Designation=@desg, EMP_DoJ=@doj, EMP_Adrs=@adrs WHERE EMP_ID=@id", con);

            cmd.Parameters.AddWithValue("@id", txtEmpID.Text);
            cmd.Parameters.AddWithValue("@fn", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@ln", txtLastName.Text);
            cmd.Parameters.AddWithValue("@cell", txtCell.Text);
            cmd.Parameters.AddWithValue("@dept", txtDept.Text);
            cmd.Parameters.AddWithValue("@desg", txtDesignation.Text);
            cmd.Parameters.AddWithValue("@doj", txtDoJ.Text);
            cmd.Parameters.AddWithValue("@adrs", txtAddress.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Record Updated");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Employee WHERE EMP_ID=@id", con);

            cmd.Parameters.AddWithValue("@id", txtEmpID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Record Deleted");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Employee WHERE EMP_ID=@id", con);
            da.SelectCommand.Parameters.AddWithValue("@id", txtEmpID.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count == 1)
            {
                txtFirstName.Text = dt.Rows[0]["EMP_First_Name"].ToString();
                txtLastName.Text = dt.Rows[0]["EMP_Last_Name"].ToString();
                txtCell.Text = dt.Rows[0]["EMP_Cell"].ToString();
                txtDept.Text = dt.Rows[0]["EMP_Dept"].ToString();
                txtDesignation.Text = dt.Rows[0]["EMP_Designation"].ToString();
                txtDoJ.Text = dt.Rows[0]["EMP_DoJ"].ToString();
                txtAddress.Text = dt.Rows[0]["EMP_Adrs"].ToString();
            }
            else if (dt.Rows.Count > 1)
            {
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Record Not Found");
            }
        }

        private void btnView_All_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Employee", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEmpID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtCell.Clear();
            txtDept.Clear();
            txtDesignation.Clear();
            txtDoJ.Clear();
            txtAddress.Clear();
        }
    }
}
