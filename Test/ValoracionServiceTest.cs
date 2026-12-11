using System;
using System.Data.Entity;
using SqlException = System.Data.SqlClient.SqlException;
using System.Linq;
using System.Transactions;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Test
{
    [TestClass]
    public class ValoracionServiceTest
    {
        private IKernel kernel;
        private IValoracionService service;
        private DbContext context;
        private TransactionScope transaction;
        private string seller;
        private string buyer;
        private int productId;

        [TestInitialize]
        public void Initialize()
        {
            transaction = new TransactionScope(TransactionScopeOption.RequiresNew,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted });
            kernel = TestManager.ConfigureNInjectKernel();
            context = kernel.Get<DbContext>();
            context.Database.Connection.Open();
            service = kernel.Get<IValoracionService>();
            seller = CreateUser();
            buyer = CreateUser();
            productId = CreateProduct();
        }

        [TestCleanup]
        public void Cleanup()
        {
            try
            {
                if (kernel != null) TestManager.ClearNInjectKernel(kernel);
            }
            finally
            {
                if (transaction != null) transaction.Dispose();
            }
        }

        [TestMethod]
        public void RateSellerPersistsRatingAndDerivesSellerFromProduct()
        {
            DateTime before = DateTime.Now;
            int id = service.RateSeller(productId, buyer, 4, "Buen vendedor");
            VALORACION actual = context.Set<VALORACION>().AsNoTracking().Single(v => v.ID_Valoracion == id);
            Assert.AreEqual(productId, actual.ID_Producto);
            Assert.AreEqual(buyer, actual.Login_Usuario_Valorante);
            Assert.AreEqual(seller, actual.Login_Vendedor_Valorado);
            Assert.AreEqual(4, actual.Puntuacion);
            Assert.AreEqual("Buen vendedor", actual.Texto_Comentario);
            Assert.IsTrue(actual.Fecha >= before.AddSeconds(-1) && actual.Fecha <= DateTime.Now.AddSeconds(1));
        }

        [TestMethod]
        public void RateSellerRejectsSameUserAndProduct()
        {
            service.RateSeller(productId, buyer, 4, "Primera");
            DuplicateRatingException exception = AssertThrows<DuplicateRatingException>(
                () => service.RateSeller(productId, buyer, 5, "Repetida"));
            Assert.AreEqual(productId, exception.ProductId);
            Assert.AreEqual(buyer, exception.LoginValorante);
        }

        [TestMethod]
        public void RateSellerAllowsSameUserOnDifferentProductsAndCalculatesSummary()
        {
            service.RateSeller(productId, buyer, 4, "Bien");
            service.RateSeller(CreateProduct(), buyer, 5, "Excelente");
            RatingSummaryDetails summary = service.GetSellerRatingSummary(seller);
            Assert.AreEqual(2, summary.TotalRatings);
            Assert.AreEqual(4.5, summary.AverageRating);
            Assert.AreEqual(2, service.GetSellerRatingsPaged(seller, 0, 10).Count);
        }

        [TestMethod]
        public void RateSellerAllowsDifferentUsersOnSameProduct()
        {
            service.RateSeller(productId, buyer, 1, null);
            service.RateSeller(productId, CreateUser(), 5, null);
            Assert.AreEqual(2, service.GetSellerRatingSummary(seller).TotalRatings);
            Assert.AreEqual(3.0, service.GetSellerRatingSummary(seller).AverageRating);
        }

        [TestMethod]
        public void CommentAndRatingAreIndependentInEitherOrder()
        {
            IComentarioService comments = kernel.Get<IComentarioService>();
            comments.AddComment(buyer, productId, "Comentario del producto");
            service.RateSeller(productId, buyer, 4, "Valoración del vendedor");
            int secondProduct = CreateProduct();
            service.RateSeller(secondProduct, buyer, 5, null);
            comments.AddComment(buyer, secondProduct, "También puedo comentar");
            Assert.AreEqual(1, comments.FindCommentsByProduct(productId).Count);
            Assert.AreEqual(1, comments.FindCommentsByProduct(secondProduct).Count);
            Assert.AreEqual(2, service.GetSellerRatingSummary(seller).TotalRatings);
        }

        [TestMethod]
        public void DatabaseRejectsDuplicateRatingWithoutServiceCheck()
        {
            service.RateSeller(productId, buyer, 4, null);
            SqlException exception = AssertThrows<SqlException>(() => context.Database.ExecuteSqlCommand(
                "INSERT INTO VALORACION (ID_Producto, Login_Usuario_Valorante, Login_Vendedor_Valorado, Puntuacion, Fecha) VALUES (@p0, @p1, @p2, @p3, @p4)",
                productId, buyer, seller, 5, DateTime.Now));
            Assert.AreEqual(2627, exception.Number);
            StringAssert.Contains(exception.Message, "UQ_Valoracion_Unica");
        }

        [TestMethod]
        public void RatingSummaryIsEmptyWithoutRatings()
        {
            RatingSummaryDetails summary = service.GetSellerRatingSummary(seller);
            Assert.AreEqual(0, summary.TotalRatings);
            Assert.AreEqual(0.0, summary.AverageRating);
            Assert.AreEqual(0, service.GetSellerRatingsPaged(seller, 0, 10).Count);
        }

        [TestMethod]
        public void RateSellerRejectsInvalidInput()
        {
            AssertThrows<ArgumentException>(() => service.RateSeller(0, buyer, 4, null));
            AssertThrows<ArgumentException>(() => service.RateSeller(productId, " ", 4, null));
            AssertThrows<ArgumentException>(() => service.RateSeller(productId, buyer, 0, null));
            AssertThrows<ArgumentException>(() => service.RateSeller(productId, buyer, 6, null));
            AssertThrows<ArgumentException>(() => service.RateSeller(productId, buyer, 4, new string('x', 2001)));
        }

        [TestMethod]
        public void RateSellerRejectsMissingUserAndProduct()
        {
            AssertThrows<InstanceNotFoundException>(() => service.RateSeller(productId, "missing_" + Guid.NewGuid().ToString("N"), 4, null));
            AssertThrows<InstanceNotFoundException>(() => service.RateSeller(Int32.MaxValue, buyer, 4, null));
        }

        private string CreateUser()
        {
            string login = "rating_" + Guid.NewGuid().ToString("N");
            context.Set<USUARIO>().Add(new USUARIO
            {
                Login = login, Contrasena = "No se usa para autenticar", Nombre = "Usuario",
                Apellidos = "De prueba", Correo = login + "@example.com"
            });
            context.SaveChanges();
            return login;
        }

        private int CreateProduct()
        {
            var product = new PRODUCTO
            {
                Nombre = "Producto de prueba", Categoria = CategoriaEnum.Electronica,
                Fecha_Alta = DateTime.Now, Login_Vendedor = seller
            };
            context.Set<PRODUCTO>().Add(product);
            context.SaveChanges();
            return product.ID_Producto;
        }

        private static T AssertThrows<T>(Action action) where T : Exception
        {
            try { action(); }
            catch (T exception) { return exception; }
            Assert.Fail("Se esperaba " + typeof(T).Name);
            return null;
        }
    }
}
