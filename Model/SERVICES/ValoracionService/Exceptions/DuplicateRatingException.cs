using System;
using System.Runtime.Serialization;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService.Exceptions
{
    /// <summary>El usuario ya ha valorado al vendedor por este producto.</summary>
    [Serializable]
    public class DuplicateRatingException : Exception
    {
        public int ProductId { get; private set; }
        public string LoginValorante { get; private set; }

        public DuplicateRatingException(int productId, string loginValorante)
            : base($"El usuario '{loginValorante}' ya ha emitido una valoración para el producto con ID {productId}.")
        {
            ProductId = productId;
            LoginValorante = loginValorante;
        }

        protected DuplicateRatingException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            ProductId = info.GetInt32("ProductId");
            LoginValorante = info.GetString("LoginValorante");
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("ProductId", ProductId);
            info.AddValue("LoginValorante", LoginValorante);
        }
    }
}