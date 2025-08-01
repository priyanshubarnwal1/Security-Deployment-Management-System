<%@ Page Title="" Language="C#" MasterPageFile="~/MstPage.Master" AutoEventWireup="true" CodeBehind="AgncyPrsn.aspx.cs" Inherits="SDMS.SDMS.AgncyPrsn" %>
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
    <div class="container mt-5 shadow p-4 rounded bg-white">
        <h2 class="text-center mb-4" style="background-color: #5E936C; font-weight: 600; font-style: oblique; padding:8px;">Agency Person</h2>

        <!-- Input Form -->
        <div class="row mb-3">
            <div class="col-md-6">
                <label>Manpower Code</label>
                <asp:TextBox ID="txtManpowerCode" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-6">
                <label>Manpower Name</label>
                <asp:TextBox ID="txtManpowerName" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-6 mt-3">
                <label>Agency</label>
                <asp:TextBox ID="txtAgency" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-6 mt-3">
                <label>Rank</label>
                <asp:TextBox ID="txtRank" runat="server" CssClass="form-control" />
            </div>
        </div>

        <!-- Add Button -->
        <div class="row mb-4">
            <div class="col-md-6">
                <asp:Button ID="btnAddPrsn" runat="server" CssClass="btn-custom" Text="Add Person" OnClick="btnAddPrsn_Click" />
            </div>
        </div>

        <hr />

        <!-- GridView -->
        <asp:GridView ID="GridViewPersons" runat="server" CssClass="table table-bordered mt-3"
            AutoGenerateColumns="False" DataKeyNames="prsn_ID"
            OnRowCommand="GridViewPersons_RowCommand"
            OnRowEditing="GridViewPersons_RowEditing"
            OnRowUpdating="GridViewPersons_RowUpdating"
            OnRowCancelingEdit="GridViewPersons_RowCancelingEdit">

            <Columns>
                <asp:BoundField DataField="prsn_ID" HeaderText="prsn_ID" ReadOnly="True" />

                <asp:TemplateField HeaderText="Manpower Code">
                    <ItemTemplate><%# Eval("ManpowerCode") %></ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditManpowerCode" runat="server" CssClass="form-control" Text='<%# Bind("ManpowerCode") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Manpower Name">
                    <ItemTemplate><%# Eval("ManpowerName") %></ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditManpowerName" runat="server" CssClass="form-control" Text='<%# Bind("ManpowerName") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Agency">
                    <ItemTemplate><%# Eval("Agency") %></ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditAgency" runat="server" CssClass="form-control" Text='<%# Bind("Agency") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Rank">
                    <ItemTemplate><%# Eval("Rank") %></ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditRank" runat="server" CssClass="form-control" Text='<%# Bind("Rank") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Operation">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-info mr-2"
                            CommandName="Edit" CommandArgument='<%# Eval("prsn_ID") %>' />
                        <asp:LinkButton ID="btnRemove" runat="server" Text="Remove" CssClass="btn btn-sm btn-danger"
                            CommandName="Remove" CommandArgument='<%# Eval("prsn_ID") %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:LinkButton ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-sm btn-success mr-2"
                            CommandName="Update" CommandArgument='<%# Eval("prsn_ID") %>' />
                        <asp:LinkButton ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary"
                            CommandName="Cancel" />
                    </EditItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div></asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
