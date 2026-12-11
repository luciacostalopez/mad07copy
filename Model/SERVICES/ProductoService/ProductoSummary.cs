using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService
{
    /// <summary>Datos de un resultado de búsqueda para construir la página y sus enlaces.</summary>
    [Serializable]
    public sealed class ProductoSummary
    {
        /// <summary>Identificador para enlazar con los comentarios del producto.</summary>
        public int IdProducto { get; private set; }
        /// <summary>Nombre del producto.</summary>
        public string Nombre { get; private set; }
        /// <summary>Categoría del catálogo.</summary>
        public CategoriaEnum Categoria { get; private set; }
        /// <summary>Nombre de la categoría definido en el modelo.</summary>
        public string NombreCategoria { get { return Categoria.ToString(); } }
        /// <summary>Fecha de incorporación al catálogo.</summary>
        public DateTime FechaAlta { get; private set; }
        /// <summary>Seudónimo para enlazar con las valoraciones del vendedor.</summary>
        public string LoginVendedor { get; private set; }
        /// <summary>Permite mostrar el enlace a comentarios solo cuando existen.</summary>
        public bool TieneComentarios { get; private set; }

        /// <summary>Construye un resultado independiente del contexto de Entity Framework.</summary>
        public ProductoSummary(int idProducto, string nombre, CategoriaEnum categoria,
            DateTime fechaAlta, string loginVendedor, bool tieneComentarios)
        {
            IdProducto = idProducto;
            Nombre = nombre;
            Categoria = categoria;
            FechaAlta = fechaAlta;
            LoginVendedor = loginVendedor;
            TieneComentarios = tieneComentarios;
        }
    }
}
