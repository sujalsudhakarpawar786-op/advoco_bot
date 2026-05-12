<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InvoiceDetails.aspx.cs" Inherits="ADVOCABOT.InvoiceDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Invoice Details</h1>
        <a href="Billing.aspx" class="btn btn-outline">Back to Billing</a>
    </div>

    <div class="card" style="max-width:700px;">
        <div class="overview-grid">
            <div class="overview-item">
                <div class="overview-label">Invoice Number</div>
                <div class="overview-value"><asp:Label ID="lblInvoiceNumber" runat="server" /></div>
            </div>
            <div class="overview-item">
                <div class="overview-label">Client</div>
                <div class="overview-value"><asp:Label ID="lblClient" runat="server" /></div>
            </div>
            <div class="overview-item">
                <div class="overview-label">Status</div>
                <div class="overview-value"><asp:Label ID="lblStatus" runat="server" /></div>
            </div>
            <div class="overview-item">
                <div class="overview-label">Case</div>
                <div class="overview-value"><asp:Label ID="lblCase" runat="server" /></div>
            </div>
            <div class="overview-item">
                <div class="overview-label">Issue Date</div>
                <div class="overview-value"><asp:Label ID="lblIssueDate" runat="server" /></div>
            </div>
            <div class="overview-item">
                <div class="overview-label">Due Date</div>
                <div class="overview-value"><asp:Label ID="lblDueDate" runat="server" /></div>
            </div>
        </div>

        <div style="border-top:1px solid #E2E8F0;margin-top:16px;padding-top:16px;">
            <div class="overview-grid">
                <div class="overview-item">
                    <div class="overview-label">Fee Type</div>
                    <div class="overview-value"><asp:Label ID="lblFeeType" runat="server" /></div>
                </div>
                <div class="overview-item">
                    <div class="overview-label">Description</div>
                    <div class="overview-value"><asp:Label ID="lblDescription" runat="server" /></div>
                </div>
                <div class="overview-item">
                    <div class="overview-label">Total Amount</div>
                    <div class="overview-value" style="font-size:20px;font-weight:700;color:#2563EB;"><asp:Label ID="lblTotal" runat="server" /></div>
                </div>
                <div class="overview-item">
                    <div class="overview-label">Generated From</div>
                    <div class="overview-value"><asp:Label ID="lblGeneratedFrom" runat="server" /></div>
                </div>
            </div>
        </div>
    </div>

    <!-- Linked Activities (for auto-generated invoices) -->
    <asp:Panel ID="pnlLinkedActivities" runat="server" Visible="false">
        <div class="card" style="max-width:700px;margin-top:24px;">
            <h3 class="section-title">Linked Activities</h3>
            <asp:Repeater ID="rptLinkedActivities" runat="server">
                <HeaderTemplate>
                    <table class="data-table">
                        <thead><tr><th>Type</th><th>Description</th><th>Date</th><th>Hours</th></tr></thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("ActivityType") %></td>
                        <td><%# Eval("Description") %></td>
                        <td><%# Eval("ActivityDate", "{0:MMM dd, yyyy}") %></td>
                        <td><%# Eval("DurationHours", "{0:N2}") %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></tbody></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </asp:Panel>

    <!-- Payment History -->
    <div class="card" style="max-width:700px;margin-top:24px;">
        <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px;">
            <h3 class="section-title" style="margin-bottom:0;">Payment History</h3>
            <asp:Button ID="btnShowPayment" runat="server" Text="Record Payment" CssClass="btn btn-primary" OnClick="btnShowPayment_Click" />
        </div>

        <!-- Record Payment Form -->
        <asp:Panel ID="pnlRecordPayment" runat="server" Visible="false" CssClass="card" style="background:#F8FAFC;margin-bottom:16px;">
            <div class="form-row">
                <div class="form-group">
                    <label class="form-label">Amount</label>
                    <asp:TextBox ID="txtPayAmount" runat="server" CssClass="form-control" placeholder="0.00" />
                </div>
                <div class="form-group">
                    <label class="form-label">Date</label>
                    <asp:TextBox ID="txtPayDate" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
            </div>
            <div class="form-group">
                <label class="form-label">Reference</label>
                <asp:TextBox ID="txtPayReference" runat="server" CssClass="form-control" placeholder="Payment reference" />
            </div>
            <div style="display:flex;gap:8px;">
                <asp:Button ID="btnSavePayment" runat="server" Text="Save Payment" CssClass="btn btn-primary" OnClick="btnSavePayment_Click" />
                <asp:Button ID="btnCancelPayment" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelPayment_Click" />
            </div>
        </asp:Panel>

        <asp:Repeater ID="rptPayments" runat="server">
            <HeaderTemplate>
                <table class="data-table">
                    <thead><tr><th>Amount</th><th>Date</th><th>Reference</th></tr></thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>&#8377;<%# Eval("AmountPaid", "{0:N2}") %></td>
                    <td><%# Eval("PaidOn", "{0:MMM dd, yyyy}") %></td>
                    <td><%# Eval("Reference") %></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
        <asp:Label ID="lblNoPayments" runat="server" Text="No payments recorded yet." CssClass="text-muted" Visible="false" />

        <div style="text-align:right;margin-top:16px;padding-top:16px;border-top:1px solid #E2E8F0;">
            <span class="text-muted">Total Paid:</span>
            <span style="margin-left:12px;font-weight:700;font-size:18px;color:#22C55E;"><asp:Label ID="lblTotalPaid" runat="server" Text="&#8377;0.00" /></span>
            <br />
            <span class="text-muted">Balance Due:</span>
            <span style="margin-left:12px;font-weight:700;font-size:18px;color:#EF4444;"><asp:Label ID="lblBalance" runat="server" Text="&#8377;0.00" /></span>
        </div>
    </div>
</asp:Content>
