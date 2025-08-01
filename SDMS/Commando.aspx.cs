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
    public partial class Commando : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCommandoReport();
            }

        }
        private void LoadCommandoReport()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT ManpowerCode, ManpowerName, Agency, Rank, Location, Shift, ShiftDate FROM Deployement WHERE Agency = 'Commando' ORDER BY ShiftDate DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvCommandoReport.DataSource = dt;
                    gvCommandoReport.DataBind();
                }
            }
        }

        protected void gvCommandoReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCommandoReport.PageIndex = e.NewPageIndex;
            LoadCommandoReport();  // Refresh data after page change
        }

        protected void gvCommandoReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: Handle row selection logic here
            GridViewRow row = gvCommandoReport.SelectedRow;
            string manpowerCode = row.Cells[1].Text;  // Adjust index based on column

            // Example: You can show a message or redirect to detail page
            lblMessage.Text = "Selected ManpowerCode: " + manpowerCode;
        }

        protected void btnSubmitReport_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    string fetchQuery = @"SELECT ManpowerCode, ManpowerName, Agency, Rank, Location, Shift, ShiftDate 
                                  FROM Deployement 
                                  WHERE Agency = 'Commando' AND Status = 'Submitted'";

                    SqlCommand cmdFetch = new SqlCommand(fetchQuery, con);
                    SqlDataReader reader = cmdFetch.ExecuteReader();

                    List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();

                    while (reader.Read())
                    {
                        var row = new Dictionary<string, object>
                        {
                            ["ManpowerCode"] = reader["ManpowerCode"],
                            ["ManpowerName"] = reader["ManpowerName"],
                            ["Agency"] = reader["Agency"],
                            ["Rank"] = reader["Rank"],
                            ["Location"] = reader["Location"],
                            ["Shift"] = reader["Shift"],
                            ["ShiftDate"] = reader["ShiftDate"]
                        };
                        data.Add(row);
                    }

                    reader.Close();

                    foreach (var item in data)
                    {
                        // ✅ Check if this record already exists in ApprovalRequests
                        string checkQuery = @"SELECT COUNT(*) FROM ApprovalRequests 
                                      WHERE ManpowerCode = @ManpowerCode AND ShiftDate = @ShiftDate AND Status IN ('Pending','Confirmed')";

                        SqlCommand cmdCheck = new SqlCommand(checkQuery, con);
                        cmdCheck.Parameters.AddWithValue("@ManpowerCode", item["ManpowerCode"]);
                        cmdCheck.Parameters.AddWithValue("@ShiftDate", item["ShiftDate"]);

                        int count = (int)cmdCheck.ExecuteScalar();

                        if (count == 0) // Only Insert if not exists
                        {
                            string insertQuery = @"INSERT INTO ApprovalRequests
                                    (ManpowerCode, ManpowerName, Agency, Rank, Location, Shift, ShiftDate, SubmittedOn, Status)
                                    VALUES
                                    (@ManpowerCode, @ManpowerName, @Agency, @Rank, @Location, @Shift, @ShiftDate, @SubmittedOn, 'Pending')";

                            SqlCommand cmdInsert = new SqlCommand(insertQuery, con);
                            cmdInsert.Parameters.AddWithValue("@ManpowerCode", item["ManpowerCode"]);
                            cmdInsert.Parameters.AddWithValue("@ManpowerName", item["ManpowerName"]);
                            cmdInsert.Parameters.AddWithValue("@Agency", item["Agency"]);
                            cmdInsert.Parameters.AddWithValue("@Rank", item["Rank"]);
                            cmdInsert.Parameters.AddWithValue("@Location", item["Location"]);
                            cmdInsert.Parameters.AddWithValue("@Shift", item["Shift"]);
                            cmdInsert.Parameters.AddWithValue("@ShiftDate", item["ShiftDate"]);
                            cmdInsert.Parameters.AddWithValue("@SubmittedOn", DateTime.Now);

                            cmdInsert.ExecuteNonQuery();
                        }
                    }

                    lblMessage.Text = "✅ Report submitted for approval.";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "❌ Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}