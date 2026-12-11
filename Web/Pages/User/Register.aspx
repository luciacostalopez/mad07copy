<%@ Page Language="C#" MasterPageFile="~/PracticaMAD.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Es.Udc.DotNet.MiniPortal.Web.Pages.User.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder_Body" runat="server">
    <div style="margin: 15px auto; max-width: 700px;">
        <h2>
            <asp:Localize ID="locRegisterTitle" runat="server" Text="<%$ Resources:Marketplace, Register_locRegisterTitle_Text %>" />
        </h2>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblLogin" runat="server" AssociatedControlID="txtLogin" Text="<%$ Resources:Marketplace, Register_lblLogin_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtLogin" runat="server" MaxLength="50" />
                <asp:RequiredFieldValidator ID="rfvLogin" runat="server" ControlToValidate="txtLogin"
                    ErrorMessage="<%$ Resources:Marketplace, Register_rfvLogin_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" Text="<%$ Resources:Marketplace, Register_lblPassword_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                    ErrorMessage="<%$ Resources:Marketplace, Register_rfvPassword_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblConfirmPassword" runat="server" AssociatedControlID="txtConfirmPassword" Text="<%$ Resources:Marketplace, Register_lblConfirmPassword_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                    ErrorMessage="<%$ Resources:Marketplace, Register_rfvConfirmPassword_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
                <asp:CompareValidator ID="cvPassword" runat="server" ControlToValidate="txtConfirmPassword"
                    ControlToCompare="txtPassword" ErrorMessage="<%$ Resources:Marketplace, Register_cvPassword_ErrorMessage %>"
                    CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblFirstName" runat="server" AssociatedControlID="txtFirstName" Text="<%$ Resources:Marketplace, Register_lblFirstName_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtFirstName" runat="server" MaxLength="50" />
                <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName"
                    ErrorMessage="<%$ Resources:Marketplace, Register_rfvFirstName_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblLastName" runat="server" AssociatedControlID="txtLastName" Text="<%$ Resources:Marketplace, Register_lblLastName_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtLastName" runat="server" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName"
                    ErrorMessage="<%$ Resources:Marketplace, Register_rfvLastName_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" Text="<%$ Resources:Marketplace, Register_lblEmail_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtEmail" runat="server" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                    ErrorMessage="<%$ Resources:Marketplace, Register_rfvEmail_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="<%$ Resources:Marketplace, Register_revEmail_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblLanguage" runat="server" AssociatedControlID="ddlLanguage" Text="<%$ Resources:Marketplace, Register_lblLanguage_Text %>" />
            </span>
            <span class="entry">
                <asp:DropDownList ID="ddlLanguage" runat="server" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblCountry" runat="server" AssociatedControlID="ddlCountry" Text="<%$ Resources:Marketplace, Register_lblCountry_Text %>" />
            </span>
            <span class="entry">
                <asp:DropDownList ID="ddlCountry" runat="server" />
            </span>
        </div>

        <div class="button">
            <asp:Button ID="btnRegister" runat="server" Text="<%$ Resources:Marketplace, Register_btnRegister_Text %>" OnClick="btnRegister_Click" />
        </div>

        <div class="button">
            <asp:Label ID="lblError" runat="server" CssClass="errorMessage" Visible="false" />
        </div>
    </div>
</asp:Content>