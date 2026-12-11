using System;
using System.Data.Entity.Infrastructure;
using SqlException = System.Data.SqlClient.SqlException;
using System.Collections.Generic;
using System.Linq;
using Es.Udc.DotNet.ModelUtil.Transactions;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ComentarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ProductoDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ReporteDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService
{
    /// <summary>Aplica las reglas de autoría y validación de comentarios.</summary>
    public class ComentarioService : IComentarioService
    {
        private const int MaxCommentLength = 2000;

        /// <summary>DAO proporcionado por Ninject.</summary>
        [Inject]
        public IComentarioDao ComentarioDao { private get; set; }

        /// <summary>DAO proporcionado por Ninject.</summary>
        [Inject]
        public IUsuarioDao UsuarioDao { private get; set; }

        /// <summary>DAO proporcionado por Ninject.</summary>
        [Inject]
        public IProductoDao ProductoDao { private get; set; }

        /// <summary>Servicio que determina si el comentario alcanzó el umbral de revisión.</summary>
        [Inject]
        public IReporteService ReporteService { private get; set; }

        /// <summary>DAO proporcionado por Ninject para resolver estados de revisión en lote.</summary>
        [Inject]
        public IReporteDao ReporteDao { private get; set; }

        /// <inheritdoc />
        [Transactional]
        public List<ComentarioSummary> FindCommentsByProduct(int productId)
        {
            ValidateProductId(productId);
            List<COMENTARIO> comentarios = ComentarioDao.FindByProductId(productId);
            if (comentarios.Count == 0)
                return new List<ComentarioSummary>();

            var commentIds = comentarios.Select(comentario => comentario.ID_Comentario).ToList();
            var underReviewIds = new HashSet<int>(
                ReporteDao.FindCommentIdsUnderReview(commentIds, ReporteService.ReportsRequiredForReview));

            return comentarios.Select(comentario => new ComentarioSummary(
                comentario.ID_Comentario,
                comentario.Login_Autor,
                comentario.Fecha,
                comentario.Texto,
                underReviewIds.Contains(comentario.ID_Comentario)))
                .ToList();
        }

        /// <inheritdoc />
        [Transactional]
        public int AddComment(string authorLogin, int productId, string text)
        {
            ValidateLogin(authorLogin);
            ValidateProductId(productId);
            ValidateText(text);
            UsuarioDao.Find(authorLogin);

            ProductoDao.Find(productId);

            if (ComentarioDao.ExistsByProductAndAuthor(productId, authorLogin))
                throw new DuplicateCommentException(productId, authorLogin);

            var comentario = new COMENTARIO
            {
                Login_Autor = authorLogin,
                ID_Producto = productId,
                Texto = text,
                Fecha = DateTime.Now
            };
            try
            {
                ComentarioDao.Create(comentario);
            }
            catch (DbUpdateException exception)
            {
                SqlException sqlException = exception.GetBaseException() as SqlException;
                if (sqlException != null && (sqlException.Number == 2601 || sqlException.Number == 2627))
                    throw new DuplicateCommentException(productId, authorLogin);
                throw;
            }
            return comentario.ID_Comentario;
        }

        /// <inheritdoc />
        [Transactional]
        public void UpdateComment(string authorLogin, int commentId, string text)
        {
            ValidateLogin(authorLogin);
            ValidateCommentId(commentId);
            ValidateText(text);
            UsuarioDao.Find(authorLogin);

            COMENTARIO comentario = ComentarioDao.Find(commentId);
            EnsureOwner(authorLogin, comentario);
            EnsureNotUnderReview(commentId);
            comentario.Texto = text;
            ComentarioDao.Update(comentario);
        }

        /// <inheritdoc />
        [Transactional]
        public void DeleteComment(string authorLogin, int commentId)
        {
            ValidateLogin(authorLogin);
            ValidateCommentId(commentId);
            UsuarioDao.Find(authorLogin);

            COMENTARIO comentario = ComentarioDao.Find(commentId);
            EnsureOwner(authorLogin, comentario);
            EnsureNotUnderReview(commentId);
            ComentarioDao.RemoveTags(commentId);
            ReporteDao.DeleteByComment(commentId);
            ComentarioDao.Remove(commentId);
        }

        private static void ValidateLogin(string login)
        {
            if (String.IsNullOrWhiteSpace(login) || login.Length > 50 || login != login.Trim())
                throw new ArgumentException("El login es obligatorio y admite hasta 50 caracteres.", "authorLogin");
        }

        private static void ValidateProductId(int productId)
        {
            if (productId <= 0)
                throw new ArgumentException("El identificador del producto debe ser positivo.", "productId");
        }

        private static void ValidateCommentId(int commentId)
        {
            if (commentId <= 0)
                throw new ArgumentException("El identificador del comentario debe ser positivo.", "commentId");
        }

        private static void ValidateText(string text)
        {
            if (String.IsNullOrWhiteSpace(text) || text.Length > MaxCommentLength)
                throw new ArgumentException("El comentario es obligatorio y admite hasta "
                    + MaxCommentLength + " caracteres.", "text");
        }

        private static void EnsureOwner(string authorLogin, COMENTARIO comentario)
        {
            if (!String.Equals(authorLogin, comentario.Login_Autor, StringComparison.Ordinal))
                throw new UnauthorizedAccessException("Solo el autor puede modificar o eliminar este comentario.");
        }

        private void EnsureNotUnderReview(int commentId)
        {
            if (ReporteService.IsCommentUnderReview(commentId))
                throw new CommentUnderReviewException(commentId);
        }
    }
}
