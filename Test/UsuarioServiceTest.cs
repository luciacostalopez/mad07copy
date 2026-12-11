using System;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Test
{
    [TestClass]
    public class UsuarioServiceTest
    {
        private const string Password = "Clave de prueba 123!";
        private IKernel kernel;
        private IUsuarioService service;
        private IUsuarioDao dao;
        private DbContext context;
        private TransactionScope transaction;
        private string login;

        [TestInitialize]
        public void Initialize()
        {
            // Un contexto y una conexión por prueba; rollback incluso cuando falla una aserción.
            transaction = new TransactionScope(TransactionScopeOption.RequiresNew,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted });
            kernel = TestManager.ConfigureNInjectKernel();
            context = kernel.Get<DbContext>();
            context.Database.Connection.Open();
            service = kernel.Get<IUsuarioService>();
            dao = kernel.Get<IUsuarioDao>();
            login = "test_" + Guid.NewGuid().ToString("N");
        }

        [TestCleanup]
        public void Cleanup()
        {
            try
            {
                if (kernel != null)
                    TestManager.ClearNInjectKernel(kernel);
            }
            finally
            {
                // No se llama a Complete: los datos de cada prueba se deshacen.
                if (transaction != null)
                    transaction.Dispose();
            }
        }

        private static UsuarioDetails Details()
        {
            return new UsuarioDetails("Ana", "García López", "ana@example.com", "es", "ES");
        }

        private void Register()
        {
            service.RegisterUser(login, Password, Details());
        }

        private USUARIO ReloadUser()
        {
            // Evita que una prueba pase solo porque el objeto cambió en memoria.
            foreach (var entry in context.ChangeTracker.Entries().ToList())
                entry.State = EntityState.Detached;
            return dao.Find(login);
        }

        private static void AssertThrows<T>(Action action) where T : Exception
        {
            try
            {
                action();
            }
            catch (T)
            {
                return;
            }
            Assert.Fail("Se esperaba " + typeof(T).Name);
        }

        [TestMethod]
        public void RegisterUserPersistsProfileAndHashesPassword()
        {
            Assert.AreEqual(login, service.RegisterUser(login, Password, Details()));
            USUARIO usuario = ReloadUser();
            Assert.AreEqual(login, usuario.Login);
            Assert.AreEqual("Ana", usuario.Nombre);
            Assert.AreEqual("García López", usuario.Apellidos);
            Assert.AreEqual("ana@example.com", usuario.Correo);
            Assert.AreEqual("es", usuario.Idioma);
            Assert.AreEqual("ES", usuario.Pais);
            Assert.AreNotEqual(Password, usuario.Contrasena);
            Assert.IsTrue(usuario.Contrasena.Length <= 255);
            Assert.AreEqual(login, service.Login(login, Password).Login);
        }

        [TestMethod]
        public void RegisterUserAllowsOptionalPreferencesAndSharedEmail()
        {
            Register();
            string otherLogin = "test_" + Guid.NewGuid().ToString("N");
            service.RegisterUser(otherLogin, Password,
                new UsuarioDetails("Otra", "Persona", "ana@example.com", null, null));
            UsuarioDetails actual = service.FindUserDetails(otherLogin);
            Assert.IsNull(actual.Idioma);
            Assert.IsNull(actual.Pais);
        }

        [TestMethod]
        public void SamePasswordUsesDifferentHashesForEachUser()
        {
            Register();
            string otherLogin = "test_" + Guid.NewGuid().ToString("N");
            service.RegisterUser(otherLogin, Password, Details());
            Assert.AreNotEqual(dao.Find(login).Contrasena, dao.Find(otherLogin).Contrasena);
            Assert.AreEqual(otherLogin, service.Login(otherLogin, Password).Login);
        }

        [TestMethod]
        public void RegisterDuplicateLoginFails()
        {
            Register();
            AssertThrows<DuplicateInstanceException>(() => service.RegisterUser(login, Password, Details()));
        }

        [TestMethod]
        public void FindUserDetailsReturnsProfile()
        {
            Register();
            ReloadUser();
            UsuarioDetails actual = service.FindUserDetails(login);
            Assert.AreEqual("Ana", actual.Nombre);
            Assert.AreEqual("García López", actual.Apellidos);
            Assert.AreEqual("ana@example.com", actual.Correo);
            Assert.AreEqual("es", actual.Idioma);
            Assert.AreEqual("ES", actual.Pais);
        }

        [TestMethod]
        public void FindMissingUserFails()
        {
            AssertThrows<InstanceNotFoundException>(() => service.FindUserDetails(login));
        }

        [TestMethod]
        public void UpdateProfilePersistsChangesAndPreservesCredentials()
        {
            Register();
            string originalHash = dao.Find(login).Contrasena;
            service.UpdateUserDetails(login,
                new UsuarioDetails("Eva", "Pérez", "eva@example.com", "gl", "ES"));
            USUARIO actual = ReloadUser();
            Assert.AreEqual(login, actual.Login);
            Assert.AreEqual(originalHash, actual.Contrasena);
            Assert.AreEqual("Eva", actual.Nombre);
            Assert.AreEqual("Pérez", actual.Apellidos);
            Assert.AreEqual("eva@example.com", actual.Correo);
            Assert.AreEqual("gl", actual.Idioma);
            Assert.AreEqual("ES", actual.Pais);
            Assert.AreEqual("Eva", service.Login(login, Password).Nombre);
        }

        [TestMethod]
        public void UpdateMissingUserFails()
        {
            AssertThrows<InstanceNotFoundException>(() => service.UpdateUserDetails(login, Details()));
        }

        [TestMethod]
        public void LoginReturnsIdentityAndPreferences()
        {
            Register();
            LoginResult result = service.Login(login, Password);
            Assert.AreEqual(login, result.Login);
            Assert.AreEqual("Ana", result.Nombre);
            Assert.AreEqual("es", result.Idioma);
            Assert.AreEqual("ES", result.Pais);
        }

        [TestMethod]
        public void LoginWithWrongPasswordFails()
        {
            Register();
            AssertThrows<IncorrectPasswordException>(() => service.Login(login, "Otra contraseña"));
        }

        [TestMethod]
        public void LoginDoesNotAcceptTheStoredHashAsPassword()
        {
            Register();
            string storedHash = dao.Find(login).Contrasena;
            AssertThrows<IncorrectPasswordException>(() => service.Login(login, storedHash));
        }

        [TestMethod]
        public void LoginWithMalformedStoredHashFails()
        {
            Register();
            USUARIO usuario = dao.Find(login);
            usuario.Contrasena = "PBKDF2-SHA256$600000$invalid$invalid";
            dao.Update(usuario);
            AssertThrows<IncorrectPasswordException>(() => service.Login(login, Password));
        }

        [TestMethod]
        public void LoginForMissingUserFails()
        {
            AssertThrows<InstanceNotFoundException>(() => service.Login(login, Password));
        }

        [TestMethod]
        public void ChangePasswordPersistsNewPasswordAndRejectsOldPassword()
        {
            Register();
            string oldHash = dao.Find(login).Contrasena;
            service.ChangePassword(login, Password, "Nueva contraseña 456!");
            Assert.AreNotEqual(oldHash, ReloadUser().Contrasena);
            Assert.AreEqual(login, service.Login(login, "Nueva contraseña 456!").Login);
            AssertThrows<IncorrectPasswordException>(() => service.Login(login, Password));
        }

        [TestMethod]
        public void ChangePasswordWithWrongCurrentPasswordFails()
        {
            Register();
            AssertThrows<IncorrectPasswordException>(() =>
                service.ChangePassword(login, "Incorrecta", "Nueva contraseña"));
        }

        [TestMethod]
        public void ChangePasswordForMissingUserFails()
        {
            AssertThrows<InstanceNotFoundException>(() =>
                service.ChangePassword(login, Password, "Nueva contraseña"));
        }

        [TestMethod]
        public void UserExistsDistinguishesRegisteredAndMissingUsers()
        {
            Assert.IsFalse(service.UserExists(login));
            Register();
            Assert.IsTrue(service.UserExists(login));
        }

        [TestMethod]
        public void RegisterRejectsInvalidLogins()
        {
            foreach (string invalid in new[] { null, "", " ", " login", "login ", new string('x', 51) })
                AssertThrows<ArgumentException>(() => service.RegisterUser(invalid, Password, Details()));
        }

        [TestMethod]
        public void RegisterRejectsEmptyPassword()
        {
            AssertThrows<ArgumentException>(() => service.RegisterUser(login, " ", Details()));
        }

        [TestMethod]
        public void RegisterRejectsInvalidDetails()
        {
            var invalidProfiles = new[]
            {
                null,
                new UsuarioDetails("", "Apellidos", "ana@example.com", null, null),
                new UsuarioDetails("Ana", " ", "ana@example.com", null, null),
                new UsuarioDetails(new string('a', 101), "Apellidos", "ana@example.com", null, null),
                new UsuarioDetails("Ana", new string('a', 101), "ana@example.com", null, null),
                new UsuarioDetails("Ana", "Apellidos", "no-es-correo", null, null),
                new UsuarioDetails("Ana", "Apellidos", new string('a', 100) + "@example.com", null, null),
                new UsuarioDetails("Ana", "Apellidos", "ana@example.com", new string('a', 51), null),
                new UsuarioDetails("Ana", "Apellidos", "ana@example.com", null, new string('a', 51))
            };
            foreach (UsuarioDetails invalid in invalidProfiles)
                AssertThrows<ArgumentException>(() => service.RegisterUser(login, Password, invalid));
        }

        [TestMethod]
        public void UpdateRejectsInvalidDetails()
        {
            Register();
            AssertThrows<ArgumentException>(() => service.UpdateUserDetails(login,
                new UsuarioDetails("Ana", "Apellidos", "correo-invalido", null, null)));
        }

        [TestMethod]
        public void ChangePasswordRejectsEmptyNewPassword()
        {
            Register();
            AssertThrows<ArgumentException>(() => service.ChangePassword(login, Password, ""));
        }
    }
}
