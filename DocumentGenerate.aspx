<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DocumentGenerate.aspx.cs" Inherits="ADVOCABOT.DocumentGenerate" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Generate Document</h1>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="error-message" Visible="false" />
    <asp:Label ID="lblSuccess" runat="server" CssClass="text-muted" Visible="false" style="color:#22C55E;display:block;margin-bottom:16px;" />

    <%-- Step 1: Select Case, Template, Title --%>
    <asp:Panel ID="pnlSelectForm" runat="server">
        <div class="card" style="max-width:700px;">
            <div class="form-row">
                <div class="form-group">
                    <label class="form-label">Select Case</label>
                    <asp:DropDownList ID="ddlCase" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group">
                    <label class="form-label">Select Template</label>
                    <asp:DropDownList ID="ddlTemplate" runat="server" CssClass="form-control">
                        <asp:ListItem Value="">-- Select Template --</asp:ListItem>
                        <asp:ListItem Value="LegalNotice">Legal Notice</asp:ListItem>
                        <asp:ListItem Value="CaseFilingSummary">Case Filing Summary</asp:ListItem>
                        <asp:ListItem Value="ClientEngagementLetter">Client Engagement Letter</asp:ListItem>
                        <asp:ListItem Value="Petition">Petition</asp:ListItem>
                        <asp:ListItem Value="Affidavit">Affidavit</asp:ListItem>
                        <asp:ListItem Value="PowerOfAttorney">Power of Attorney</asp:ListItem>
                        <asp:ListItem Value="CourtOrderRequest">Court Order Request</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="form-group">
                <label class="form-label">Document Title</label>
                <asp:TextBox ID="txtDocTitle" runat="server" CssClass="form-control" placeholder="Enter document title" />
            </div>

            <div style="display:flex;gap:12px;margin-top:24px;">
                <asp:Button ID="btnPreview" runat="server" Text="Preview Document" CssClass="btn btn-primary" OnClick="btnPreview_Click" />
                <a href="Documents.aspx" class="btn btn-outline">Cancel</a>
            </div>
        </div>
    </asp:Panel>

    <%-- Step 2: Preview / Edit --%>
    <asp:Panel ID="pnlPreview" runat="server" Visible="false">
        <asp:HiddenField ID="hdnCaseID" runat="server" />
        <asp:HiddenField ID="hdnTemplateName" runat="server" />
        <asp:HiddenField ID="hdnDocTitle" runat="server" />

        <div class="card" style="max-width:900px;">
            <div style="display:flex;gap:12px;margin-bottom:16px;">
                <button type="button" id="btnTogglePreview" class="btn btn-outline" style="padding:6px 16px;font-size:13px;" onclick="toggleEditMode()">Edit HTML</button>
                <span id="modeLabel" style="color:#64748B;font-size:13px;line-height:32px;">Visual Preview</span>
            </div>

            <%-- Visual Preview --%>
            <div id="previewContainer" style="border:1px solid #E2E8F0;border-radius:8px;overflow:hidden;min-height:400px;">
                <iframe id="previewFrame" style="width:100%;min-height:500px;border:none;"></iframe>
            </div>

            <%-- HTML Editor (hidden by default) --%>
            <div id="editorContainer" style="display:none;">
                <asp:TextBox ID="txtEditContent" runat="server" TextMode="MultiLine" CssClass="form-control"
                    style="width:100%;min-height:500px;font-family:'Consolas','Courier New',monospace;font-size:13px;line-height:1.5;white-space:pre;overflow:auto;" />
            </div>

            <div style="display:flex;gap:12px;margin-top:24px;">
                <asp:Button ID="btnSave" runat="server" Text="Save Document" CssClass="btn btn-primary" OnClick="btnSave_Click" OnClientClick="syncEditorToTextarea();" />
                <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-outline" OnClick="btnBack_Click" CausesValidation="false" />
            </div>
        </div>
    </asp:Panel>

    <script type="text/javascript">
        var isEditMode = false;

        function initPreview() {
            var content = document.getElementById('<%= txtEditContent.ClientID %>');
            if (content && content.value) {
                var frame = document.getElementById('previewFrame');
                frame.srcdoc = content.value;
            }
        }

        function toggleEditMode() {
            var previewDiv = document.getElementById('previewContainer');
            var editorDiv = document.getElementById('editorContainer');
            var toggleBtn = document.getElementById('btnTogglePreview');
            var label = document.getElementById('modeLabel');

            if (isEditMode) {
                // Switch to preview: update iframe from textarea
                var content = document.getElementById('<%= txtEditContent.ClientID %>');
                var frame = document.getElementById('previewFrame');
                frame.srcdoc = content.value;
                previewDiv.style.display = '';
                editorDiv.style.display = 'none';
                toggleBtn.textContent = 'Edit HTML';
                label.textContent = 'Visual Preview';
            } else {
                // Switch to editor
                previewDiv.style.display = 'none';
                editorDiv.style.display = '';
                toggleBtn.textContent = 'Visual Preview';
                label.textContent = 'Editing HTML';
            }
            isEditMode = !isEditMode;
        }

        function syncEditorToTextarea() {
            // Ensure textarea has latest content before postback
            return true;
        }

        // Initialize preview on page load
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', initPreview);
        } else {
            initPreview();
        }
    </script>
</asp:Content>
