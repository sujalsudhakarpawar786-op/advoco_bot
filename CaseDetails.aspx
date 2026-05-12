<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CaseDetails.aspx.cs" Inherits="ADVOCABOT.CaseDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Case Details</h1>
        <span class="text-muted">Case ID: <asp:Label ID="lblCaseId" runat="server" /></span>
    </div>

    <!-- Tabs -->
    <div class="tabs">
        <asp:LinkButton ID="tabOverview" runat="server" CssClass="tab-link active" OnClick="tabOverview_Click">Overview</asp:LinkButton>
        <asp:LinkButton ID="tabTasks" runat="server" CssClass="tab-link" OnClick="tabTasks_Click">Tasks &amp; Hearings</asp:LinkButton>
        <asp:LinkButton ID="tabDocuments" runat="server" CssClass="tab-link" OnClick="tabDocuments_Click">Documents</asp:LinkButton>
        <asp:LinkButton ID="tabInvoices" runat="server" CssClass="tab-link" OnClick="tabInvoices_Click">Invoices</asp:LinkButton>
        <asp:LinkButton ID="tabActivities" runat="server" CssClass="tab-link" OnClick="tabActivities_Click">Activities</asp:LinkButton>
        <asp:LinkButton ID="tabNotes" runat="server" CssClass="tab-link" OnClick="tabNotes_Click">Notes</asp:LinkButton>
    </div>

    <asp:MultiView ID="mvTabs" runat="server" ActiveViewIndex="0">

        <!-- Tab 0: Overview -->
        <asp:View ID="viewOverview" runat="server">
            <div class="card">
                <h3 class="section-title">Overview</h3>
                <div class="overview-grid">
                    <div class="overview-item">
                        <div class="overview-label">Case Name</div>
                        <div class="overview-value"><asp:Label ID="lblCaseName" runat="server" /></div>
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
                        <div class="overview-label">Date Opened</div>
                        <div class="overview-value"><asp:Label ID="lblDateOpened" runat="server" /></div>
                    </div>
                    <div class="overview-item">
                        <div class="overview-label">Case Type</div>
                        <div class="overview-value"><asp:Label ID="lblCaseType" runat="server" /></div>
                    </div>
                    <div class="overview-item">
                        <div class="overview-label">Court</div>
                        <div class="overview-value"><asp:Label ID="lblCourt" runat="server" /></div>
                    </div>
                    <div class="overview-item">
                        <div class="overview-label">Assigned Lawyer</div>
                        <div class="overview-value"><asp:Label ID="lblAssignedLawyer" runat="server" /></div>
                    </div>
                </div>

                <!-- Case Result (Admin/Lawyer only) -->
                <asp:Panel ID="pnlCaseResult" runat="server" Visible="false" style="margin-top:16px;padding-top:16px;border-top:1px solid #E2E8F0;">
                    <div style="display:flex;gap:12px;align-items:center;">
                        <label class="form-label" style="margin-bottom:0;">Case Result:</label>
                        <asp:DropDownList ID="ddlCaseResult" runat="server" CssClass="form-control" style="width:auto;min-width:160px;">
                            <asp:ListItem Value="">-- Not Set --</asp:ListItem>
                            <asp:ListItem Value="Won">Won</asp:ListItem>
                            <asp:ListItem Value="Lost">Lost</asp:ListItem>
                            <asp:ListItem Value="Settled">Settled</asp:ListItem>
                            <asp:ListItem Value="Dismissed">Dismissed</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnSaveResult" runat="server" Text="Save Result" CssClass="btn btn-outline" OnClick="btnSaveResult_Click" style="padding:6px 16px;" />
                    </div>
                    <asp:Label ID="lblResultMsg" runat="server" CssClass="text-muted" Visible="false" style="display:block;margin-top:8px;color:#22C55E;" />
                </asp:Panel>

                <!-- Reassign Panel (Admin only) -->
                <asp:Panel ID="pnlReassign" runat="server" Visible="false" style="margin-top:16px;padding-top:16px;border-top:1px solid #E2E8F0;">
                    <div style="display:flex;gap:12px;align-items:center;">
                        <label class="form-label" style="margin-bottom:0;">Reassign to:</label>
                        <asp:DropDownList ID="ddlReassign" runat="server" CssClass="form-control" style="width:auto;min-width:200px;" />
                        <asp:Button ID="btnReassign" runat="server" Text="Reassign" CssClass="btn btn-outline" OnClick="btnReassign_Click" style="padding:6px 16px;" />
                    </div>
                    <asp:Label ID="lblReassignMsg" runat="server" CssClass="text-muted" Visible="false" style="display:block;margin-top:8px;color:#22C55E;" />
                </asp:Panel>
            </div>
        </asp:View>

        <!-- Tab 1: Tasks & Hearings -->
        <asp:View ID="viewTasks" runat="server">
            <div class="card">
                <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px;">
                    <h3 class="section-title" style="margin-bottom:0;">Tasks &amp; Hearings</h3>
                    <asp:Button ID="btnShowAddTask" runat="server" Text="Add Task/Hearing" CssClass="btn btn-primary" OnClick="btnShowAddTask_Click" />
                </div>

                <!-- Add Task Form (hidden by default) -->
                <asp:Panel ID="pnlAddTask" runat="server" Visible="false" CssClass="card" style="background:#F8FAFC;margin-bottom:16px;">
                    <div class="form-row">
                        <div class="form-group">
                            <label class="form-label">Title</label>
                            <asp:TextBox ID="txtTaskTitle" runat="server" CssClass="form-control" placeholder="Task title" />
                        </div>
                        <div class="form-group">
                            <label class="form-label">Type</label>
                            <asp:DropDownList ID="ddlTaskType" runat="server" CssClass="form-control">
                                <asp:ListItem Value="Task">Task</asp:ListItem>
                                <asp:ListItem Value="Hearing">Hearing</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="form-row">
                        <div class="form-group">
                            <label class="form-label">Due Date</label>
                            <asp:TextBox ID="txtTaskDueDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="form-group">
                            <label class="form-label">Status</label>
                            <asp:DropDownList ID="ddlTaskStatus" runat="server" CssClass="form-control">
                                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                <asp:ListItem Value="In Progress">In Progress</asp:ListItem>
                                <asp:ListItem Value="Scheduled">Scheduled</asp:ListItem>
                                <asp:ListItem Value="Completed">Completed</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="form-label">Notes</label>
                        <asp:TextBox ID="txtTaskNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                    </div>
                    <div style="display:flex;gap:8px;">
                        <asp:Button ID="btnSaveTask" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveTask_Click" />
                        <asp:Button ID="btnCancelTask" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelTask_Click" />
                    </div>
                </asp:Panel>

                <!-- Tasks List -->
                <asp:Repeater ID="rptTasks" runat="server" OnItemCommand="rptTasks_ItemCommand">
                    <HeaderTemplate>
                        <table class="data-table">
                            <thead>
                                <tr>
                                    <th>Task/Hearing</th>
                                    <th>Due Date</th>
                                    <th>Status</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("Title") %></td>
                            <td><%# Eval("DueDate", "{0:yyyy-MM-dd}") %></td>
                            <td><span class='badge badge-<%# Eval("Status").ToString().ToLower().Replace(" ", "-") %>'><%# Eval("Status") %></span></td>
                            <td>
                                <asp:LinkButton ID="btnDeleteTask" runat="server" CommandName="Delete" CommandArgument='<%# Eval("TaskID") %>'
                                    CssClass="btn btn-danger" style="padding:4px 12px;font-size:12px;"
                                    OnClientClick="return confirmDelete('task');">Delete</asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                            </tbody>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoTasks" runat="server" Text="No tasks or hearings yet." CssClass="text-muted" Visible="false" />
            </div>
        </asp:View>

        <!-- Tab 2: Documents -->
        <asp:View ID="viewDocuments" runat="server">
            <div class="card">
                <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px;">
                    <h3 class="section-title" style="margin-bottom:0;">Documents</h3>
                    <a href='<%# "DocumentGenerate.aspx?caseId=" + Request.QueryString["id"] %>' class="btn btn-primary">Generate Document</a>
                </div>
                <asp:Repeater ID="rptDocuments" runat="server">
                    <HeaderTemplate>
                        <table class="data-table">
                            <thead><tr><th>Title</th><th>Template</th><th>Created</th></tr></thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("Title") %></td>
                            <td><%# Eval("TemplateName") %></td>
                            <td><%# Eval("CreatedAt", "{0:MMM dd, yyyy}") %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoDocuments" runat="server" Text="No documents yet." CssClass="text-muted" Visible="false" />
            </div>
        </asp:View>

        <!-- Tab 3: Invoices -->
        <asp:View ID="viewInvoices" runat="server">
            <div class="card">
                <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px;">
                    <h3 class="section-title" style="margin-bottom:0;">Invoices</h3>
                    <a class="btn btn-primary" id="lnkNewInvoice" runat="server">New Invoice</a>
                </div>
                <asp:Repeater ID="rptInvoices" runat="server">
                    <HeaderTemplate>
                        <table class="data-table">
                            <thead><tr><th>Invoice #</th><th>Amount</th><th>Status</th><th>Date</th></tr></thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><a href='InvoiceDetails.aspx?id=<%# Eval("InvoiceID") %>' style="color:#2563EB;"><%# Eval("InvoiceNumber") %></a></td>
                            <td>&#8377;<%# Eval("TotalAmount", "{0:N2}") %></td>
                            <td><span class='badge badge-<%# Eval("Status").ToString().ToLower().Replace(" ", "-") %>'><%# Eval("Status") %></span></td>
                            <td><%# Eval("IssuedOn", "{0:MMM dd, yyyy}") %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoInvoices" runat="server" Text="No invoices yet." CssClass="text-muted" Visible="false" />
            </div>
        </asp:View>

        <!-- Tab 4: Activities -->
        <asp:View ID="viewActivities" runat="server">
            <div class="card">
                <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px;">
                    <h3 class="section-title" style="margin-bottom:0;">Activities</h3>
                    <asp:Button ID="btnShowAddActivity" runat="server" Text="Log Activity" CssClass="btn btn-primary" OnClick="btnShowAddActivity_Click" />
                </div>

                <!-- Add Activity Form -->
                <asp:Panel ID="pnlAddActivity" runat="server" Visible="false" CssClass="card" style="background:#F8FAFC;margin-bottom:16px;">
                    <div class="form-row">
                        <div class="form-group">
                            <label class="form-label">Activity Type</label>
                            <asp:DropDownList ID="ddlActivityType" runat="server" CssClass="form-control">
                                <asp:ListItem Value="Court Appearance">Court Appearance</asp:ListItem>
                                <asp:ListItem Value="Research">Research</asp:ListItem>
                                <asp:ListItem Value="Client Meeting">Client Meeting</asp:ListItem>
                                <asp:ListItem Value="Document Drafting">Document Drafting</asp:ListItem>
                                <asp:ListItem Value="Hearing Attended">Hearing Attended</asp:ListItem>
                                <asp:ListItem Value="Affidavit Submitted">Affidavit Submitted</asp:ListItem>
                                <asp:ListItem Value="Court Document Filed">Court Document Filed</asp:ListItem>
                                <asp:ListItem Value="Other">Other</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="form-group">
                            <label class="form-label">Date</label>
                            <asp:TextBox ID="txtActivityDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                    </div>
                    <div class="form-row">
                        <div class="form-group">
                            <label class="form-label">Duration (Hours)</label>
                            <asp:TextBox ID="txtActivityHours" runat="server" CssClass="form-control" placeholder="e.g. 2.5" />
                        </div>
                        <div class="form-group">
                            <label class="form-label">Description</label>
                            <asp:TextBox ID="txtActivityDesc" runat="server" CssClass="form-control" placeholder="Brief description of activity" />
                        </div>
                    </div>
                    <div style="display:flex;gap:8px;">
                        <asp:Button ID="btnSaveActivity" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveActivity_Click" />
                        <asp:Button ID="btnCancelActivity" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelActivity_Click" />
                    </div>
                </asp:Panel>

                <!-- Activities List -->
                <asp:Repeater ID="rptActivities" runat="server" OnItemCommand="rptActivities_ItemCommand">
                    <HeaderTemplate>
                        <table class="data-table">
                            <thead>
                                <tr>
                                    <th>Type</th>
                                    <th>Description</th>
                                    <th>Date</th>
                                    <th>Hours</th>
                                    <th>Billed</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("ActivityType") %></td>
                            <td><%# Eval("Description") %></td>
                            <td><%# Eval("ActivityDate", "{0:MMM dd, yyyy}") %></td>
                            <td><%# Eval("DurationHours", "{0:N2}") %></td>
                            <td>
                                <span class='badge <%# Convert.ToBoolean(Eval("Billed")) ? "badge-paid" : "badge-pending" %>'>
                                    <%# Convert.ToBoolean(Eval("Billed")) ? "Billed" : "Unbilled" %>
                                </span>
                            </td>
                            <td>
                                <asp:LinkButton ID="btnDeleteActivity" runat="server" CommandName="Delete" CommandArgument='<%# Eval("ActivityID") %>'
                                    CssClass="btn btn-danger" style="padding:4px 12px;font-size:12px;"
                                    OnClientClick="return confirmDelete('activity');"
                                    Visible='<%# !Convert.ToBoolean(Eval("Billed")) %>'>Delete</asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                            </tbody>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoActivities" runat="server" Text="No activities logged yet." CssClass="text-muted" Visible="false" />

                <div style="margin-top:16px;padding-top:12px;border-top:1px solid #E2E8F0;display:flex;justify-content:space-between;align-items:center;">
                    <span class="text-muted">Total Hours: <strong><asp:Label ID="lblTotalHours" runat="server" Text="0.00" /></strong></span>
                    <asp:HyperLink ID="lnkGenerateInvoice" runat="server" CssClass="btn btn-outline" Visible="false">Generate Invoice from Activities</asp:HyperLink>
                </div>
            </div>
        </asp:View>

        <!-- Tab 5: Notes -->
        <asp:View ID="viewNotes" runat="server">
            <div class="card">
                <h3 class="section-title">Case Notes</h3>
                <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="10" placeholder="Enter case notes here..." />
                <div style="margin-top:12px;">
                    <asp:Button ID="btnSaveNotes" runat="server" Text="Save Notes" CssClass="btn btn-primary" OnClick="btnSaveNotes_Click" />
                </div>
                <asp:Label ID="lblNotesSaved" runat="server" Text="Notes saved successfully." CssClass="text-muted" Visible="false" style="margin-top:8px;display:block;color:#22C55E;" />
            </div>
        </asp:View>
    </asp:MultiView>
</asp:Content>
