using System.Collections.Generic;
using Ninject;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.ComentarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.EtiquetaDao;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.ModelUtil.Transactions;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService
{
    public class EtiquetaService : IEtiquetaService
    {
        [Inject]
        public IComentarioDao ComentarioDao { get; set; }

        [Inject]
        public IEtiquetaDao EtiquetaDao { get; set; }

        [Transactional]
        public void TagComment(long commentId, List<string> nombresEtiquetas)
        {
            int id = checked((int)commentId);
            ComentarioDao.Find(id);

            foreach (string nombre in nombresEtiquetas)
            {
                string tagLimpio = nombre.Trim().ToLower();
                if (string.IsNullOrWhiteSpace(tagLimpio)) continue;

                ETIQUETA etiqueta;
                try
                {
                    etiqueta = EtiquetaDao.Find(tagLimpio);
                }
                catch (InstanceNotFoundException)
                {
                    etiqueta = new ETIQUETA { Nombre_Etiqueta = tagLimpio };
                    EtiquetaDao.Create(etiqueta);
                }

                ComentarioDao.AddTag(id, etiqueta);
            }
        }
    }
}
