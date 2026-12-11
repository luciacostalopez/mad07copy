using Es.Udc.DotNet.ModelUtil.IoC;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ComentarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.EtiquetaDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ProductoDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ReporteDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ValoracionDao;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService;
using Ninject;
using System.Configuration;
using System.Data.Entity;
using System;
using System.Web;

namespace Es.Udc.DotNet.MiniPortal.HTTP.Util.IoC
{
    internal class IoCManagerNinject : IIoCManager, IDisposable
    {
        private IKernel kernel;
        private NinjectSettings settings;

        public void Configure()
        {
            settings = new NinjectSettings() { LoadExtensions = true };
            kernel = new StandardKernel(settings);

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

            /* DbContext */
            string connectionString =
                ConfigurationManager.ConnectionStrings["PracticaMADEntities"].ConnectionString;

            Database.SetInitializer<DbContext>(null);
            kernel.Bind<DbContext>().ToMethod(c => GetRequestContext(connectionString));
        }

        private static DbContext GetRequestContext(string connectionString)
        {
            HttpContext request = HttpContext.Current;
            if (request == null) throw new InvalidOperationException("Se necesita una petición HTTP.");
            const string key = "Marketplace.DbContext";
            var context = request.Items[key] as DbContext;
            if (context == null)
            {
                context = new DbContext(connectionString);
                request.Items[key] = context;
            }
            return context;
        }

        public static void EndRequest(HttpContext request)
        {
            var context = request.Items["Marketplace.DbContext"] as DbContext;
            if (context != null) context.Dispose();
        }

        public void Dispose() { if (kernel != null) kernel.Dispose(); }

        public T Resolve<T>()
        {
            return kernel.Get<T>();
        }
    }
}