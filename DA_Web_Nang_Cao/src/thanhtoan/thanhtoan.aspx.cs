using DA_Web_Nang_Cao.src.model;
using Microsoft.AspNet.Identity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.EnterpriseServices;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Net.Mime.MediaTypeNames;

namespace DA_Web_Nang_Cao.src.thanhtoan
{
    public class modelItems
    {
        public string idItem { get; set; }
        public string nameItem { get; set; }
        public int price { get; set; }
        public int promotion { get; set; }
        public string img0 { get; set; }
        public int quantity { get; set; } // Số lượng khách mua

        // === THÊM 2 DÒNG NÀY (thay cho StockQuantity) ===
        public int TotalQuantity { get; set; } // Tổng số lượng
        public int QuantitySold { get; set; }  // Đã bán
    }
    public partial class thanhtoan : System.Web.UI.Page
    {
        public List<modelItems> ListOrderProduct = new List<modelItems>();

        private Dictionary<string, List<string>> tinhToXa = new Dictionary<string, List<string>>()
        {
            { "Hà Nội ", new List<string> { "Phường Cửa Nam", "Phường Hoàn Kiếm", "Phường Thanh Xuân", "Phường Cầu Giấy", "Phường Chương Mỹ"}},
            { "Thành phố Hồ Chí Minh", new List<string> {"Phường Sài Gòn", "Phường Tân Định", "Phường Bến Thành", "Phường Gò Vấp", "Phường Thủ Dầu Một"}},
            { "Bắc Ninh", new List<string> {"Phường Từ Sơn", "Phường Vũ Ninh", "Phường Nam Sơn", "Xã Xuân Cẩm", "Xã Đồng Việt"}},
            { "Lâm Đồng", new List<string> {"Phường Hàm Thắng", "Phường Bình Thuận", "Phường Phan Thiết", "Xã Thuận An", "Xã Tân Hải"}},
            {"Ninh Bình" , new List<string> { "Xã Yên Mạc","Xã Đồng Thái","Xã Yên Từ", "Xã Lai Thành", "Xã Yên Mô" } },
        };
        private int tongTien;
        protected void Page_Load(object sender, EventArgs e)
        {
            string userId = GetUserIdFromCookie();

            if (userId == null)

            {
                Response.Redirect("/src/dangkydangnhap/login");
                return;
            }

            if (!IsPostBack)
            {
                LoadTinh();
                LoadOrderList();
            }
        }

        private void LoadTinh()

        {

            ListOrderProduct = GetOrderProduct();

            rptListoder.DataSource = ListOrderProduct;

            rptListoder.DataBind();

            ddlTinh.Items.Clear();

            ddlTinh.Items.Add("--- Chọn tỉnh/thành phố ---");

            foreach (var tinh in tinhToXa.Keys)
            {

                ddlTinh.Items.Add(tinh);
            }
            ddlTinh.Items.Add("-- Khác --");
            LoadOrderList();
            ddlXa.Items.Clear();
            ddlXa.Items.Add("--- Chọn phường/xã ---");
        }

        private string GetUserIdFromCookie()
        {
            HttpCookie cookie = Request.Cookies["loginUser"];
            if (cookie != null && cookie["idUsers"] != null)
            {
                return cookie["idUsers"];
            }
            return null;
        }
        private void ResetForm()

        {

            txtTenNguoiMua.Text = "";

            txtEmail.Text = "";

            txtSDTNhan.Text = "";

            txtTenNguoiNhan.Text = "";

            txtSDTMua.Text = "";

            txtDiaChi.Text = "";

            txtGhiChu.Text = "";

            ddlTinh.SelectedIndex = 0;
            ddlXa.Items.Clear();
            ddlXa.Items.Add("--- Chọn xã/phường---");

        }
        public void LoadOrderList()
        {
            ListOrderProduct = GetOrderProduct();
            rptListoder.DataSource = ListOrderProduct;
            rptListoder.DataBind();

            //  Khai báo "tongTien" ở đây
            int tongTien = 0;

            if (ListOrderProduct.Count > 0)
            {
                foreach (modelItems item in ListOrderProduct)
                {
                    tongTien += item.price * item.quantity;
                }

                // Dòng này gán giá trị cho Label Tạm tính
                totalMoney.Text = tongTien.ToString("N0") + "d";
            }
            else
            {
                totalMoney.Text = "0d";
            }
            int shippingFee = 0;
            if (tongTien < 500000 && tongTien > 0)
            {
                shippingFee = 15000; // shippingFee sẽ là 15,000
            }
            else if (tongTien >= 500000)
            {
                shippingFee = 20000;
            }
            int finalTotal = tongTien + shippingFee;
            // Gán giá trị ra 2 Label còn lại
            lblPhiShip.Text = shippingFee.ToString("N0") + "d";
            lblTongCong.Text = finalTotal.ToString("N0") + "d";
        }
        public List<modelItems> GetOrderProduct()
        {
            List<modelItems> modelItens = new List<modelItems>();
            string contro = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(contro))
            {
                // === SỬA CÂU QUERY: Lấy totalQuantity và quantitySold ===
                string query = @"SELECT ITEMS.idItems, ITEMS.img0, ITEMS.promotion, ITEMS.nameItem, ITEMS.price, 
                                    ITEMS.totalQuantity,  -- Lấy tổng số lượng
                                    ITEMS.quantitySold,   -- Lấy số lượng đã bán
                                    ORDERS.quantity       -- Lấy số lượng khách mua
                             FROM ORDERS
                             JOIN ITEMS ON ORDERS.idItems = ITEMS.idItems
                             JOIN USERS ON ORDERS.idUsers = USERS.idUsers
                             WHERE ORDERS.idUsers = @userId
                             ORDER BY ITEMS.dates";

                SqlCommand cmd = new SqlCommand(query, con);
                string userId = GetUserIdFromCookie();
                cmd.Parameters.AddWithValue("@userId", userId);
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        int pri = Convert.ToInt32(reader["price"]);
                        int pro_percent = Convert.ToInt32(reader["promotion"]);
                        int quant = Convert.ToInt32(reader["quantity"]);

                        int finalUnitPrice = (pro_percent > 0) ? (pri - (pri * pro_percent) / 100) : pri;

                        string[] name = reader["nameItem"].ToString().Trim().Split(' ');
                        string displayName = name.Length >= 3
                                ? $"{name[0]} {name[1]} {name[2]}..."
                                : reader["nameItem"].ToString();

                        modelItems item = new modelItems
                        {
                            idItem = reader["idItems"].ToString(),
                            nameItem = displayName,
                            price = finalUnitPrice,
                            promotion = pro_percent,
                            img0 = reader["img0"].ToString(),
                            quantity = quant, // Số lượng khách mua

                            // === THÊM 2 DÒNG NÀY ===
                            TotalQuantity = Convert.ToInt32(reader["totalQuantity"]),
                            QuantitySold = Convert.ToInt32(reader["quantitySold"])
                        };
                        modelItens.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    Response.Write("Lỗi: " + ex.Message);
                }
            }
            return modelItens;
        }
        protected void ddlTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTinh = ddlTinh.SelectedValue;

            if (selectedTinh == "-- Khác --")
            {
                // --- Lôgic khi chọn "Khác" ---

                // 1. Ẩn DropDown Xã
                ddlXa.Visible = false;

                // 2. Hiện 2 TextBox để tự nhập
                txtTinhKhac.Visible = true;
                txtXaKhac.Visible = true;
            }
            else
            {
                // --- Lôgic bình thường (như cũ) ---

                // 1. Hiện DropDown Xã
                ddlXa.Visible = true;

                // 2. Ẩn 2 TextBox
                txtTinhKhac.Visible = false;
                txtXaKhac.Visible = false;

                // 3. Nạp danh sách Xã như cũ
                ddlXa.Items.Clear();
                ddlXa.Items.Add("-- Chọn phường/xã --");
                if (tinhToXa.ContainsKey(selectedTinh))
                {
                    foreach (var Xa in tinhToXa[selectedTinh])
                    {
                        ddlXa.Items.Add(Xa);
                    }
                }
            }
        }
        protected void btnThanhToan_Click(object sender, EventArgs e)
        {
            string userId = GetUserIdFromCookie();
            if (userId == null)
            {
                Response.Redirect("/src/dangkydangnhap/login");
                return;
            }

            ListOrderProduct = GetOrderProduct();
            if (ListOrderProduct.Count == 0)
            {
                Response.Write("<script>alert('Giỏ hàng của bạn đang rỗng.');</script>");
                return;
            }

            // BƯỚC 1: KIỂM TRA TỒN KHO (Đã tách ra hàm con)
            if (!KiemTraTonKho(ListOrderProduct))
            {
                return; // Dừng lại nếu không đủ hàng
            }

            // BƯỚC 2: LẤY THÔNG TIN ĐỊA CHỈ (Đã tách ra hàm con)
            string fullAddress = LayDiaChiDayDu();
            if (fullAddress == null)
            {
                return; // Dừng lại nếu địa chỉ không hợp lệ
            }

            // BƯỚC 3: TÍNH TOÁN TIỀN (Đã tách ra hàm con)
            int shippingFee;
            int subtotal;
            int finalTotal = TinhToanChiPhi(ListOrderProduct, out subtotal, out shippingFee);

            // BƯỚC 4: XỬ LÝ DATABASE (Transaction)
            string DefaultConnection = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(DefaultConnection))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string paymentMethod = rblPaymentMethod.SelectedValue;

                    // BƯỚC 4.1: XỬ LÝ THANH TOÁN ONLINE (Nếu có)
                    if (paymentMethod == "Online")
                    {
                        if (!XuLyThanhToanOnline(conn, transaction, userId, finalTotal))
                        {
                            transaction.Rollback(); // Hoàn tác nếu không đủ tiền
                            return;
                        }
                    }

                    // BƯỚC 4.2 -> 4.4: LƯU HÓA ĐƠN, TRỪ KHO, XÓA GIỎ HÀNG
                    LuuDonHangVaoDatabase(conn, transaction, userId, fullAddress, paymentMethod, subtotal, shippingFee, finalTotal, ListOrderProduct);

                    // BƯỚC 4.5: HOÀN TẤT
                    transaction.Commit();
                    Session["ThanhToanMessage"] = "Thanh toán thành công!";
                    Response.Redirect("/src/pages/home/home.aspx", false); ;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Response.Write("<script>alert('Đã xảy ra lỗi: " + ex.Message.Replace("'", "") + " ');</script>");
                }
            }
        }

        // Hàm con cho BƯỚC 1
        private bool KiemTraTonKho(List<modelItems> ListOrderProduct)
        {
            foreach (modelItems item in ListOrderProduct)
            {
                int soLuongConLai = item.TotalQuantity - item.QuantitySold;
                if (soLuongConLai < item.quantity)
                {
                    Response.Write($"<script>alert('Sản phẩm [{item.nameItem}] không đủ hàng. Chỉ còn {soLuongConLai} sản phẩm.');</script>");
                    return false; // Không đủ hàng
                }
            }
            return true; // Đủ hàng
        }

        // Hàm con cho BƯỚC 2
        private string LayDiaChiDayDu()
        {
            string diaChi_Tinh = "";
            string diaChi_Xa = "";

            if (ddlTinh.SelectedValue == "-- Khác --")
            {
                diaChi_Tinh = txtTinhKhac.Text.Trim();
                diaChi_Xa = txtXaKhac.Text.Trim();
            }
            else
            {
                diaChi_Tinh = ddlTinh.SelectedValue;
                diaChi_Xa = ddlXa.SelectedValue;
                if (ddlXa.SelectedIndex == 0 || ddlTinh.SelectedIndex == 0)
                {
                    Response.Write("<script>alert('Vui lòng chọn đầy đủ Tỉnh và Xã.');</script>");
                    return null; // Địa chỉ không hợp lệ
                }
            }

            if (string.IsNullOrEmpty(txtDiaChi.Text) || string.IsNullOrEmpty(diaChi_Tinh) || string.IsNullOrEmpty(diaChi_Xa))
            {
                Response.Write("<script>alert('Vui lòng nhập đầy đủ địa chỉ, tỉnh thành, và phường xã.');</script>");
                return null; // Địa chỉ không hợp lệ
            }

            return $"{txtDiaChi.Text.Trim()}, {diaChi_Xa}, {diaChi_Tinh}"; // Trả về địa chỉ đầy đủ
        }

        // Hàm con cho BƯỚC 3
        private int TinhToanChiPhi(List<modelItems> ListOrderProduct, out int subtotal, out int shippingFee)
        {
            subtotal = 0;
            foreach (modelItems item in ListOrderProduct)
            {
                subtotal += item.price * item.quantity;
            }

            shippingFee = (subtotal < 500000) ? 15000 : 20000;

            return subtotal + shippingFee; // Trả về tổng tiền cuối cùng
        }

        // Hàm con cho BƯỚC 4.1
        private bool XuLyThanhToanOnline(SqlConnection conn, SqlTransaction transaction, string userId, int finalTotal)
        {
            SqlCommand getMoneyCmd = new SqlCommand("SELECT moneys FROM USERS WHERE idUsers = @idUsers", conn, transaction);
            getMoneyCmd.Parameters.AddWithValue("@idUsers", Convert.ToInt32(userId)); // CHUYỂN ĐÚNG KIỂU

            object result = getMoneyCmd.ExecuteScalar();

            // Nếu NULL → gán = 0
            int soDu = (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);

            if (soDu < finalTotal)
            {
                Response.Write("<script>alert('Bạn không đủ tiền trong tài khoản để thanh toán.');</script>");
                return false; // Không đủ tiền
            }

            int soDuMoi = soDu - finalTotal;
            SqlCommand updateMoneyCmd = new SqlCommand("UPDATE USERS SET moneys = @total WHERE idUsers = @idUsers", conn, transaction);
            updateMoneyCmd.Parameters.AddWithValue("@total", soDuMoi);
            updateMoneyCmd.Parameters.AddWithValue("@idUsers", Convert.ToInt32(userId)); // CHUYỂN ĐÚNG KIỂU
            updateMoneyCmd.ExecuteNonQuery();

            return true; // Trừ tiền thành công
        }


        // Hàm con cho BƯỚC 4.2, 4.3, 4.4
        private void LuuDonHangVaoDatabase(SqlConnection conn, SqlTransaction transaction, string userId, string fullAddress, string paymentMethod, int subtotal, int shippingFee, int finalTotal, List<modelItems> ListOrderProduct)
        {
            // BƯỚC 4.2: LƯU HÓA ĐƠN
            string sqlInsertInvoice = @"
        INSERT INTO Invoices (idUsers, CustomerName, Phone, FullAddress, Note, PaymentMethod, Subtotal, ShippingFee, FinalTotal, OrderDate, Status)
        VALUES (@idUsers, @CustomerName, @Phone, @FullAddress, @Note, @PaymentMethod, @Subtotal, @ShippingFee, @FinalTotal, GETDATE(), N'Chờ xử lý');
        SELECT SCOPE_IDENTITY();";

            SqlCommand cmdInvoice = new SqlCommand(sqlInsertInvoice, conn, transaction);
            cmdInvoice.Parameters.AddWithValue("@idUsers", userId);
            cmdInvoice.Parameters.AddWithValue("@CustomerName", txtTenNguoiNhan.Text);
            cmdInvoice.Parameters.AddWithValue("@Phone", txtSDTNhan.Text);
            cmdInvoice.Parameters.AddWithValue("@FullAddress", fullAddress);
            cmdInvoice.Parameters.AddWithValue("@Note", txtGhiChu.Text);
            cmdInvoice.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
            cmdInvoice.Parameters.AddWithValue("@Subtotal", subtotal);
            cmdInvoice.Parameters.AddWithValue("@ShippingFee", shippingFee);
            cmdInvoice.Parameters.AddWithValue("@FinalTotal", finalTotal);
            int newInvoiceID = Convert.ToInt32(cmdInvoice.ExecuteScalar());

            // BƯỚC 4.3: LƯU CHI TIẾT HÓA ĐƠN VÀ TRỪ KHO
            foreach (modelItems item in ListOrderProduct)
            {
                // 4.3a: Lưu chi tiết
                string sqlInsertDetail = @"
            INSERT INTO InvoiceDetails (InvoiceID, idItem, quantity, priceAtPurchase)
            VALUES (@InvoiceID, @idItem, @quantity, @priceAtPurchase)";
                SqlCommand cmdDetail = new SqlCommand(sqlInsertDetail, conn, transaction);
                cmdDetail.Parameters.AddWithValue("@InvoiceID", newInvoiceID);
                cmdDetail.Parameters.AddWithValue("@idItem", item.idItem);
                cmdDetail.Parameters.AddWithValue("@quantity", item.quantity);
                cmdDetail.Parameters.AddWithValue("@priceAtPurchase", item.price);
                cmdDetail.ExecuteNonQuery();

                // 4.3b: Cập nhật kho (Trừ số lượng)
                SqlCommand updateStockCmd = new SqlCommand(
                    "UPDATE ITEMS SET quantitySold = quantitySold + @SoLuongMua WHERE idItems = @idItems",
                    conn, transaction);
                updateStockCmd.Parameters.AddWithValue("@SoLuongMua", item.quantity);
                updateStockCmd.Parameters.AddWithValue("@idItems", item.idItem);
                updateStockCmd.ExecuteNonQuery();
            }

            // BƯỚC 4.4: XÓA GIỎ HÀNG (Bảng ORDERS)
            SqlCommand deleteOrdersCmd = new SqlCommand("DELETE FROM ORDERS WHERE idUsers = @idUsers", conn, transaction);
            deleteOrdersCmd.Parameters.AddWithValue("@idUsers", userId);
            deleteOrdersCmd.ExecuteNonQuery();
        }
    }

}