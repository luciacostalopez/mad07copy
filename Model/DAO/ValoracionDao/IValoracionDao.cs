using System.Collections.Generic;
using Es.Udc.DotNet.ModelUtil.Dao;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.ValoracionDao
{
    public interface IValoracionDao : IGenericDao<VALORACION, int>
    {
        List<VALORACION> FindBySeller(string loginVendedor, int startIndex, int count);
        int GetTotalRatingsBySeller(string loginVendedor);
        double GetAverageRatingBySeller(string loginVendedor);
        bool ExistsByProductAndUser(int productId, string loginValorante);
    }
}