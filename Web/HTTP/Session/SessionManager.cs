using Es.Udc.DotNet.MiniPortal.Web.HTTP.Util;
using Es.Udc.DotNet.MiniPortal.Web.HTTP.View.ApplicationObjects;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService.Exceptions;
using System;
using System.Web;
using System.Web.Security;

namespace Es.Udc.DotNet.MiniPortal.Web.HTTP.Session
{
    /// <summary>
    /// Manages user session state, authentication cookies, and preferred locale.
    /// </summary>
    public class SessionManager
    {
        public static readonly String LOCALE_SESSION_ATTRIBUTE = "locale";
        public static readonly String USER_SESSION_ATTRIBUTE = "userSession";

        private static IUsuarioService usuarioService
        {
            get { return ((IIoCManager)HttpContext.Current.Application["managerIoC"]).Resolve<IUsuarioService>(); }
        }

        /// <summary>
        /// Registra un usuario, inicializa su sesión y emite la cookie de autenticación.
        /// </summary>
        /// <exception cref="DuplicateInstanceException"/>
        /// <exception cref="ArgumentException"/>
        public static void RegisterUser(HttpContext context,
            String loginName, String clearPassword,
            UsuarioDetails usuarioDetails)
        {
            string registeredLogin = usuarioService.RegisterUser(loginName, clearPassword,
                usuarioDetails);

            UserSession userSession = new UserSession
            {
                Login = registeredLogin,
                FirstName = usuarioDetails.Nombre
            };

            Locale locale = BuildSafeLocale(usuarioDetails.Idioma, usuarioDetails.Pais);

            UpdateSessionForAuthenticatedUser(context, userSession, locale);

            FormsAuthentication.SetAuthCookie(registeredLogin, false);
        }

        /// <summary>
        /// Autentica al usuario y crea el ticket de autenticación (persistente si marcó "recordar contraseña").
        /// </summary>
        /// <exception cref="IncorrectPasswordException"/>
        /// <exception cref="InstanceNotFoundException"/>
        /// <exception cref="ArgumentException"/>
        public static void Login(HttpContext context, String loginName,
           String clearPassword, Boolean rememberMyPassword)
        {
            LoginResult loginResult =
                usuarioService.Login(loginName, clearPassword);

            UserSession userSession = new UserSession
            {
                Login = loginResult.Login,
                FirstName = loginResult.Nombre
            };

            Locale locale = BuildSafeLocale(loginResult.Idioma, loginResult.Pais);

            UpdateSessionForAuthenticatedUser(context, userSession, locale);

            FormsAuthentication.SetAuthCookie(loginResult.Login, rememberMyPassword);
        }

        private static Locale BuildSafeLocale(string idioma, string pais)
        {
            string safeLang = string.IsNullOrWhiteSpace(idioma) ? "es" : idioma;
            string safeCountry = string.IsNullOrWhiteSpace(pais) ? "ES" : pais;
            return new Locale(safeLang, safeCountry);
        }

        private static void UpdateSessionForAuthenticatedUser(
            HttpContext context, UserSession userSession, Locale locale)
        {
            context.Session[USER_SESSION_ATTRIBUTE] = userSession;
            context.Session[LOCALE_SESSION_ATTRIBUTE] = locale;
        }

        /// <summary>
        /// Indica si existe un usuario autenticado en la sesión actual.
        /// </summary>
        public static Boolean IsUserAuthenticated(HttpContext context)
        {
            if (context == null || context.Session == null)
                return false;

            return context.Request.IsAuthenticated && context.Session[USER_SESSION_ATTRIBUTE] != null;
        }

        public static Locale? GetLocale(HttpContext context)
        {
            if (context == null || context.Session == null)
                return null;

            object storedLocale = context.Session[LOCALE_SESSION_ATTRIBUTE];
            if (storedLocale is Locale locale)
                return locale;

            return null;
        }

        /// <summary>
        /// Actualiza los datos del perfil del usuario autenticado y refresca la sesión.
        /// </summary>
        /// <exception cref="InstanceNotFoundException"/>
        /// <exception cref="ArgumentException"/>
        public static void UpdateUserProfileDetails(HttpContext context,
            UsuarioDetails usuarioDetails)
        {
            UserSession userSession =
                (UserSession)context.Session[USER_SESSION_ATTRIBUTE];

            usuarioService.UpdateUserDetails(userSession.Login, usuarioDetails);

            Locale locale = BuildSafeLocale(usuarioDetails.Idioma, usuarioDetails.Pais);
            userSession.FirstName = usuarioDetails.Nombre;

            UpdateSessionForAuthenticatedUser(context, userSession, locale);
        }

        /// <summary>
        /// Obtiene los detalles del perfil del usuario almacenado en sesión.
        /// </summary>
        /// <exception cref="InstanceNotFoundException"/>
        public static UsuarioDetails FindUserProfileDetails(HttpContext context)
        {
            UserSession userSession =
                (UserSession)context.Session[USER_SESSION_ATTRIBUTE];

            return usuarioService.FindUserDetails(userSession.Login);
        }

        /// <summary>
        /// Devuelve el objeto UserSession del usuario autenticado o null si es anónimo.
        /// </summary>
        public static UserSession GetUserSession(HttpContext context)
        {
            if (IsUserAuthenticated(context))
                return (UserSession)context.Session[USER_SESSION_ATTRIBUTE];
            else
                return null;
        }

        /// <summary>
        /// Cambia la contraseña del usuario autenticado.
        /// </summary>
        /// <exception cref="IncorrectPasswordException"/>
        /// <exception cref="InstanceNotFoundException"/>
        /// <exception cref="ArgumentException"/>
        public static void ChangePassword(HttpContext context,
               String oldClearPassword, String newClearPassword)
        {
            UserSession userSession =
                (UserSession)context.Session[USER_SESSION_ATTRIBUTE];

            usuarioService.ChangePassword(userSession.Login,
                oldClearPassword, newClearPassword);

            CookiesManager.RemoveCookies(context);
        }

        /// <summary>
        /// Cierra la sesión, limpia cookies y revoca el ticket de FormsAuthentication.
        /// </summary>
        public static void Logout(HttpContext context)
        {
            CookiesManager.RemoveCookies(context);

            if (context.Session != null)
            {
                context.Session.Clear();
                context.Session.Abandon();
            }

            FormsAuthentication.SignOut();
        }

        /// <summary>
        /// Garantiza que la sesión contenga UserSession y Locale si el usuario tiene
        /// una cookie de autenticación persistente válida ("recordar contraseña").
        /// </summary>
        public static void TouchSession(HttpContext context)
        {
            if (context == null || context.Session == null)
                return;

            if (!context.Request.IsAuthenticated)
            {
                context.Session.Remove(USER_SESSION_ATTRIBUTE);
                return;
            }
            var user = context.Session[USER_SESSION_ATTRIBUTE] as UserSession;
            if (user != null && user.Login == context.User.Identity.Name) return;
            context.Session.Remove(USER_SESSION_ATTRIBUTE);
            UpdateSessionFromAuthCookie(context);
        }

        private static void UpdateSessionFromAuthCookie(HttpContext context)
        {
            if (context.Request == null || !context.Request.IsAuthenticated || context.User == null)
                return;

            string loginName = context.User.Identity.Name;
            if (string.IsNullOrWhiteSpace(loginName))
                return;

            try
            {
                UsuarioDetails details = usuarioService.FindUserDetails(loginName);

                UserSession userSession = new UserSession
                {
                    Login = loginName,
                    FirstName = details.Nombre
                };

                Locale locale = BuildSafeLocale(details.Idioma, details.Pais);
                UpdateSessionForAuthenticatedUser(context, userSession, locale);
            }
            catch (InstanceNotFoundException)
            {
                FormsAuthentication.SignOut();
            }
        }
    }
}