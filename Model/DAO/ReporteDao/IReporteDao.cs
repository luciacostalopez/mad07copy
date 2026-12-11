using System.Collections.Generic;
using Es.Udc.DotNet.ModelUtil.Dao;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.ReporteDao
{
    /// <summary>Operaciones de persistencia de reportes de comentarios.</summary>
    public interface IReporteDao : IGenericDao<REPORTE, int>
    {
        /// <summary>Indica si el usuario ya reportó el comentario.</summary>
        bool ExistsByCommentAndUser(int commentId, string userLogin);

        /// <summary>Devuelve el número de reportes del comentario.</summary>
        int CountByComment(int commentId);

        /// <summary>Busca los identificadores de comentarios que alcanzaron el umbral.</summary>
        List<int> FindCommentIdsUnderReview(IList<int> commentIds, int threshold);

        /// <summary>Elimina los reportes asociados a un comentario antes de borrarlo.</summary>
        void DeleteByComment(int commentId);
    }
}
