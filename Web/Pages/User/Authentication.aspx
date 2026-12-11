<%@ Page Language="C#" MasterPageFile="~/PracticaMAD.Master" AutoEventWireup="true" CodeBehind="Authentication.aspx.cs" Inherits="Es.Udc.DotNet.MiniPortal.Web.Pages.User.Authentication" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder_Body" runat="server">
    <div style="margin: 15px auto; max-width: 650px;">
        <h2>
            <asp:Localize ID="locLoginTitle" runat="server" Text="<%$ Resources:Marketplace, Authentication_locLoginTitle_Text %>" />
        </h2>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblLogin" runat="server" AssociatedControlID="txtLogin" Text="<%$ Resources:Marketplace, Authentication_lblLogin_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtLogin" runat="server" MaxLength="50" />
                <asp:RequiredFieldValidator ID="rfvLogin" runat="server" ControlToValidate="txtLogin"
                    ErrorMessage="<%$ Resources:Marketplace, Authentication_rfvLogin_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" Text="<%$ Resources:Marketplace, Authentication_lblPassword_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                    ErrorMessage="<%$ Resources:Marketplace, Authentication_rfvPassword_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="checkbox">
            <asp:CheckBox ID="chkRememberPassword" runat="server" Text="<%$ Resources:Marketplace, Authentication_chkRememberPassword_Text %>" />
        </div>

        <div class="button">
            <asp:Button ID="btnLogin" runat="server" Text="<%$ Resources:Marketplace, Authentication_btnLogin_Text %>" OnClick="btnLogin_Click" />
        </div>

        <div class="button">
            <asp:Label ID="lblError" runat="server" CssClass="errorMessage" Visible="false" />
        </div>

        <div class="button">
            <asp:HyperLink ID="lnkRegister" runat="server" NavigateUrl="~/Pages/User/Register.aspx"
                Text="<%$ Resources:Marketplace, Authentication_lnkRegister_Text %>" />
        </div>
    </div>
</asp:Content>