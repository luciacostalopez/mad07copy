using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using Es.Udc.DotNet.ModelUtil.Transactions;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ProductoDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ComentarioDao;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService
{
    /// <summary>Valida la búsqueda y prepara los datos que necesita la capa Web.</summary>
    public class ProductoService : IProductoService
    {
        private const int MaxCachedSearches = 5;
        private static readonly MemoryCache SearchCache = new MemoryCache("ProductSearchCache");
        private static readonly LinkedList<string> RecentSearches = new LinkedList<string>();
        private static readonly object CacheLock = new object();

        /// <summary>DAO proporcionado por Ninject.</summary>
        [Inject]
        public IProductoDao ProductoDao { private get; set; }

        /// <summary>DAO para consultar la existencia de comentarios en lote.</summary>
        [Inject]
        public IComentarioDao ComentarioDao { private get; set; }

        /// <inheritdoc />
        [Transactional]
        public ProductBlock SearchProducts(string keyword, int startIndex, int count)
        {
            if (String.IsNullOrWhiteSpace(keyword))
                throw new ArgumentException("Introduce una palabra para buscar.", "keyword");

            keyword = keyword.Trim();
            if (keyword.Any(Char.IsWhiteSpace))
                throw new ArgumentException("La búsqueda debe contener una única palabra.", "keyword");

            // Rechaza limites invalidos y evita desbordar count + 1.
            if (startIndex < 0)
                throw new ArgumentOutOfRangeException("startIndex");
            if (count <= 0 || count == Int32.MaxValue)
                throw new ArgumentOutOfRangeException("count");

            // Modificamos la clave de caché para que cada página sea independiente
            string cacheKey = $"{keyword.ToLowerInvariant()}_{startIndex}_{count}";

            lock (CacheLock)
            {
                var cachedBlock = SearchCache.Get(cacheKey) as ProductBlock;
                if (cachedBlock != null)
                {
                    MarkAsMostRecent(cacheKey);
                    // Devuelve una copia para proteger la lista almacenada en cache.
                    return new ProductBlock(new List<ProductoSummary>(cachedBlock.Products), cachedBlock.ExistMoreItems);
                }
            }

            // El DAO recupera solo la pagina y un elemento extra para detectar la siguiente.
            List<PRODUCTO> productos = ProductoDao.FindByName(keyword, startIndex, count + 1);
            var productIds = productos.Select(producto => producto.ID_Producto).ToList();
            var productsWithComments = new HashSet<int>(
                ComentarioDao.FindProductIdsWithComments(productIds));
            List<ProductoSummary> results = productos
                .Select(producto => new ProductoSummary(producto.ID_Producto, producto.Nombre,
                    producto.Categoria, producto.Fecha_Alta, producto.Login_Vendedor,
                    productsWithComments.Contains(producto.ID_Producto)))
                .ToList();

            // Comprobamos si hay más resultados para habilitar el botón "Siguiente"
            bool existMoreItems = (results.Count == count + 1);

            if (existMoreItems)
            {
                results.RemoveAt(count); // Eliminamos el elemento extra de la lista
            }

            // Envolvemos en el ProductBlock
            ProductBlock block = new ProductBlock(results, existMoreItems);

            lock (CacheLock)
            {
                var cachedBlock = SearchCache.Get(cacheKey) as ProductBlock;
                if (cachedBlock != null)
                {
                    MarkAsMostRecent(cacheKey);
                    // Protege tambien la cache si otra llamada guardo antes esta pagina.
                    return new ProductBlock(new List<ProductoSummary>(cachedBlock.Products), cachedBlock.ExistMoreItems);
                }

                RemoveEvictedSearches();
                // Guarda una copia para que el primer resultado tampoco exponga la cache.
                SearchCache.Set(cacheKey, new ProductBlock(new List<ProductoSummary>(results), existMoreItems), new CacheItemPolicy());
                MarkAsMostRecent(cacheKey);

                while (RecentSearches.Count > MaxCachedSearches)
                {
                    string oldestSearch = RecentSearches.First.Value;
                    RecentSearches.RemoveFirst();
                    SearchCache.Remove(oldestSearch);
                }
            }

            return block;
        }

        private static void MarkAsMostRecent(string cacheKey)
        {
            RecentSearches.Remove(cacheKey);
            RecentSearches.AddLast(cacheKey);
        }

        private static void RemoveEvictedSearches()
        {
            LinkedListNode<string> search = RecentSearches.First;
            while (search != null)
            {
                LinkedListNode<string> next = search.Next;
                if (!SearchCache.Contains(search.Value))
                    RecentSearches.Remove(search);
                search = next;
            }
        }
    }
}
