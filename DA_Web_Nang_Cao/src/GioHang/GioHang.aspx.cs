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

namespace DA_Web_Nang_Cao.src.GioHang
{
    public partial class GioHang : System.Web.UI.Page
    {
        public List<modelItems> ListOrderProduct = new List<modelItems>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            
                pageLoad();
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
        public void pageLoad()
        {
            ListOrderProduct = GetOrderProduct();
            rptListOder.DataSource = ListOrderProduct;
            rptListOder.DataBind();
            if (ListOrderProduct.Count > 0)
            {


                int tongTien = 0;


                foreach (modelItems item in ListOrderProduct)
                {
                    if (item.promotion == 0)
                    {
                        tongTien += item.price * item.quantity;
                    }
                    tongTien += item.promotion * item.quantity;
                }

                lblTongTient.Text = tongTien.ToString("N0") + "đ";


            }
            else
            {
                lblTongTient.Text = "0";

            }
        }
        public List<modelItems> GetOrderProduct()
        {
            List<modelItems> listItems = new List<modelItems>();
            string userId = GetUserIdFromCookie();

            if (!string.IsNullOrEmpty(userId))
            {
                // ✅ Người dùng đã login → lấy từ DB
                string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = @"
                        SELECT ITEMS.idItems, ITEMS.img0, ITEMS.promotion, ITEMS.nameItem, ITEMS.price, ORDERS.quantity, ORDERS.idOrders
                        FROM ORDERS
                        JOIN ITEMS ON ORDERS.idItems = ITEMS.idItems
                        WHERE ORDERS.idUsers = @userId
                        ORDER BY ITEMS.dates";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@userId", userId);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        int pri = Convert.ToInt32(reader["price"]);
                        int pro = Convert.ToInt32(reader["promotion"]);
                        int quant = Convert.ToInt32(reader["quantity"]);

                        int pricePromotion = pro > 0 ? pri - (pri * pro) / 100 : 0;

                        modelItems item = new modelItems
                        {
                            idItem = reader["idItems"].ToString(),
                            nameItem = reader["nameItem"].ToString(),
                            price = pri,
                            promotion = pricePromotion,
                            img0 = reader["img0"].ToString(),
                            quantity = quant,
                            idOrder = Convert.ToInt32(reader["idOrders"])
                        };

                        listItems.Add(item);
                    }
                }
            }
            else
            {
                // ✅ Người dùng chưa login → lấy từ cookie TempCart
                HttpCookie cookieCart = Request.Cookies["TempCart"];
                if (cookieCart != null)
                {
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    List<modelItems> tempCart = js.Deserialize<List<modelItems>>(cookieCart.Value);

                    string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        con.Open();
                        foreach (var cartItem in tempCart)
                        {
                            string query = "SELECT idItems, img0, price, promotion, nameItem FROM ITEMS WHERE idItems=@idItem";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@idItem", cartItem.idItem);
                                SqlDataReader reader = cmd.ExecuteReader();
                                if (reader.Read())
                                {
                                    int pri = Convert.ToInt32(reader["price"]);
                                    int pro = Convert.ToInt32(reader["promotion"]);
                                    int pricePromotion = pro > 0 ? pri - (pri * pro) / 100 : 0;

                                    modelItems item = new modelItems
                                    {
                                        idItem = reader["idItems"].ToString(),
                                        nameItem = reader["nameItem"].ToString(),
                                        price = pri,
                                        promotion = pricePromotion,
                                        img0 = reader["img0"].ToString(),
                                        quantity = cartItem.quantity,
                                        idOrder = Int32.Parse(reader["idItems"].ToString())
                                    };
                                    listItems.Add(item);
                                }
                                reader.Close();
                            }
                        }
                    }
                }
            }

            return listItems;
        }

        // DA_Web_Nang_Cao.src.GioHang.GioHang
        protected void btnXemThem_Click(object sender, EventArgs e)
        {
            Response.Redirect("/src/pages/product/product");
        }
        protected void btnThanhToan_Click(object sender, EventArgs e)
        {
            string userId = GetUserIdFromCookie();

            if (!string.IsNullOrEmpty(userId))
            {
                // Đã đăng nhập -> Chuyển hướng đến trang thanh toán
                Response.Redirect("/src/thanhtoan/thanhtoan");
            }
            else
            {
                // Chưa đăng nhập -> Chuyển hướng đến trang đăng nhập và lưu lại trang đích
                Response.Redirect("/src/dangkydangnhap/login.aspx?ReturnUrl=/src/thanhtoan/thanhtoan");
            }
        }
        protected void OnclickConFirm(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "updateQuantity")
            {
                TextBox txtQty = (TextBox)e.Item.FindControl("txt_Quantity");
                int newQty = 1;
                if (txtQty != null && int.TryParse(txtQty.Text.Trim(), out int parsedQty))
                    newQty = parsedQty;

                string userId = GetUserIdFromCookie();
                string id = e.CommandArgument.ToString();
                string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

                if (!string.IsNullOrEmpty(userId))
                {
                    // update DB
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        string query = "UPDATE ORDERS SET quantity=@quan WHERE idOrders=@id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@quan", newQty);
                        cmd.Parameters.AddWithValue("@id", id);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    // update cookie TempCart
                    HttpCookie cookieCart = Request.Cookies["TempCart"];
                    if (cookieCart != null)
                    {
                        JavaScriptSerializer js = new JavaScriptSerializer();
                        List<modelItems> tempCart = js.Deserialize<List<modelItems>>(cookieCart.Value);
                        var existItem = tempCart.FirstOrDefault(x => x.idItem == id);
                        if (existItem != null)
                            existItem.quantity = newQty;

                        cookieCart.Value = js.Serialize(tempCart);
                        cookieCart.Expires = DateTime.Now.AddDays(7);
                        Response.Cookies.Add(cookieCart);
                    }
                }

                pageLoad();
                headerHome.LoadOrderList();
                UpdatePanel updHeader = (UpdatePanel)this.FindControl("updHeaderCart");

                if (updHeader != null)
                {
                    updHeader.Update(); // Yêu cầu AJAX làm mới Giỏ hàng mini
                }
            }
        }
        public void xoa(object sender, CommandEventArgs e)
        {
            string userId = GetUserIdFromCookie();
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            string id = e.CommandArgument.ToString();

            if (!string.IsNullOrEmpty(userId))
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "DELETE FROM ORDERS WHERE idOrders=@idO";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@idO", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            else
            {
                // xóa cookie
                HttpCookie cookieCart = Request.Cookies["TempCart"];
                if (cookieCart != null)
                {
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    List<modelItems> tempCart = js.Deserialize<List<modelItems>>(cookieCart.Value);
                    tempCart.RemoveAll(x => x.idItem == id);

                    cookieCart.Value = js.Serialize(tempCart);
                    cookieCart.Expires = DateTime.Now.AddDays(7);
                    Response.Cookies.Add(cookieCart);
                }
            }

            pageLoad();
            headerHome.LoadOrderList();
            UpdatePanel updHeader = (UpdatePanel)this.FindControl("updHeaderCart");

            if (updHeader != null)
            {
                updHeader.Update(); // Yêu cầu AJAX làm mới Giỏ hàng mini
            }
        }

    }
}