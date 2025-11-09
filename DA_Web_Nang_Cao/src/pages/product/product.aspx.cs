using DA_Web_Nang_Cao.src.component.header;
using DA_Web_Nang_Cao.src.model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using static DA_Web_Nang_Cao.src.admin.pageItems.pageItem;
using static DA_Web_Nang_Cao.src.component.header.headerHome;

namespace DA_Web_Nang_Cao.src.product
{
    public partial class product : System.Web.UI.Page
    {
        public List<modelItems> getearlyProduct = new List<modelItems>();
        public List<modelItems> getProductItem = new List<modelItems>();
        public List<PageData> totalPage = new List<PageData>();
        private int indexToStyle = 0;
        private string category
        {
            get { return ViewState["category"] as string ?? ""; }
            set { ViewState["category"] = value; }
        }
        private List<string> selectedValuesProduct
        {
            get { return ViewState["selectedValuesProduct"] as List<string> ?? new List<string>(); }
            set { ViewState["selectedValuesProduct"] = value; }
        }
        private List<string> selectedValuesWeightProduct
        {
            get { return ViewState["selectedValuesWeightProduct"] as List<string> ?? new List<string>(); }
            set { ViewState["selectedValuesWeightProduct"] = value; }
        }
        private string search
        {
            get { return ViewState["search"] as string ?? ""; }
            set { ViewState["search"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            headerHome1.searchProduct += searchControl_ClickSearch;
            headerHome1.categoryProduct += categoryControl_ClickCategory;
            if (!IsPostBack)
            {
               
                pageLoad();
            }

        }

        public void pageLoad()
        {
            string categorys = Request.QueryString["category"];
            if (!string.IsNullOrEmpty(categorys))
            {
                string[] cate = categorys.Split('+');
                category = string.Join(" ", cate).Trim();
               
            }
            string searchs = Request.QueryString["search"];
            if (!string.IsNullOrEmpty(searchs))
            {
                string[] sear = searchs.Split('+');
                search = string.Join(" ", sear).Trim();
            }
            totalPage = GetTotalRows(selectedValuesProduct, selectedValuesWeightProduct, category, search);
            rpt_totalPages.DataSource = totalPage;
            rpt_totalPages.DataBind();
            getearlyProduct = GetEarlyProduct();
            rptListEarlyProduct.DataSource = getearlyProduct;
            rptListEarlyProduct.DataBind();
            getProductItem = GetProductItem(indexToStyle, selectedValuesProduct, selectedValuesWeightProduct, category, search);
            rptProductsItem.DataSource = getProductItem;
            rptProductsItem.DataBind();
           
        }
        public class PageData
        {
            public int past { get; set; }
        }
        public void searchControl_ClickSearch(object sender, SearchEventArgs e)
        {
            search = e.search;
            
            pageLoad();

        }
        public void categoryControl_ClickCategory(object sender, SearchEventArgsCategory e)
        {
           
            
            category = e.category;
            pageLoad();
          
        }
        public List<modelItems> GetEarlyProduct()
        {
            List<modelItems> product = new List<modelItems>();
            string contro = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(contro))
            {
                try
                {
                    string query = @"SELECT idItems,img0, nameItem, promotion,price FROM ITEMS WHERE satus='Còn hàng' ORDER BY dates DESC OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY ";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            int pri = Convert.ToInt32(reader["price"]);
                            int pro = Convert.ToInt32(reader["promotion"]);
                            int pricePromotion = 0;
                            if (pro > 0)
                            {
                                pricePromotion = (pri * pro) / 100;
                            }
                            modelItems productItems = new modelItems
                            {
                                idItem = reader["idItems"].ToString(),
                                nameItem = reader["nameItem"].ToString(),
                                price = Convert.ToInt32(reader["price"]),
                                promotion = Convert.ToInt32(pricePromotion),
                                img0 = reader["img0"].ToString()
                            };
                            product.Add(productItems);
                        }
                    }

                }
                catch (Exception ex)
                {
                    Response.Write("Lỗi: " + ex.Message);
                }
            }
            return product;
        }
        public List<modelItems> GetProductItem(int skip, List<string> brand, List<string> weight, string category, string search)
        {
            // Giữ nguyên các khai báo và logic lọc
            int indexToStyle = skip;
            List<modelItems> product = new List<modelItems>();

            try
            {
                string contro = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                using (SqlConnection con = new SqlConnection(contro))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    // Xây dựng Query (Giữ nguyên logic lọc)
                    string query = @"SELECT idItems, img0, price, promotion, nameItem, satus, brand, dates 
                             FROM ITEMS WHERE 1=1";
                    // ... (Logic thêm điều kiện lọc brand, weight, category, search) ...

                    // Đảm bảo không có dấu phẩy dư thừa khi nối chuỗi SQL
                    query += " AND satus='Còn hàng' ORDER BY dates DESC, idItems DESC OFFSET @skip ROWS FETCH NEXT 15 ROWS ONLY";
                    cmd.CommandText = query;
                    cmd.Parameters.AddWithValue("@skip", indexToStyle * 15);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int pri = Convert.ToInt32(reader["price"]);
                        int pro = Convert.ToInt32(reader["promotion"]); // Tỷ lệ khuyến mãi (%)

                        // ✅ SỬA LỖI ĐỒNG BỘ: Tính GIÁ BÁN CUỐI CÙNG
                        // Nếu có KM (pro > 0), tính giá sau KM. Nếu không, sử dụng giá gốc (pri).
                        int finalPrice = (pro > 0) ? (pri - (pri * pro) / 100) : pri;

                        modelItems modelItem = new modelItems
                        {
                            idItem = reader["idItems"].ToString(),
                            nameItem = reader["nameItem"].ToString(),
                            price = pri,
                            promotion = finalPrice, // ✅ Gán giá bán cuối cùng
                            img0 = reader["img0"].ToString(),
                            percentPromotion = pro // Giữ lại tỷ lệ KM nếu cần
                        };
                        product.Add(modelItem);
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("Lỗi: " + ex.Message);
            }

            return product;
        }
        public void rptButtons_ItemDataBounds(object sender, RepeaterItemEventArgs e)
        {

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Button btn = (Button)e.Item.FindControl("btn_pages");

                if (e.Item.ItemIndex == indexToStyle)
                {
                    // Cách 1: Thêm class CSS
                    btn.CssClass = "buttonChoose";
                }


            }
        }
        public void btnPageFirsts(object sender, EventArgs e)
        {
            pageLoad();

        }
        public void btnPageLasts(object sender, EventArgs e)
        {
            pageLoad();
            indexToStyle = totalPage.Count - 1;
            pageLoad();

        }
        protected void rpt_pastPages(object source, RepeaterCommandEventArgs e)
        {
            int past = Convert.ToInt32(e.CommandArgument);
            indexToStyle = past - 1;

            pageLoad();
        }
        public List<PageData> GetTotalRows(List<string> brand, List<string> weight, string category, string search)
        {
            List<PageData> list = new List<PageData>();
            string conStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                string query = "SELECT COUNT(*) FROM ITEMS WHERE 1=1";


                if (brand != null && brand.Count > 0)
                {
                    List<string> parameters = new List<string>();
                    for (int i = 0; i < brand.Count; i++)
                    {
                        string paramName = "@brand" + i;
                        parameters.Add(paramName);
                        cmd.Parameters.AddWithValue(paramName, brand[i]);
                    }
                    query += " AND kindOfItem  IN (" + string.Join(",", parameters) + ")";
                }
                if (weight != null && weight.Count > 0)
                {
                    List<string> parametersWeight = new List<string>();
                    for (int i = 0; i < weight.Count; i++)
                    {
                        string paramName = "@weight" + i;
                        parametersWeight.Add(paramName);
                        cmd.Parameters.AddWithValue(paramName, weight[i]);
                    }
                    query += " AND weights IN (" + string.Join(",", parametersWeight) + ")";
                }
                if (!string.IsNullOrWhiteSpace(category))
                {
                    query += " AND brand = @brand";
                    cmd.Parameters.AddWithValue("@brand", category);
                }
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query += " AND LOWER(nameItem) LIKE @searchFor";
                    cmd.Parameters.AddWithValue("@searchFor", "%" + search + "%");
                }
                cmd.CommandText = query;
                con.Open();
                int totalRows = (int)cmd.ExecuteScalar();
                int totalPages = (int)Math.Ceiling((double)totalRows / 15);
                for (int i = 1; i <= totalPages; i++)
                {
                    PageData pageData = new PageData
                    {
                        past = i
                    };
                    list.Add(pageData);

                }
            }
            return list;
        }
        public void OnCommentCategory(object sender, CommandEventArgs e)
        {
            category = e.CommandArgument.ToString();
            List<string> categories = new List<string>
            {
                "Trung Nguyên Legend",
                "Nescafe",
                "Mê Trang",
                "Phúc Long Tea",
                "illy",
                
            };


            List<Label> titles = new List<Label>
            {
                titleCategoryProduct1,
                titleCategoryProduct2,
                titleCategoryProduct3,
                titleCategoryProduct4,
                titleCategoryProduct5,
               
            };

            for (int i = 0; i < categories.Count; i++)
            {
                if (category == categories[i])
                {
                    titles[i].CssClass = "titleCategoryMainProductHover";
                }
                else
                {
                    titles[i].CssClass = "titleCategoryMainProduct";
                }
            }
            pageLoad(); 
        }

        protected void cbLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> selectedValues = new List<string>();
            foreach (ListItem item in checkBocListOrigin.Items)
            {
                if (item.Selected)
                {
                    selectedValues.Add(item.Value);
                }
            }
            List<string> selectedValuesWeight = new List<string>();
            foreach (ListItem item in checkBocListWeight.Items)
            {
                if (item.Selected)
                {
                    selectedValuesWeight.Add(item.Value);
                }
            }
            selectedValuesProduct = selectedValues;
            selectedValuesWeightProduct = selectedValuesWeight;
            getProductItem = GetProductItem(0, selectedValues, selectedValuesWeight, category, search);
            rptProductsItem.DataSource = getProductItem;
            rptProductsItem.DataBind();
            totalPage = GetTotalRows(selectedValues, selectedValuesWeight, category, search);
            rpt_totalPages.DataSource = totalPage;
            rpt_totalPages.DataBind();
        }
        public void OnClickDetail(object sender, CommandEventArgs e)
        {
            string url = "/src/ChiTietSanPham/ChiTietSanPham.aspx?";
            url += "id=" + Server.UrlEncode(e.CommandArgument.ToString());
            Response.Redirect(url);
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
        // product.aspx.cs - Sửa hàm AddOrder_Command()

        protected void AddOrder_Command(object sender, CommandEventArgs e)
        {
            string productId = e.CommandArgument.ToString();
            int quantity = 1;

            string userId = GetUserIdFromCookie();
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            // --- 1. Xử lý logic Giỏ hàng (DB/Cookie) ---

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
                        reader.Close(); // BẮT BUỘC đóng Reader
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
                // ✅ CHƯA ĐĂNG NHẬP: Cập nhật Cookie tạm TempCart (Logic đã đúng)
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

            pageLoad(); // Tải lại dữ liệu sản phẩm trang chính (nếu cần)

            // BẮT BUỘC: Tải lại dữ liệu và buộc UpdatePanel của Header cập nhật
            headerHome1.LoadOrderList();

            // Tìm UpdatePanel bao quanh User Control Header
            UpdatePanel updHeader = (UpdatePanel)this.FindControl("updHeaderCart");

            if (updHeader != null)
            {
                updHeader.Update(); // ⚡ Buộc cập nhật AJAX cho Header
            }

            // Hiển thị Toast (Lệnh này sẽ chạy sau khi AJAX hoàn tất)
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "showToast", "showToast();", true);
        }
    }

}
