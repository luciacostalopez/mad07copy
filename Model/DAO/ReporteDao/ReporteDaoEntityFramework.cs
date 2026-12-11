using System.Collections.Generic;
using System.Linq;
using Es.Udc.DotNet.ModelUtil.Dao;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.ReporteDao
{
    /// <summary>Persiste y consulta reportes con Entity Framework.</summary>
    public class ReporteDaoEntityFramework : GenericDaoEntityFramework<REPORTE, int>, IReporteDao
    {
        /// <inheritdoc />
        public bool ExistsByCommentAndUser(int commentId, string userLogin)
        {
            return Context.Set<REPORTE>().Any(reporte =>
                reporte.ID_Comentario == commentId && reporte.Login_Usuario == userLogin);
        }

        /// <inheritdoc />
        public int CountByComment(int commentId)
        {
            return Context.Set<REPORTE>()
                .Where(reporte => reporte.ID_Comentario == commentId)
                .Select(reporte => reporte.Login_Usuario)
                .Distinct()
                .Count();
        }

        /// <inheritdoc />
        public List<int> FindCommentIdsUnderReview(IList<int> commentIds, int threshold)
        {
            if (commentIds == null || commentIds.Count == 0)
                return new List<int>();

            return Context.Set<REPORTE>()
                .Where(reporte => commentIds.Contains(reporte.ID_Comentario))
                .GroupBy(reporte => reporte.ID_Comentario)
                .Where(group => group.Select(reporte => reporte.Login_Usuario).Distinct().Count() >= threshold)
                .Select(group => group.Key)
                .ToList();
        }

        /// <inheritdoc />
        public void DeleteByComment(int commentId)
        {
            var reportes = Context.Set<REPORTE>()
                .Where(reporte => reporte.ID_Comentario == commentId)
                .ToList();
            Context.Set<REPORTE>().RemoveRange(reportes);
        }
    }
}
