using DA_Web_Nang_Cao.src.component.header;
using DA_Web_Nang_Cao.src.model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DA_Web_Nang_Cao.src.ChiTietSanPham
{
    public partial class ChiTietSanPham : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string userId = GetUserIdFromCookie();
                if (userId == null)
                {
                    Response.Redirect("/src/dangkydangnhap/login");
                    return;
                }
                LoadData();
              
            }
        }

        public void LoadData()
        {
            string id = Request.QueryString["id"];
            if (!string.IsNullOrEmpty(id))
            {
                LoadSanPham();
                LoadSanPhamLienQuan(id);
            }
          
        }
        private void LoadSanPham()
        {
          
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                int idProduct=Convert.ToInt32(Request.QueryString["id"]);
                string query = " SELECT idItems, img0, nameItem,price,descs,img1,img2,satus,brand FROM ITEMS WHERE  idItems = @id ORDER BY ITEMS.dates";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idProduct);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {

                        lblMaSP.Text = dr["idItems"].ToString();
                        lblTen.Text = dr["nameItem"].ToString();
                        litMoTa.Text = dr["descs"].ToString();
                        img00.ImageUrl = dr["img0"].ToString();
                        img11.ImageUrl = dr["img1"].ToString();
                        img22.ImageUrl = dr["img2"].ToString();
                        lblTinhTrang.Text = dr["satus"].ToString();
                        lblGiaGoc.Text = dr["price"].ToString();
                       
                    
                }
            }
           
        }
        // DA_Web_Nang_Cao.src.ChiTietSanPham.ChiTietSanPham.cs (Thêm các hàm sau)

        // Thêm class Model tạm thời để chứa thông tin User cho Repeater
        public class CommentDisplayModel
        {
            public int idComment { get; set; }
            public string content { get; set; }
            public DateTime createdDate { get; set; }
            public string UserName { get; set; }
            public string idUserComment { get; set; } // ID người comment
            public bool CanDelete { get; set; } // Quyền xóa
        }

        // Hàm tải dữ liệu bình luận và xác định quyền xóa
        private void LoadComments(string idItems)
        {
            string userId = GetUserIdFromCookie(); // Lấy ID của người dùng đang đăng nhập

            // Cần phải có một hàm SQL để lấy tên người dùng (UserName) từ bảng USERS
            // Hàm này giả định bạn có thể JOIN USERS và ITEM_COMMENTS
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            List<CommentDisplayModel> comments = new List<CommentDisplayModel>();

            string query = @"
        SELECT 
            C.idComment, C.content, C.createdDate, C.idUsers, U.userNames 
        FROM ITEM_COMMENTS C 
        INNER JOIN USERS U ON C.idUsers = U.idUsers
        WHERE C.idItems = @idItem AND C.status = N'Hiển thị'
        ORDER BY C.createdDate DESC";

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@idItem", idItems);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string commentUserId = reader["idUsers"].ToString();

                        comments.Add(new CommentDisplayModel
                        {
                            idComment = Convert.ToInt32(reader["idComment"]),
                            content = reader["content"].ToString(),
                            createdDate = Convert.ToDateTime(reader["createdDate"]),
                            UserName = reader["userNames"].ToString(),
                            idUserComment = commentUserId,
                            // Quyền xóa: Người comment hoặc Admin (Bạn cần thêm logic kiểm tra vai trò Admin)
                            CanDelete = (!string.IsNullOrEmpty(userId) && userId == commentUserId)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi
            }

            rptComments.DataSource = comments;
            rptComments.DataBind();

            // Ẩn/hiện form bình luận
            if (string.IsNullOrEmpty(userId))
            {
                pnlCommentForm.Visible = true;
                lblLoginPrompt.Visible = true;
                txtCommentContent.Visible = false;
                btnSubmitComment.Visible = false;
            }
            else
            {
                pnlCommentForm.Visible = true;
                lblLoginPrompt.Visible = false;
                txtCommentContent.Visible = true;
                btnSubmitComment.Visible = true;
            }
        }

        // Cần gọi LoadComments trong Page_Load sau khi lấy idItems
        // (Đảm bảo Page_Load của bạn gọi LoadData/LoadComments)
        // Ví dụ: Sau khi lấy idItems = lblMaSP.Text
        // LoadComments(lblMaSP.Text);


        // 3. Hàm xử lý gửi bình luận
        protected void btnSubmitComment_Click(object sender, EventArgs e)
        {
            string userId = GetUserIdFromCookie();
            string idItems = lblMaSP.Text; // Giả định bạn đã lưu mã sản phẩm vào đây
            string content = txtCommentContent.Text.Trim();

            if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(content))
            {
                string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                string insertQuery = "INSERT INTO ITEM_COMMENTS (idItems, idUsers, content) VALUES (@idItems, @idUsers, @content)";

                try
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        SqlCommand cmd = new SqlCommand(insertQuery, con);
                        cmd.Parameters.AddWithValue("@idItems", idItems);
                        cmd.Parameters.AddWithValue("@idUsers", userId);
                        cmd.Parameters.AddWithValue("@content", content);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                    txtCommentContent.Text = ""; // Xóa nội dung sau khi gửi
                    LoadComments(idItems); // Tải lại danh sách bình luận
                }
                catch (Exception ex)
                {
                    // Ghi log lỗi
                }
            }
        }

        // 4. Hàm xử lý xóa bình luận
        protected void rptComments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteComment")
            {
                string idComment = e.CommandArgument.ToString();
                string userId = GetUserIdFromCookie();
                string idItems = lblMaSP.Text;

                // Thêm logic kiểm tra quyền xóa (Bạn phải viết hàm này)
                // Hiện tại, ta chỉ xóa nếu user đăng nhập là người tạo comment (hoặc admin)

                string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                string deleteQuery = "DELETE FROM ITEM_COMMENTS WHERE idComment = @idComment AND idUsers = @idUsers"; // Chỉ xóa comment của chính mình

                try
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        SqlCommand cmd = new SqlCommand(deleteQuery, con);
                        cmd.Parameters.AddWithValue("@idComment", idComment);
                        cmd.Parameters.AddWithValue("@idUsers", userId);
                        con.Open();

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Thành công
                        }
                    }
                    LoadComments(idItems); // Tải lại danh sách bình luận
                }
                catch (Exception ex)
                {
                    // Ghi log lỗi
                }
            }
        }

        private void LoadSanPhamLienQuan(string id)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT TOP 5 * FROM ITEMS  ORDER BY dates";
                SqlCommand cmd = new SqlCommand(query, conn);
               
                conn.Open();
                rptRelated.DataSource = cmd.ExecuteReader();
                rptRelated.DataBind();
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
        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            HttpCookie cookie = Request.Cookies["loginUser"];
            if (cookie == null || cookie["idUsers"] == null)
            {

                Response.Redirect("/src/dangkydangnhap/login");

            }
            string userId = GetUserIdFromCookie();
            string productId = Request.QueryString["id"];
            string contro = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
          

            
            using (SqlConnection con = new SqlConnection(contro))
            {
                string query = @"INSERT INTO ORDERS (quantity,idUsers,idItems) VALUES(@quantity,@idUsers,@idItems)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@quantity", Convert.ToInt32(txtSoLuong.Text));
                    cmd.Parameters.AddWithValue("@idUsers", userId); 
                    cmd.Parameters.AddWithValue("@idItems", productId);
      
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
            headerHome2.LoadOrderList();
        }
    }
}