using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DA_Web_Nang_Cao.src.pages.New
{
    public partial class News : System.Web.UI.Page
    {

        string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTinTuc("RANDOM");
                rptSanPham.Visible = false;
            }
        }

        private void LoadTinTuc(string sortOrder)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // 1. Khai báo biến
                string sql;
                string orderByClause; // Chỉ khai báo, không gán giá trị

                // 2. Dùng khối IF/ELSE IF/ELSE để gán ĐÚNG giá trị cho orderByClause
                if (sortOrder.ToUpper() == "ASC")
                {
                    // Nếu là "Cũ nhất"
                    orderByClause = " ORDER BY N.createdDate ASC";
                }
                else if (sortOrder.ToUpper() == "RANDOM")
                {
                    // Nếu là "Ngẫu nhiên"
                    orderByClause = " ORDER BY NEWID()";
                }
                else // Mặc định, bao gồm cả "DESC" (Mới nhất)
                {
                    orderByClause = " ORDER BY N.createdDate DESC";
                }

                // 3. Xây dựng câu SQL (CHỈ MỘT LẦN) với JOIN
                //    Nó sẽ lấy giá trị orderByClause chính xác từ khối IF ở trên
                sql = @"
            SELECT 
                N.*, 
                U.names AS AuthorName  
            FROM 
                NEWS AS N
            LEFT JOIN 
                USERS AS U ON N.idUsers = U.idUsers
            " + orderByClause; // Nối mệnh đề sắp xếp đã được gán đúng

                // 4. Code còn lại của bạn giữ y hệt
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                rptTinTuc.DataSource = dt;
                rptTinTuc.DataBind();
            }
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

            // Sẽ tìm panel bằng ID và ẩn nó sau 5000ms (5 giây)
            string script = $@"
        setTimeout(function() {{
            var element = document.getElementById('{panelClientID}');
            if (element) {{0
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
                string sql = "SELECT nameItem, price, img0 FROM ITEMS WHERE kindOfItem = @Loai";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Loai", loai);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptSanPham.DataSource = dt;
                rptSanPham.DataBind();
            }
        }

    }
}

