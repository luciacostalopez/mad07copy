using System;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ReporteDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Test
{
    [TestClass]
    public class ReporteServiceTest
    {
        private const string Password = "Clave de prueba 123!";
        private IKernel kernel;
        private IReporteService service;
        private IReporteDao reporteDao;
        private IComentarioService comentarioService;
        private IUsuarioService usuarioService;
        private DbContext context;
        private TransactionScope transaction;
        private string authorLogin;
        private string firstReporterLogin;
        private string secondReporterLogin;
        private int productId;

        [TestInitialize]
        public void Initialize()
        {
            transaction = new TransactionScope(TransactionScopeOption.RequiresNew,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted });
            kernel = TestManager.ConfigureNInjectKernel();
            context = kernel.Get<DbContext>();
            context.Database.Connection.Open();
            service = kernel.Get<IReporteService>();
            reporteDao = kernel.Get<IReporteDao>();
            comentarioService = kernel.Get<IComentarioService>();
            usuarioService = kernel.Get<IUsuarioService>();
            authorLogin = NewLogin();
            firstReporterLogin = NewLogin();
            secondReporterLogin = NewLogin();
            Register(authorLogin);
            Register(firstReporterLogin);
            Register(secondReporterLogin);
            productId = CreateProduct(authorLogin);
        }

        [TestCleanup]
        public void Cleanup()
        {
            try
            {
                if (kernel != null)
                    TestManager.ClearNInjectKernel(kernel);
            }
            finally
            {
                if (transaction != null)
                    transaction.Dispose();
            }
        }

        [TestMethod]
        public void ReportCommentPersistsEachReason()
        {
            MotivoEnum[] reasons = { MotivoEnum.Spam, MotivoEnum.Ofensivo, MotivoEnum.Inapropiado };

            foreach (MotivoEnum reason in reasons)
            {
                int commentId = comentarioService.AddComment(authorLogin,
                    CreateProduct(authorLogin), "Comentario de prueba");
                service.ReportComment(firstReporterLogin, commentId, reason);

                REPORTE actual = context.Set<REPORTE>().Single(reporte =>
                    reporte.ID_Comentario == commentId && reporte.Login_Usuario == firstReporterLogin);
                Assert.AreEqual(reason, actual.Motivo);
            }
        }

        [TestMethod]
        public void ReportCommentRejectsDuplicateBySameUser()
        {
            int commentId = AddComment();
            service.ReportComment(firstReporterLogin, commentId, MotivoEnum.Spam);
            Assert.AreEqual(1, reporteDao.CountByComment(commentId));

            AssertThrows<DuplicateReportException>(
                () => service.ReportComment(firstReporterLogin, commentId, MotivoEnum.Ofensivo));
        }

        [TestMethod]
        public void ReportCommentRejectsMissingUserAndComment()
        {
            int commentId = AddComment();

            AssertThrows<InstanceNotFoundException>(
                () => service.ReportComment(NewLogin(), commentId, MotivoEnum.Spam));
            AssertThrows<InstanceNotFoundException>(
                () => service.ReportComment(firstReporterLogin, Int32.MaxValue, MotivoEnum.Spam));
        }

        [TestMethod]
        public void ReportCommentRejectsInvalidLoginIdAndReason()
        {
            int commentId = AddComment();

            AssertThrows<ArgumentException>(
                () => service.ReportComment(" " + firstReporterLogin, commentId, MotivoEnum.Spam));
            AssertThrows<ArgumentException>(
                () => service.ReportComment(firstReporterLogin, 0, MotivoEnum.Spam));
            AssertThrows<ArgumentException>(
                () => service.ReportComment(firstReporterLogin, commentId, (MotivoEnum)99));
        }

        [TestMethod]
        public void CommentEntersReviewAfterThreeDistinctReporters()
        {
            int commentId = AddComment();
            string thirdReporterLogin = NewLogin();
            Register(thirdReporterLogin);

            service.ReportComment(firstReporterLogin, commentId, MotivoEnum.Spam);
            Assert.IsFalse(service.IsCommentUnderReview(commentId));
            service.ReportComment(secondReporterLogin, commentId, MotivoEnum.Ofensivo);
            Assert.IsFalse(service.IsCommentUnderReview(commentId));
            service.ReportComment(thirdReporterLogin, commentId, MotivoEnum.Inapropiado);

            Assert.AreEqual(3, service.ReportsRequiredForReview);
            Assert.AreEqual(3, reporteDao.CountByComment(commentId));
            Assert.IsTrue(service.IsCommentUnderReview(commentId));
        }

        [TestMethod]
        public void ReviewQueryRejectsMissingComment()
        {
            AssertThrows<ArgumentException>(() => service.IsCommentUnderReview(0));
            AssertThrows<InstanceNotFoundException>(() => service.IsCommentUnderReview(Int32.MaxValue));
        }

        [TestMethod]
        public void CommentInReviewCannotBeUpdated()
        {
            int commentId = AddComment();
            COMENTARIO comment = context.Set<COMENTARIO>().Find(commentId);
            PutCommentUnderReview(commentId);

            AssertThrows<CommentUnderReviewException>(
                () => comentarioService.UpdateComment(authorLogin, commentId, "No permitido"));
            Assert.AreEqual("Comentario de prueba", comment.Texto);
        }

        [TestMethod]
        public void CommentInReviewCannotBeDeleted()
        {
            int commentId = AddComment();
            COMENTARIO comment = context.Set<COMENTARIO>().Find(commentId);
            PutCommentUnderReview(commentId);

            AssertThrows<CommentUnderReviewException>(
                () => comentarioService.DeleteComment(authorLogin, commentId));
            Assert.AreEqual(EntityState.Unchanged, context.Entry(comment).State);
        }

        [TestMethod]
        public void DeleteCommentRemovesReportsAndTagAssociationsBeforeReview()
        {
            int commentId = AddComment();
            var etiqueta = new ETIQUETA { Nombre_Etiqueta = "test_" + Guid.NewGuid().ToString("N") };
            context.Set<ETIQUETA>().Add(etiqueta);
            context.SaveChanges();
            context.Set<COMENTARIO>().Find(commentId).ETIQUETA.Add(etiqueta);
            context.SaveChanges();
            service.ReportComment(firstReporterLogin, commentId, MotivoEnum.Spam);
            service.ReportComment(secondReporterLogin, commentId, MotivoEnum.Ofensivo);

            comentarioService.DeleteComment(authorLogin, commentId);

            Assert.AreEqual(0, reporteDao.CountByComment(commentId));
            Assert.IsNull(context.Set<COMENTARIO>().AsNoTracking()
                .SingleOrDefault(comentario => comentario.ID_Comentario == commentId));
            ETIQUETA etiquetaReloaded = context.Set<ETIQUETA>()
                .Include(item => item.COMENTARIO)
                .Single(item => item.Nombre_Etiqueta == etiqueta.Nombre_Etiqueta);
            Assert.AreEqual(0, etiquetaReloaded.COMENTARIO.Count);
        }

        private int AddComment()
        {
            return comentarioService.AddComment(authorLogin, productId, "Comentario de prueba");
        }

        private void PutCommentUnderReview(int commentId)
        {
            string thirdReporterLogin = NewLogin();
            Register(thirdReporterLogin);
            service.ReportComment(firstReporterLogin, commentId, MotivoEnum.Spam);
            service.ReportComment(secondReporterLogin, commentId, MotivoEnum.Ofensivo);
            service.ReportComment(thirdReporterLogin, commentId, MotivoEnum.Inapropiado);
        }

        private void Register(string login)
        {
            usuarioService.RegisterUser(login, Password,
                new UsuarioDetails("Ana", "García", login + "@example.com", null, null));
        }

        private int CreateProduct(string sellerLogin)
        {
            var product = new PRODUCTO
            {
                Nombre = "Producto de prueba",
                Categoria = CategoriaEnum.Electronica,
                Fecha_Alta = DateTime.Now,
                Login_Vendedor = sellerLogin
            };
            context.Set<PRODUCTO>().Add(product);
            context.SaveChanges();
            return product.ID_Producto;
        }

        private static string NewLogin()
        {
            return "report_" + Guid.NewGuid().ToString("N");
        }

        private static void AssertThrows<T>(Action action) where T : Exception
        {
            try
            {
                action();
            }
            catch (T)
            {
                return;
            }
            Assert.Fail("Se esperaba " + typeof(T).Name);
        }
    }
}
