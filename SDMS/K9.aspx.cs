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
    public partial class K9 : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadK9Report();
            }

        }
        private void LoadK9Report()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT ManpowerCode, ManpowerName, Agency, Rank, Shift, Location, ShiftDate FROM Deployement WHERE Agency = 'K9' ORDER BY ShiftDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvK9Report.DataSource = dt;
                    gvK9Report.DataBind();
                }
            }
        }

        protected void gvK9Report_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvK9Report.PageIndex = e.NewPageIndex;
            LoadK9Report();
        }

        protected void gvK9Report_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvK9Report.SelectedRow;
            string manpowerCode = row.Cells[0].Text;
            // Optional logic here
        }
    }
}
