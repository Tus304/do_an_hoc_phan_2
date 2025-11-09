<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="thanhtoan.aspx.cs" Inherits="DA_Web_Nang_Cao.src.thanhtoan.thanhtoan" %>
<%@ Register Src="../component/header/headerHome.ascx" TagPrefix="uc" TagName="Header" %>
<%@ Register Src="../component/footer/footerHome.ascx" TagPrefix="ux" TagName="FooterHome" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Thanh Toán</title>
    <link href="ThanhToan.css" rel="stylesheet" />
    <link rel="stylesheet" href="../component/header/header.css" />
    <link rel="stylesheet" href="../component/footer/footer.css" />

</head>
<body>

    <form id="form1" runat="server">
        <uc:Header ID="headerHome" runat="server" />
        <div class="main-container">
            <div style="margin: 30px 0; display: flex; gap: 30px;">
                <div class="left-column">
                    <h3>THÔNG TIN MUA HÀNG</h3>
                    <div class="row-flex">
                        <div class="col-half">
                            <h4>NGƯỜI MUA HÀNG</h4>
                            <asp:TextBox ID="txtTenNguoiMua" runat="server" CssClass="input" placeholder=" *Họ và tên người mua" />
                            <asp:RequiredFieldValidator ID="reqTenNguoiMua" runat="server" ControlToValidate="txtTenNguoiMua" ErrorMessage="Vui lòng nhập họ và tên!" ForeColor="Red" Display="Dynamic" />
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="input" placeholder=" *Email" />
                            <asp:RequiredFieldValidator ID="reqEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Vui lòng nhập email!" ForeColor="Red" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="regexEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email không đúng định dạng!" ValidationExpression="^([\w\.\-]+)@([\w\-]+)((\.(\w){2,10})+)$" ForeColor="Red" Display="Dynamic" />
                            <asp:TextBox ID="txtSDTMua" runat="server" CssClass="input" placeholder=" *Số điện thoại người mua" />
                            <asp:RequiredFieldValidator ID="reqSDTMua" runat="server" ControlToValidate="txtSDTMua" ErrorMessage="Vui lòng nhập số điện thoại!" ForeColor="Red" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="regexSDTMua" runat="server" ControlToValidate="txtSDTMua" ErrorMessage="Số điện thoại phải là 10 số (bắt đầu bằng 03, 05, 07, 08, 09)!" ValidationExpression="^(0[35789][0-9]{8})$" ForeColor="Red" Display="Dynamic" />
        
                        </div>

                        <div class="col-half">
                            <h4>NGƯỜI NHẬN HÀNG</h4>
                            <asp:TextBox ID="txtTenNguoiNhan" runat="server" CssClass="input" placeholder=" *Họ và tên người nhận" />
                            <asp:RequiredFieldValidator ID="reqTenNguoiNhan" runat="server" ControlToValidate="txtTenNguoiNhan" ErrorMessage="Vui lòng nhập tên người nhận!" ForeColor="Red" Display="Dynamic" />
                            <%-- Sửa lỗi: Đưa txtSDTNhan vào trong col-half --%>
                            <asp:TextBox ID="txtSDTNhan" runat="server" CssClass="input" placeholder=" *Số điện thoại người nhận" />
                            <asp:RequiredFieldValidator ID="reqSDTNhan" runat="server" ControlToValidate="txtSDTNhan" ErrorMessage="Vui lòng nhập số điện thoại!" ForeColor="Red" Display="Dynamic" />
                            <asp:RegularExpressionValidator ID="regexSDTNhan" runat="server" ControlToValidate="txtSDTNhan" ErrorMessage="Số điện thoại phải là 10 số (bắt đầu bằng 03, 05, 07, 08, 09)!" ValidationExpression="^(0[35789][0-9]{8})$" ForeColor="Red" Display="Dynamic" />
                        </div>
                    </div>

                    <h4>ĐỊA CHỈ NHẬN HÀNG</h4>
                    <asp:TextBox ID="txtDiaChi" runat="server" CssClass="input" placeholder=" *Số nhà, tên đường" />
                    <asp:DropDownList ID="ddlQuocGia" runat="server" CssClass="input">
                        <asp:ListItem Text="Việt Nam" Value="VN" />
                    </asp:DropDownList>
                    <asp:DropDownList ID="ddlTinh" runat="server" CssClass="input" AutoPostBack="true" OnSelectedIndexChanged="ddlTinh_SelectedIndexChanged" />
                    <asp:TextBox ID="txtTinhKhac" runat="server" CssClass="input" placeholder=" *Nhập tên Tỉnh/Thành phố khác" Visible="false" />
                    <asp:DropDownList ID="ddlXa" runat="server" CssClass="input" AutoPostBack="true" />
                    <asp:TextBox ID="txtXaKhac" runat="server" CssClass="input" placeholder="*Nhập tên Phường/Xã khác" Visible="false" />
                 
                    <%-- === ĐÃ CHUYỂN SANG ĐÂY === --%>
                    <h4>CHỌN PHƯƠNG THỨC THANH TOÁN</h4>
                    <div class="payment-method" style="padding: 10px 5px;">
                        <asp:RadioButtonList ID="rblPaymentMethod" runat="server" RepeatDirection="Vertical">
                            <asp:ListItem Value="Online" Selected="True">Thanh toán Online (Trừ vào số dư)</asp:ListItem>
                            <asp:ListItem Value="COD">Thanh toán khi nhận hàng (COD)</asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvPaymentMethod" runat="server" ControlToValidate="rblPaymentMethod" ErrorMessage="Vui lòng chọn phương thức thanh toán!" Display="Dynamic" ForeColor="Red" />
                    </div>

                </div> <%-- Hết Cột Trái --%>

                <div class="right-column">

                    <h3>THÔNG TIN ĐƠN HÀNG</h3>

                    <asp:Repeater runat="server" ID="rptListoder">
                        <ItemTemplate>
                            <div class="listOrdered">
                                <div class="ordered" style="padding: 5px; border-radius: 5px; border-bottom: 1px gray solid; display: grid; grid-template-columns: 70px 1fr; align-items: center; gap: 10px; margin-bottom: 10px;">
                                    <img class="imgOdered" style="width: 70px; height: 70px; border-radius: 5px; object-fit: cover;" src="<%# Eval("img0") %>" />
                                    <div>
                                        <p class="nameOrdered" style="color: #2d2a6e; font-size: 16px; font-weight: 500; margin: 0;"><%# Eval("nameItem")%> </p>
                                        <div class="priceAndQuantity" style="display: grid; grid-template-columns: 3fr 1fr; align-items: center">
                                            <p class="priceOrdered" style="color: red; margin: 0;"><%# Eval("promotion").ToString()=="0"? String.Format("{0:N0}", Eval("price")) : String.Format("{0:N0}", Eval("promotion"))%>đ</p>
                                            <div style="width: 20px; height: 20px; color: #fff; border-radius: 100%; display: flex; justify-content: center; align-items: center; background-color: #2d2a6e; font-size: 12px;" class="quantityOrdered"><%# Eval("quantity") %></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    
                  <div class="totalPay" style="display: block; width: 100%; border-top: 1px solid #eee; margin-top: 15px;">
                      <p style="display: flex; justify-content: space-between; align-items: center; margin: 0; padding: 12px 0; border-bottom: 1px solid #eee;">
                          <span style="font-size: 1.1em; color: #555;">Tổng tiền hàng</span>
                          <asp:Label runat="server" ID="totalMoney" Style="color: red; font-size: 1.1em;"></asp:Label> 
                      </p>

                      <p style="display: flex; justify-content: space-between; align-items: center; margin: 0; padding: 12px 0; border-bottom: 1px solid #eee;">
                          <span style="font-size: 1.1em; color: #555;">Phí vận chuyển</span>
                          <asp:Label ID="lblPhiShip" runat="server" Text="0d" Style="color: red; font-size: 1.1em;"></asp:Label>
                      </p>
                      <p style="display: flex; justify-content: space-between; align-items: center; margin: 0; padding: 12px 0; font-weight: bold; font-size: 1.2em;">
                          <span style="color: #333;">Thành tiền</span>
                          <asp:Label ID="lblTongCong" runat="server" Text="0d" Style="color: red;"></asp:Label>
                      </p>
                  </div>

                    <%-- === ĐÃ CHUYỂN SANG ĐÂY === --%>
                    <h4 style="margin-top: 20px;">Ghi chú</h4>
                    <asp:TextBox ID="txtGhiChu" runat="server" CssClass="input" TextMode="MultiLine" Rows="3" placeholder="Ghi chú (nếu có)..." />

                    <%-- Nút thanh toán --%>
                    <div style="display: flex; justify-content: flex-end; padding: 5px; margin-top: 20px;">
                        <asp:Button ID="btnThanhToan" runat="server" Text="Thanh Toán" OnClick="btnThanhToan_Click" CssClass="btn-primary" />
                    </div>

                </div> <%-- Hết Cột Phải --%>

            </div> <%-- Hết Flex Container --%>
        </div> <%-- Hết Main Container --%>
          <ux:FooterHome ID="footerHome" runat="server" />
    </form>
</body>
</html>
