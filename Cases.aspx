<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cases.aspx.cs" Inherits="ADVOCABOT.Cases" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Cases</h1>
        <a href="CaseNew.aspx" id="lnkNewCase" runat="server" class="btn btn-primary">New Case</a>
    </div>

    <div class="card">
        <div style="display:flex;gap:12px;margin-bottom:16px;">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search cases..." style="max-width:300px;" />
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-control" style="max-width:180px;" AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                <asp:ListItem Value="">All Statuses</asp:ListItem>
                <asp:ListItem Value="Open">Open</asp:ListItem>
                <asp:ListItem Value="In Progress">In Progress</asp:ListItem>
                <asp:ListItem Value="Closed">Closed</asp:ListItem>
                <asp:ListItem Value="On Hold">On Hold</asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-outline" OnClick="btnSearch_Click" />
        </div>

        <asp:Repeater ID="rptCases" runat="server">
            <HeaderTemplate>
                <table class="data-table">
                    <thead>
                        <tr>
                            <th>Title</th>
                            <th>Client</th>
                            <th>Case Type</th>
                            <th>Court</th>
                            <th>Status</th>
                            <th>Start Date</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><a href='CaseDetails.aspx?id=<%# Eval("CaseID") %>' style="color:#2563EB;font-weight:500;"><%# Eval("Title") %></a></td>
                    <td><%# Eval("ClientName") %></td>
                    <td><%# Eval("CaseType") %></td>
                    <td><%# Eval("Court") %></td>
                    <td><span class='badge badge-<%# Eval("Status").ToString().ToLower().Replace(" ", "-") %>'><%# Eval("Status") %></span></td>
                    <td><%# Eval("StartDate", "{0:yyyy-MM-dd}") %></td>
                    <td>
                        <a href='CaseNew.aspx?id=<%# Eval("CaseID") %>' class="btn btn-outline" style="padding:4px 12px;font-size:12px;">Edit</a>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <asp:Label ID="lblNoCases" runat="server" Text="No cases found." CssClass="text-muted" Visible="false" />
    </div>
</asp:Content>
