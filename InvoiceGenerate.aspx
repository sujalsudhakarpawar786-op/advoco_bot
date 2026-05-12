<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InvoiceGenerate.aspx.cs" Inherits="ADVOCABOT.InvoiceGenerate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Generate Invoice from Activities</h1>
        <asp:HyperLink ID="lnkBack" runat="server" CssClass="btn btn-outline">Back to Case</asp:HyperLink>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="error-message" Visible="false" style="display:block;margin-bottom:16px;" />

    <!-- Case & Lawyer Info -->
    <div class="card" style="margin-bottom:16px;">
        <div class="overview-grid">
            <div class="overview-item">
                <div class="overview-label">Case</div>
                <div class="overview-value"><asp:Label ID="lblCaseTitle" runat="server" /></div>
            </div>
            <div class="overview-item">
                <div class="overview-label">Lawyer</div>
                <div class="overview-value"><asp:Label ID="lblLawyerName" runat="server" /></div>
            </div>
            <div class="overview-item">
                <div class="overview-label">Billing Mode</div>
                <div class="overview-value"><asp:Label ID="lblBillingMode" runat="server" /></div>
            </div>
            <asp:Panel ID="pnlRateLabel" runat="server">
                <div class="overview-item">
                    <div class="overview-label">Hourly Rate</div>
                    <div class="overview-value" style="font-weight:700;color:#2563EB;">&#8377;<asp:Label ID="lblHourlyRate" runat="server" Text="0.00" /></div>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlLumpSumLabel" runat="server" Visible="false">
                <div class="overview-item">
                    <div class="overview-label">Fixed Amount</div>
                    <div class="overview-value" style="font-weight:700;color:#2563EB;">&#8377;<asp:Label ID="lblFixedAmount" runat="server" Text="0.00" /></div>
                </div>
            </asp:Panel>
        </div>
    </div>

    <!-- Unbilled Activities -->
    <div class="card" style="margin-bottom:16px;">
        <h3 class="section-title">Unbilled Activities</h3>
        <asp:Repeater ID="rptActivities" runat="server">
            <HeaderTemplate>
                <table class="data-table">
                    <thead>
                        <tr>
                            <th style="width:40px;"><input type="checkbox" id="checkAll" onclick="toggleAll(this)" /></th>
                            <th>Type</th>
                            <th>Description</th>
                            <th>Date</th>
                            <th>Hours</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <asp:CheckBox ID="chkSelect" runat="server" Checked="true" />
                        <asp:HiddenField ID="hdnActivityId" runat="server" Value='<%# Eval("ActivityID") %>' />
                        <asp:HiddenField ID="hdnHours" runat="server" Value='<%# Eval("DurationHours") %>' />
                    </td>
                    <td><%# Eval("ActivityType") %></td>
                    <td><%# Eval("Description") %></td>
                    <td><%# Eval("ActivityDate", "{0:MMM dd, yyyy}") %></td>
                    <td><%# Eval("DurationHours", "{0:N2}") %></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <asp:Label ID="lblNoActivities" runat="server" Text="No unbilled activities found for this case." CssClass="text-muted" Visible="false" />
    </div>

    <!-- Invoice Summary -->
    <asp:Panel ID="pnlSummary" runat="server">
        <div class="card" style="max-width:400px;">
            <h3 class="section-title">Invoice Summary</h3>
            <div style="border-top:1px solid #E2E8F0;padding-top:12px;">
                <div style="display:flex;justify-content:space-between;margin-bottom:8px;">
                    <span class="text-muted">Total Hours:</span>
                    <strong><asp:Label ID="lblTotalHours" runat="server" Text="0.00" /></strong>
                </div>
                <div style="display:flex;justify-content:space-between;margin-bottom:8px;">
                    <span class="text-muted">Hourly Rate:</span>
                    <span>&#8377;<asp:Label ID="lblRateDisplay" runat="server" Text="0.00" /></span>
                </div>
                <div style="display:flex;justify-content:space-between;margin-bottom:8px;">
                    <span class="text-muted">Subtotal:</span>
                    <span>&#8377;<asp:Label ID="lblSubtotal" runat="server" Text="0.00" /></span>
                </div>
                <div style="display:flex;justify-content:space-between;margin-bottom:8px;">
                    <span class="text-muted">Tax (10%):</span>
                    <span>&#8377;<asp:Label ID="lblTax" runat="server" Text="0.00" /></span>
                </div>
                <div style="display:flex;justify-content:space-between;padding-top:8px;border-top:1px solid #E2E8F0;">
                    <strong>Total:</strong>
                    <strong style="font-size:18px;color:#2563EB;">&#8377;<asp:Label ID="lblTotal" runat="server" Text="0.00" /></strong>
                </div>
            </div>
            <div style="margin-top:16px;">
                <asp:Button ID="btnGenerate" runat="server" Text="Generate Invoice" CssClass="btn btn-primary" OnClick="btnGenerate_Click" />
            </div>
        </div>
    </asp:Panel>

    <!-- Lump Sum Invoice Summary -->
    <asp:Panel ID="pnlSummaryLumpSum" runat="server" Visible="false">
        <div class="card" style="max-width:400px;">
            <h3 class="section-title">Invoice Summary (Lump Sum)</h3>
            <div style="border-top:1px solid #E2E8F0;padding-top:12px;">
                <div style="display:flex;justify-content:space-between;margin-bottom:8px;">
                    <span class="text-muted">Total Hours (reference):</span>
                    <strong><asp:Label ID="lblLumpSumTotalHours" runat="server" Text="0.00" /></strong>
                </div>
                <div style="display:flex;justify-content:space-between;margin-bottom:8px;">
                    <span class="text-muted">Fixed Amount:</span>
                    <span>&#8377;<asp:Label ID="lblLumpSumFixedAmount" runat="server" Text="0.00" /></span>
                </div>
                <div style="display:flex;justify-content:space-between;margin-bottom:8px;">
                    <span class="text-muted">Tax (10%):</span>
                    <span>&#8377;<asp:Label ID="lblLumpSumTax" runat="server" Text="0.00" /></span>
                </div>
                <div style="display:flex;justify-content:space-between;padding-top:8px;border-top:1px solid #E2E8F0;">
                    <strong>Total:</strong>
                    <strong style="font-size:18px;color:#2563EB;">&#8377;<asp:Label ID="lblLumpSumTotal" runat="server" Text="0.00" /></strong>
                </div>
            </div>
            <div style="margin-top:16px;">
                <asp:Button ID="btnGenerateLumpSum" runat="server" Text="Generate Invoice" CssClass="btn btn-primary" OnClick="btnGenerate_Click" />
            </div>
        </div>
    </asp:Panel>

    <script type="text/javascript">
        function toggleAll(source) {
            var checkboxes = document.querySelectorAll('input[type="checkbox"][id*="chkSelect"]');
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }
    </script>
</asp:Content>
