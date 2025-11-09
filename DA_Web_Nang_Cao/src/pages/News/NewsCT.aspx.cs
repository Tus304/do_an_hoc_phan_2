using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace DA_Web_Nang_Cao.src.pages.New
{
    public partial class NewsCT : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // SỬA LỖI 1: Kiểm tra QueryString an toàn
                int id = 0;
                if (Request.QueryString["idNews"] != null && int.TryParse(Request.QueryString["idNews"], out id))
                {
                    // Nếu có idNews và nó là một con số, thì mới tải chi tiết
                    LoadChiTiet(id);
                }
                else
                {
                    // Nếu không có id hoặc id không phải là số, hiển thị thông báo
                    lblTieuDe.Text = "Không tìm thấy tin tức";
                    ltNoiDung.Text = "Đường dẫn không hợp lệ, vui lòng quay lại trang danh sách tin tức.";
                    imgTin.Visible = false; // Ẩn khung ảnh nếu không có tin
                }

                // SỬA LỖI 2: Tải sản phẩm mặc định cho sidebar
                LoadSanPham("Trong nước"); // Tải "Trong nước" làm mặc định
                pnlDanhMuc.Visible = true;  // Hiển thị panel sản phẩm
                rptSanPham.Visible = false;
            }
        }

        private void LoadChiTiet(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    string sql = @"
                SELECT 
                    N.*, 
                    U.names AS AuthorName 
                FROM 
                    NEWS AS N
                LEFT JOIN 
                    USERS AS U ON N.idUsers = U.idUsers
                WHERE 
                    N.idNews = @id"; // Lọc theo idNews

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        // Gán dữ liệu vào các control
                        lblTieuDe.Text = dr["title"].ToString();
                        lblTacGia.Text = "Tác giả: " + dr["AuthorName"].ToString();
                        lblNgay.Text = Convert.ToDateTime(dr["createdDate"]).ToString("dd/MM/yyyy");
                        ltNoiDung.Text = dr["content"].ToString();

                        // QUAN TRỌNG: Đảm bảo đường dẫn ảnh là tương đối (ví dụ: ~/images/news/ten-anh.jpg)
                        imgTin.ImageUrl = dr["image"].ToString();
                    }
                    else
                    {
                        // Xử lý trường hợp ID có, nhưng không tìm thấy tin trong database
                        lblTieuDe.Text = "Tin tức không tồn tại";
                        ltNoiDung.Text = "Tin tức bạn tìm kiếm có thể đã bị xóa hoặc không tồn tại.";
                        imgTin.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    // Xử lý nếu có lỗi SQL
                    lblTieuDe.Text = "Có lỗi xảy ra khi tải tin";
                    ltNoiDung.Text = "Chi tiết lỗi: " + ex.Message;
                }
                // conn.Close() được tự động xử lý bởi 'using'
            }
        }

        // SỬA LỖI 3: Hàm này nên dùng để chuyển trang
        private void LoadTinTuc(string sortOrder)
        {
            // Thay "NewsList.aspx" bằng tên trang danh sách tin tức của bạn
            Response.Redirect($"NewsList.aspx?sort={sortOrder}");
        }

        protected void btnMoiNhat_Click(object sender, EventArgs e)
        {
            LoadTinTuc("DESC");
        }

        protected void btnCuNhat_Click(object sender, EventArgs e)
        {
            LoadTinTuc("ASC");
        }



        protected void btnTrongNuoc_Click(object sender, EventArgs e)
        {
            LoadSanPham("Trong nước");
            rptSanPham.Visible = true;
            DangKyScriptTuDongAn();
        }

        protected void btnNgoaiNuoc_Click(object sender, EventArgs e)
        {
            LoadSanPham("Ngoài nước");
            rptSanPham.Visible = true;
            DangKyScriptTuDongAn();
        }

        private void DangKyScriptTuDongAn()
        {
            // Lấy ID thật của Panel (ClientID) mà ASP.NET sẽ tạo ra
            string panelClientID = pnlSanPham.ClientID;

            // Tạo đoạn mã JavaScript
            // Sẽ tìm panel bằng ID và ẩn nó sau 5000ms (5 giây)
            string script = $@"
        setTimeout(function() {{
            var element = document.getElementById('{panelClientID}');
            if (element) {{
                element.style.display = 'none';
            }}
        }}, 5000);";

            // Đăng ký script để chạy trên trình duyệt
            ScriptManager.RegisterStartupScript(this, this.GetType(), "AutoHiddenScript", script, true);
        }
        private void LoadSanPham(string loai)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    // Tốt hơn nên lấy cả Top 5 hoặc 10 sản phẩm
                    string sql = "SELECT TOP 5 nameItem, price, img0 FROM ITEMS WHERE kindOfItem = @Loai";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Loai", loai);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    rptSanPham.DataSource = dt;
                    rptSanPham.DataBind();
                }
                catch (Exception)
                {
                    // Hiển thị lỗi nếu không tải được sản phẩm
                    // (Bạn có thể thêm một Label để hiển thị lỗi này)
                }
            }
        }
    }
}