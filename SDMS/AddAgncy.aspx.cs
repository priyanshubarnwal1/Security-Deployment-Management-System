using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SDMS.SDMS
{
    public partial class AddAgncy : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAgencies();
            }

        }

        protected void btnAdd_Agency_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtAgenciesName.Text))
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = "INSERT INTO AgencyMaster (AgencyName,UserMst,Status) VALUES (@AgencyName,@UserMst,1)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@AgencyName", txtAgenciesName.Text.Trim());
                    cmd.Parameters.AddWithValue("@UserMst", txtAgenciesName.Text.Trim());
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                txtAgenciesName.Text = "";
                BindAgencies();
            }
        }

        protected void BindAgencies()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT [AgencyID], AgencyName FROM AgencyMaster Where Status=1 ";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewAgencies.DataSource = dt;
                GridViewAgencies.DataBind();
            }
        }

     
        protected void GridViewAgencies_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewAgencies.EditIndex = e.NewEditIndex;
            BindAgencies();
        }

        protected void GridViewAgencies_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewAgencies.EditIndex = -1;
            BindAgencies();
        }

        protected void GridViewAgencies_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int agencyID = Convert.ToInt32(GridViewAgencies.DataKeys[e.RowIndex].Value);
            GridViewRow row = GridViewAgencies.Rows[e.RowIndex];
            TextBox txtEditAgencyName = (TextBox)row.FindControl("txtEditAgencyName");
            string newAgencyName = txtEditAgencyName.Text.Trim();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "UPDATE AgencyMaster SET AgencyName = @AgencyName WHERE AgencyID = @AgencyID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@AgencyName", newAgencyName);
                cmd.Parameters.AddWithValue("@AgencyID", agencyID);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            GridViewAgencies.EditIndex = -1;
            BindAgencies();
        }

        protected void GridViewAgencies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Remove")
            {
                int agencyID = Convert.ToInt32(e.CommandArgument);
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = "UPDATE AgencyMaster SET  Status = 0 WHERE AgencyID = @AgencyID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@AgencyID", agencyID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                BindAgencies();
            }

        }


        }
}
