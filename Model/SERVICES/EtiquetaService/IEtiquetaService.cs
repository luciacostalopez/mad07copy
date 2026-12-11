using System.Collections.Generic;
using Es.Udc.DotNet.ModelUtil.Exceptions;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService
{
    public interface IEtiquetaService
    {
        /// <exception cref="InstanceNotFoundException"/>
        void TagComment(long commentId, List<string> nombresEtiquetas);
    }
}