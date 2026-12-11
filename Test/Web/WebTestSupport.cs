using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;
using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;

namespace Es.Udc.DotNet.PracticaMAD.Test.Web
{
    // Pruebas de integración HTTP reales: formularios Web Forms + servicios + SQL Server.
    // Se ejecutan explícitamente contra una publicación local cuya conexión sea la de Test.
    public abstract class WebTestSupport
    {
        protected IKernel Kernel;
        protected DbContext Db;
        protected Browser Browser;
        protected string Seller, Buyer, Keyword;
        protected int ProductId;
        protected const string Password = "WebTest-123!";
        private readonly List<string> users = new List<string>();

        [TestInitialize]
        public void SetUpWeb()
        {
            string url = Environment.GetEnvironmentVariable("MAD_WEB_TEST_URL");
            string root = Environment.GetEnvironmentVariable("MAD_WEB_TEST_ROOT");
            if (String.IsNullOrEmpty(url) || String.IsNullOrEmpty(root))
                Assert.Inconclusive("Ejecutar Test/Scripts/Test-Web.ps1: requiere una publicación aislada contra PracticaMAD_test.");
            Uri uri = new Uri(url);
            Assert.IsTrue(uri.IsLoopback, "Las pruebas HTTP solo pueden usar localhost.");
            var xml = System.Xml.Linq.XDocument.Load(Path.Combine(root, "web.config"));
            var connection = xml.Descendants("connectionStrings").Elements("add")
                .Single(x => (string)x.Attribute("name") == "PracticaMADEntities");
            var entity = new EntityConnectionStringBuilder((string)connection.Attribute("connectionString"));
            var sql = new SqlConnectionStringBuilder(entity.ProviderConnectionString);
            Assert.AreEqual("PracticaMAD_test", sql.InitialCatalog, true);
            var expected = new EntityConnectionStringBuilder(ConfigurationManager.ConnectionStrings["PracticaMADTestEntities"].ConnectionString);
            var expectedSql = new SqlConnectionStringBuilder(expected.ProviderConnectionString);
            Assert.AreEqual(expectedSql.DataSource, sql.DataSource, true);
            Kernel = TestManager.ConfigureNInjectKernel();
            Db = Kernel.Get<DbContext>();
            Browser = new Browser(uri);
            Keyword = "web" + Guid.NewGuid().ToString("N");
            Seller = NewUser();
            Buyer = NewUser();
            ProductId = NewProduct("00");
        }

        protected string NewUser()
        {
            string login = "web_" + Guid.NewGuid().ToString("N");
            users.Add(login);
            Kernel.Get<IUsuarioService>().RegisterUser(login, Password,
                new UsuarioDetails("Prueba", "Web", login + "@example.com", "es", "ES"));
            return login;
        }

        protected int NewProduct(string suffix)
        {
            var product = new PRODUCTO { Nombre = Keyword + suffix, Categoria = CategoriaEnum.Electronica,
                Fecha_Alta = DateTime.Now, Login_Vendedor = Seller };
            Db.Set<PRODUCTO>().Add(product);
            Db.SaveChanges();
            return product.ID_Producto;
        }

        protected void Login(bool remember = false, string returnUrl = null, string password = Password)
        {
            Browser.Get("Pages/User/Authentication.aspx" + (returnUrl == null ? "" : "?ReturnUrl=" + HttpUtility.UrlEncode(returnUrl)));
            Browser.Post("btnLogin", new Dictionary<string, string> {
                {"txtLogin", Buyer}, {"txtPassword", password}, {"chkRememberPassword", remember ? "on" : null} });
        }

        protected void Search()
        {
            Browser.Get("Pages/MainPage.aspx");
            Browser.Post("btnSearch", new Dictionary<string, string> {{"txtKeyword", Keyword.ToUpperInvariant()}});
        }

        [TestCleanup]
        public void TearDownWeb()
        {
            if (Db == null) return;
            try
            {
                // Solo borra filas de las cuentas únicas creadas por ESTA prueba.
                foreach (string login in users)
                {
                    Db.Database.ExecuteSqlCommand("DELETE FROM VALORACION WHERE Login_Vendedor_Valorado=@p0 OR Login_Usuario_Valorante=@p0", login);
                    Db.Database.ExecuteSqlCommand("DELETE FROM REPORTE WHERE Login_Usuario=@p0 OR ID_Comentario IN (SELECT ID_Comentario FROM COMENTARIO WHERE Login_Autor=@p0 OR ID_Producto IN (SELECT ID_Producto FROM PRODUCTO WHERE Login_Vendedor=@p0))", login);
                    Db.Database.ExecuteSqlCommand("DELETE FROM COMENTARIO_ETIQUETA WHERE ID_Comentario IN (SELECT ID_Comentario FROM COMENTARIO WHERE Login_Autor=@p0 OR ID_Producto IN (SELECT ID_Producto FROM PRODUCTO WHERE Login_Vendedor=@p0))", login);
                    Db.Database.ExecuteSqlCommand("DELETE FROM COMENTARIO WHERE Login_Autor=@p0 OR ID_Producto IN (SELECT ID_Producto FROM PRODUCTO WHERE Login_Vendedor=@p0)", login);
                    Db.Database.ExecuteSqlCommand("DELETE FROM PRODUCTO WHERE Login_Vendedor=@p0", login);
                }
                foreach (string login in users) Db.Database.ExecuteSqlCommand("DELETE FROM USUARIO WHERE Login=@p0", login);
            }
            finally { Kernel.Dispose(); }
        }

        protected string RegisterThroughWeb(string returnUrl = null)
        {
            string login = "web_" + Guid.NewGuid().ToString("N");
            users.Add(login);
            Browser.Get("Pages/User/Register.aspx" + (returnUrl == null ? "" : "?ReturnUrl=" + HttpUtility.UrlEncode(returnUrl)));
            Browser.Post("btnRegister", new Dictionary<string, string> {
                {"txtLogin", login}, {"txtPassword", Password}, {"txtConfirmPassword", Password}, {"txtFirstName", "Nombre"},
                {"txtLastName", "Apellidos"}, {"txtEmail", login + "@example.com"},
                {"ddlLanguage", "es"}, {"ddlCountry", "ES"} });
            Assert.IsTrue(Kernel.Get<IUsuarioService>().UserExists(login), Browser.Html);
            return login;
        }
    }

    public sealed class Browser
    {
        public CookieContainer Cookies = new CookieContainer();
        public string Html { get; private set; }
        public Uri Current { get; private set; }
        public Uri Root { get; private set; }
        public Browser(Uri root) { Root = root; }
        public void Get(string path) { Send(new Uri(Root, path), null); }
        private void Send(Uri url, string body)
        {
            for (int redirects = 0; redirects < 10; redirects++)
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.CookieContainer = Cookies;
                request.AllowAutoRedirect = false;
                request.Timeout = 60000;
                request.Headers[HttpRequestHeader.AcceptLanguage] = "es-ES";
                if (body != null)
                {
                    request.Method = "POST";
                    request.ContentType = "application/x-www-form-urlencoded";
                    byte[] data = Encoding.UTF8.GetBytes(body);
                    request.ContentLength = data.Length;
                    using (var stream = request.GetRequestStream()) stream.Write(data, 0, data.Length);
                }
                HttpWebResponse response;
                try { response = (HttpWebResponse)request.GetResponse(); }
                catch (WebException e)
                {
                    using (var reader = new StreamReader(e.Response.GetResponseStream()))
                        Assert.Fail(url + " devolvió error HTTP: " + reader.ReadToEnd());
                    throw;
                }
                using (response)
                {
                    if ((int)response.StatusCode >= 300 && (int)response.StatusCode < 400)
                    {
                        url = new Uri(url, response.Headers["Location"]);
                        Assert.AreEqual(Root.Authority, url.Authority, "Redirección fuera de la aplicación.");
                        body = null;
                        continue;
                    }
                    Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
                    Current = url;
                    using (var reader = new StreamReader(response.GetResponseStream())) Html = reader.ReadToEnd();
                    return;
                }
            }
            Assert.Fail("Bucle de redirecciones.");
        }
        private static string Attr(string tag, string name)
        {
            Match m = Regex.Match(tag, "\\b" + name + "=\"([^\"]*)\"", RegexOptions.IgnoreCase);
            return m.Success ? HttpUtility.HtmlDecode(m.Groups[1].Value) : null;
        }
        public void Post(string button, IDictionary<string, string> values = null)
        {
            var form = new Dictionary<string, string>();
            var names = new Dictionary<string, string>();
            foreach (Match m in Regex.Matches(Html, "<(?:input|select|textarea)\\b[^>]*>", RegexOptions.IgnoreCase))
            {
                string tag = m.Value, name = Attr(tag, "name"), type = Attr(tag, "type");
                if (name == null) continue;
                names[name.Split('$').Last()] = name;
                if (type == "hidden" || type == "text" || type == "password") form[name] = Attr(tag, "value") ?? "";
            }
            foreach (Match m in Regex.Matches(Html, "<select\\b[^>]*>.*?</select>", RegexOptions.Singleline | RegexOptions.IgnoreCase))
            {
                string name = Attr(m.Value, "name");
                Match option = Regex.Match(m.Value, "<option[^>]*selected[^>]*>", RegexOptions.IgnoreCase);
                if (!option.Success) option = Regex.Match(m.Value, "<option[^>]*>", RegexOptions.IgnoreCase);
                if (name != null && option.Success) form[name] = Attr(option.Value, "value") ?? "";
            }
            if (values != null) foreach (var value in values)
            {
                Assert.IsTrue(names.ContainsKey(value.Key), "Falta control " + value.Key + " en " + Current);
                if (value.Value != null) form[names[value.Key]] = value.Value;
                else form.Remove(names[value.Key]);
            }
            if (names.ContainsKey(button)) form[names[button]] = button;
            else
            {
                Match link = Regex.Match(HttpUtility.HtmlDecode(Html), "__doPostBack\\('([^']*" + Regex.Escape(button) + ")',''\\)");
                Assert.IsTrue(link.Success, "Falta botón " + button);
                form["__EVENTTARGET"] = link.Groups[1].Value;
                form["__EVENTARGUMENT"] = "";
            }
            Send(Current, String.Join("&", form.Select(x => HttpUtility.UrlEncode(x.Key) + "=" + HttpUtility.UrlEncode(x.Value))));
        }
        public void KeepOnlyPersistentCookies()
        {
            var fresh = new CookieContainer();
            foreach (Cookie cookie in Cookies.GetCookies(Root))
                if (cookie.Expires != DateTime.MinValue && cookie.Expires > DateTime.Now) fresh.Add(Root, cookie);
            Cookies = fresh;
        }
    }
}
