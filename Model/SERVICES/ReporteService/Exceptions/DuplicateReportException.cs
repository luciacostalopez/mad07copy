using System;
using System.Runtime.Serialization;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService.Exceptions
{
    /// <summary>El usuario ya ha reportado este comentario.</summary>
    [Serializable]
    public class DuplicateReportException : Exception
    {
        /// <summary>Identificador del comentario que ya fue reportado.</summary>
        public int CommentId { get; private set; }

        /// <summary>Login del usuario que ya reportó el comentario.</summary>
        public string UserLogin { get; private set; }

        /// <summary>Construye la excepción con el usuario y comentario duplicados.</summary>
        public DuplicateReportException(int commentId, string userLogin)
            : base("El usuario ya ha reportado el comentario.")
        {
            CommentId = commentId;
            UserLogin = userLogin;
        }

        /// <summary>Restaura una excepción serializada.</summary>
        protected DuplicateReportException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            CommentId = info.GetInt32("CommentId");
            UserLogin = info.GetString("UserLogin");
        }

        /// <summary>Conserva los datos del reporte al serializar la excepción.</summary>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("CommentId", CommentId);
            info.AddValue("UserLogin", UserLogin);
        }
    }
}
