<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InvoiceNew.aspx.cs" Inherits="ADVOCABOT.InvoiceNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">New Invoice</h1>
    </div>
    <div class="card" style="max-width:700px;">
        <asp:Label ID="lblError" runat="server" CssClass="error-message" Visible="false" />

        <div class="form-row">
            <div class="form-group">
                <label class="form-label">Client</label>
                <asp:DropDownList ID="ddlClient" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label class="form-label">Invoice Number</label>
                <asp:TextBox ID="txtInvoiceNumber" runat="server" CssClass="form-control" ReadOnly="true" />
            </div>
        </div>

        <div class="form-row">
            <div class="form-group">
                <label class="form-label">Issue Date</label>
                <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="form-group">
                <label class="form-label">Due Date</label>
                <asp:TextBox ID="txtDueDate" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
        </div>

        <div class="form-group">
            <label class="form-label">Case</label>
            <asp:DropDownList ID="ddlCase" runat="server" CssClass="form-control" />
        </div>

        <h3 class="section-title" style="margin-top:24px;">Billing Method</h3>
        <div style="display:flex;gap:8px;margin-bottom:16px;">
            <asp:Button ID="btnHourly" runat="server" Text="Hourly Rate" CssClass="btn btn-primary" OnClick="btnHourly_Click" />
            <asp:Button ID="btnFixed" runat="server" Text="Fixed Rate" CssClass="btn btn-outline" OnClick="btnFixed_Click" />
        </div>
        <asp:HiddenField ID="hdnFeeType" runat="server" Value="Hourly" />

        <!-- Hourly Fields -->
        <asp:Panel ID="pnlHourly" runat="server">
            <div class="form-row">
                <div class="form-group">
                    <label class="form-label">Hourly Rate</label>
                    <asp:TextBox ID="txtRate" runat="server" CssClass="form-control" placeholder="&#8377; 150.00" onkeyup="calculateInvoiceTotal()" />
                </div>
                <div class="form-group">
                    <label class="form-label">Hours Worked</label>
                    <asp:TextBox ID="txtHours" runat="server" CssClass="form-control" placeholder="10" onkeyup="calculateInvoiceTotal()" />
                </div>
            </div>
        </asp:Panel>

        <!-- Fixed Fields -->
        <asp:Panel ID="pnlFixed" runat="server" Visible="false">
            <div class="form-group">
                <label class="form-label">Fixed Amount</label>
                <asp:TextBox ID="txtFixedAmount" runat="server" CssClass="form-control" placeholder="&#8377; 1500.00" onkeyup="calculateInvoiceTotal()" />
            </div>
        </asp:Panel>

        <div class="form-group">
            <label class="form-label">Description</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="e.g. Legal consultation for case #12345" />
        </div>

        <!-- Invoice Summary -->
        <div class="invoice-summary" style="text-align:right;margin-top:24px;padding-top:16px;border-top:1px solid #E2E8F0;">
            <div style="margin-bottom:8px;">
                <span class="text-muted">Subtotal</span>
                <span style="margin-left:24px;font-weight:600;font-size:18px;"><asp:Label ID="lblSubtotal" runat="server" Text="&#8377;0.00" /></span>
            </div>
            <div style="margin-bottom:8px;">
                <span class="text-muted">Taxes (10%)</span>
                <span style="margin-left:24px;font-size:16px;"><asp:Label ID="lblTax" runat="server" Text="&#8377;0.00" /></span>
            </div>
            <div>
                <span style="font-weight:600;">Total</span>
                <span style="margin-left:24px;font-weight:700;font-size:24px;color:#2563EB;"><asp:Label ID="lblTotal" runat="server" Text="&#8377;0.00" /></span>
            </div>
        </div>

        <div style="display:flex;gap:12px;justify-content:flex-end;margin-top:24px;">
            <a href="Billing.aspx" class="btn btn-outline">Cancel</a>
            <asp:Button ID="btnCreate" runat="server" Text="Create Invoice" CssClass="btn btn-primary" OnClick="btnCreate_Click" />
        </div>
    </div>
</asp:Content>
