<%@ Page Title="" Language="C#" MasterPageFile="~/MstPage.Master" AutoEventWireup="true" CodeBehind="AddAgncy.aspx.cs" Inherits="SDMS.SDMS.AddAgncy" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <link href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        .btn-custom {
            background-color: #61d6d8;
            color: white;
            border: none;
            padding: 8px 20px;
            font-size: 16px;
            border-radius: 4px;
            cursor: pointer;
            transition: background-color 0.3s ease;
        }

        .btn-custom:hover {
            background-color: #4ac8ca;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
       <div class="container mt-5 shadow p-4 rounded bg-white" style="color: #000000">

        <!-- Center Heading -->
        <h2 class="text-center mb-4"style="background-color: #5E936C;  font-weight: 600; font-style: oblique; font-variant: normal; padding:8px; ">New Agencies</h2>

        <!-- Form Section -->
        <div class="row mb-3">
            <div class="col-md-6">
                <label>Agencies Name</label>
                <asp:TextBox ID="txtAgenciesName" runat="server" CssClass="form-control" Placeholder="Enter Agency Name" />
            </div>
        </div>

        <!-- Button -->
        <div class="row mb-4">
            <div class="col-md-6">
                <asp:Button ID="btnAdd_Agency" runat="server" CssClass="btn-custom" Text="Add Agency" OnClick="btnAdd_Agency_Click" CausesValidation="False" />
            </div>
        </div>

        <hr />

        <!-- GridView -->
       <%-- <asp:GridView ID="GridViewAgencies" runat="server" CssClass="table table-bordered mt-3" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="AgencyID" HeaderText="Sr. No" />
                <asp:BoundField DataField="AgencyName" HeaderText="Agency" />
                <asp:TemplateField HeaderText="Operation">
                    <ItemTemplate>
                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-info mr-2" CommandName="Edit" CommandArgument='<%# Eval("AgencyID") %>' />
                        <asp:Button ID="btnRemove" runat="server" Text="Remove" CssClass="btn btn-sm btn-danger" CommandName="Remove" CommandArgument='<%# Eval("AgencyID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>--%>
            <asp:GridView ID="GridViewAgencies" runat="server" CssClass="table table-bordered mt-3"
            AutoGenerateColumns="False" DataKeyNames="AgencyID"
            OnRowEditing="GridViewAgencies_RowEditing"
            OnRowCancelingEdit="GridViewAgencies_RowCancelingEdit"
            OnRowUpdating="GridViewAgencies_RowUpdating"
            OnRowCommand="GridViewAgencies_RowCommand">

            <Columns>
                <asp:BoundField DataField="AgencyID" HeaderText="Sr. No" ReadOnly="True" />

                <asp:TemplateField HeaderText="Agency Name">
                    <ItemTemplate>
                        <%# Eval("AgencyName") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditAgencyName" runat="server" Text='<%# Bind("AgencyName") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Operations">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-info mr-2"
                            CommandName="Edit" CommandArgument='<%# Eval("AgencyID") %>' />
                        <asp:LinkButton ID="btnRemove" runat="server" Text="Remove" CssClass="btn btn-sm btn-danger"
                            CommandName="Remove" CommandArgument='<%# Eval("AgencyID") %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:LinkButton ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-sm btn-success mr-2"
                            CommandName="Update" CommandArgument='<%# Eval("AgencyID") %>' />
                        <asp:LinkButton ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary"
                            CommandName="Cancel" />
                    </EditItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
