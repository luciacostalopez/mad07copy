using System;
using System.Data.Entity.Infrastructure;
using SqlException = System.Data.SqlClient.SqlException;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.Transactions;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ComentarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ReporteDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService.Exceptions;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService
{
    /// <summary>Aplica las reglas de duplicidad y moderación colaborativa.</summary>
    public class ReporteService : IReporteService
    {
        private const int ReviewThreshold = 3;

        /// <summary>DAO proporcionado por Ninject.</summary>
        [Inject]
        public IReporteDao ReporteDao { private get; set; }

        /// <summary>DAO proporcionado por Ninject.</summary>
        [Inject]
        public IComentarioDao ComentarioDao { private get; set; }

        /// <summary>DAO proporcionado por Ninject.</summary>
        [Inject]
        public IUsuarioDao UsuarioDao { private get; set; }

        /// <inheritdoc />
        public int ReportsRequiredForReview
        {
            get { return ReviewThreshold; }
        }

        /// <inheritdoc />
        [Transactional]
        public void ReportComment(string userLogin, int commentId, MotivoEnum reason)
        {
            ValidateLogin(userLogin);
            ValidateCommentId(commentId);
            if (!Enum.IsDefined(typeof(MotivoEnum), reason))
                throw new ArgumentException("El motivo del reporte no es válido.", "reason");

            UsuarioDao.Find(userLogin);
            ComentarioDao.Find(commentId);

            if (ReporteDao.ExistsByCommentAndUser(commentId, userLogin))
                throw new DuplicateReportException(commentId, userLogin);

            var reporte = new REPORTE
            {
                ID_Comentario = commentId,
                Login_Usuario = userLogin,
                Motivo = reason
            };

            try
            {
                ReporteDao.Create(reporte);
            }
            catch (DbUpdateException exception)
            {
                SqlException sqlException = exception.GetBaseException() as SqlException;
                if (sqlException != null && (sqlException.Number == 2601 || sqlException.Number == 2627))
                    throw new DuplicateReportException(commentId, userLogin);
                throw;
            }
        }

        /// <inheritdoc />
        [Transactional]
        public bool IsCommentUnderReview(int commentId)
        {
            ValidateCommentId(commentId);
            ComentarioDao.Find(commentId);
            return ReporteDao.CountByComment(commentId) >= ReviewThreshold;
        }

        private static void ValidateLogin(string login)
        {
            if (String.IsNullOrWhiteSpace(login) || login.Length > 50 || login != login.Trim())
                throw new ArgumentException("El login es obligatorio y admite hasta 50 caracteres.", "userLogin");
        }

        private static void ValidateCommentId(int commentId)
        {
            if (commentId <= 0)
                throw new ArgumentException("El identificador del comentario debe ser positivo.", "commentId");
        }
    }
}
