using System.Collections.Generic;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService
{
	public class ProductBlock
	{
		public List<ProductoSummary> Products { get; private set; }
		public bool ExistMoreItems { get; private set; }

		public ProductBlock(List<ProductoSummary> products, bool existMoreItems)
		{
			this.Products = products;
			this.ExistMoreItems = existMoreItems;
		}
	}
}