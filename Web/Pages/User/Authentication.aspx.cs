using Es.Udc.DotNet.MiniPortal.Web.HTTP.Util;
using Es.Udc.DotNet.MiniPortal.Web.HTTP.Session;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService.Exceptions;
using System;
using System.Web;
using System.Web.Security;

namespace Es.Udc.DotNet.MiniPortal.Web.Pages.User
{
    public partial class Authentication : SpecificCulturePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblError.Visible = false;
                lnkRegister.NavigateUrl = "~/Pages/User/Register.aspx?ReturnUrl=" + Server.UrlEncode(Navigation.LocalReturnUrl(Request));
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            lblError.Visible = false;

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            bool rememberPassword = chkRememberPassword.Checked;

            try
            {
                SessionManager.Login(Context, login, password, rememberPassword);

                Navigation.ReturnAfterLogin(this);
            }
            catch (InstanceNotFoundException)
            {
                ShowError((string)GetGlobalResourceObject("Marketplace", "InvalidCredentials"));
            }
            catch (IncorrectPasswordException)
            {
                ShowError((string)GetGlobalResourceObject("Marketplace", "InvalidCredentials"));
            }
            catch (ArgumentException)
            {
                ShowError((string)GetGlobalResourceObject("Marketplace", "InvalidDetails"));
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

    }
}
