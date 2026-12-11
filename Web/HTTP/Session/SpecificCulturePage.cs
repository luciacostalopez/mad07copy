using Es.Udc.DotNet.MiniPortal.Web.HTTP.View.ApplicationObjects;
using Es.Udc.DotNet.ModelUtil.Log;
using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;

namespace Es.Udc.DotNet.MiniPortal.Web.HTTP.Session
{
    /// <summary>
    /// This class selects the cultural preferences of the Web application
    /// </summary>
    public class SpecificCulturePage : Page
    {
        /// <summary>
        /// Initializes the cultural preferences
        /// </summary>
        protected override void InitializeCulture()
        {
            Locale? locale = SessionManager.GetLocale(Context);

            if (locale.HasValue)
            {
                String culture = locale.Value.Language + "-" + locale.Value.Country;
                CultureInfo cultureInfo;

                try
                {
                    cultureInfo = CultureInfo.CreateSpecificCulture(culture);

                    LogManager.RecordMessage("Specific culture created: " + cultureInfo.Name, MessageType.Info);
                }
                catch (ArgumentException)
                {
                    try
                    {
                        cultureInfo = CultureInfo.CreateSpecificCulture(locale.Value.Language);
                    }
                    catch (ArgumentException)
                    {
                        cultureInfo = CultureInfo.CreateSpecificCulture("en-US");
                    }

                    LogManager.RecordMessage("Default Specific culture created: " + cultureInfo.Name, MessageType.Info);
                }

                Thread.CurrentThread.CurrentCulture = cultureInfo;
                Thread.CurrentThread.CurrentUICulture = cultureInfo;
            }
        }
    }
}