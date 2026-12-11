using Ninject;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ValoracionDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService;
using System.Configuration;
using System.Data.Entity;
using System;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ComentarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ReporteDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ProductoDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.EtiquetaDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;

namespace Es.Udc.DotNet.PracticaMAD.Test
{
    public class TestManager
    {
        /// <summary>
        /// Configures and populates the Ninject kernel
        /// </summary>
        /// <returns>The NInject kernel</returns>
        public static IKernel ConfigureNInjectKernel()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["PracticaMADTestEntities"].ConnectionString;
            var entityConnection = new EntityConnectionStringBuilder(connectionString);
            var sqlConnection = new SqlConnectionStringBuilder(entityConnection.ProviderConnectionString);
            if (!String.Equals(sqlConnection.InitialCatalog, "PracticaMAD_test", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Las pruebas solo pueden usar PracticaMAD_test.");

            NinjectSettings settings = new NinjectSettings() { LoadExtensions = true };

            IKernel kernel = new StandardKernel(settings);

            #region PracticaMAD Bindings

            kernel.Bind<IUsuarioDao>().To<UsuarioDaoEntityFramework>();
            kernel.Bind<IUsuarioService>().To<UsuarioService>();
            kernel.Bind<IProductoDao>().To<ProductoDaoEntityFramework>();
            kernel.Bind<IProductoService>().To<ProductoService>();
            kernel.Bind<IComentarioDao>().To<ComentarioDaoEntityFramework>();
            kernel.Bind<IComentarioService>().To<ComentarioService>();
            kernel.Bind<IValoracionDao>().To<ValoracionDaoEntityFramework>();
            kernel.Bind<IValoracionService>().To<ValoracionService>();
            kernel.Bind<IReporteDao>().To<ReporteDaoEntityFramework>();
            kernel.Bind<IReporteService>().To<ReporteService>();
            kernel.Bind<IEtiquetaDao>().To<EtiquetaDaoEntityFramework>();
            kernel.Bind<IEtiquetaService>().To<EtiquetaService>();

            #endregion

            Database.SetInitializer<DbContext>(null);
            kernel.Bind<DbContext>().
                ToSelf().
                InSingletonScope().
                WithConstructorArgument("nameOrConnectionString", connectionString);

            return kernel;
        }


        public static void ClearNInjectKernel(IKernel kernel)
        {
            kernel.Dispose();
        }
    }
}
