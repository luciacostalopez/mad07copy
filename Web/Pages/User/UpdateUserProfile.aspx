<%@ Page Language="C#" MasterPageFile="~/PracticaMAD.Master" AutoEventWireup="true" CodeBehind="UpdateUserProfile.aspx.cs" Inherits="Es.Udc.DotNet.MiniPortal.Web.Pages.User.UpdateUserProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder_Body" runat="server">
    <div style="margin: 15px auto; max-width: 700px;">
        <h2>
            <asp:Localize ID="locProfileTitle" runat="server" Text="<%$ Resources:Marketplace, UpdateUserProfile_locProfileTitle_Text %>" />
        </h2>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblFirstName" runat="server" AssociatedControlID="txtFirstName" Text="<%$ Resources:Marketplace, UpdateUserProfile_lblFirstName_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtFirstName" runat="server" MaxLength="50" />
                <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName"
                    ValidationGroup="ProfileGroup" ErrorMessage="<%$ Resources:Marketplace, UpdateUserProfile_rfvFirstName_ErrorMessage %>"
                    CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblLastName" runat="server" AssociatedControlID="txtLastName" Text="<%$ Resources:Marketplace, UpdateUserProfile_lblLastName_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtLastName" runat="server" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName"
                    ValidationGroup="ProfileGroup" ErrorMessage="<%$ Resources:Marketplace, UpdateUserProfile_rfvLastName_ErrorMessage %>"
                    CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" Text="<%$ Resources:Marketplace, UpdateUserProfile_lblEmail_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtEmail" runat="server" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                    ValidationGroup="ProfileGroup" ErrorMessage="<%$ Resources:Marketplace, UpdateUserProfile_rfvEmail_ErrorMessage %>"
                    CssClass="errorMessage" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                    ValidationGroup="ProfileGroup" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="<%$ Resources:Marketplace, UpdateUserProfile_revEmail_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblLanguage" runat="server" AssociatedControlID="ddlLanguage" Text="<%$ Resources:Marketplace, UpdateUserProfile_lblLanguage_Text %>" />
            </span>
            <span class="entry">
                <asp:DropDownList ID="ddlLanguage" runat="server" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblCountry" runat="server" AssociatedControlID="ddlCountry" Text="<%$ Resources:Marketplace, UpdateUserProfile_lblCountry_Text %>" />
            </span>
            <span class="entry">
                <asp:DropDownList ID="ddlCountry" runat="server" />
            </span>
        </div>

        <div class="button">
            <asp:Button ID="btnSaveProfile" runat="server" Text="<%$ Resources:Marketplace, UpdateUserProfile_btnSaveProfile_Text %>"
                ValidationGroup="ProfileGroup" OnClick="btnSaveProfile_Click" />
        </div>

        <hr style="margin: 25px 0;" />

        <h3>
            <asp:Localize ID="locChangePasswordTitle" runat="server" Text="<%$ Resources:Marketplace, UpdateUserProfile_locChangePasswordTitle_Text %>" />
        </h3>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblOldPassword" runat="server" AssociatedControlID="txtOldPassword" Text="<%$ Resources:Marketplace, UpdateUserProfile_lblOldPassword_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvOldPassword" runat="server" ControlToValidate="txtOldPassword"
                    ValidationGroup="PasswordGroup" ErrorMessage="<%$ Resources:Marketplace, UpdateUserProfile_rfvOldPassword_ErrorMessage %>"
                    CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblNewPassword" runat="server" AssociatedControlID="txtNewPassword" Text="<%$ Resources:Marketplace, UpdateUserProfile_lblNewPassword_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                    ValidationGroup="PasswordGroup" ErrorMessage="<%$ Resources:Marketplace, UpdateUserProfile_rfvNewPassword_ErrorMessage %>"
                    CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblConfirmNewPassword" runat="server" AssociatedControlID="txtConfirmNewPassword" Text="<%$ Resources:Marketplace, UpdateUserProfile_lblConfirmNewPassword_Text %>" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtConfirmNewPassword" runat="server" TextMode="Password" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvConfirmNewPassword" runat="server" ControlToValidate="txtConfirmNewPassword"
                    ValidationGroup="PasswordGroup" ErrorMessage="<%$ Resources:Marketplace, UpdateUserProfile_rfvConfirmNewPassword_ErrorMessage %>"
                    CssClass="errorMessage" Display="Dynamic" />
                <asp:CompareValidator ID="cvNewPassword" runat="server" ControlToValidate="txtConfirmNewPassword"
                    ControlToCompare="txtNewPassword" ValidationGroup="PasswordGroup"
                    ErrorMessage="<%$ Resources:Marketplace, UpdateUserProfile_cvNewPassword_ErrorMessage %>" CssClass="errorMessage" Display="Dynamic" />
            </span>
        </div>

        <div class="button">
            <asp:Button ID="btnChangePassword" runat="server" Text="<%$ Resources:Marketplace, UpdateUserProfile_btnChangePassword_Text %>"
                ValidationGroup="PasswordGroup" OnClick="btnChangePassword_Click" />
        </div>

        <div class="button">
            <asp:Label ID="lblMessage" runat="server" CssClass="info" Visible="false" />
            <asp:Label ID="lblError" runat="server" CssClass="errorMessage" Visible="false" />
        </div>
    </div>
</asp:Content>