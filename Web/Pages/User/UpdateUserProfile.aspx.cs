using Es.Udc.DotNet.MiniPortal.Web.HTTP.Session;
using Es.Udc.DotNet.MiniPortal.Web.HTTP.View.ApplicationObjects;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService.Exceptions;
using System;
using System.Threading;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.MiniPortal.Web.Pages.User
{
    public partial class UpdateUserProfile : SpecificCulturePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SessionManager.IsUserAuthenticated(Context))
            {
                Response.Redirect("~/Pages/User/Authentication.aspx?ReturnUrl=" + Server.UrlEncode(Request.AppRelativeCurrentExecutionFilePath));
                return;
            }

            if (!IsPostBack)
            {
                ClearFeedback();
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            try
            {
                UsuarioDetails details = SessionManager.FindUserProfileDetails(Context);

                string lang = string.IsNullOrWhiteSpace(details.Idioma)
                    ? GetCurrentLanguageCode()
                    : details.Idioma;

                BindLanguageAndCountryDropdowns(lang, details.Pais);

                txtFirstName.Text = details.Nombre;
                txtLastName.Text = details.Apellidos;
                txtEmail.Text = details.Correo;
            }
            catch (InstanceNotFoundException)
            {
                ShowError((string)GetGlobalResourceObject("Marketplace", "UserNotFound"));
            }
        }

        private void BindLanguageAndCountryDropdowns(string selectedLang, string selectedCountry)
        {
            if (selectedLang != "es" && selectedLang != "gl" && selectedLang != "en")
            {
                selectedLang = "es";
            }

            ddlLanguage.DataSource = Languages.GetLanguages(selectedLang);
            ddlLanguage.DataTextField = "Text";
            ddlLanguage.DataValueField = "Value";
            ddlLanguage.DataBind();

            ListItem langItem = ddlLanguage.Items.FindByValue(selectedLang);
            if (langItem != null)
            {
                ddlLanguage.ClearSelection();
                langItem.Selected = true;
            }

            ddlCountry.DataSource = Countries.GetCountries(selectedLang);
            ddlCountry.DataTextField = "Text";
            ddlCountry.DataValueField = "Value";
            ddlCountry.DataBind();

            string countryCode = string.IsNullOrWhiteSpace(selectedCountry) ? "ES" : selectedCountry;
            ListItem countryItem = ddlCountry.Items.FindByValue(countryCode);
            if (countryItem != null)
            {
                ddlCountry.ClearSelection();
                countryItem.Selected = true;
            }
        }

        private string GetCurrentLanguageCode()
        {
            Locale? currentLocale = SessionManager.GetLocale(Context);
            string lang = currentLocale.HasValue
                ? currentLocale.Value.Language
                : Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

            if (lang != "es" && lang != "gl" && lang != "en")
            {
                return "es";
            }

            return lang;
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            Page.Validate("ProfileGroup");
            if (!Page.IsValid)
            {
                return;
            }

            ClearFeedback();

            UsuarioDetails updatedDetails = new UsuarioDetails(
                nombre: txtFirstName.Text.Trim(),
                apellidos: txtLastName.Text.Trim(),
                correo: txtEmail.Text.Trim(),
                idioma: ddlLanguage.SelectedValue,
                pais: ddlCountry.SelectedValue
            );

            try
            {
                SessionManager.UpdateUserProfileDetails(Context, updatedDetails);
                lblMessage.Text = (string)GetGlobalResourceObject("Marketplace", "ProfileSaved");
                lblMessage.Visible = true;
            }
            catch (InstanceNotFoundException)
            {
                ShowError((string)GetGlobalResourceObject("Marketplace", "UserNotFound"));
            }
            catch (ArgumentException)
            {
                ShowError((string)GetGlobalResourceObject("Marketplace", "InvalidDetails"));
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            Page.Validate("PasswordGroup");
            if (!Page.IsValid)
            {
                return;
            }

            ClearFeedback();

            try
            {
                SessionManager.ChangePassword(Context, txtOldPassword.Text, txtNewPassword.Text);
                txtOldPassword.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                txtConfirmNewPassword.Text = string.Empty;

                lblMessage.Text = (string)GetGlobalResourceObject("Marketplace", "PasswordSaved");
                lblMessage.Visible = true;
            }
            catch (IncorrectPasswordException)
            {
                ShowError((string)GetGlobalResourceObject("Marketplace", "WrongCurrentPassword"));
            }
            catch (InstanceNotFoundException)
            {
                ShowError((string)GetGlobalResourceObject("Marketplace", "UserNotFound"));
            }
            catch (ArgumentException)
            {
                ShowError((string)GetGlobalResourceObject("Marketplace", "InvalidDetails"));
            }
        }

        private void ClearFeedback()
        {
            lblMessage.Visible = false;
            lblError.Visible = false;
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}