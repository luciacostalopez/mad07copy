using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService
{
    /// <summary>Datos de un comentario para mostrarlo sin exponer una entidad de Entity Framework.</summary>
    public class ComentarioSummary
    {
        /// <summary>Identificador del comentario.</summary>
        public int IdComentario { get; private set; }

        /// <summary>Login del autor del comentario.</summary>
        public string LoginAutor { get; private set; }

        /// <summary>Fecha de publicación.</summary>
        public DateTime Fecha { get; private set; }

        /// <summary>Texto del comentario.</summary>
        public string Texto { get; private set; }

        /// <summary>Indica si el comentario alcanzó el umbral de revisión.</summary>
        public bool EnRevision { get; private set; }

        /// <summary>Crea un resumen con los datos del comentario.</summary>
        public ComentarioSummary(int idComentario, string loginAutor, DateTime fecha, string texto, bool enRevision)
        {
            IdComentario = idComentario;
            LoginAutor = loginAutor;
            Fecha = fecha;
            Texto = texto;
            EnRevision = enRevision;
        }
    }
}
