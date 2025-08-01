using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SDMS
{
    public partial class MstPage : System.Web.UI.MasterPage
    {
        string conStr = ConfigurationManager.ConnectionStrings["SecuritySysDB"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
           // lblname.Text = (string)Session["NAME"] + "(" + (string)Session["ID"] + ")";

            if (!IsPostBack)
            {
                if (Session["Username"] != null)
                {
                    lblUsername.Text = Session["Username"].ToString();
                }

                // string userType = Session["UserType"] as string;

                //Control visibility of menu items based on user type
                //if (userType == "Creator") // Creator
                //{
                //    menuHome.Visible = true;
                //    Home.Visible = true;
                //    Master.Visible = false;
                //    AddAgency.Visible = false;
                //    AgencyPerson.Visible = false;

                //    Locations.Visible = false;
                //    DutyAssign.Visible = true;
                //    Report.Visible = false;
                //    Content.Visible = false;

                //    Approve.Visible = false;
                //}
                //else if (userType == "Creator and Verifier") // Approver
                //{
                //    Home.Visible = true;
                //    Master.Visible = false;
                //    AddAgency.Visible = false;
                //    AgencyPerson.Visible = false;
                //    Locations.Visible = false;
                //    DutyAssign.Visible = true;
                //    Report.Visible = true;
                //    Approve.Visible = false;

                //}
                //else if (userType == "Verifier") // Approver
                //{
                //    Home.Visible = true;
                //    Master.Visible = false;
                //    AddAgency.Visible = false;
                //    AgencyPerson.Visible = false;
                //    Locations.Visible = false;
                //    DutyAssign.Visible = false;
                //    Report.Visible = true;
                //    Content.Visible = false;

                //    Approve.Visible = false;
                //}
                //else if (userType == "Admin") // Approver
                //{
                //    Home.Visible = true;
                //    Master.Visible = true;
                //    AddAgency.Visible = true;
                //    AgencyPerson.Visible = true;
                //    Locations.Visible = true;
                //    DutyAssign.Visible = false;
                //    Report.Visible = false;
                //    Content.Visible = true;

                //    Approve.Visible = true;
                //}
                //else if (userType == "ActionTaker") // Action Taker
                //{
                //    menuObservation.Visible = false;
                //    menuApprove.Visible = false;
                //    menuMaster.Visible = false;
                //    menuAudit.Visible = false;
                //    menuCreate.Visible = false;
                //    menuView.Visible = false;

                //    //menuHome.Visible = true;
                //    menuActionTaker.Visible = true;
                //}
                //else if (userType == "Auditor") // Auditor
                //{
                //    menuObservation.Visible = false;
                //    menuCreate.Visible = false;
                //    menuView.Visible = false;
                //    menuApprove.Visible = false;
                //    menuMaster.Visible = false;
                //    menuActionTaker.Visible = false;

                //    //menuHome.Visible = true;
                //    menuAudit.Visible = true;
                //}
                //else if (userType == "Defaultor") // Default User
                //{
                //    //menuHome.Visible = true;
                //    menuObservation.Visible = true;
                //    menuApprove.Visible = true;
                //    menuMaster.Visible = true;
                //}
            }
        }

        protected void lnkCommando_Click(object sender, EventArgs e)
        {
            //Set the Commando agency ID(21 in your scenario)
            Session["SubAgencyID"] = 21;
            Response.Redirect("~/Admin/CommandoFrm.aspx");
        }

        protected void lnkK9_Click(object sender, EventArgs e)
        {
           // Set the Commando agency ID(21 in your scenario)
            Session["SubAgencyID"] = 23;
            Response.Redirect("~/Admin/K9Frm.aspx");
        }

        protected void btnLogOut_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/SDMS/Login.aspx");
        }
    }
}