using Es.Udc.DotNet.MiniPortal.Web.HTTP.Session;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Es.Udc.DotNet.ModelUtil.IoC;
using System;

namespace Es.Udc.DotNet.MiniPortal.Web.Pages
{
    public partial class MainPage : SpecificCulturePage
    {
        private const int PageSize = 10;

        private IProductoService ProductoService
        {
            get { return ((IIoCManager)Context.Application["managerIoC"]).Resolve<IProductoService>(); }
        }

        private string CurrentKeyword
        {
            get => ViewState["CurrentKeyword"] as string ?? string.Empty;
            set => ViewState["CurrentKeyword"] = value;
        }

        private int CurrentStartIndex
        {
            get => ViewState["CurrentStartIndex"] is int idx ? idx : 0;
            set => ViewState["CurrentStartIndex"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlResults.Visible = false;
                lblError.Visible = false;
                lblInfo.Visible = false;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            CurrentKeyword = keyword;
            CurrentStartIndex = 0;
            BindProducts();
        }

        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            CurrentStartIndex = Math.Max(0, CurrentStartIndex - PageSize);
            BindProducts();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            CurrentStartIndex += PageSize;
            BindProducts();
        }

        private void BindProducts()
        {
            lblError.Visible = false;
            lblInfo.Visible = false;

            try
            {
                ProductBlock block = ProductoService.SearchProducts(CurrentKeyword, CurrentStartIndex, PageSize);

                if (block == null || block.Products == null || block.Products.Count == 0)
                {
                    gvProducts.DataSource = null;
                    gvProducts.DataBind();
                    pnlResults.Visible = false;
                    btnPrevious.Enabled = false;
                    btnNext.Enabled = false;

                    lblInfo.Text = "No se encontraron productos.";
                    lblInfo.Visible = true;
                    return;
                }

                gvProducts.DataSource = block.Products;
                gvProducts.DataBind();
                pnlResults.Visible = true;

                btnPrevious.Enabled = CurrentStartIndex > 0;
                btnNext.Enabled = block.ExistMoreItems;
            }
            catch (ArgumentException ex)
            {
                pnlResults.Visible = false;
                lblError.Text = ex.Message;
                lblError.Visible = true;
            }
        }
    }
}