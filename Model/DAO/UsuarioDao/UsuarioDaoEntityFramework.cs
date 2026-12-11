using Es.Udc.DotNet.ModelUtil.Dao;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao
{
    /// <summary>Reutiliza el DAO genérico de la asignatura con una clave de texto.</summary>
    public class UsuarioDaoEntityFramework : GenericDaoEntityFramework<USUARIO, string>, IUsuarioDao
    {
    }
}
