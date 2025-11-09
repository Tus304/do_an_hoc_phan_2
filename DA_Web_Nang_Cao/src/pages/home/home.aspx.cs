using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using DA_Web_Nang_Cao.src.component.header;
using DA_Web_Nang_Cao.src.model;
using System.Web.Script.Serialization;
namespace do_an_2.src.home

{
    public partial class home : System.Web.UI.Page
    {
        public List<modelItems> ProductsList = new List<modelItems>();
        public List<modelItems> SpecialProduct = new List<modelItems>();
        public List<modelItems> SpecialProductPromotion = new List<modelItems>();
        public List<modelItems> FoodGuide = new List<modelItems>();
        protected void Page_Load(object sender, EventArgs e)
        {


            if (!IsPostBack)
            {
                // Không cần đăng nhập nữa
                LoadData();
            }



        }

        private void LoadData()
        {
            ProductsList = GetProducts();
            SpecialProduct = GetsSpecialProducts();
            SpecialProductPromotion = GetProductPromotion();
          

            rptProducts.DataSource = ProductsList;
            rptSpecialProduct.DataSource = SpecialProduct;
            rptSpecialProductPromotion.DataSource = SpecialProductPromotion;
            

            rptProducts.DataBind();
            rptSpecialProduct.DataBind();
            rptSpecialProductPromotion.DataBind();
        

        }

        private List<modelItems> GetProducts()
        {
            List<modelItems> products = new List<modelItems>();
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT idItems,img0,price,promotion,nameItem FROM ITEMS WHERE satus='Còn hàng' ORDER BY dates DESC OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY";

                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int pri = Convert.ToInt32(reader["price"]); // Giá gốc
                        int pro = Convert.ToInt32(reader["promotion"]); // Tỷ lệ khuyến mãi (%)

                        // ✅ SỬA LỖI ĐỒNG BỘ: Tính GIÁ BÁN CUỐI CÙNG (Final Price)
                        int finalPrice = pri;
                        if (pro > 0)
                        {
                            // Nếu có KM, tính giá sau khi giảm
                            int discountAmount = (pri * pro) / 100;
                            finalPrice = pri - discountAmount;
                        }
                        // Nếu pro = 0, finalPrice giữ nguyên giá gốc (pri)

                        modelItems items = new modelItems
                        {
                            idItem = reader["idItems"].ToString(),
                            nameItem = reader["nameItem"].ToString(),
                            price = Convert.ToInt32(reader["price"]),
                            promotion = finalPrice, // ✅ Gán giá bán cuối cùng
                            img0 = reader["img0"].ToString()
                        };
                        products.Add(items);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    Response.Write("Lỗi: " + ex.Message);
                }
            }

            return products;
        }
        private List<modelItems> GetsSpecialProducts()
{
    List<modelItems> products = new List<modelItems>();
    string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

    using (SqlConnection conn = new SqlConnection(conStr))
    {
        // Query chỉ lấy 1 sản phẩm có KM cao nhất (ORDER BY promotion DESC)
        string query = @"select idItems,img0,price,promotion,nameItem,descs,satus,brand FROM ITEMS WHERE satus='Còn hàng' ORDER BY promotion DESC OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY";
        SqlCommand cmd = new SqlCommand(query, conn);
        try
        {
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int pri = Convert.ToInt32(reader["price"]);
                int pro = Convert.ToInt32(reader["promotion"]); // Tỷ lệ khuyến mãi (%)
                
                // ✅ SỬA LỖI ĐỒNG BỘ: Tính GIÁ BÁN CUỐI CÙNG (Final Price)
                int finalPrice = pri;
                if (pro > 0)
                {
                    int discountAmount = (pri * pro) / 100;
                    finalPrice = pri - discountAmount;
                }
                // Nếu pro = 0, finalPrice giữ nguyên giá gốc (pri)

                int pricePromotion = 0; // Giá trị tiền giảm tuyệt đối (giữ lại nếu cần hiển thị tỉ lệ)
                if (pro > 0)
                {
                    pricePromotion = (pri * pro) / 100;
                }
                
                string[] descSplit = reader["descs"].ToString().Trim().Split('.');
                
                modelItems item = new modelItems
                {
                    idItem = reader["idItems"].ToString(),
                    nameItem = reader["nameItem"].ToString(),
                    price = Convert.ToInt32(reader["price"]),
                    
                    // ✅ Gán giá bán cuối cùng đã tính (Final Price)
                    promotion = finalPrice, 
                    
                    img0 = reader["img0"].ToString(),
                    descs = descSplit[0],
                    satus = reader["satus"].ToString(),
                    brand = reader["brand"].ToString(),
                    
                    // Thêm trường này nếu bạn cần hiển thị phần trăm KM
                    percentPromotion = pro 
                };
                products.Add(item);
            }
        }
        catch (Exception ex)
        {
            Response.Write("Lỗi: " + ex.Message);
        }
    }
    return products;
}
        private List<modelItems> GetProductPromotion()
        {
            List<modelItems> products = new List<modelItems>();
            string conTro = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conTro))
            {
                string query = @"SELECT idItems,img0,price,promotion,nameItem FROM ITEMS WHERE satus='Còn hàng' AND quantitySold>500 ORDER BY dates OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY ";
                SqlCommand cmd = new SqlCommand(query, con);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int pri = Convert.ToInt32(reader["price"]); // Giá gốc
                        int pro = Convert.ToInt32(reader["promotion"]); // Tỷ lệ khuyến mãi (%)

                        // ✅ SỬA LỖI ĐỒNG BỘ: Tính GIÁ BÁN CUỐI CÙNG (Final Price)
                        int finalPrice = pri;
                        if (pro > 0)
                        {
                            int discountAmount = (pri * pro) / 100;
                            finalPrice = pri - discountAmount;
                        }
                        // Nếu pro = 0, finalPrice giữ nguyên giá gốc (pri)

                        modelItems items = new modelItems
                        {
                            idItem = reader["idItems"].ToString(),
                            nameItem = reader["nameItem"].ToString(),
                            price = Convert.ToInt32(reader["price"]), // Giá gốc
                            promotion = finalPrice, // ✅ Gán giá bán cuối cùng (để đồng bộ với Mini Cart)
                            img0 = reader["img0"].ToString()
                        };
                        products.Add(items);
                    }
                }
                catch (Exception ex)
                {
                    Response.Write("Lỗi: " + ex.Message);
                }
            }
            return products;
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
        // do_an_2.src.home.home.cs - Sửa hàm AddOrder_Command()

        protected void AddOrder_Command(object sender, CommandEventArgs e)
        {
            string productId = e.CommandArgument.ToString();
            int quantity = 1;

            string userId = GetUserIdFromCookie();
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            if (!string.IsNullOrEmpty(userId))
            {
                // ✅ ĐÃ ĐĂNG NHẬP: Triển khai logic SELECT -> UPDATE/INSERT
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // BƯỚC 1: Kiểm tra sản phẩm đã tồn tại
                    string checkQuery = "SELECT quantity, idOrders FROM ORDERS WHERE idUsers = @idUsers AND idItems = @idItems";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@idUsers", userId);
                    checkCmd.Parameters.AddWithValue("@idItems", productId);

                    SqlDataReader reader = checkCmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // BƯỚC 2A: Đã tồn tại -> UPDATE số lượng
                        int currentQty = reader.GetInt32(0);
                        int idOrderToUpdate = reader.GetInt32(1);
                        reader.Close(); // BẮT BUỘC đóng Reader

                        string updateQuery = "UPDATE ORDERS SET quantity = @newQuantity WHERE idOrders = @idOrder";
                        SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                        updateCmd.Parameters.AddWithValue("@newQuantity", currentQty + quantity);
                        updateCmd.Parameters.AddWithValue("@idOrder", idOrderToUpdate);
                        updateCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        // BƯỚC 2B: Chưa tồn tại -> INSERT dòng mới
                        reader.Close(); // BẮT BUỘT đóng Reader
                        string insertQuery = @"INSERT INTO ORDERS (quantity,idUsers,idItems) VALUES(@quantity,@idUsers,@idItems)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                        insertCmd.Parameters.AddWithValue("@quantity", quantity);
                        insertCmd.Parameters.AddWithValue("@idUsers", userId);
                        insertCmd.Parameters.AddWithValue("@idItems", productId);
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
            else
            {
                // ✅ CHƯA ĐĂNG NHẬP: Cập nhật Cookie tạm TempCart (Logic của bạn đã đúng)
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<modelItems> tempCart = new List<modelItems>();

                if (Request.Cookies["TempCart"] != null)
                    tempCart = js.Deserialize<List<modelItems>>(Request.Cookies["TempCart"].Value);

                var existingItem = tempCart.FirstOrDefault(x => x.idItem == productId);
                if (existingItem != null)
                    existingItem.quantity += quantity;
                else
                    tempCart.Add(new modelItems { idItem = productId, quantity = quantity });

                HttpCookie cookie = new HttpCookie("TempCart");
                cookie.Value = js.Serialize(tempCart);
                cookie.Expires = DateTime.Now.AddDays(7);
                Response.Cookies.Add(cookie);
            }

            // --- 2. Đồng bộ hóa UI (Header/Mini Cart và Toast) ---

            LoadData(); // Tải lại dữ liệu sản phẩm trang chính (nếu cần)

            // BẮT BUỘC: Tải lại dữ liệu và buộc UpdatePanel của Header cập nhật
            header1.LoadOrderList();

            // Tìm UpdatePanel bao quanh User Control Header (ID là "updHeaderCart")
            UpdatePanel updHeader = (UpdatePanel)this.FindControl("updHeaderCart");

            if (updHeader != null)
            {
                updHeader.Update(); // ⚡ Buộc cập nhật AJAX cho Header
            }

            // Hiển thị Toast (chạy sau khi AJAX hoàn tất)
            ScriptManager.RegisterStartupScript(this, GetType(), "showToast", "showToast();", true);
        }


    }



    }

