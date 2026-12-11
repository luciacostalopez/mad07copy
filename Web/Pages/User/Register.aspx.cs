using Es.Udc.DotNet.MiniPortal.Web.HTTP.Util;
using Es.Udc.DotNet.MiniPortal.Web.HTTP.Session;
using Es.Udc.DotNet.MiniPortal.Web.HTTP.View.ApplicationObjects;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;
using System;
using System.Threading;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.MiniPortal.Web.Pages.User
{
    public partial class Register : SpecificCulturePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblError.Visible = false;
                LoadLanguagesAndCountries();
            }
        }

        private void LoadLanguagesAndCountries()
        {
            string currentLang = GetCurrentLanguageCode();

            ddlLanguage.DataSource = Languages.GetLanguages(currentLang);
            ddlLanguage.DataTextField = "Text";
            ddlLanguage.DataValueField = "Value";
            ddlLanguage.DataBind();

            ListItem selectedLang = ddlLanguage.Items.FindByValue(currentLang);
            if (selectedLang != null)
            {
                ddlLanguage.ClearSelection();
                selectedLang.Selected = true;
            }

            ddlCountry.DataSource = Countries.GetCountries(currentLang);
            ddlCountry.DataTextField = "Text";
            ddlCountry.DataValueField = "Value";
            ddlCountry.DataBind();

            Locale? currentLocale = SessionManager.GetLocale(Context);
            string defaultCountry = currentLocale.HasValue ? currentLocale.Value.Country : "ES";
            ListItem selectedCountry = ddlCountry.Items.FindByValue(defaultCountry);
            if (selectedCountry != null)
            {
                ddlCountry.ClearSelection();
                selectedCountry.Selected = true;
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

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            lblError.Visible = false;

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            UsuarioDetails details = new UsuarioDetails(
                nombre: txtFirstName.Text.Trim(),
                apellidos: txtLastName.Text.Trim(),
                correo: txtEmail.Text.Trim(),
                idioma: ddlLanguage.SelectedValue,
                pais: ddlCountry.SelectedValue
            );

            try
            {
                SessionManager.RegisterUser(Context, login, password, details);
                Navigation.ReturnAfterLogin(this);
            }
            catch (DuplicateInstanceException)
            {
                lblError.Text = (string)GetGlobalResourceObject("Marketplace", "DuplicateUser");
                lblError.Visible = true;
            }
            catch (ArgumentException)
            {
                lblError.Text = (string)GetGlobalResourceObject("Marketplace", "InvalidDetails");
                lblError.Visible = true;
            }
        }
    }
}