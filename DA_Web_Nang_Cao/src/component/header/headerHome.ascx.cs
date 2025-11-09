using DA_Web_Nang_Cao.src.model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DA_Web_Nang_Cao.src.component.header
{
    public partial class headerHome : System.Web.UI.UserControl
    {
        public List<modelItems> ListOrderProduct = new List<modelItems>();
        public List<modelUsers> totalMonyProduct = new List<modelUsers>();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string userId = GetUserIdFromCookie();

                // ✅ Kiểm tra cookie đăng nhập
                if (!string.IsNullOrEmpty(userId))
                {
                    pnlLoggedIn.Visible = true;
                    pnlNotLogin.Visible = false;

                    // Chỉ load dữ liệu khi có user
                    LoadOrderList();
                }
                else
                {
                    pnlLoggedIn.Visible = false;
                    pnlNotLogin.Visible = true;

                    // Xóa dữ liệu hiển thị cũ
                    ListOrderProduct.Clear();
                    totalMonyProduct.Clear();
                    rptListOder.DataSource = null;
                    rptListOder.DataBind();
                    rptTotalMony.DataSource = null;
                    rptTotalMony.DataBind();
                    totalMoney.Text = "0đ";
                    lblInform.Text = "0";
                }

                p_boxSearch.Visible = false;
            }

            string url = Request.Url.AbsolutePath;
            if (url == "/src/pages/home/home")
            {
                lbl_homeLink.CssClass = "linkPageChoose";
            }
            else if (url == "/src/pages/product/product")
            {
                lbl_ProductLink.CssClass = "linkPageChoose";
            }
            else if (url == "/src/LienHe/LienHe")
            {
                lbl_ContactLink.CssClass = "linkPageChoose";
            }
            else if (url == "/src/pages/News/News")
            {
                lbl_newsLink.CssClass = "linkPageChoose";
            }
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
        public void OnclickOpendSearch(object sender, EventArgs e)
        {
            if (p_boxSearch.Visible == true)
            {
                p_boxSearch.Visible = false;
            }
            else
            {
                p_boxSearch.Visible = true;
            }

        }
        public void LoadOrderList()
        {
            ListOrderProduct = GetOrderProduct();
            rptListOder.DataSource = ListOrderProduct;
            rptListOder.DataBind();
            totalMonyProduct = GetTotalMony();
            rptTotalMony.DataSource = totalMonyProduct;
            rptTotalMony.DataBind();

            // Đặt lại text mặc định
            lblCorrect.Text = "Không có thông tin cho loại dữ liệu này";

            if (ListOrderProduct.Count > 0)
            {
                lblInform.Text = ListOrderProduct.Count.ToString();
                lblCorrect.Text = "";
                int tongTien = 0;

                foreach (modelItems item in ListOrderProduct)
                {
                    int giaThanhToan;

                    // ✅ SỬA LỖI CỘNG DỒN: Xác định giá thanh toán cuối cùng (Final Price)
                    // Nếu item.promotion > 0, sử dụng giá khuyến mãi.
                    if (item.promotion > 0)
                    {
                        giaThanhToan = item.promotion;
                    }
                    else
                    {
                        // Nếu item.promotion = 0, sử dụng giá gốc (item.price)
                        giaThanhToan = item.price;
                    }

                    // ✅ Chỉ cộng một lần giá cuối cùng
                    tongTien += giaThanhToan * item.quantity;
                }

                totalMoney.Text = tongTien.ToString("N0") + "đ";
            }
            else
            {
                lblInform.Text = "0";
                totalMoney.Text = "0đ";
            }
        }
        public List<modelUsers> GetTotalMony()
        {
            List<modelUsers> user = new List<modelUsers>();
                string userId = GetUserIdFromCookie();
                if (userId != null)
                {
                     try
            {
                
                string contro = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                using (SqlConnection con = new SqlConnection(contro))
                {
                    string query = @" SELECT moneys FROM USERS WHERE idUsers=@idUser";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@idUser", userId);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            modelUsers modelUsers = new modelUsers
                            {
                                moneys = Convert.ToInt32(reader["moneys"]),
                            };
                            user.Add(modelUsers);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("Lỗi: " + ex.Message);

            }
                }
         
            return user;
        }
        public List<modelItems> GetOrderProduct()
        {
            List<modelItems> listItems = new List<modelItems>();
            string userId = GetUserIdFromCookie();
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                if (!string.IsNullOrEmpty(userId))
                {
                    // ✅ ĐÃ ĐĂNG NHẬP: Lấy từ Database (Bảng ORDERS)
                    string query = @"
                SELECT ITEMS.idItems, ITEMS.img0, ITEMS.promotion, ITEMS.nameItem, ITEMS.price, ORDERS.quantity, ORDERS.idOrders
                FROM ORDERS
                JOIN ITEMS ON ORDERS.idItems = ITEMS.idItems
                WHERE ORDERS.idUsers = @userId
                ORDER BY ITEMS.dates"; // Giữ nguyên ORDER BY ITEMS.dates nếu bạn cần sắp xếp

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            int pri = Convert.ToInt32(reader["price"]);
                            int pro = Convert.ToInt32(reader["promotion"]);
                            int quant = Convert.ToInt32(reader["quantity"]);

                            // Tính GIÁ CUỐI CÙNG: Giá gốc nếu không KM (pro=0), hoặc Giá sau KM
                            int finalPrice = pro > 0 ? pri - (pri * pro) / 100 : pri;

                            listItems.Add(new modelItems
                            {
                                idItem = reader["idItems"].ToString(),
                                nameItem = reader["nameItem"].ToString(),
                                price = pri,
                                promotion = finalPrice, // ✅ Gán giá cuối cùng
                                img0 = reader["img0"].ToString(),
                                quantity = quant,
                                idOrder = Convert.ToInt32(reader["idOrders"])
                            });
                        }
                        reader.Close();
                    }
                }
                else
                {
                    // ✅ CHƯA ĐĂNG NHẬP: Lấy từ cookie TempCart
                    HttpCookie cookieCart = Request.Cookies["TempCart"];
                    if (cookieCart != null)
                    {
                        JavaScriptSerializer js = new JavaScriptSerializer();
                        List<modelItems> tempCart = js.Deserialize<List<modelItems>>(cookieCart.Value);

                        // Lặp qua các item trong cookie để lấy chi tiết từ DB
                        foreach (var cartItem in tempCart)
                        {
                            // TẠO SqlCommand MỚI và MỞ Reader trong mỗi vòng lặp
                            string query = "SELECT idItems, img0, price, promotion, nameItem FROM ITEMS WHERE idItems=@idItem";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@idItem", cartItem.idItem);
                                SqlDataReader reader = cmd.ExecuteReader();

                                if (reader.Read())
                                {
                                    int pri = Convert.ToInt32(reader["price"]);
                                    int pro = Convert.ToInt32(reader["promotion"]);

                                    // ✅ SỬA LỖI: Tính GIÁ CUỐI CÙNG (Gán giá gốc nếu không KM)
                                    int finalPrice = pro > 0 ? pri - (pri * pro) / 100 : pri;

                                    listItems.Add(new modelItems
                                    {
                                        idItem = reader["idItems"].ToString(),
                                        nameItem = reader["nameItem"].ToString(),
                                        price = pri,
                                        promotion = finalPrice, // ✅ Gán giá cuối cùng
                                        img0 = reader["img0"].ToString(),
                                        quantity = cartItem.quantity,
                                        // ✅ ĐỒNG BỘ: Gán idItem cho idOrder để các nút xóa/cập nhật hoạt động
                                        idOrder = Int32.Parse(reader["idItems"].ToString())
                                    });
                                }
                                reader.Close();
                            }
                        }
                    }
                }
            }
            return listItems;
        }

        public class SearchEventArgs : EventArgs
        {
            public string search { get; set; }

            public SearchEventArgs(string searchs)
            {
                search = searchs;
            }
        }
        public event EventHandler<SearchEventArgs> searchProduct;
        public void OnclickSearchProduct(object sender, EventArgs e)
        {
            if (searchProduct != null)
            {
                searchProduct(this, new SearchEventArgs(txt_search.Text));

            }
            if (Request.Url.AbsolutePath != "/src/pages/product/product"|| Request.Url.AbsolutePath != "/src/pages/product/product?search=" + Server.UrlEncode(txt_search.Text))
            {
                Response.Redirect("/src/pages/product/product.aspx?search=" + Server.UrlEncode(txt_search.Text));
            }

        }
        public class SearchEventArgsCategory : EventArgs
        {
            public string category { get; set; }

            public SearchEventArgsCategory(string categorys)
            {
                category = categorys;
            }
        }
        public event EventHandler<SearchEventArgsCategory> categoryProduct;
        public void OnCommentCategoryHeader(object sender, CommandEventArgs e)
        {
            if (categoryProduct != null)
            {
                categoryProduct(this, new SearchEventArgsCategory(e.CommandArgument.ToString()));
            }
           
            if(Request.Url.AbsolutePath != "/src/pages/product/product")
            {
                Response.Redirect("/src/pages/product/product.aspx?category=" + Server.UrlEncode(e.CommandArgument.ToString()));
            }

        }
        public void OnclickGioHang(object sender, EventArgs e)
        {
            Response.Redirect("/src/GioHang/GioHang");

        }
        public void OnclickThanhToan(object sender, EventArgs e)
        {
            Response.Redirect("/src/thanhtoan/thanhtoan");
        }
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // Xóa cookie đăng nhập
            if (Request.Cookies["loginUser"] != null)
            {
                HttpCookie cookie = new HttpCookie("loginUser");
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie);
            }

            // Ẩn phần đã đăng nhập
            pnlLoggedIn.Visible = false;
            pnlNotLogin.Visible = true;

            // ✅ Xóa dữ liệu cũ trong giỏ hàng + số tiền
            ListOrderProduct.Clear();
            totalMonyProduct.Clear();
            rptListOder.DataSource = null;
            rptListOder.DataBind();
            rptTotalMony.DataSource = null;
            rptTotalMony.DataBind();
            totalMoney.Text = "0đ";
            lblInform.Text = "0";
            lblCorrect.Text = "Không có thông tin cho loại dữ liệu này";
        }




    }
}