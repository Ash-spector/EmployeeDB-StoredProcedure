using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;

namespace Employee_SP
{
    public partial class Emp_SP : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection();
        protected void Page_Load(object sender, EventArgs e)
        {
            con.ConnectionString = ConfigurationManager.ConnectionStrings["Constr"].ConnectionString;
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "insemp";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = con;
            cmd.Parameters.AddWithValue("@emp_no", TextBox1.Text);
            cmd.Parameters.AddWithValue("@emp_name", TextBox2.Text);
            cmd.Parameters.AddWithValue("@emp_address", TextBox3.Text);
            cmd.Parameters.AddWithValue("@emp_salary", TextBox4.Text);
            cmd.Parameters.AddWithValue("@emp_phoneno", TextBox5.Text);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            Clear_rec();  
        }

        private void Clear_rec()
        {
            TextBox1.Text = string.Empty;
            TextBox2.Text = string.Empty;
            TextBox3.Text = string.Empty;
            TextBox4.Text = string.Empty;
            TextBox5.Text = string.Empty;
            TextBox1.Focus();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("disemp", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader();
            ListBox1.DataTextField = "emp_name";
            ListBox1.DataValueField = "emp_no";
            ListBox1.DataSource = dr;
            ListBox1.DataBind();
            dr.Close();
            cmd.Dispose();
        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                SqlCommand cmd = new SqlCommand("findemp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@emp_no", ListBox1.SelectedValue);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    dr.Read();
                    {
                        TextBox1.Text = dr["emp_no"].ToString();
                        TextBox2.Text = dr["emp_name"].ToString();
                        TextBox3.Text = dr["emp_address"].ToString();
                        TextBox4.Text = dr["emp_salary"].ToString();
                        TextBox5.Text = dr["emp_phoneno"].ToString();
                    }
                    dr.Close();
                    cmd.Dispose();
                }
            }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("upemp" , con);
            cmd.CommandType= CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@emp_no",TextBox1.Text);
            cmd.Parameters.AddWithValue("@emp_name" ,TextBox2.Text);
            cmd.Parameters.AddWithValue("@emp_address",TextBox3.Text);
            cmd.Parameters.AddWithValue("@emp_salary", TextBox4.Text);
            cmd.Parameters.AddWithValue("@emp_phoneno",TextBox5.Text);
            cmd. ExecuteNonQuery();
            cmd.Dispose();
            Clear_rec();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand ("delemp",con);
            cmd.CommandType= CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("emp_no",TextBox1.Text);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            Clear_rec();
        }
    }
}