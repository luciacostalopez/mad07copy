using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService
{
    /// <summary>Datos editables del perfil. No contiene credenciales ni cambia el login.</summary>
    [Serializable]
    public sealed class UsuarioDetails
    {
        /// <summary>Nombre del usuario.</summary>
        public string Nombre { get; private set; }
        /// <summary>Apellidos del usuario.</summary>
        public string Apellidos { get; private set; }
        /// <summary>Dirección de correo electrónico.</summary>
        public string Correo { get; private set; }
        /// <summary>Idioma preferido, opcional.</summary>
        public string Idioma { get; private set; }
        /// <summary>País, opcional.</summary>
        public string Pais { get; private set; }

        /// <summary>Construye los datos de un perfil.</summary>
        public UsuarioDetails(string nombre, string apellidos, string correo,
            string idioma, string pais)
        {
            Nombre = nombre;
            Apellidos = apellidos;
            Correo = correo;
            Idioma = idioma;
            Pais = pais;
        }
    }
}
