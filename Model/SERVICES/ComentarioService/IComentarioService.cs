using System;
using System.Collections.Generic;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService.Exceptions;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService
{
    /// <summary>Alta, modificación y eliminación de comentarios de productos.</summary>
    public interface IComentarioService
    {
        /// <summary>Devuelve los comentarios de un producto, del más reciente al más antiguo.</summary>
        /// <exception cref="ArgumentException">El identificador del producto no es positivo.</exception>
        List<ComentarioSummary> FindCommentsByProduct(int productId);

        /// <summary>Añade un comentario y devuelve el identificador generado.</summary>
        /// <exception cref="ArgumentException">El login, producto o texto no son válidos.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">No existe el usuario o el producto.</exception>
        /// <exception cref="DuplicateCommentException">El autor ya tiene un comentario en ese producto.</exception>
        int AddComment(string authorLogin, int productId, string text);

        /// <summary>Modifica el texto de un comentario propio.</summary>
        /// <exception cref="ArgumentException">El login, identificador o texto no son válidos.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">No existe el usuario o el comentario.</exception>
        /// <exception cref="UnauthorizedAccessException">El comentario pertenece a otro usuario.</exception>
        /// <exception cref="CommentUnderReviewException">El comentario está en revisión.</exception>
        void UpdateComment(string authorLogin, int commentId, string text);

        /// <summary>Elimina un comentario propio.</summary>
        /// <exception cref="ArgumentException">El login o identificador no son válidos.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">No existe el usuario o el comentario.</exception>
        /// <exception cref="UnauthorizedAccessException">El comentario pertenece a otro usuario.</exception>
        /// <exception cref="CommentUnderReviewException">El comentario está en revisión.</exception>
        void DeleteComment(string authorLogin, int commentId);
    }
}
