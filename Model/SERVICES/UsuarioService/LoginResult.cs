using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService
{
    /// <summary>Identidad y preferencias para la sesión, sin contraseña ni hash.</summary>
    [Serializable]
    public sealed class LoginResult
    {
        /// <summary>Identificador del usuario autenticado.</summary>
        public string Login { get; private set; }
        /// <summary>Nombre que puede mostrar la web.</summary>
        public string Nombre { get; private set; }
        /// <summary>Idioma preferido, opcional.</summary>
        public string Idioma { get; private set; }
        /// <summary>País, opcional.</summary>
        public string Pais { get; private set; }

        /// <summary>Construye el resultado de una autenticación correcta.</summary>
        public LoginResult(string login, string nombre, string idioma, string pais)
        {
            Login = login;
            Nombre = nombre;
            Idioma = idioma;
            Pais = pais;
        }
    }
}
