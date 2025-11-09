<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="News.aspx.cs" Inherits="DA_Web_Nang_Cao.src.pages.New.News" %>
<%@ Register Src="../../component/header/headerHome.ascx" TagPrefix="uc" TagName="Header" %>
<%@ Register Src="../../component/footer/footerHome.ascx" TagPrefix="ux" TagName="FooterHome" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Trang tin tức</title>
    <link rel="stylesheet" href="../../component/header/header.css?v=126" />
    <link rel="stylesheet" href="../../component/footer/footer.css?v=126" />
    <link href="Tin.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <uc:Header ID="headerHome" runat="server" />
        <div class="container">
            <!-- Cột trái: Tin tức -->
            <div class="left-column">
                <asp:Repeater ID="rptTinTuc" runat="server">
                    <ItemTemplate>
                        <div class="news-item">
                            <a href="NewsCT.aspx?idNews=<%# Eval("idNews") %>">
                                <img src='<%# Eval("image") %>' class="news-image" />
                            </a>
                            <h2 class="news-title">
                                <a href='NewsCT.aspx?idNews=<%# Eval("idNews") %>'><%# Eval("title") %></a>
                            </h2>
                            <p class="meta">
                                <span><%# Eval("AuthorName") %></span> -
                                <span><%# Eval("createdDate", "{0:dd/MM/yyyy}") %></span>
                            </p>
                            <p class="summary"><%# Eval("content").ToString().Length > 150 ? Eval("content").ToString().Substring(0,150) + "..." : Eval("content").ToString() %></p>
                        </div>
                    </ItemTemplate>
               </asp:Repeater>
            </div>

            <!-- Cột phải: Danh mục -->
            <div class="right-column">
                <div class="category">
                    <h3>Danh mục tin tức</h3>
                    <asp:Button ID="btnMoiNhat" runat="server" Text="Mới nhất" CssClass="btn" OnClick="btnMoiNhat_Click" />
                    <asp:Button ID="btnCuNhat" runat="server" Text="Cũ nhất" CssClass="btn" OnClick="btnCuNhat_Click" />
              
                    <h3>Danh mục sản phẩm</h3>
                    <asp:Panel ID="pnlDanhMuc" runat="server" Visible="True">
                        <asp:Button ID="btnTrongNuoc" runat="server" Text="Trong nước" CssClass="btn" OnClick="btnTrongNuoc_Click" />
                        <asp:Button ID="btnNgoaiNuoc" runat="server" Text="Ngoài nước" CssClass="btn" OnClick="btnNgoaiNuoc_Click" />
                       </asp:Panel>
                    <asp:Panel ID="pnlSanPham" runat="server" Visible="True">
                         <asp:Repeater ID="rptSanPham" runat="server">
                             <ItemTemplate>
                                 <div class="product-item">
                                     <img src='<%# Eval("img0") %>' alt='<%# Eval("nameItem") %>' class="product-image" />
                                     <h3 class="product-name"><%# Eval("nameItem") %></h3>
                                     <p class="product-price"><%# string.Format("{0:N0} VNĐ", Eval("price")) %></p>

                                 </div>
                             </ItemTemplate>
                         </asp:Repeater>
                    </asp:Panel>
                </div>
            </div>
        </div>
        <ux:FooterHome ID="footerHome" runat="server" />
    </form>
</body>
</html>
