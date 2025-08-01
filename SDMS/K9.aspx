<%@ Page Title="" Language="C#" MasterPageFile="~/MstPage.Master" AutoEventWireup="true" CodeBehind="K9.aspx.cs" Inherits="SDMS.SDMS.K9" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style>
     .report-table {
         width: 100%;
         margin-top: 20px;
     }
 </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
     <h2 class="text-center">K9 Deployement Report</h2>

    <asp:GridView ID="gvK9Report" runat="server" CssClass="table table-bordered report-table"
        AutoGenerateColumns="False" AllowPaging="true" PageSize="10"
        OnPageIndexChanging="gvK9Report_PageIndexChanging" OnSelectedIndexChanged="gvK9Report_SelectedIndexChanged">
        <Columns>
            <asp:BoundField DataField="ManpowerCode" HeaderText="Manpower Code" />
            <asp:BoundField DataField="ManpowerName" HeaderText="Name" />
            <asp:BoundField DataField="Agency" HeaderText="Agency" />
            <asp:BoundField DataField="Rank" HeaderText="Rank" />
            <asp:BoundField DataField="Shift" HeaderText="Shift" />
            <asp:BoundField DataField="Location" HeaderText="Location" />
            <asp:BoundField DataField="ShiftDate" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" />
        </Columns>
    </asp:GridView>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
