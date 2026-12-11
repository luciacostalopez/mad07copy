using System;
using System.Runtime.Serialization;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService.Exceptions
{
    /// <summary>La contraseña proporcionada no coincide con la del usuario.</summary>
    [Serializable]
    public class IncorrectPasswordException : Exception
    {
        /// <summary>Login del usuario cuya autenticación ha fallado.</summary>
        public string Login { get; private set; }

        /// <summary>Construye el error sin incluir la contraseña.</summary>
        public IncorrectPasswordException(string login)
            : base("Contraseña incorrecta para el usuario: " + login)
        {
            Login = login;
        }

        /// <summary>Restaura una excepción serializada.</summary>
        protected IncorrectPasswordException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            Login = info.GetString("Login");
        }

        /// <summary>Conserva el login al serializar la excepción.</summary>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("Login", Login);
        }
    }
}
