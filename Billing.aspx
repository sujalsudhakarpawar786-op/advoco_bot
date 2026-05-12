<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Billing.aspx.cs" Inherits="ADVOCABOT.Billing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Billing</h1>
        <a href="InvoiceNew.aspx" id="lnkNewInvoice" runat="server" class="btn btn-primary">New Invoice</a>
    </div>
    <div class="card">
        <div style="margin-bottom:16px;">
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-control" style="max-width:200px;display:inline-block;" AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                <asp:ListItem Value="">All Statuses</asp:ListItem>
                <asp:ListItem Value="Unpaid">Unpaid</asp:ListItem>
                <asp:ListItem Value="Paid">Paid</asp:ListItem>
                <asp:ListItem Value="Partially Paid">Partially Paid</asp:ListItem>
            </asp:DropDownList>
        </div>
        <asp:Repeater ID="rptInvoices" runat="server">
            <HeaderTemplate>
                <table class="data-table">
                    <thead><tr><th>Invoice #</th><th>Client</th><th>Case</th><th>Amount</th><th>Status</th><th>Issued</th><th>Actions</th></tr></thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><a href='InvoiceDetails.aspx?id=<%# Eval("InvoiceID") %>' style="color:#2563EB;font-weight:500;"><%# Eval("InvoiceNumber") %></a></td>
                    <td><%# Eval("ClientName") %></td>
                    <td><%# Eval("CaseTitle") %></td>
                    <td>&#8377;<%# Eval("TotalAmount", "{0:N2}") %></td>
                    <td><span class='badge badge-<%# Eval("Status").ToString().ToLower().Replace(" ", "-") %>'><%# Eval("Status") %></span></td>
                    <td><%# Eval("IssuedOn", "{0:MMM dd, yyyy}") %></td>
                    <td><a href='InvoiceDetails.aspx?id=<%# Eval("InvoiceID") %>' class="btn btn-outline" style="padding:4px 12px;font-size:12px;">View</a></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
        <asp:Label ID="lblNoInvoices" runat="server" Text="No invoices found." CssClass="text-muted" Visible="false" />
    </div>
</asp:Content>
