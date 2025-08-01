<%@ Page Title="" Language="C#" MasterPageFile="~/MstPage.Master" AutoEventWireup="true" CodeBehind="Approval_Form.aspx.cs" Inherits="SDMS.SDMS.Approval_Form" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
      <h2 class="text-center">Approval Requests</h2>

  <asp:GridView ID="gvApprovals" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
      OnRowCommand="gvApprovals_RowCommand">
      <Columns>
          <asp:BoundField DataField="ManpowerCode" HeaderText="Manpower Code" />
          <asp:BoundField DataField="ManpowerName" HeaderText="Name" />
          <asp:BoundField DataField="Agency" HeaderText="Agency" />
          <asp:BoundField DataField="Rank" HeaderText="Rank" />
          <asp:BoundField DataField="Location" HeaderText="Location" />
          <asp:BoundField DataField="Shift" HeaderText="Shift" />
          <asp:BoundField DataField="ShiftDate" HeaderText="Shift Date" DataFormatString="{0:dd-MM-yyyy}" />
          <asp:TemplateField HeaderText="Actions">
              <ItemTemplate>
                  <asp:Button runat="server" Text="Approve" CommandName="Approve" CommandArgument='<%# Eval("ApprovalID") %>' CssClass="btn btn-success btn-sm" />
                  <asp:Button runat="server" Text="Reject" CommandName="Reject" CommandArgument='<%# Eval("ApprovalID") %>' CssClass="btn btn-danger btn-sm" />
                  <asp:Button runat="server" Text="Confirm" CommandName="Confirm" CommandArgument='<%# Eval("ApprovalID") %>' CssClass="btn btn-primary btn-sm" />
              </ItemTemplate>
          </asp:TemplateField>
      </Columns>
  </asp:GridView>

  <asp:Label ID="lblApprovalStatus" runat="server" ForeColor="Green" />

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  
    
</asp:Content>
