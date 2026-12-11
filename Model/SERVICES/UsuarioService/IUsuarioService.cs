using System;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService.Exceptions;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService
{
    /// <summary>Registro, edición del perfil y autenticación, independientes de HTTP.</summary>
    public interface IUsuarioService
    {
        /// <summary>Registra un usuario y devuelve su login.</summary>
        /// <exception cref="DuplicateInstanceException">El login ya está registrado.</exception>
        /// <exception cref="ArgumentException">Hay datos obligatorios vacíos, demasiado largos o inválidos.</exception>
        string RegisterUser(string login, string clearPassword, UsuarioDetails details);

        /// <summary>Consulta los datos del perfil sin devolver credenciales.</summary>
        /// <exception cref="InstanceNotFoundException">El usuario no existe.</exception>
        /// <exception cref="ArgumentException">El login no es válido.</exception>
        UsuarioDetails FindUserDetails(string login);

        /// <summary>Modifica los datos del perfil conservando el login y la contraseña.</summary>
        /// <exception cref="InstanceNotFoundException">El usuario no existe.</exception>
        /// <exception cref="ArgumentException">El login o los datos del perfil no son válidos.</exception>
        void UpdateUserDetails(string login, UsuarioDetails details);

        /// <summary>Cambia la contraseña tras comprobar la anterior.</summary>
        /// <exception cref="InstanceNotFoundException">El usuario no existe.</exception>
        /// <exception cref="IncorrectPasswordException">La contraseña anterior no coincide.</exception>
        /// <exception cref="ArgumentException">El login o alguna contraseña están vacíos o no son válidos.</exception>
        void ChangePassword(string login, string oldClearPassword, string newClearPassword);

        /// <summary>Autentica con la contraseña en claro y devuelve la identidad del usuario.</summary>
        /// <exception cref="InstanceNotFoundException">El usuario no existe.</exception>
        /// <exception cref="IncorrectPasswordException">La contraseña no coincide.</exception>
        /// <exception cref="ArgumentException">El login o la contraseña no son válidos.</exception>
        LoginResult Login(string login, string clearPassword);

        /// <summary>Indica si el login está registrado.</summary>
        /// <exception cref="ArgumentException">El login no es válido.</exception>
        bool UserExists(string login);
    }
}
