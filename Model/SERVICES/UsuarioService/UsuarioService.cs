using System;
using System.Data.Entity.Infrastructure;
using SqlException = System.Data.SqlClient.SqlException;
using System.Net.Mail;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.Transactions;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService.Util;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService
{
    /// <summary>Adapta los casos de uso de MiniPortal a USUARIO y su clave Login.</summary>
    public class UsuarioService : IUsuarioService
    {
        /// <summary>DAO proporcionado por Ninject.</summary>
        [Inject]
        public IUsuarioDao UsuarioDao { private get; set; }

        /// <inheritdoc />
        [Transactional]
        public string RegisterUser(string login, string clearPassword, UsuarioDetails details)
        {
            ValidateLogin(login);
            ValidatePassword(clearPassword, "clearPassword");
            ValidateDetails(details);

            if (UsuarioDao.Exists(login))
                throw new DuplicateInstanceException(login, typeof(USUARIO).FullName);

            var usuario = new USUARIO
            {
                Login = login,
                Contrasena = PasswordHasher.Hash(clearPassword)
            };
            CopyDetails(details, usuario);

            try
            {
                UsuarioDao.Create(usuario);
            }
            catch (DbUpdateException exception)
            {
                // La clave primaria también protege frente a altas simultáneas.
                var sqlException = exception.GetBaseException() as SqlException;
                if (sqlException != null && (sqlException.Number == 2601 || sqlException.Number == 2627))
                    throw new DuplicateInstanceException(login, typeof(USUARIO).FullName);
                throw;
            }
            return usuario.Login;
        }

        /// <inheritdoc />
        [Transactional]
        public UsuarioDetails FindUserDetails(string login)
        {
            ValidateLogin(login);
            USUARIO usuario = UsuarioDao.Find(login);
            return new UsuarioDetails(usuario.Nombre, usuario.Apellidos, usuario.Correo,
                usuario.Idioma, usuario.Pais);
        }

        /// <inheritdoc />
        [Transactional]
        public void UpdateUserDetails(string login, UsuarioDetails details)
        {
            ValidateLogin(login);
            ValidateDetails(details);
            USUARIO usuario = UsuarioDao.Find(login);
            CopyDetails(details, usuario);
            UsuarioDao.Update(usuario);
        }

        /// <inheritdoc />
        [Transactional]
        public void ChangePassword(string login, string oldClearPassword, string newClearPassword)
        {
            ValidateLogin(login);
            ValidatePassword(oldClearPassword, "oldClearPassword");
            ValidatePassword(newClearPassword, "newClearPassword");
            USUARIO usuario = UsuarioDao.Find(login);
            if (!PasswordHasher.Verify(oldClearPassword, usuario.Contrasena))
                throw new IncorrectPasswordException(usuario.Login);

            usuario.Contrasena = PasswordHasher.Hash(newClearPassword);
            UsuarioDao.Update(usuario);
        }

        /// <inheritdoc />
        [Transactional]
        public LoginResult Login(string login, string clearPassword)
        {
            ValidateLogin(login);
            ValidatePassword(clearPassword, "clearPassword");
            USUARIO usuario = UsuarioDao.Find(login);
            if (!PasswordHasher.Verify(clearPassword, usuario.Contrasena))
                throw new IncorrectPasswordException(usuario.Login);

            return new LoginResult(usuario.Login, usuario.Nombre, usuario.Idioma, usuario.Pais);
        }

        /// <inheritdoc />
        [Transactional]
        public bool UserExists(string login)
        {
            ValidateLogin(login);
            return UsuarioDao.Exists(login);
        }

        private static void ValidateLogin(string login)
        {
            ValidateRequiredText(login, 50, "login");
            if (login != login.Trim())
                throw new ArgumentException("El login no puede comenzar ni terminar con espacios.", "login");
        }

        private static void ValidatePassword(string password, string parameter)
        {
            if (String.IsNullOrWhiteSpace(password))
                throw new ArgumentException("La contraseña no puede estar vacía.", parameter);
        }

        private static void ValidateRequiredText(string value, int maxLength, string parameter)
        {
            if (String.IsNullOrWhiteSpace(value) || value.Length > maxLength)
                throw new ArgumentException("El campo es obligatorio y admite hasta " + maxLength + " caracteres.", parameter);
        }

        private static void ValidateDetails(UsuarioDetails details)
        {
            if (details == null)
                throw new ArgumentNullException("details");
            ValidateRequiredText(details.Nombre, 100, "Nombre");
            ValidateRequiredText(details.Apellidos, 100, "Apellidos");
            ValidateRequiredText(details.Correo, 100, "Correo");
            try
            {
                if (new MailAddress(details.Correo).Address != details.Correo)
                    throw new FormatException();
            }
            catch (FormatException)
            {
                throw new ArgumentException("La dirección de correo no es válida.", "Correo");
            }
            if (details.Idioma != null && details.Idioma.Length > 50)
                throw new ArgumentException("El idioma admite hasta 50 caracteres.", "Idioma");
            if (details.Pais != null && details.Pais.Length > 50)
                throw new ArgumentException("El país admite hasta 50 caracteres.", "Pais");
        }

        private static void CopyDetails(UsuarioDetails details, USUARIO usuario)
        {
            usuario.Nombre = details.Nombre;
            usuario.Apellidos = details.Apellidos;
            usuario.Correo = details.Correo;
            usuario.Idioma = details.Idioma;
            usuario.Pais = details.Pais;
        }
    }
}
