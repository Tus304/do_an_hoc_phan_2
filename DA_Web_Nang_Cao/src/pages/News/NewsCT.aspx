<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NewsCT.aspx.cs" Inherits="DA_Web_Nang_Cao.src.pages.New.NewsCT" %>
<%@ Register Src="../../component/header/headerHome.ascx" TagPrefix="uc" TagName="Header" %>
<%@ Register Src="../../component/footer/footerHome.ascx" TagPrefix="ux" TagName="FooterHome" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Trang tin chi tiết</title>

    <link rel="stylesheet" href="../../component/header/header.css?v=126" />
    <link rel="stylesheet" href="../../component/footer/footer.css?v=126" />
    <link href="Tin.css" rel="stylesheet" />
    <style>
        .left-column {
            /* Bỏ wrap, hiển thị 1 cột duy nhất */
            flex-wrap: nowrap !important; }
        
        /* 2. Bắt .news-item chiếm 100% chiều rộng */
        .news-item {
            /* Chiếm 100% thay vì 50% */
            flex-basis: 100% !important; 
            max-width: 100% !important;}
        .news-separator {
            border: none;
            border-top: 3px solid #eee;
            margin: 15px 0;}
        .news-detail-content {
            font-size: 1.1em;
            line-height: 1.7;
            margin-top: 20px;
            color: #333;}
        .news-detail-content p {
            margin-bottom: 1em; }
        .news-image {
            display: block; /* Biến ảnh thành một khối (block) */
            margin-left: auto; /* Tự động căn lề trái */
            margin-right: auto; /* Tự động căn lề phải */
  
            width: 80%;
            max-width: 700px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <uc:Header ID="headerHome" runat="server" />
        <div class="container">
            <div class="left-column">
                <div class="news-item"> 
                    <h2 class="news-title"> 
                        <asp:Label ID="lblTieuDe" runat="server" />
                    </h2>
                    <p class="meta"> 
                        <asp:Label ID="lblTacGia" runat="server" /> -
                        <asp:Label ID="lblNgay" runat="server" />
                    </p>
                    <hr class="news-separator" />
                    <asp:Image ID="imgTin" runat="server" CssClass="news-image" /> 
                    <div class="news-detail-content">
                        <asp:Literal ID="ltNoiDung" runat="server" />
                    </div>
                </div>
            </div>

            <div class="right-column">
                <div class="category">
                    <h3>Danh mục tin tức</h3>
                    <asp:Button ID="btnMoiNhat" runat="server" Text="Mới nhất" CssClass="btn" OnClick="btnMoiNhat_Click" />
                    <asp:Button ID="btnCuNhat" runat="server" Text="Cũ nhất" CssClass="btn" OnClick="btnCuNhat_Click" />

                    <h3>Danh mục sản phẩm</h3>
                    <asp:Panel ID="pnlDanhMuc" runat="server" Visible="False">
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
        <ux:FooterHome ID="footerHome1" runat="server" />
    </form>
</body>
</html>
