using System;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using Es.Udc.DotNet.PracticaMAD.Model;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Test
{
    [TestClass]
    public class ProductoServiceTest
    {
        private IKernel kernel;
        private DbContext context;
        private IProductoService service;
        private TransactionScope transaction;
        private string keyword;
        private string vendedor;
        private static readonly DateTime FechaAlta = new DateTime(2026, 10, 1, 12, 0, 0);

        [TestInitialize]
        public void Initialize()
        {
            transaction = new TransactionScope(TransactionScopeOption.RequiresNew,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted });
            kernel = TestManager.ConfigureNInjectKernel();
            context = kernel.Get<DbContext>();
            context.Database.Connection.Open();
            context.Configuration.LazyLoadingEnabled = false;
            service = kernel.Get<IProductoService>();
            keyword = "producto" + Guid.NewGuid().ToString("N");
            vendedor = "vendedor_" + Guid.NewGuid().ToString("N");
            // Datos de catálogo: buscar no requiere iniciar sesión ni invocar el servicio de usuarios.
            context.Set<USUARIO>().Add(new USUARIO
            {
                Login = vendedor, Contrasena = "No se usa para autenticar",
                Nombre = "Vendedor", Apellidos = "De prueba", Correo = "vendedor@example.com"
            });
            context.SaveChanges();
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

        private PRODUCTO AddProduct(string nombre, string descripcion = null)
        {
            var producto = new PRODUCTO
            {
                Nombre = nombre, Categoria = CategoriaEnum.Electronica, Fecha_Alta = FechaAlta,
                Login_Vendedor = vendedor, Descripcion = descripcion
            };
            context.Set<PRODUCTO>().Add(producto);
            context.SaveChanges();
            return producto;
        }

        private void DetachEntities()
        {
            foreach (var entry in context.ChangeTracker.Entries().ToList())
                entry.State = EntityState.Detached;
        }

        private void AssertInvalidKeyword(string invalid)
        {
            try
            {
                service.SearchProducts(invalid, 0, 10);
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual("keyword", exception.ParamName);
                return;
            }
            Assert.Fail("Se esperaba ArgumentException para la palabra de búsqueda.");
        }

        [TestMethod]
        public void SearchMatchesPartOfNameAndReturnsRequiredFields()
        {
            PRODUCTO producto = AddProduct("Antes " + keyword + " después");
            DetachEntities();
            var results = service.SearchProducts(keyword, 0, 10).Products;
            Assert.AreEqual(1, results.Count);
            ProductoSummary actual = results.Single();
            Assert.AreEqual(producto.ID_Producto, actual.IdProducto);
            Assert.AreEqual(producto.Nombre, actual.Nombre);
            Assert.AreEqual(CategoriaEnum.Electronica, actual.Categoria);
            Assert.AreEqual("Electronica", actual.NombreCategoria);
            Assert.AreEqual(FechaAlta, actual.FechaAlta);
            Assert.AreEqual(vendedor, actual.LoginVendedor);
            Assert.IsFalse(actual.TieneComentarios);
        }

        [TestMethod]
        public void SearchIgnoresCaseInBothDirections()
        {
            PRODUCTO lower = AddProduct(keyword.ToLowerInvariant());
            PRODUCTO upper = AddProduct(keyword.ToUpperInvariant());
            DetachEntities();
            int[] expected = new[] { lower.ID_Producto, upper.ID_Producto };
            CollectionAssert.AreEquivalent(expected,
                service.SearchProducts(keyword.ToLowerInvariant(), 0, 10).Products.Select(p => p.IdProducto).ToArray());
            CollectionAssert.AreEquivalent(expected,
                service.SearchProducts(keyword.ToUpperInvariant(), 0, 10).Products.Select(p => p.IdProducto).ToArray());
        }

        [TestMethod]
        public void SearchOnlyMatchesNameAndNotDescription()
        {
            AddProduct("Otro nombre " + Guid.NewGuid().ToString("N"), keyword);
            DetachEntities();
            Assert.AreEqual(0, service.SearchProducts(keyword, 0, 10).Products.Count);
        }

        [TestMethod]
        public void SearchWithoutMatchesReturnsEmptyList()
        {
            Assert.AreEqual(0, service.SearchProducts(keyword, 0, 10).Products.Count);
        }

        [TestMethod]
        public void SearchTrimsOuterWhitespace()
        {
            PRODUCTO producto = AddProduct(keyword);
            DetachEntities();
            Assert.AreEqual(producto.ID_Producto,
                service.SearchProducts(" \t" + keyword + "\r\n", 0, 10).Products.Single().IdProducto);
        }

        [TestMethod]
        public void SearchOrdersByNameAndThenId()
        {
            PRODUCTO last = AddProduct("Z " + keyword);
            PRODUCTO first = AddProduct("A " + keyword);
            PRODUCTO second = AddProduct("A " + keyword);
            DetachEntities();
            CollectionAssert.AreEqual(new[] { first.ID_Producto, second.ID_Producto, last.ID_Producto },
                service.SearchProducts(keyword, 0, 10).Products.Select(p => p.IdProducto).ToArray());
        }

        [TestMethod]
        public void SearchIndicatesWhichProductsHaveCommentsWithoutDuplicates()
        {
            PRODUCTO withComments = AddProduct("Con comentarios " + keyword);
            PRODUCTO withoutComments = AddProduct("Sin comentarios " + keyword);
            string otherAuthor = "autor_" + Guid.NewGuid().ToString("N");
            context.Set<USUARIO>().Add(new USUARIO
            {
                Login = otherAuthor, Contrasena = "No se usa para autenticar",
                Nombre = "Autor", Apellidos = "De prueba", Correo = otherAuthor + "@example.com"
            });
            context.SaveChanges();
            for (int i = 0; i < 2; i++)
                context.Set<COMENTARIO>().Add(new COMENTARIO
                {
                    ID_Producto = withComments.ID_Producto, Login_Autor = i == 0 ? vendedor : otherAuthor,
                    Texto = "Comentario " + i, Fecha = FechaAlta.AddDays(1)
                });
            context.SaveChanges();
            DetachEntities();
            var results = service.SearchProducts(keyword, 0, 10).Products;
            Assert.AreEqual(2, results.Count);
            Assert.IsTrue(results.Single(p => p.IdProducto == withComments.ID_Producto).TieneComentarios);
            Assert.IsFalse(results.Single(p => p.IdProducto == withoutComments.ID_Producto).TieneComentarios);
        }

        [TestMethod]
        public void SearchTreatsSqlWildcardsAsLiteralText()
        {
            foreach (string character in new[] { "%", "_", "[" })
            {
                string literal = keyword + character;
                PRODUCTO expected = AddProduct(literal);
                AddProduct(keyword + "otro");
                DetachEntities();
                Assert.AreEqual(expected.ID_Producto, service.SearchProducts(literal, 0, 10).Products.Single().IdProducto);
            }
        }

        [TestMethod]
        public void SearchRejectsEmptyOrMultipleKeywords()
        {
            foreach (string invalid in new[] { null, "", " \t\n", "dos palabras", "dos\tpalabras", "dos\npalabras" })
                AssertInvalidKeyword(invalid);
        }

        // Comprueba paginas consecutivas, ultima parcial, limite exacto y fuera de rango.
        [TestMethod]
        public void SearchPaginatesWithoutRepeatingOrOmittingProducts()
        {
            int[] expected = Enumerable.Range(0, 5)
                .Select(index => AddProduct(keyword).ID_Producto).ToArray();
            DetachEntities();

            for (int startIndex = 0; startIndex <= 6; startIndex += 2)
            {
                ProductBlock block = service.SearchProducts(keyword, startIndex, 2);
                CollectionAssert.AreEqual(expected.Skip(startIndex).Take(2).ToArray(),
                    block.Products.Select(product => product.IdProducto).ToArray());
                Assert.AreEqual(startIndex + 2 < expected.Length, block.ExistMoreItems);
            }

            ProductBlock exact = service.SearchProducts(keyword, 0, 5);
            Assert.AreEqual(5, exact.Products.Count);
            Assert.IsFalse(exact.ExistMoreItems);
            ProductBlock empty = service.SearchProducts(keyword + "sincoincidencias", 0, 2);
            Assert.AreEqual(0, empty.Products.Count);
            Assert.IsFalse(empty.ExistMoreItems);
        }

        // Comprueba que los limites invalidos se rechazan con el parametro correcto.
        [TestMethod]
        public void SearchRejectsInvalidPagination()
        {
            foreach (int[] limits in new[] { new[] { -1, 2 }, new[] { 0, 0 },
                new[] { 0, -1 }, new[] { 0, Int32.MaxValue } })
            {
                try
                {
                    service.SearchProducts(keyword, limits[0], limits[1]);
                    Assert.Fail("Se esperaba ArgumentOutOfRangeException.");
                }
                catch (ArgumentOutOfRangeException exception)
                {
                    Assert.AreEqual(limits[0] < 0 ? "startIndex" : "count", exception.ParamName);
                }
            }
        }

        // Verifica que ni el primer resultado ni los aciertos de cache comparten su lista.
        [TestMethod]
        public void SearchProtectsCachedPagesFromCallerChanges()
        {
            PRODUCTO first = AddProduct(keyword);
            PRODUCTO second = AddProduct(keyword);
            DetachEntities();

            ProductBlock initial = service.SearchProducts(keyword, 0, 1);
            initial.Products.Clear();
            ProductBlock cached = service.SearchProducts(keyword, 0, 1);
            Assert.AreEqual(first.ID_Producto, cached.Products.Single().IdProducto);
            Assert.IsTrue(cached.ExistMoreItems);
            cached.Products.Clear();
            Assert.AreEqual(first.ID_Producto,
                service.SearchProducts(keyword, 0, 1).Products.Single().IdProducto);

            ProductBlock next = service.SearchProducts(keyword, 1, 1);
            Assert.AreEqual(second.ID_Producto, next.Products.Single().IdProducto);
            Assert.IsFalse(next.ExistMoreItems);
        }

        [TestMethod]
        public void SearchCachesFiveMostRecentlyUsedQueries()
        {
            string[] keywords = Enumerable.Range(0, 6)
                .Select(index => keyword + "_" + index)
                .ToArray();
            foreach (string searchKeyword in keywords)
                AddProduct(searchKeyword);
            DetachEntities();

            for (int i = 0; i < 5; i++)
                Assert.AreEqual(1, service.SearchProducts(keywords[i], 0, 10).Products.Count);

            AddProduct(keywords[0]);
            AddProduct(keywords[1]);
            DetachEntities();

            Assert.AreEqual(1, service.SearchProducts(keywords[0].ToUpperInvariant(), 0, 10).Products.Count);
            Assert.AreEqual(1, service.SearchProducts(keywords[5], 0, 10).Products.Count);
            Assert.AreEqual(1, service.SearchProducts(keywords[0], 0, 10).Products.Count);
            Assert.AreEqual(2, service.SearchProducts(keywords[1], 0, 10).Products.Count);
        }
    }
}
