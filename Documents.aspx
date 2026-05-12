<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Documents.aspx.cs" Inherits="ADVOCABOT.Documents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Documents</h1>
        <a href="DocumentGenerate.aspx" id="lnkGenerateDoc" runat="server" class="btn btn-primary">Generate Document</a>
    </div>
    <div class="card">
        <asp:Repeater ID="rptDocuments" runat="server">
            <HeaderTemplate>
                <table class="data-table">
                    <thead><tr><th>Title</th><th>Case</th><th>Template</th><th>Created</th><th>Actions</th></tr></thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Title") %></td>
                    <td><%# Eval("CaseTitle") %></td>
                    <td><%# Eval("TemplateName") %></td>
                    <td><%# Eval("CreatedAt", "{0:MMM dd, yyyy}") %></td>
                    <td style="display:flex;gap:6px;">
                        <a href='<%# Eval("FilePath") %>' target="_blank" class="btn btn-outline" style="padding:4px 12px;font-size:12px;">View</a>
                        <a href='DocumentExport.ashx?docId=<%# Eval("DocID") %>&format=pdf' class="btn btn-outline" style="padding:4px 12px;font-size:12px;">PDF</a>
                        <a href='DocumentExport.ashx?docId=<%# Eval("DocID") %>&format=docx' class="btn btn-outline" style="padding:4px 12px;font-size:12px;">DOCX</a>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
        <asp:Label ID="lblNoDocuments" runat="server" Text="No documents generated yet." CssClass="text-muted" Visible="false" />
    </div>
</asp:Content>
