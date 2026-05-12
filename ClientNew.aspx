<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ClientNew.aspx.cs" Inherits="ADVOCABOT.ClientNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title"><asp:Label ID="lblPageTitle" runat="server" Text="Add New Client" /></h1>
    </div>

    <div class="card" style="max-width:600px;">
        <asp:Label ID="lblError" runat="server" CssClass="error-message" Visible="false" />

        <div class="form-group">
            <label class="form-label">Full Name</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter client name" />
        </div>

        <div class="form-row">
            <div class="form-group">
                <label class="form-label">Email Address</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="client@example.com" />
            </div>
            <div class="form-group">
                <label class="form-label">Phone Number</label>
                <asp:TextBox ID="txtContact" runat="server" CssClass="form-control" placeholder="(555) 123-4567" />
            </div>
        </div>

        <div class="form-group">
            <label class="form-label">Address</label>
            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter address" />
        </div>

        <div class="form-group">
            <label class="form-label">Status</label>
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                <asp:ListItem Value="Active">Active</asp:ListItem>
                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                <asp:ListItem Value="Closed">Closed</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div style="display:flex;gap:12px;margin-top:24px;">
            <asp:Button ID="btnSave" runat="server" Text="Save Client" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <a href="Clients.aspx" class="btn btn-outline">Cancel</a>
        </div>
    </div>
</asp:Content>
