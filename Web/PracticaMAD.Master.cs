using Es.Udc.DotNet.MiniPortal.Web.HTTP.Session;
using Es.Udc.DotNet.MiniPortal.Web.HTTP.View.ApplicationObjects;
using System;
using System.Threading;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.MiniPortal.Web
{
    public partial class PracticaMAD : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLanguageDropdown();
                LoadTagCloud();
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            ConfigureNavigationMenu();
            base.OnPreRender(e);
        }

        private void ConfigureNavigationMenu()
        {
            if (SessionManager.IsUserAuthenticated(Context))
            {
                UserSession userSession = SessionManager.GetUserSession(Context);
                string welcomePrefix = GetGlobalResourceObject("Common", "menuWelcome")?.ToString() ?? "Hola,";

                lblWelcome.Text = $"{welcomePrefix} {Server.HtmlEncode(userSession.FirstName)} &nbsp;|&nbsp;";
                lblWelcome.Visible = true;

                phAnonymous.Visible = false;
                phAuthenticated.Visible = true;
            }
            else
            {
                lblWelcome.Visible = false;
                phAnonymous.Visible = true;
                phAuthenticated.Visible = false;
            }
        }

        private void LoadLanguageDropdown()
        {
            Locale? currentLocale = SessionManager.GetLocale(Context);
            string currentLang = currentLocale.HasValue
                ? currentLocale.Value.Language
                : Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

            if (currentLang != "es" && currentLang != "gl" && currentLang != "en")
            {
                currentLang = "en";
            }

            ddlLanguage.DataSource = Languages.GetLanguages(currentLang);
            ddlLanguage.DataTextField = "Text";
            ddlLanguage.DataValueField = "Value";
            ddlLanguage.DataBind();

            ListItem selected = ddlLanguage.Items.FindByValue(currentLang);
            if (selected != null)
            {
                ddlLanguage.ClearSelection();
                selected.Selected = true;
            }
        }

        private void LoadTagCloud()
        {
            // Se enlazará con IEtiquetaService en cuanto revisemos los métodos de IEtiquetaService.cs
        }

        protected void ddlLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedLang = ddlLanguage.SelectedValue;
            Locale? currentLocale = SessionManager.GetLocale(Context);
            string country = currentLocale.HasValue ? currentLocale.Value.Country : "ES";

            Context.Session[SessionManager.LOCALE_SESSION_ATTRIBUTE] = new Locale(selectedLang, country);
            Response.Redirect(Request.RawUrl);
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            SessionManager.Logout(Context);
            Response.Redirect("~/Pages/MainPage.aspx");
        }
    }
}