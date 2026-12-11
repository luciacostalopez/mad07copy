using Ninject;
using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;
namespace Es.Udc.DotNet.PracticaMAD.Test.Web
{
    [TestClass]
    public class UsersWebTest : WebTestSupport
    {
        [TestMethod, TestCategory("WebUsers")]
        public void RegistrationPersistsProfileAndReturnsToDestination()
        {
            string login = RegisterThroughWeb("/Pages/User/UpdateUserProfile.aspx");
            Assert.AreEqual("Nombre", Kernel.Get<IUsuarioService>().FindUserDetails(login).Nombre);
            StringAssert.Contains(Browser.Current.AbsolutePath, "UpdateUserProfile.aspx");
        }
        [TestMethod, TestCategory("WebUsers")]
        public void LoginReturnsToProtectedDestination()
        {
            Browser.Get("Pages/User/UpdateUserProfile.aspx");
            StringAssert.Contains(Browser.Current.AbsolutePath, "Authentication.aspx");
            Browser.Post("btnLogin", new Dictionary<string,string>{{"txtLogin",Buyer},{"txtPassword",Password}});
            StringAssert.Contains(Browser.Current.AbsolutePath, "UpdateUserProfile.aspx");
        }
        [TestMethod, TestCategory("WebUsers")]
        public void BadPasswordShowsMessageAndDoesNotAuthenticate()
        {
            Login(password:"incorrecta");
            StringAssert.Contains(Browser.Html, "no son correctos");
            Browser.Get("Pages/User/UpdateUserProfile.aspx");
            StringAssert.Contains(Browser.Current.AbsolutePath, "Authentication.aspx");
        }
        [TestMethod, TestCategory("WebUsers")]
        public void RememberRestoresSessionAndLogoutRevokesIt()
        {
            Login(remember:true);
            Assert.IsNotNull(Browser.Cookies.GetCookies(Browser.Root)[".ASPXAUTH"]);
            Browser.KeepOnlyPersistentCookies();
            Browser.Get("Pages/User/UpdateUserProfile.aspx");
            StringAssert.Contains(Browser.Current.AbsolutePath,"UpdateUserProfile.aspx");
            Browser.Post("btnLogout");
            Browser.Get("Pages/User/UpdateUserProfile.aspx");
            StringAssert.Contains(Browser.Current.AbsolutePath,"Authentication.aspx");
        }
        [TestMethod, TestCategory("WebUsers")]
        public void SessionOnlyLoginDoesNotSurviveBrowserRestart()
        {
            Login();
            Browser.KeepOnlyPersistentCookies();
            Browser.Get("Pages/User/UpdateUserProfile.aspx");
            StringAssert.Contains(Browser.Current.AbsolutePath,"Authentication.aspx");
        }
        [TestMethod, TestCategory("WebUsers")]
        public void ProfileAndPasswordFormsUseExistingService()
        {
            Login();
            Browser.Get("Pages/User/UpdateUserProfile.aspx");
            Browser.Post("btnSaveProfile", new Dictionary<string,string>{{"txtFirstName","Actualizado"},{"txtLastName","Web"},{"txtEmail",Buyer+"@example.com"}});
            Db.Entry(Db.Set<Es.Udc.DotNet.PracticaMAD.Model.USUARIO>().Find(Buyer)).Reload();
            Assert.AreEqual("Actualizado", Kernel.Get<IUsuarioService>().FindUserDetails(Buyer).Nombre);
            StringAssert.Contains(Browser.Html, "Perfil actualizado");
            Browser.Post("btnChangePassword",new Dictionary<string,string>{{"txtOldPassword",Password},{"txtNewPassword","New-123!"},{"txtConfirmNewPassword","New-123!"}});
            StringAssert.Contains(Browser.Html, "Contrase");
            Db.Entry(Db.Set<Es.Udc.DotNet.PracticaMAD.Model.USUARIO>().Find(Buyer)).Reload();
            Assert.AreEqual(Buyer,Kernel.Get<IUsuarioService>().Login(Buyer,"New-123!").Login);
        }
        [TestMethod, TestCategory("WebUsers")]
        public void ExternalReturnUrlCannotRedirectOutOfApplication()
        {
            Login(returnUrl:"https://example.com/");
            StringAssert.Contains(Browser.Current.AbsolutePath,"MainPage.aspx");
        }
    }
}
