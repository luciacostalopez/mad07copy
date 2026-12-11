<%@ Page Language="C#" MasterPageFile="~/PracticaMAD.Master" AutoEventWireup="true" CodeBehind="MainPage.aspx.cs" Inherits="Es.Udc.DotNet.MiniPortal.Web.Pages.MainPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder_Body" runat="server">
    <div style="margin: 15px auto; max-width: 850px;">
        <h2>
            <asp:Localize ID="locSearchTitle" runat="server" Text="Buscar productos" />
        </h2>

        <div class="field">
            <span class="label">
                <asp:Label ID="lblKeyword" runat="server" AssociatedControlID="txtKeyword" Text="Palabra clave:" />
            </span>
            <span class="entry">
                <asp:TextBox ID="txtKeyword" runat="server" MaxLength="100" />
                <asp:Button ID="btnSearch" runat="server" Text="Buscar" OnClick="btnSearch_Click" />
            </span>
        </div>

        <div class="button">
            <asp:Label ID="lblError" runat="server" CssClass="errorMessage" Visible="false" />
            <asp:Label ID="lblInfo" runat="server" CssClass="info" Visible="false" />
        </div>

        <asp:Panel ID="pnlResults" runat="server" Visible="false" style="margin-top: 20px;">
            <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="false"
                Width="100%" CellPadding="6" GridLines="Horizontal">
                <Columns>
                    <asp:BoundField DataField="Nombre" HeaderText="Producto" />
                    <asp:BoundField DataField="NombreCategoria" HeaderText="Categoría" />
                    <asp:BoundField DataField="FechaAlta" HeaderText="Fecha de alta" DataFormatString="{0:d}" />
                    <asp:TemplateField HeaderText="Vendedor">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkSeller" runat="server"
                                NavigateUrl='<%# "~/Pages/Rating/SellerRatings.aspx?seller=" + Server.UrlEncode(Eval("LoginVendedor").ToString()) %>'
                                Text='<%# Eval("LoginVendedor") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Comentarios">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkComments" runat="server"
                                Visible='<%# Convert.ToBoolean(Eval("TieneComentarios")) %>'
                                NavigateUrl='<%# "~/Pages/Comment/ProductComments.aspx?productId=" + Eval("IdProducto") %>'
                                Text="Ver comentarios" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <div class="button">
                <asp:Button ID="btnPrevious" runat="server" Text="Anterior" OnClick="btnPrevious_Click" Enabled="false" />
                &nbsp;
                <asp:Button ID="btnNext" runat="server" Text="Siguiente" OnClick="btnNext_Click" Enabled="false" />
            </div>
        </asp:Panel>
    </div>
</asp:Content>