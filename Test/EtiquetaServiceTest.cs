using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Test
{
    [TestClass]
    public class EtiquetaServiceTest
    {
        private IKernel kernel;
        private DbContext context;
        private IEtiquetaService service;
        private TransactionScope transaction;
        private int commentId;
        private string tagName;

        [TestInitialize]
        public void Initialize()
        {
            transaction = new TransactionScope(TransactionScopeOption.RequiresNew,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted });
            kernel = TestManager.ConfigureNInjectKernel();
            context = kernel.Get<DbContext>();
            context.Database.Connection.Open();
            context.Configuration.LazyLoadingEnabled = false;
            service = kernel.Get<IEtiquetaService>();
            string login = "tag_" + Guid.NewGuid().ToString("N");
            tagName = "tag_" + Guid.NewGuid().ToString("N");
            context.Set<USUARIO>().Add(new USUARIO
            {
                Login = login, Contrasena = "No se usa para autenticar",
                Nombre = "Usuario", Apellidos = "Prueba", Correo = "tag@example.com"
            });
            var product = new PRODUCTO
            {
                Nombre = "Producto", Categoria = CategoriaEnum.Electronica,
                Fecha_Alta = DateTime.Now, Login_Vendedor = login
            };
            context.Set<PRODUCTO>().Add(product);
            context.SaveChanges();
            var comment = new COMENTARIO
            {
                Texto = "Comentario", Fecha = DateTime.Now,
                ID_Producto = product.ID_Producto, Login_Autor = login
            };
            context.Set<COMENTARIO>().Add(comment);
            context.SaveChanges();
            commentId = comment.ID_Comentario;
            DetachEntities();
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
        public void TagCommentNormalizesNamesAndAvoidsDuplicatesWithoutLazyLoading()
        {
            service.TagComment(commentId, new List<string> { " " + tagName.ToUpperInvariant() + " ", tagName, " " });
            DetachEntities();
            service.TagComment(commentId, new List<string> { tagName, tagName + "_otra" });
            DetachEntities();

            var comment = context.Set<COMENTARIO>().Include(c => c.ETIQUETA).Single(c => c.ID_Comentario == commentId);
            CollectionAssert.AreEquivalent(new[] { tagName, tagName + "_otra" },
                comment.ETIQUETA.Select(e => e.Nombre_Etiqueta).ToArray());
            Assert.AreEqual(1, context.Set<ETIQUETA>().Count(e => e.Nombre_Etiqueta == tagName));
        }

        [TestMethod]
        [ExpectedException(typeof(InstanceNotFoundException))]
        public void TagCommentRejectsMissingComment()
        {
            service.TagComment(Int32.MaxValue, new List<string> { tagName });
        }

        private void DetachEntities()
        {
            foreach (var entry in context.ChangeTracker.Entries().ToList())
                entry.State = EntityState.Detached;
        }
    }
}
