<%@ Page Title="" Language="C#" MasterPageFile="~/MstPage.Master" AutoEventWireup="true" CodeBehind="Deployement_Form.aspx.cs" Inherits="SDMS.SDMS.Deployement_Frm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/css/bootstrap.min.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
     <div class="container mt-5 shadow p-4 rounded bg-white">
        <h2 class="text-center mb-4" style="background-color: #33CCCC" padding="8px">Security Shift Assignment</h2>

        <div class="row">
            <div class="col-md-6 mb-3">
                <label>Agency Manpower Code</label>
<asp:TextBox ID="txtManpowerCode" runat="server" AutoPostBack="true" OnTextChanged="txtManpowerCode_TextChanged" CssClass="form-control" />
                


            </div>
            <div class="col-md-6 mb-3">
                <label>Agency Manpower Name</label>
                <asp:TextBox ID="txtManpowerName" runat="server" CssClass="form-control" Placeholder="Enter Name"  />
            </div>

            <%--<div class="col-md-6 mb-3">
                <label>Agency</label>
             
     <div class="profile_data">
    <asp:Label  ID="lblUsername" runat="server" CssClass="font-weight-bold text-dark" />
</div> 
            </div>--%>
            <div class="col-md-6 mb-3">
    <label>Agency</label>
    <div class="form-control font-weight-bold text-dark" style="min-height:38px;">
        <asp:Label ID="lblUsername" runat="server" />
    </div>
</div>

            <div class="col-md-6 mb-3">
                <label>Select Rank</label>
                <asp:DropDownList ID="ddlRank" runat="server" CssClass="form-control" >
                    <asp:ListItem Text="Select Rank" Value="" />
                    <asp:ListItem Text="Executive" Value="Executive" />
                    <asp:ListItem Text="Guard" Value="Guard" />
                     <asp:ListItem Text="Commandant" Value="Commandant" />
                         <asp:ListItem Text="SUP" Value="SUP" />
                      <asp:ListItem Text="GM" Value="GM" />
                   
                </asp:DropDownList>
            </div>

            <div class="col-md-6 mb-3">
                <label>Select Shift</label>
                <asp:DropDownList ID="ddlShift" runat="server" CssClass="form-control" >
                    <asp:ListItem Text="Select Shift" Value="" />
                    <asp:ListItem Text="A" Value="A" />
                    <asp:ListItem Text="B" Value="B" />
                    <asp:ListItem Text="C" Value="C" />
                </asp:DropDownList>
            </div>

            <div class="col-md-6 mb-3">
                <label>Select Location</label>
                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control" >
                    <asp:ListItem Text="Select Location" Value="" />
                    <asp:ListItem Text="SCRAP YARD" Value="SCRAP YARD" />
                     <asp:ListItem Text="Main Gate" Value="Main Gate" />
                   
                </asp:DropDownList>
            </div>

            <div class="col-md-6 mb-3">
                <label>Select Date</label>
                <asp:TextBox ID="txtShiftDate" runat="server" CssClass="form-control" Placeholder="dd-mm-yyyy" TextMode="Date"  />
            </div>
        </div>
        <style>
    .btn-assign-custom {
        background-color: #61d6d8;
        border: none;
        color: white;
        padding: 8px 20px;
        font-size: 16px;
        border-radius: 4px;
        cursor: pointer;
        transition: background-color 0.3s ease;
    }

    .btn-assign-custom:hover {
        background-color: #4ac8ca;
    }
</style>
        
<div class="text-center">
    <asp:Button ID="btnAssign" runat="server" CssClass="btn-assign-custom" Text="Assign" OnClick="btnAssign_Click" CausesValidation="False" Width="95px" />
</div>


        <hr />
        
   <asp:GridView ID="GridViewAssignments" runat="server" CssClass="table table-bordered mt-4" 
    AutoGenerateColumns="False" DataKeyNames="ManpowerID" 
    OnRowEditing="GridViewAssignments_RowEditing"
    OnRowCancelingEdit="GridViewAssignments_RowCancelingEdit"
    OnRowUpdating="GridViewAssignments_RowUpdating"
    OnRowCommand="GridViewAssignments_RowCommand">

    <Columns>
           <asp:TemplateField HeaderText="Select">
        <ItemTemplate>
            <asp:CheckBox ID="chkSelect" runat="server" />
        </ItemTemplate>
    </asp:TemplateField>

        <asp:BoundField DataField="ManpowerID" HeaderText="ManpowerID" ReadOnly="True" />
        <asp:BoundField DataField="ManpowerCode" HeaderText="ManpowerCode" ReadOnly="True" />

        <asp:TemplateField HeaderText="Manpower Name">
            <ItemTemplate>
                <%# Eval("ManpowerName") %>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Agency">
            <ItemTemplate>
                <%# Eval("Agency") %>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Rank">
            <ItemTemplate>
                <%# Eval("Rank") %>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Location">
            <ItemTemplate>
                <%# Eval("Location") %>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEditLocation" runat="server" Text='<%# Bind("Location") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Shift">
            <ItemTemplate>
                <%# Eval("Shift") %>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEditShift" runat="server" Text='<%# Bind("Shift") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Shift Date">
            <ItemTemplate>
                <%# Eval("ShiftDate", "{0:yyyy-MM-dd}") %>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEditShiftDate" runat="server" Text='<%# Bind("ShiftDate", "{0:yyyy-MM-dd}") %>' CssClass="form-control" TextMode="Date" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Operations">
            <ItemTemplate>
                <asp:LinkButton ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-info mr-2"
                    CommandName="Edit" CommandArgument='<%# Eval("ManpowerID") %>' />
                <asp:LinkButton ID="btnRemove" runat="server" Text="Remove" CssClass="btn btn-sm btn-danger"
                    CommandName="Remove" CommandArgument='<%# Eval("ManpowerID") %>' />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:LinkButton ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-sm btn-success mr-2"
                    CommandName="Update" CommandArgument='<%# Eval("ManpowerID") %>' />
                <asp:LinkButton ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary"
                    CommandName="Cancel" />
            </EditItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>
         <div class="text-center mt-3">
    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-success"
        OnClick="btnSubmit_Click" Height="49px" Width="144px" />
</div>
         <div class="text-center mt-2">
    <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Font-Bold="true" />
</div>

    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
