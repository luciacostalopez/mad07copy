using System;
using System.Web;
using System.Web.UI;

namespace Es.Udc.DotNet.MiniPortal.Web.HTTP.Util
{
    /// <summary>Conserva el destino tras autenticarse sin permitir redirecciones externas.</summary>
    public static class Navigation
    {
        public static string LocalReturnUrl(HttpRequest request)
        {
            string value = request.QueryString["ReturnUrl"];
            if (String.IsNullOrWhiteSpace(value) || value.IndexOfAny(new[] {'\\', '\r', '\n'}) >= 0)
                return "~/Pages/MainPage.aspx";
            if (value.StartsWith("~/", StringComparison.Ordinal)) value = VirtualPathUtility.ToAbsolute(value);
            string application = request.ApplicationPath.TrimEnd('/') + "/";
            if (!value.StartsWith(application, StringComparison.OrdinalIgnoreCase) || value.StartsWith("//", StringComparison.Ordinal))
                return "~/Pages/MainPage.aspx";
            return value;
        }

        public static void ReturnAfterLogin(Page page)
        {
            page.Response.Redirect(LocalReturnUrl(page.Request), false);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }
}
