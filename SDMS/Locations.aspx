<%@ Page Title="" Language="C#" MasterPageFile="~/MstPage.Master" AutoEventWireup="true" CodeBehind="Locations.aspx.cs" Inherits="SDMS.SDMS.Locations" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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

        <!-- Page Title -->
        <h2 class="text-center" style="background-color: #5E936C;  font-weight: 600; font-style: oblique; font-variant: normal; padding:8px; ">Location</h2>

        <!-- Input Form -->
        <div class="row mb-3">
            <div class="col-md-6">
                <label>Location Name</label>
                <asp:TextBox ID="txtLocationName" runat="server" CssClass="form-control" Placeholder="Enter Location Name" />
            </div>
        </div>

       <%-- <div class="row mb-3">
            <div class="col-md-6">
                <label>Maximum Days</label>
                <asp:TextBox ID="txtMaxDays" runat="server" CssClass="form-control" Placeholder="Enter Maximum Days" TextMode="Number" />
            </div>
        </div>--%>

        <!-- Add Button -->
        <div class="row mb-4">
            <div class="col-md-6">
                <asp:Button ID="btnAddLocation" runat="server" CssClass="btn-custom" Text="Add Location" OnClick="btnAddLocation_Click" />
            </div>
        </div>

        <!-- GridView -->
        <%--<asp:GridView ID="GridViewLocations" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False" OnRowCommand="GridViewLocations_RowCommand">
            <Columns>
                <asp:BoundField DataField="Loc_ID" HeaderText="Sr. No" />
                <asp:BoundField DataField="Loc_Name" HeaderText="Location" />
              
                <asp:TemplateField HeaderText="Operation">
                    <ItemTemplate>
                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-info mr-2" CommandName="Edit" CommandArgument='<%# Eval("Loc_ID") %>' />
                        <asp:Button ID="btnRemove" runat="server" Text="Remove" CssClass="btn btn-sm btn-danger" CommandName="Remove" CommandArgument='<%# Eval("Loc_ID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>--%>
         <asp:GridView ID="GridViewLocations" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False"
            DataKeyNames="Loc_ID"
            OnRowEditing="GridViewLocations_RowEditing"
            OnRowUpdating="GridViewLocations_RowUpdating"
            OnRowCancelingEdit="GridViewLocations_RowCancelingEdit"
            OnRowCommand="GridViewLocations_RowCommand">
            <Columns>
                <asp:BoundField DataField="Loc_ID" HeaderText="Sr. No" ReadOnly="true" />

                <asp:TemplateField HeaderText="Location">
                    <ItemTemplate>
                        <%# Eval("Loc_Name") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEditLocation" runat="server" CssClass="form-control" Text='<%# Bind("Loc_Name") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Operation">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-info mr-2"
                            CommandName="Edit" CommandArgument='<%# Eval("Loc_ID") %>' />
                        <asp:LinkButton ID="btnRemove" runat="server" Text="Remove" CssClass="btn btn-sm btn-danger"
                            CommandName="Remove" CommandArgument='<%# Eval("Loc_ID") %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:LinkButton ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-sm btn-success mr-2"
                            CommandName="Update" CommandArgument='<%# Eval("Loc_ID") %>' />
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
