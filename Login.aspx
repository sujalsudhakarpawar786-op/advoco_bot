<%@ Page Language="C#" MasterPageFile="~/Login.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ADVOCABOT.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="login-card">
        <h1 class="login-title">Sign in to your account</h1>
        <p class="login-subtitle">Enter your credentials to access your legal case management dashboard.</p>

        <asp:Label ID="lblError" runat="server" CssClass="error-message" Visible="false" />

        <div class="form-group">
            <label class="form-label">Email address</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="you@example.com" />
        </div>

        <div class="form-group">
            <label class="form-label">Password</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="••••••••" />
        </div>

        <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="btn btn-primary login-btn" OnClick="btnLogin_Click" />

        <p class="forgot-link">Forgot your password? <a href="#">Click here to reset</a></p>
    </div>
</asp:Content>
