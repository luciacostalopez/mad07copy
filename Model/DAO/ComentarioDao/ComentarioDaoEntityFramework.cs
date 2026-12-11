using Es.Udc.DotNet.ModelUtil.Dao;
using System.Collections.Generic;
using System.Linq;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.ComentarioDao
{
    /// <summary>Persiste comentarios con Entity Framework.</summary>
    public class ComentarioDaoEntityFramework : GenericDaoEntityFramework<COMENTARIO, int>, IComentarioDao
    {
        /// <inheritdoc />
        public List<COMENTARIO> FindByProductId(int productId)
        {
            return Context.Set<COMENTARIO>()
                .Where(comentario => comentario.ID_Producto == productId)
                .OrderByDescending(comentario => comentario.Fecha)
                .ThenByDescending(comentario => comentario.ID_Comentario)
                .ToList();
        }

        /// <inheritdoc />
        public bool ExistsByProductAndAuthor(int productId, string authorLogin)
        {
            return Context.Set<COMENTARIO>().Any(comentario =>
                comentario.ID_Producto == productId &&
                comentario.Login_Autor == authorLogin);
        }

        /// <inheritdoc />
        public List<int> FindProductIdsWithComments(IList<int> productIds)
        {
            if (productIds == null || productIds.Count == 0)
                return new List<int>();

            return Context.Set<COMENTARIO>()
                .Where(comentario => productIds.Contains(comentario.ID_Producto))
                .Select(comentario => comentario.ID_Producto)
                .Distinct()
                .ToList();
        }

        /// <inheritdoc />
        public void AddTag(int commentId, ETIQUETA etiqueta)
        {
            COMENTARIO comentario = Find(commentId);
            Context.Entry(comentario).Collection(c => c.ETIQUETA).Load();
            if (!comentario.ETIQUETA.Any(existing => existing.Nombre_Etiqueta == etiqueta.Nombre_Etiqueta))
            {
                comentario.ETIQUETA.Add(etiqueta);
                Update(comentario);
            }
        }

        /// <inheritdoc />
        public void RemoveTags(int commentId)
        {
            COMENTARIO comentario = Find(commentId);
            Context.Entry(comentario).Collection(c => c.ETIQUETA).Load();
            comentario.ETIQUETA.Clear();
        }
    }
}
