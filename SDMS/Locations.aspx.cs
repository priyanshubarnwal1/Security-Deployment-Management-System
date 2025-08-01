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
    public partial class Locations : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLocations();
            }

        }

        protected void btnAddLocation_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtLocationName.Text))
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = "INSERT INTO LocationMaster (Loc_Name,Status) VALUES (@Loc_Name,1)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Loc_Name", txtLocationName.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                txtLocationName.Text = "";

                BindLocations();
            }
        }

        protected void BindLocations()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT [Loc_ID], Loc_Name FROM LocationMaster where Status = 1";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewLocations.DataSource = dt;
                GridViewLocations.DataBind();
            }
        }

        protected void GridViewLocations_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewLocations.EditIndex = e.NewEditIndex;
            BindLocations();
        }

        protected void GridViewLocations_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewLocations.EditIndex = -1;
            BindLocations();
        }

        protected void GridViewLocations_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int locId = Convert.ToInt32(GridViewLocations.DataKeys[e.RowIndex].Value);
            GridViewRow row = GridViewLocations.Rows[e.RowIndex];
            TextBox txtEditLocation = (TextBox)row.FindControl("txtEditLocation");
            string updatedLocation = txtEditLocation.Text.Trim();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "UPDATE LocationMaster SET Loc_Name = @Loc_Name WHERE Loc_ID = @Loc_ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Loc_Name", updatedLocation);
                cmd.Parameters.AddWithValue("@Loc_ID", locId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            GridViewLocations.EditIndex = -1;
            BindLocations();
        }

        protected void GridViewLocations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Remove")
            {
                int locId = Convert.ToInt32(e.CommandArgument);
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = " UPDATE LocationMaster SET Status = 0 WHERE Loc_ID = @Loc_ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Loc_ID", locId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                BindLocations();
            }
           

        }
    }
}