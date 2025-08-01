using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SDMS.SDMS
{
    public partial class Login : System.Web.UI.Page
    {
      

        protected void btnLogin_Click(object sender, EventArgs e)

        //string username = txtUsername.Text.Trim();
        //string password = txtPassword.Text;

        //string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;

        //using (SqlConnection con = new SqlConnection(conStr))
        //{
        //    string query = "SELECT COUNT(*) FROM UserType WHERE Username = @Username AND Password = @Password";

        //    using (SqlCommand cmd = new SqlCommand(query, con))
        //    {
        //        cmd.Parameters.AddWithValue("@Username", username);
        //        cmd.Parameters.AddWithValue("@Password", password);

        //        con.Open();
        //        int count = Convert.ToInt32(cmd.ExecuteScalar());

        //        if (count > 0)
        //        {
        //            //lblMessage.Text = "Login successful!";
        //            //lblMessage.ForeColor = System.Drawing.Color.Green;

        //            // Optionally redirect:
        //            // Response.Redirect("Dashboard.aspx");

        //            Response.Redirect("Dashboard.aspx");


        //        }
        //        else
        //        {
        //            lblMessage.Text = "Invalid username or password.";
        //            lblMessage.ForeColor = System.Drawing.Color.Red;
        //        }
        //    }
        //}

        { 
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT Username, agency_id, role FROM UserMst WHERE Username = @Username AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Set session values
                        Session["Username"] = reader["Username"].ToString();
                      
                        Session["UserMst"] = reader["Role"].ToString(); // Optional, if needed

                        // Redirect to dashboard
                        Response.Redirect("Dashboard.aspx");
                    }
                    else
                    {
                        lblMessage.Text = "Invalid username or password.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

    }
}
