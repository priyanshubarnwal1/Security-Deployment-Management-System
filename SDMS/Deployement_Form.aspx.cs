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
    public partial class Deployement_Frm : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                if (Session["Username"] != null)
                {
                    lblUsername.Text = Session["Username"].ToString();
                }
                LoadGrid();
            }
        }

        protected void btnAssign_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"INSERT INTO Deployement 
                                (ManpowerCode, ManpowerName, Agency, Rank, Shift, Location, ShiftDate, Status) 
                                VALUES (@ManpowerCode, @ManpowerName, @Agency, @Rank, @Shift, @Location, @ShiftDate, 'New')";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ManpowerCode", txtManpowerCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@ManpowerName", txtManpowerName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Agency", lblUsername.Text);
                    cmd.Parameters.AddWithValue("@Rank", ddlRank.SelectedValue);
                    cmd.Parameters.AddWithValue("@Shift", ddlShift.SelectedValue);
                    cmd.Parameters.AddWithValue("@Location", ddlLocation.SelectedValue);
                    cmd.Parameters.AddWithValue("@ShiftDate", Convert.ToDateTime(txtShiftDate.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            ClearForm();
            LoadGrid();
        }

        private void LoadGrid()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT * FROM Deployement WHERE Status = 'New' OR Status = 'Submitted'";
                using (SqlDataAdapter sda = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    GridViewAssignments.DataSource = dt;
                    GridViewAssignments.DataKeyNames = new string[] { "ManpowerID" };
                    GridViewAssignments.DataBind();
                }
            }
        }

        private void ClearForm()
        {
            txtManpowerCode.Text = "";
            txtManpowerName.Text = "";
            ddlRank.ClearSelection();
            ddlShift.ClearSelection();
            ddlLocation.ClearSelection();
            txtShiftDate.Text = "";
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                foreach (GridViewRow row in GridViewAssignments.Rows)
                {
                    CheckBox chk = (CheckBox)row.FindControl("chkSelect");
                    if (chk != null && chk.Checked)
                    {
                        int manpowerID = Convert.ToInt32(GridViewAssignments.DataKeys[row.RowIndex].Value);

                        string updateQuery = "UPDATE Deployement SET Status = 'Submitted' WHERE ManpowerID = @ManpowerID";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@ManpowerID", manpowerID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            LoadGrid();
            lblMessage.Text = "✅ Selected records submitted for report.";
        }

        protected void txtManpowerCode_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT ManpowerName, Rank FROM AgencyPerson WHERE ManpowerCode = @ManpowerCode AND Status = 1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ManpowerCode", txtManpowerCode.Text.Trim());

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtManpowerName.Text = reader["ManpowerName"].ToString();
                    string rank = reader["Rank"].ToString();
                    if (ddlRank.Items.FindByValue(rank) != null)
                    {
                        ddlRank.ClearSelection();
                        ddlRank.Items.FindByValue(rank).Selected = true;
                    }
                }
                else
                {
                    txtManpowerName.Text = "";
                    ddlRank.ClearSelection();
                }
                con.Close();
            }
        }

        protected void GridViewAssignments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Remove")
            {
                int manpowerID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = "DELETE FROM Deployement WHERE ManpowerID = @ManpowerID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ManpowerID", manpowerID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadGrid();
            }
        }

        protected void GridViewAssignments_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewAssignments.EditIndex = e.NewEditIndex;
            LoadGrid();
        }

        protected void GridViewAssignments_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewAssignments.EditIndex = -1;
            LoadGrid();
        }

        protected void GridViewAssignments_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int manpowerID = Convert.ToInt32(GridViewAssignments.DataKeys[e.RowIndex].Value);
            GridViewRow row = GridViewAssignments.Rows[e.RowIndex];
            string location = ((TextBox)row.FindControl("txtEditLocation")).Text.Trim();
            string shift = ((TextBox)row.FindControl("txtEditShift")).Text.Trim();
            string shiftDate = ((TextBox)row.FindControl("txtEditShiftDate")).Text.Trim();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "UPDATE Deployement SET Location=@Location, Shift=@Shift, ShiftDate=@ShiftDate WHERE ManpowerID=@ManpowerID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Location", location);
                cmd.Parameters.AddWithValue("@Shift", shift);
                cmd.Parameters.AddWithValue("@ShiftDate", Convert.ToDateTime(shiftDate));
                cmd.Parameters.AddWithValue("@ManpowerID", manpowerID);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            GridViewAssignments.EditIndex = -1;
            LoadGrid();
        }
    }
}
