using Es.Udc.DotNet.ModelUtil.Dao;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao
{
    /// <summary>Operaciones de persistencia de usuarios, identificados por su login.</summary>
    public interface IUsuarioDao : IGenericDao<USUARIO, string>
    {
    }
}
