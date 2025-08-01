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
    public partial class AgncyPrsn : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPersons();
            }

        }

        protected void btnAddPrsn_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(txtManpowerCode.Text))
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = @"INSERT INTO AgencyPerson (ManpowerCode, ManpowerName, Agency, Rank, status)
                                     VALUES (@ManpowerCode, @ManpowerName, @Agency, @Rank, 1)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ManpowerCode", txtManpowerCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@ManpowerName", txtManpowerName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Agency", txtAgency.Text.Trim());
                    cmd.Parameters.AddWithValue("@Rank", txtRank.Text.Trim());
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                txtManpowerCode.Text = "";
                txtManpowerName.Text = "";
                txtAgency.Text = "";
                txtRank.Text = "";

                BindPersons();
            }
        }

        protected void BindPersons()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT prsn_ID, ManpowerCode, ManpowerName, Agency, Rank
                                 FROM AgencyPerson WHERE status = 1";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewPersons.DataSource = dt;
                GridViewPersons.DataBind();
            }
        }

        protected void GridViewPersons_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewPersons.EditIndex = e.NewEditIndex;
            BindPersons();
        }

        protected void GridViewPersons_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewPersons.EditIndex = -1;
            BindPersons();
        }

        protected void GridViewPersons_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int prsn_ID = Convert.ToInt32(GridViewPersons.DataKeys[e.RowIndex].Value);
            GridViewRow row = GridViewPersons.Rows[e.RowIndex];

            string manpowerCode = ((TextBox)row.FindControl("txtEditManpowerCode")).Text.Trim();
            string manpowerName = ((TextBox)row.FindControl("txtEditManpowerName")).Text.Trim();
            string agency = ((TextBox)row.FindControl("txtEditAgency")).Text.Trim();
            string rank = ((TextBox)row.FindControl("txtEditRank")).Text.Trim();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"UPDATE AgencyPerson SET 
                                 ManpowerCode = @ManpowerCode, 
                                 ManpowerName = @ManpowerName, 
                                 Agency = @Agency, 
                                 Rank = @Rank 
                                 WHERE prsn_ID = @prsn_ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ManpowerCode", manpowerCode);
                cmd.Parameters.AddWithValue("@ManpowerName", manpowerName);
                cmd.Parameters.AddWithValue("@Agency", agency);
                cmd.Parameters.AddWithValue("@Rank", rank);
                cmd.Parameters.AddWithValue("@prsn_ID", prsn_ID);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            GridViewPersons.EditIndex = -1;
            BindPersons();
        }

        protected void GridViewPersons_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            if (e.CommandName == "Remove")
            {
                int prsn_ID = Convert.ToInt32(e.CommandArgument);
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = "UPDATE AgencyPerson SET status = 0 WHERE prsn_ID = @prsn_ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@prsn_ID", prsn_ID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                BindPersons();
            }
        }
    }
}
