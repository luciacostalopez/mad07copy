using System;
using System.Runtime.Serialization;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService.Exceptions
{
    /// <summary>El usuario ya ha publicado un comentario para este producto.</summary>
    [Serializable]
    public class DuplicateCommentException : Exception
    {
        /// <summary>Identificador del producto.</summary>
        public int ProductId { get; private set; }

        /// <summary>Login del autor del comentario.</summary>
        public string AuthorLogin { get; private set; }

        /// <summary>Construye la excepción para el producto y autor indicados.</summary>
        public DuplicateCommentException(int productId, string authorLogin)
            : base($"El usuario '{authorLogin}' ya ha comentado el producto con ID {productId}. Solo se permite un comentario por usuario y producto.")
        {
            ProductId = productId;
            AuthorLogin = authorLogin;
        }

        /// <summary>Restaura una excepción serializada.</summary>
        protected DuplicateCommentException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            ProductId = info.GetInt32("ProductId");
            AuthorLogin = info.GetString("AuthorLogin");
        }

        /// <summary>Conserva los datos al serializar la excepción.</summary>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("ProductId", ProductId);
            info.AddValue("AuthorLogin", AuthorLogin);
        }
    }
}