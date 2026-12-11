using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Es.Udc.DotNet.PracticaMAD.Test.Web
{
    [TestClass]
    public class IntegrationWebTest : WebTestSupport
    {
        [TestMethod, TestCategory("WebIntegration")]
        public void AnonymousHomeSearchUsesRealService()
        {
            Search();
            StringAssert.Contains(Browser.Current.AbsolutePath, "MainPage.aspx");
            StringAssert.Contains(Browser.Html, Keyword + "00");
        }
        [TestMethod, TestCategory("WebIntegration")]
        public void PublicFormsAndCssArePublished()
        {
            Browser.Get("Pages/User/Authentication.aspx");
            StringAssert.Contains(Browser.Html, "txtPassword");
            Browser.Get("Pages/User/Register.aspx");
            StringAssert.Contains(Browser.Html, "txtEmail");
            Browser.Get("Css/styles.css");
            Assert.IsTrue(Browser.Html.Length > 20);
        }
    }
}
