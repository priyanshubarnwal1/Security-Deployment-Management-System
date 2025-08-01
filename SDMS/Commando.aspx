<%@ Page Title="" Language="C#" MasterPageFile="~/MstPage.Master" AutoEventWireup="true" CodeBehind="Commando.aspx.cs" Inherits="SDMS.SDMS.Commando" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .report-table {
            width: 100%;
            margin-top: 20px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <h2 class="text-center">Commando Deployment Report</h2>

    <asp:GridView ID="gvCommandoReport" runat="server" CssClass="table table-bordered report-table"
        AutoGenerateColumns="False" AllowPaging="true" PageSize="10"
        OnPageIndexChanging="gvCommandoReport_PageIndexChanging" OnSelectedIndexChanged="gvCommandoReport_SelectedIndexChanged">
        <Columns>
            <asp:TemplateField HeaderText="Select">
                <ItemTemplate>
                    <asp:CheckBox ID="chkSelect" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="ManpowerCode" HeaderText="Manpower Code" />
            <asp:BoundField DataField="ManpowerName" HeaderText="Manpower Name" />
            <asp:BoundField DataField="Agency" HeaderText="Agency" />
            <asp:BoundField DataField="Rank" HeaderText="Rank" />
            <asp:BoundField DataField="Location" HeaderText="Location" />
            <asp:BoundField DataField="Shift" HeaderText="Shift" />
            <asp:BoundField DataField="ShiftDate" HeaderText="Shift Date" DataFormatString="{0:dd-MM-yyyy}" />
        </Columns>
    </asp:GridView>

    <asp:Button ID="btnSubmitReport" runat="server" Text="Submit" 
        CssClass="btn btn-primary mt-3" OnClick="btnSubmitReport_Click" />
    <br />
    <asp:Label ID="lblMessage" runat="server" ForeColor="Green" />

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
