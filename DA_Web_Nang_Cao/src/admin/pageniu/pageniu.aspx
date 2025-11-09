<%@ Page Title="" Language="C#" MasterPageFile="~/src/admin/masterAdmin/pageAdmin.Master" AutoEventWireup="true" CodeBehind="pageniu.aspx.cs" Inherits="DA_Web_Nang_Cao.src.admin.pageNews.pageniu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="news.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
<h2 class="header"></h2>

    <div style="flex: 1;">
        <%----%>
        <div class="search-container" style="margin-bottom: 10px;">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control search-box" Placeholder="🔍 Tìm theo họ tên hoặc email hoặc user..." />
            <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" CssClass="btn btn-primary search-button" OnClick="btnSearch_Click" />
            <asp:Button ID="btnReset" runat="server" Text="Làm mới" CssClass="btn btn-secondary" OnClick="btnReset_Click" />
        </div>

        <asp:GridView ID="gvNEWS" runat="server" AutoGenerateColumns="False" DataKeyNames="idNews"
            CssClass="table" AllowPaging="true" PageSize="10"
            PagerSettings-Mode="Numeric" PagerStyle-CssClass="gv-pagination"
            OnRowEditing="gvNEWS_RowEditing"
            OnRowUpdating="gvNEWS_RowUpdating" 
            OnRowCancelingEdit="gvNEWS_RowCancelingEdit"
            OnRowDeleting="gvNEWS_RowDeleting"
            OnPageIndexChanging="gvNEWS_PageIndexChanging">
            <Columns>
                <asp:TemplateField HeaderText="Tiêu đề">
                    <ItemTemplate>
                        <%# Eval("title") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txttd" runat="server" Text='<%# Bind("title") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Hình ảnh" ItemStyle-CssClass="col-image">
                    <ItemTemplate>
                        <%-- SỬA: Dùng asp:Image để hiển thị ảnh thật --%>
                        <asp:Image runat="server" ImageUrl='<%# Eval("image") %>' Width="100px" Height="100px" Style="object-fit: cover; border-radius: 6px;" AlternateText='<%# Eval("title") %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtha" runat="server" Text='<%# Bind("image") %>'/>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Tác giả" ItemStyle-CssClass="col-small" >
                    <ItemTemplate>
                        <%# Eval("author") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txttg" runat="server" Text='<%# Bind("author") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Ngày đăng" ItemStyle-CssClass="col-small" >
                   <ItemTemplate>
                       <%# Eval("createdDate", "{0:dd/MM/yyyy HH:mm}") %>
                   </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtndang" runat="server" Text='<%# Bind("createdDate") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Nội dung" ItemStyle-CssClass="col-content" HeaderStyle-CssClass="col-content">
                    <ItemTemplate>
                        <%# Eval("content") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtnd" runat="server" Text='<%# Bind("content") %>' CssClass="form-control" TextMode="MultiLine" Rows="2" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Trạng thái" ItemStyle-CssClass="col-small">
                    <ItemTemplate>
                        <%# Eval("status") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txttt" runat="server" Text='<%# Bind("status") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:CommandField ShowEditButton="true" EditText="✏️ Sửa" UpdateText="💾 Lưu" CancelText="❌ Hủy" />
                <asp:CommandField ShowDeleteButton="true" DeleteText="🗑️ Xóa" />
            </Columns>
        </asp:GridView>
    </div>

    <%-- SỬA LỖI 2: Đổi tên các ID (và ControlToValidate) để tránh xung đột với GridView --%>
    <div class="form-container">
        <h3 style="margin-top: 0;">Thêm tin tức mới</h3>
        <asp:Panel ID="pnlAdd" runat="server">
            <asp:TextBox ID="add_txttd" runat="server" Placeholder="Tiêu đề" CssClass="form-control" /><br />
            <asp:RequiredFieldValidator ID="rfvtd" runat="server" ControlToValidate="add_txttd" ErrorMessage="Bạn vui lòng nhập tiêu đề!" CssClass="text-danger" Display="Dynamic" />
            
            <asp:TextBox ID="add_txtha" runat="server" Placeholder="Hình ảnh" CssClass="form-control" /><br />
            <asp:RequiredFieldValidator ID="rfvha" runat="server" ControlToValidate="add_txtha" ErrorMessage="Bạn vui lòng thêm ảnh!" CssClass="text-danger" Display="Dynamic" />

            <asp:TextBox ID="add_txttg" runat="server" Placeholder="Tác giả" CssClass="form-control" /><br />
            <asp:RequiredFieldValidator ID="rfvtg" runat="server" ControlToValidate="add_txttg" ErrorMessage="Bạn vui lòng nhập tên tác giả!" CssClass="text-danger" Display="Dynamic" />

            <asp:TextBox ID="add_txtndang" runat="server" Placeholder="Ngày đăng" CssClass="form-control" /><br />
            <asp:RequiredFieldValidator ID="rfvndang" runat="server" ControlToValidate="add_txtndang" ErrorMessage="Bạn vui lòng nhập ngày đăng tin tức!" CssClass="text-danger" Display="Dynamic" />

            <asp:TextBox ID="add_txtnd" runat="server" Placeholder="Nội dung" CssClass="form-control" TextMode="MultiLine" Rows="3" /><br />
            <asp:RequiredFieldValidator ID="rfvNoidung" runat="server" ControlToValidate="add_txtnd" ErrorMessage="Bạn vui lòng nhập nội dung!" CssClass="text-danger" Display="Dynamic" />

            <asp:TextBox ID="add_txttt" runat="server" Placeholder="Trạng thái " CssClass="form-control" /><br />
            <asp:Button ID="btnThem" runat="server" Text="Thêm mới" CssClass="btn btn-success" OnClick="btnThem_Click" />
        </asp:Panel>
        <asp:Label ID="lblMessage" runat="server" CssClass="message-label" />
    </div>
</asp:Content>
