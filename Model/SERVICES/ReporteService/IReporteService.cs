using System;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService.Exceptions;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService
{
    /// <summary>Registro de reportes y consulta del estado de moderación.</summary>
    public interface IReporteService
    {
        /// <summary>Umbral de reportes de usuarios distintos para poner un comentario en revisión.</summary>
        int ReportsRequiredForReview { get; }

        /// <summary>Registra un reporte de un usuario sobre un comentario.</summary>
        /// <exception cref="ArgumentException">El login, identificador o motivo no son válidos.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">No existe el usuario o el comentario.</exception>
        /// <exception cref="DuplicateReportException">El usuario ya reportó este comentario.</exception>
        void ReportComment(string userLogin, int commentId, MotivoEnum reason);

        /// <summary>Indica si el comentario alcanzó el umbral de revisión.</summary>
        /// <exception cref="ArgumentException">El identificador no es positivo.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">El comentario no existe.</exception>
        bool IsCommentUnderReview(int commentId);
    }
}
