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
    public partial class Approval_Form : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadApprovalRequests();

            }
        }

        private void LoadApprovalRequests()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT * FROM ApprovalRequests WHERE Status IN ('Pending', 'Confirmed') ORDER BY ShiftDate DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvApprovals.DataSource = dt;
                gvApprovals.DataBind();
            }
        }

        protected void gvApprovals_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int approvalId = Convert.ToInt32(e.CommandArgument);
            string newStatus = "";

            if (e.CommandName == "Confirm")
            {
                newStatus = "Confirmed";
            }
            else if (e.CommandName == "Approve")
            {
                if (!IsStatusConfirmed(approvalId))
                {
                    lblApprovalStatus.Text = "Please confirm before approving.";
                    lblApprovalStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                newStatus = "Approved";
            }
            else if (e.CommandName == "Reject")
            {
                if (!IsStatusConfirmed(approvalId))
                {
                    lblApprovalStatus.Text = "Please confirm before rejecting.";
                    lblApprovalStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                newStatus = "Rejected";
            }

            UpdateApprovalStatus(approvalId, newStatus);
            lblApprovalStatus.Text = $"Status updated to {newStatus}.";
            lblApprovalStatus.ForeColor = System.Drawing.Color.Green;

            LoadApprovalRequests(); // Refresh grid
        }

        private void UpdateApprovalStatus(int approvalId, string status)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string updateQuery = "UPDATE ApprovalRequests SET Status = @Status WHERE ApprovalID = @ApprovalID";
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ApprovalID", approvalId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private bool IsStatusConfirmed(int approvalId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT Status FROM ApprovalRequests WHERE ApprovalID = @ApprovalID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ApprovalID", approvalId);
                con.Open();
                string status = cmd.ExecuteScalar() as string;
                return status == "Confirmed";
            }
        }
    }
}