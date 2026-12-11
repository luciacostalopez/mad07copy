using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Es.Udc.DotNet.ModelUtil.Dao;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.ProductoDao
{
    /// <summary>Adapta las consultas LINQ de los DAO de MiniBank al catálogo.</summary>
    public class ProductoDaoEntityFramework : GenericDaoEntityFramework<PRODUCTO, int>, IProductoDao
    {
        /// <inheritdoc />
        /// <!-- Recibe los limites para paginar antes de cargar los productos. -->
        public List<PRODUCTO> FindByName(string keyword, int startIndex, int count)
        {
            string normalizedKeyword = keyword.ToLowerInvariant();
            // El filtrado se ejecuta en SQL Server. Contains trata la entrada como texto,
            // no como un patrón LIKE escrito por el usuario.
            return Context.Set<PRODUCTO>()
                .AsNoTracking()
                .Where(producto => producto.Nombre.ToLower().Contains(normalizedKeyword))
                .OrderBy(producto => producto.Nombre)
                .ThenBy(producto => producto.ID_Producto)
                // Limita la consulta SQL manteniendo un orden estable.
                .Skip(startIndex)
                .Take(count)
                .ToList();
        }
    }
}
