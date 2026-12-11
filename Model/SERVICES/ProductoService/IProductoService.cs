using System;
using System.Collections.Generic;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService
{
    /// <summary>Consulta pública del catálogo, sin requerir autenticación.</summary>
    public interface IProductoService
    {
        /// <summary>
        /// Busca por una palabra contenida en el nombre, sin distinguir mayúsculas.
        /// Elimina espacios exteriores y ordena por nombre e identificador.
        /// </summary>
        /// <param name="keyword">Palabra a buscar.</param>
        /// <param name="startIndex">Índice del primer elemento a devolver.</param>
        /// <param name="count">Número máximo de elementos a devolver por página.</param>
        /// <returns>Un ProductBlock con los productos encontrados y si hay más elementos disponibles.</returns>
        /// <exception cref="ArgumentException">La búsqueda está vacía o contiene más de una palabra.</exception>
        /// <!-- Documenta los limites necesarios para pedir el elemento extra. -->
        /// <exception cref="ArgumentOutOfRangeException">startIndex es negativo o count no está entre 1 e Int32.MaxValue - 1.</exception>
        ProductBlock SearchProducts(string keyword, int startIndex, int count);
    }
}