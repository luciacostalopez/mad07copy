using System;
using System.Runtime.Serialization;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService.Exceptions
{
    /// <summary>El comentario está en revisión y no puede modificarse ni eliminarse.</summary>
    [Serializable]
    public class CommentUnderReviewException : Exception
    {
        /// <summary>Identificador del comentario en revisión.</summary>
        public int CommentId { get; private set; }

        /// <summary>Construye la excepción para el comentario indicado.</summary>
        public CommentUnderReviewException(int commentId)
            : base("El comentario está en revisión y no puede modificarse ni eliminarse.")
        {
            CommentId = commentId;
        }

        /// <summary>Restaura una excepción serializada.</summary>
        protected CommentUnderReviewException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            CommentId = info.GetInt32("CommentId");
        }

        /// <summary>Conserva el identificador al serializar la excepción.</summary>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("CommentId", CommentId);
        }
    }
}
