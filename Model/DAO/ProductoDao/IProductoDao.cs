using System.Collections.Generic;
using Es.Udc.DotNet.ModelUtil.Dao;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.ProductoDao
{
    /// <summary>Persistencia y consultas de productos.</summary>
    public interface IProductoDao : IGenericDao<PRODUCTO, int>
    {
        /// <summary>
        /// Busca coincidencias parciales en el nombre, sin distinguir mayúsculas.
        /// Recibe una palabra validada por el servicio y devuelve una lista vacía si no hay coincidencias.
        /// Devuelve los productos sin cargar sus relaciones.
        /// </summary>
        /// <!-- Recibe los limites para paginar en la base de datos. -->
        List<PRODUCTO> FindByName(string keyword, int startIndex, int count);
    }
}
