using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using Es.Udc.DotNet.ModelUtil.Transactions;
using Ninject;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ProductoDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ValoracionDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService.Exceptions;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService
{
    public class ValoracionService : IValoracionService
    {
        [Inject]
        public IValoracionDao ValoracionDao { get; set; }

        [Inject]
        public IProductoDao ProductoDao { get; set; }

        [Inject]
        public IUsuarioDao UsuarioDao { private get; set; }

        [Transactional]
        public int RateSeller(int productId, string loginValorante, int puntuacion, string comentario)
        {
            if (productId <= 0)
                throw new ArgumentException("El identificador del producto debe ser positivo.", "productId");
            if (String.IsNullOrWhiteSpace(loginValorante) || loginValorante.Length > 50 || loginValorante != loginValorante.Trim())
                throw new ArgumentException("El login es obligatorio y admite hasta 50 caracteres.", "loginValorante");
            if (puntuacion < 1 || puntuacion > 5)
                throw new ArgumentException("La puntuación debe estar entre 1 y 5.", "puntuacion");
            if (comentario != null && comentario.Length > 2000)
                throw new ArgumentException("El comentario admite hasta 2000 caracteres.", "comentario");

            UsuarioDao.Find(loginValorante);
            PRODUCTO producto = ProductoDao.Find(productId);

            // Comprobamos si ya existe una valoración de este usuario para este producto
            if (ValoracionDao.ExistsByProductAndUser(productId, loginValorante))
                throw new DuplicateRatingException(productId, loginValorante);

            VALORACION valoracion = new VALORACION
            {
                Puntuacion = puntuacion,
                Texto_Comentario = string.IsNullOrWhiteSpace(comentario) ? null : comentario,
                Fecha = DateTime.Now,
                Login_Vendedor_Valorado = producto.Login_Vendedor,
                Login_Usuario_Valorante = loginValorante,
                ID_Producto = productId
            };

            try
            {
                ValoracionDao.Create(valoracion);
            }
            catch (DbUpdateException exception)
            {
                SqlException sqlException = exception.GetBaseException() as SqlException;
                if (sqlException != null && (sqlException.Number == 2601 || sqlException.Number == 2627))
                    throw new DuplicateRatingException(productId, loginValorante);
                throw;
            }
            return valoracion.ID_Valoracion;
        }

        public RatingSummaryDetails GetSellerRatingSummary(string loginVendedor)
        {
            int total = ValoracionDao.GetTotalRatingsBySeller(loginVendedor);
            double average = ValoracionDao.GetAverageRatingBySeller(loginVendedor);
            return new RatingSummaryDetails(total, average);
        }

        public List<VALORACION> GetSellerRatingsPaged(string loginVendedor, int startIndex, int count)
        {
            return ValoracionDao.FindBySeller(loginVendedor, startIndex, count);
        }
    }
}
