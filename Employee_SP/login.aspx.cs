using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace Employee_SP
{
    public partial class login : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection();
        protected void Page_Load(object sender, EventArgs e)
        {
          con.ConnectionString = ConfigurationManager.ConnectionStrings["Constr"].ConnectionString;
            if(con.State==ConnectionState.Closed)
            {
                con.Open();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int d = Checkuser(TextBox1.Text, TextBox2.Text);

            if (d == -1)
            {
                Label1.Text = "Invalid Username";
            }
            else if (d == -2)
            {
                Label1.Text = "Invalid Password";
            }
            else if (d == 1)
            {
                Response.Redirect("Emp_SP.aspx");
            }
           
        }
        // Added missing closing brace for Button1_Click

        private int Checkuser (string u , string p)
        {
            SqlCommand cmd = new SqlCommand("LoginCheck", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@uname", u);
            cmd.Parameters.AddWithValue("@upass", p);
            SqlParameter param = new SqlParameter("@ret", SqlDbType.Int);
            param.Direction = ParameterDirection.ReturnValue;
            cmd.Parameters.Add(param);
            cmd.ExecuteNonQuery();
            int i = Convert.ToInt32(cmd.Parameters["@ret"].Value);
            cmd.Dispose();
            return i;
        }
    }
}