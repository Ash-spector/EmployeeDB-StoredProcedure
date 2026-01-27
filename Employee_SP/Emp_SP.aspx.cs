using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Employee_SP
{
    public partial class Emp_SP : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["Constr"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack==false)
            {
                DispRec();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insemp", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@emp_no", TextBox1.Text);
                cmd.Parameters.AddWithValue("@ename", TextBox2.Text);
                cmd.Parameters.AddWithValue("@edd", TextBox3.Text);
                cmd.Parameters.AddWithValue("@esal", TextBox4.Text);
                cmd.Parameters.AddWithValue("@e_phoneno", TextBox5.Text);

                cmd.ExecuteNonQuery();
            }

            Clear_rec();
            DispRec();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("upemp", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@emp_no", TextBox1.Text);
                cmd.Parameters.AddWithValue("@ename", TextBox2.Text);
                cmd.Parameters.AddWithValue("@eadd", TextBox3.Text);
                cmd.Parameters.AddWithValue("@esal", TextBox4.Text);
                cmd.Parameters.AddWithValue("@e_phoneno", TextBox5.Text);

                cmd.ExecuteNonQuery();
            }

            Clear_rec();
            DispRec();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("delemp", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@emp_no", TextBox1.Text);

                cmd.ExecuteNonQuery();
            }

            Clear_rec();
            DispRec();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            DispRec();
        }

        private void DispRec()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("disemp", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                ListBox1.DataTextField = "emp_name";
                ListBox1.DataValueField = "emp_no";
                ListBox1.DataSource = dr;
                ListBox1.DataBind();

                dr.Close();
            }
        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("findemp", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@emp_no", ListBox1.SelectedValue);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.HasRows)
                {
                    dr.Read();

                    TextBox1.Text = dr["emp_no"].ToString();
                    TextBox2.Text = dr["emp_name"].ToString();
                    TextBox3.Text = dr["emp_address"].ToString();
                    TextBox4.Text = dr["emp_salary"].ToString();
                    TextBox5.Text = dr["emp_phoneno"].ToString();
                }

                dr.Close();
            }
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
    }
}
