<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Clients.aspx.cs" Inherits="ADVOCABOT.Clients" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Clients</h1>
        <a href="ClientNew.aspx" id="lnkNewClient" runat="server" class="btn btn-primary">New Client</a>
    </div>

    <div class="card">
        <div style="margin-bottom:16px;">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search clients" style="max-width:400px;" />
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-outline" style="margin-left:8px;" OnClick="btnSearch_Click" />
        </div>

        <asp:Repeater ID="rptClients" runat="server" OnItemCommand="rptClients_ItemCommand">
            <HeaderTemplate>
                <table class="data-table">
                    <thead>
                        <tr>
                            <th>Name</th>
                            <th>Email</th>
                            <th>Phone</th>
                            <th>Case Type</th>
                            <th>Status</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><strong><%# Eval("Name") %></strong></td>
                    <td><%# Eval("Email") %></td>
                    <td><%# Eval("Contact") %></td>
                    <td>
                        <%# Eval("CaseType") != DBNull.Value ? "<span class='badge badge-" + GetCaseTypeBadgeClass(Eval("CaseType").ToString()) + "'>" + Eval("CaseType") + "</span>" : "" %>
                    </td>
                    <td>
                        <span class='badge badge-<%# Eval("Status").ToString().ToLower() %>'><%# Eval("Status") %></span>
                    </td>
                    <td>
                        <a href='ClientNew.aspx?id=<%# Eval("ClientID") %>' class="btn btn-outline" style="padding:4px 12px;font-size:12px;">Edit</a>
                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" CommandArgument='<%# Eval("ClientID") %>'
                            CssClass="btn btn-danger" style="padding:4px 12px;font-size:12px;"
                            OnClientClick="return confirmDelete('client');">Delete</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <asp:Label ID="lblNoClients" runat="server" Text="No clients found." CssClass="text-muted" Visible="false" />
    </div>
</asp:Content>
