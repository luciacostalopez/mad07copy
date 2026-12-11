using System.Collections.Generic;
using System;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService.Exceptions;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService
{
    public interface IValoracionService
    {
        /// <summary>Registra una valoración por usuario y producto, independiente del comentario del producto.</summary>
        /// <exception cref="InstanceNotFoundException">No existe el usuario o el producto.</exception>
        /// <exception cref="ArgumentException">Identificador, login, puntuación o longitud del comentario no válidos.</exception>
        /// <exception cref="DuplicateRatingException">El usuario ya valoró ese producto.</exception>
        int RateSeller(int productId, string loginValorante, int puntuacion, string comentario);

        RatingSummaryDetails GetSellerRatingSummary(string loginVendedor);

        List<VALORACION> GetSellerRatingsPaged(string loginVendedor, int startIndex, int count);
    }
}
