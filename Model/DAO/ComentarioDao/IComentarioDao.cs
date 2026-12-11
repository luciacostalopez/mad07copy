using Es.Udc.DotNet.ModelUtil.Dao;
using System.Collections.Generic;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.ComentarioDao
{
    /// <summary>Operaciones de persistencia de comentarios.</summary>
    public interface IComentarioDao : IGenericDao<COMENTARIO, int>
    {
        /// <summary>Busca los comentarios de un producto, del más reciente al más antiguo.</summary>
        List<COMENTARIO> FindByProductId(int productId);
        /// <summary>Comprueba si un usuario ya ha comentado en un producto.</summary>
        bool ExistsByProductAndAuthor(int productId, string authorLogin);

        /// <summary>Devuelve los productos de la lista que tienen al menos un comentario.</summary>
        List<int> FindProductIdsWithComments(IList<int> productIds);

        /// <summary>Asocia una etiqueta existente al comentario, sin duplicar la relación.</summary>
        void AddTag(int commentId, ETIQUETA etiqueta);

        /// <summary>Desvincula las etiquetas; los cambios se guardan al eliminar el comentario.</summary>
        void RemoveTags(int commentId);
    }
}
