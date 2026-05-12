<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LawyerProfile.aspx.cs" Inherits="ADVOCABOT.LawyerProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title"><asp:Label ID="lblPageTitle" runat="server" Text="My Profile" /></h1>
    </div>

    <div class="card" style="max-width:700px;">
        <asp:Label ID="lblError" runat="server" CssClass="error-message" Visible="false" />
        <asp:Label ID="lblSuccess" runat="server" CssClass="text-muted" Visible="false" style="color:#22C55E;display:block;margin-bottom:12px;" />

        <div class="form-row">
            <div class="form-group">
                <label class="form-label">Bar Registration Number</label>
                <asp:TextBox ID="txtBarNumber" runat="server" CssClass="form-control" placeholder="e.g. MAH/12345/2020" />
            </div>
            <div class="form-group">
                <label class="form-label">Experience (Years)</label>
                <asp:TextBox ID="txtExperience" runat="server" CssClass="form-control" placeholder="e.g. 5" TextMode="Number" />
            </div>
        </div>

        <div class="form-group">
            <label class="form-label">Hourly Rate (&#8377;)</label>
            <asp:TextBox ID="txtHourlyRate" runat="server" CssClass="form-control" placeholder="e.g. 150.00" style="max-width:200px;" />
        </div>

        <div class="form-row">
            <div class="form-group">
                <label class="form-label">Billing Mode</label>
                <asp:DropDownList ID="ddlBillingMode" runat="server" CssClass="form-control" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlBillingMode_SelectedIndexChanged">
                    <asp:ListItem Value="TaskWise">Task/Work-wise (Hourly)</asp:ListItem>
                    <asp:ListItem Value="LumpSum">Lump Sum (Fixed)</asp:ListItem>
                </asp:DropDownList>
            </div>
            <asp:Panel ID="pnlLumpSum" runat="server" Visible="false">
                <div class="form-group">
                    <label class="form-label">Lump Sum Amount (&#8377;)</label>
                    <asp:TextBox ID="txtLumpSumAmount" runat="server" CssClass="form-control" placeholder="e.g. 5000.00" />
                </div>
            </asp:Panel>
        </div>

        <div class="form-group">
            <label class="form-label">Specialities</label>
            <asp:CheckBoxList ID="cblSpecialities" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="checkbox-list">
                <asp:ListItem Value="Personal Injury">Personal Injury</asp:ListItem>
                <asp:ListItem Value="Family Law">Family Law</asp:ListItem>
                <asp:ListItem Value="Criminal Defense">Criminal Defense</asp:ListItem>
                <asp:ListItem Value="Real Estate">Real Estate</asp:ListItem>
                <asp:ListItem Value="Business Litigation">Business Litigation</asp:ListItem>
            </asp:CheckBoxList>
        </div>

        <div class="form-group">
            <label class="form-label">Courts</label>
            <asp:TextBox ID="txtCourts" runat="server" CssClass="form-control" placeholder="e.g. Supreme Court, District Court, High Court" />
            <span class="form-text">Comma-separated list of courts you practice in</span>
        </div>

        <div class="form-group">
            <label class="form-label">Sections &amp; Acts</label>
            <asp:TextBox ID="txtSections" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="e.g. IPC 302, CrPC 164, Family Courts Act, Motor Vehicles Act" />
            <span class="form-text">Comma-separated list of sections and acts you specialize in</span>
        </div>

        <div style="display:flex;gap:12px;margin-top:24px;">
            <asp:Button ID="btnSave" runat="server" Text="Save Profile" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <a href="Dashboard.aspx" class="btn btn-outline">Cancel</a>
            <a href="Logout.aspx" class="btn btn-outline" style="margin-left:auto;color:#EF4444;border-color:#EF4444;">Logout</a>
        </div>
    </div>
</asp:Content>
