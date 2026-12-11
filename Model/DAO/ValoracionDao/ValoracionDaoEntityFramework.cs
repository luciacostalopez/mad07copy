using System.Collections.Generic;
using System.Linq;
using Es.Udc.DotNet.ModelUtil.Dao;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.ValoracionDao
{
    public class ValoracionDaoEntityFramework : GenericDaoEntityFramework<VALORACION, int>, IValoracionDao
    {
        public List<VALORACION> FindBySeller(string loginVendedor, int startIndex, int count)
        {
            return Context.Set<VALORACION>().Where(v => v.Login_Vendedor_Valorado == loginVendedor)
                        .OrderByDescending(v => v.Fecha)
                        .Skip(startIndex)
                        .Take(count)
                        .ToList();
        }

        public int GetTotalRatingsBySeller(string loginVendedor)
        {
            return Context.Set<VALORACION>().Count(v => v.Login_Vendedor_Valorado == loginVendedor);
        }

        public double GetAverageRatingBySeller(string loginVendedor)
        {
            var ratings = Context.Set<VALORACION>().Where(v => v.Login_Vendedor_Valorado == loginVendedor);

            if (!ratings.Any())
            {
                return 0.0;
            }

            return ratings.Average(v => v.Puntuacion);
        }

        public bool ExistsByProductAndUser(int productId, string loginValorante)
        {
            return Context.Set<VALORACION>().Any(v =>
                v.ID_Producto == productId &&
                v.Login_Usuario_Valorante == loginValorante);
        }
    }
}