using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ComentarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ReporteDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Test
{
    [TestClass]
    public class ComentarioServiceTest
    {
        private const string Password = "Clave de prueba 123!";
        private IKernel kernel;
        private IComentarioService service;
        private IComentarioDao comentarioDao;
        private IReporteService reporteService;
        private IReporteDao reporteDao;
        private IUsuarioService usuarioService;
        private DbContext context;
        private TransactionScope transaction;
        private string authorLogin;
        private string otherLogin;
        private int productId;

        [TestInitialize]
        public void Initialize()
        {
            transaction = new TransactionScope(TransactionScopeOption.RequiresNew,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted });
            kernel = TestManager.ConfigureNInjectKernel();
            context = kernel.Get<DbContext>();
            context.Database.Connection.Open();
            service = kernel.Get<IComentarioService>();
            comentarioDao = kernel.Get<IComentarioDao>();
            reporteService = kernel.Get<IReporteService>();
            reporteDao = kernel.Get<IReporteDao>();
            usuarioService = kernel.Get<IUsuarioService>();
            authorLogin = NewLogin();
            otherLogin = NewLogin();
            Register(authorLogin);
            Register(otherLogin);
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
        public void AddCommentPersistsAuthorProductTextAndServerDate()
        {
            DateTime before = DateTime.Now;
            int commentId = service.AddComment(authorLogin, productId, "Comentario de prueba");
            DateTime after = DateTime.Now;

            COMENTARIO actual = ReloadComment(commentId);
            Assert.AreEqual(authorLogin, actual.Login_Autor);
            Assert.AreEqual(productId, actual.ID_Producto);
            Assert.AreEqual("Comentario de prueba", actual.Texto);
            Assert.IsTrue(actual.Fecha >= before.AddSeconds(-1) && actual.Fecha <= after.AddSeconds(1));
        }

        [TestMethod]
        public void AddCommentRejectsDuplicateCommentBySameUserAndProduct()
        {
            // Primer comentario exitoso
            service.AddComment(authorLogin, productId, "Primero");

            // El segundo comentario en el mismo producto debe lanzar la excepción
            AssertThrows<DuplicateCommentException>(
                () => service.AddComment(authorLogin, productId, "Segundo"));
        }

        [TestMethod]
        public void AddCommentAllowsSameAuthorOnDifferentProducts()
        {
            int otherProductId = CreateProduct(authorLogin);
            service.AddComment(authorLogin, productId, "Primero");
            service.AddComment(authorLogin, otherProductId, "Otro producto");
            Assert.AreEqual(1, service.FindCommentsByProduct(productId).Count);
            Assert.AreEqual(1, service.FindCommentsByProduct(otherProductId).Count);
        }

        [TestMethod]
        public void DeleteCommentAllowsAuthorToCommentAgain()
        {
            int oldId = service.AddComment(authorLogin, productId, "Anterior");
            service.DeleteComment(authorLogin, oldId);
            int newId = service.AddComment(authorLogin, productId, "Nuevo");
            Assert.AreNotEqual(oldId, newId);
            Assert.AreEqual(newId, service.FindCommentsByProduct(productId).Single().IdComentario);
        }

        [TestMethod]
        public void DatabaseRejectsDuplicateCommentWithoutServiceCheck()
        {
            service.AddComment(authorLogin, productId, "Primero");
            try
            {
                context.Database.ExecuteSqlCommand(
                    "INSERT INTO COMENTARIO (ID_Producto, Login_Autor, Texto, Fecha) VALUES (@p0, @p1, @p2, @p3)",
                    productId, authorLogin, "Duplicado", DateTime.Now);
                Assert.Fail("La base de datos debe impedir comentarios duplicados.");
            }
            catch (System.Data.SqlClient.SqlException exception)
            {
                Assert.AreEqual(2627, exception.Number);
                StringAssert.Contains(exception.Message, "UQ_Comentario_Unico");
            }
        }

        [TestMethod]
        public void AddCommentRejectsMissingUserAndProduct()
        {
            AssertThrows<InstanceNotFoundException>(
                () => service.AddComment(NewLogin(), productId, "Comentario"));
            AssertThrows<InstanceNotFoundException>(
                () => service.AddComment(authorLogin, Int32.MaxValue, "Comentario"));
        }

        [TestMethod]
        public void AddCommentRejectsInvalidTextAndProductId()
        {
            AssertThrows<ArgumentException>(() => service.AddComment(authorLogin, productId, null));
            AssertThrows<ArgumentException>(() => service.AddComment(authorLogin, productId, "  "));
            AssertThrows<ArgumentException>(() => service.AddComment(authorLogin, productId, new string('x', 2001)));
            AssertThrows<ArgumentException>(() => service.AddComment(authorLogin, 0, "Comentario"));
        }

        [TestMethod]
        public void AddCommentAcceptsTextAtMaximumLength()
        {
            string text = new string('x', 2000);

            int commentId = service.AddComment(authorLogin, productId, text);

            Assert.AreEqual(text, ReloadComment(commentId).Texto);
        }

        [TestMethod]
        public void UpdateCommentChangesTextAndPreservesAuthorAndDate()
        {
            int commentId = service.AddComment(authorLogin, productId, "Original");
            COMENTARIO before = ReloadComment(commentId);

            service.UpdateComment(authorLogin, commentId, "Actualizado");

            COMENTARIO actual = ReloadComment(commentId);
            Assert.AreEqual("Actualizado", actual.Texto);
            Assert.AreEqual(authorLogin, actual.Login_Autor);
            Assert.AreEqual(before.Fecha, actual.Fecha);
        }

        [TestMethod]
        public void UpdateCommentRejectsOtherAuthorWithoutChangingComment()
        {
            int commentId = service.AddComment(authorLogin, productId, "Original");
            COMENTARIO actual = ReloadComment(commentId);

            AssertThrows<UnauthorizedAccessException>(
                () => service.UpdateComment(otherLogin, commentId, "No permitido"));
            Assert.AreEqual("Original", actual.Texto);
        }

        [TestMethod]
        public void UpdateCommentRejectsInvalidText()
        {
            int commentId = service.AddComment(authorLogin, productId, "Original");

            AssertThrows<ArgumentException>(
                () => service.UpdateComment(authorLogin, commentId, new string('x', 2001)));
        }

        [TestMethod]
        public void UpdateCommentRejectsMissingComment()
        {
            AssertThrows<InstanceNotFoundException>(
                () => service.UpdateComment(authorLogin, Int32.MaxValue, "Comentario"));
        }

        [TestMethod]
        public void DeleteCommentRemovesCommentByAuthor()
        {
            int commentId = service.AddComment(authorLogin, productId, "A eliminar");

            service.DeleteComment(authorLogin, commentId);

            Assert.IsFalse(comentarioDao.Exists(commentId));
        }

        [TestMethod]
        public void DeleteCommentRemovesUnloadedTagLinksAndReportsButPreservesSharedTag()
        {
            int commentId = service.AddComment(authorLogin, productId, "A eliminar");
            int otherCommentId = service.AddComment(otherLogin, productId, "Conservar");
            string tagName = "tag_" + Guid.NewGuid().ToString("N");
            var tag = new ETIQUETA { Nombre_Etiqueta = tagName };
            comentarioDao.Find(commentId).ETIQUETA.Add(tag);
            comentarioDao.Find(otherCommentId).ETIQUETA.Add(tag);
            context.SaveChanges();
            reporteService.ReportComment(otherLogin, commentId, MotivoEnum.Spam);
            context.Configuration.LazyLoadingEnabled = false;
            foreach (var entry in context.ChangeTracker.Entries().ToList())
                entry.State = EntityState.Detached;

            service.DeleteComment(authorLogin, commentId);

            Assert.IsFalse(comentarioDao.Exists(commentId));
            Assert.AreEqual(0, reporteDao.CountByComment(commentId));
            Assert.IsTrue(context.Set<ETIQUETA>().Any(e => e.Nombre_Etiqueta == tagName));
            var remaining = comentarioDao.Find(otherCommentId);
            context.Entry(remaining).Collection(c => c.ETIQUETA).Load();
            Assert.AreEqual(tagName, remaining.ETIQUETA.Single().Nombre_Etiqueta);
        }

        [TestMethod]
        public void DeleteCommentRejectsOtherAuthorAndMissingComment()
        {
            int commentId = service.AddComment(authorLogin, productId, "Conservar");

            AssertThrows<UnauthorizedAccessException>(() => service.DeleteComment(otherLogin, commentId));
            AssertThrows<InstanceNotFoundException>(() => service.DeleteComment(authorLogin, Int32.MaxValue));
            Assert.IsTrue(comentarioDao.Exists(commentId));
        }

        [TestMethod]
        public void FindCommentsByProductReturnsEmptyListWhenNoCommentsExist()
        {
            Assert.AreEqual(0, service.FindCommentsByProduct(productId).Count);
            Assert.AreEqual(0, service.FindCommentsByProduct(Int32.MaxValue).Count);
        }

        [TestMethod]
        public void FindCommentsByProductReturnsSummaryInDescendingDateOrder()
        {
            int olderId = service.AddComment(authorLogin, productId, "Antiguo");
            int newerId = service.AddComment(otherLogin, productId, "Reciente");
            DateTime olderDate = new DateTime(2026, 1, 1, 12, 0, 0);
            DateTime newerDate = new DateTime(2026, 1, 2, 12, 0, 0);
            SetCommentDate(olderId, olderDate);
            SetCommentDate(newerId, newerDate);

            List<ComentarioSummary> actual = service.FindCommentsByProduct(productId);

            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(newerId, actual[0].IdComentario);
            Assert.AreEqual(otherLogin, actual[0].LoginAutor);
            Assert.AreEqual("Reciente", actual[0].Texto);
            Assert.AreEqual(newerDate, actual[0].Fecha);
            Assert.IsFalse(actual[0].EnRevision);
            Assert.AreEqual(olderId, actual[1].IdComentario);
            Assert.AreEqual(authorLogin, actual[1].LoginAutor);
            Assert.AreEqual("Antiguo", actual[1].Texto);
            Assert.AreEqual(olderDate, actual[1].Fecha);
            Assert.IsFalse(actual[1].EnRevision);
        }

        [TestMethod]
        public void FindCommentsByProductMarksCommentsUnderReview()
        {
            int commentId = service.AddComment(authorLogin, productId, "Marcado");
            string thirdLogin = NewLogin();
            usuarioService.RegisterUser(thirdLogin, Password,
                new UsuarioDetails("Luis", "Pérez", thirdLogin + "@example.com", null, null));
            reporteService.ReportComment(otherLogin, commentId, MotivoEnum.Spam);
            reporteService.ReportComment(thirdLogin, commentId, MotivoEnum.Ofensivo);
            string fourthLogin = NewLogin();
            usuarioService.RegisterUser(fourthLogin, Password,
                new UsuarioDetails("Eva", "López", fourthLogin + "@example.com", null, null));
            reporteService.ReportComment(fourthLogin, commentId, MotivoEnum.Inapropiado);

            ComentarioSummary actual = service.FindCommentsByProduct(productId).Single();

            Assert.IsTrue(actual.EnRevision);
            Assert.AreEqual("Marcado", actual.Texto);
            Assert.AreEqual(authorLogin, actual.LoginAutor);
        }

        [TestMethod]
        public void FindCommentsByProductRejectsInvalidProductId()
        {
            AssertThrows<ArgumentException>(() => service.FindCommentsByProduct(0));
        }

        private void SetCommentDate(int commentId, DateTime date)
        {
            COMENTARIO comentario = comentarioDao.Find(commentId);
            comentario.Fecha = date;
            comentarioDao.Update(comentario);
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

        private COMENTARIO ReloadComment(int commentId)
        {
            foreach (var entry in context.ChangeTracker.Entries().ToList())
                entry.State = EntityState.Detached;
            return comentarioDao.Find(commentId);
        }

        private static string NewLogin()
        {
            return "comment_" + Guid.NewGuid().ToString("N");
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
