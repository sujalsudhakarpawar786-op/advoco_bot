<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CaseNew.aspx.cs" Inherits="ADVOCABOT.CaseNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title"><asp:Label ID="lblPageTitle" runat="server" Text="New Case" /></h1>
    </div>

    <div class="card" style="max-width:700px;">
        <asp:Label ID="lblError" runat="server" CssClass="error-message" Visible="false" />

        <div class="form-group">
            <label class="form-label">Case Title</label>
            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" placeholder="Enter case title" />
        </div>

        <div class="form-row">
            <div class="form-group">
                <label class="form-label">Client</label>
                <asp:DropDownList ID="ddlClient" runat="server" CssClass="form-control">
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label class="form-label">Case Type</label>
                <asp:DropDownList ID="ddlCaseType" runat="server" CssClass="form-control">
                    <asp:ListItem Value="Personal Injury">Personal Injury</asp:ListItem>
                    <asp:ListItem Value="Family Law">Family Law</asp:ListItem>
                    <asp:ListItem Value="Criminal Defense">Criminal Defense</asp:ListItem>
                    <asp:ListItem Value="Real Estate">Real Estate</asp:ListItem>
                    <asp:ListItem Value="Business Litigation">Business Litigation</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="form-row">
            <div class="form-group">
                <label class="form-label">Court</label>
                <asp:TextBox ID="txtCourt" runat="server" CssClass="form-control" placeholder="Enter court name" />
            </div>
            <div class="form-group">
                <label class="form-label">Status</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                    <asp:ListItem Value="Open">Open</asp:ListItem>
                    <asp:ListItem Value="In Progress">In Progress</asp:ListItem>
                    <asp:ListItem Value="On Hold">On Hold</asp:ListItem>
                    <asp:ListItem Value="Closed">Closed</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <!-- Lawyer Assignment (Admin only) -->
        <asp:Panel ID="pnlAssignLawyer" runat="server" Visible="false">
            <div class="form-row">
                <div class="form-group">
                    <label class="form-label">Assign to Lawyer</label>
                    <asp:DropDownList ID="ddlLawyer" runat="server" CssClass="form-control">
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label class="form-label">&nbsp;</label>
                    <div style="display:flex;gap:8px;align-items:center;">
                        <asp:Button ID="btnSuggestLawyer" runat="server" Text="Auto-Suggest" CssClass="btn btn-outline" OnClick="btnSuggestLawyer_Click" />
                    </div>
                </div>
            </div>
            <asp:Label ID="lblSuggestion" runat="server" CssClass="text-muted" Visible="false" style="display:block;margin-bottom:12px;color:#2563EB;" />
        </asp:Panel>

        <div class="form-group">
            <label class="form-label">Start Date</label>
            <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date" />
        </div>

        <div style="display:flex;gap:12px;margin-top:24px;">
            <asp:Button ID="btnSave" runat="server" Text="Save Case" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <a href="Cases.aspx" class="btn btn-outline">Cancel</a>
        </div>
    </div>
</asp:Content>
