using DA_Web_Nang_Cao.src.pages.New;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization; // <-- THÊM DÒNG NÀY

namespace DA_Web_Nang_Cao.src.admin.pageNews
{
    public partial class pageniu : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadData();
        }
        private void LoadData(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT * FROM NEWS";
                if (!string.IsNullOrEmpty(keyword))
                {
                    query += " WHERE title LIKE @kw OR content LIKE @kw OR status LIKE @kw";
                }
                query += " ORDER BY createdDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(keyword))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvNEWS.DataSource = dt;
                gvNEWS.DataBind();
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // SỬA LỖI 3: Sửa 'LienHe' thành 'NEWS' và sửa lại tên các cột cho đúng
                string query = @"INSERT INTO NEWS (title, content, image, author, createdDate, status)
                                 VALUES (@title, @content, @image, @author, @createdDate, @status)";

                SqlCommand cmd = new SqlCommand(query, conn);

                // SỬA LỖI 4: Dùng các ID textbox 'add_' mới
                cmd.Parameters.AddWithValue("@title", add_txttd.Text.Trim());
                cmd.Parameters.AddWithValue("@content", add_txtnd.Text.Trim());
                cmd.Parameters.AddWithValue("@image", add_txtha.Text.Trim());
                cmd.Parameters.AddWithValue("@author", add_txttg.Text.Trim());
                cmd.Parameters.AddWithValue("@status", add_txttt.Text.Trim());

                // SỬA LỖI 5: Dùng ParseExact để chỉ rõ định dạng ngày tháng
                string dateString = add_txtndang.Text.Trim();

                // Thêm 'CultureInfo.InvariantCulture' làm tham số thứ 3
                DateTime createdDate = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                cmd.Parameters.AddWithValue("@createdDate", createdDate);

                try
                {
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        lblMessage.Text = "✅ Thêm tin tức thành công!";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        ClearForm();
                        LoadData();
                    }
                    else
                    {
                        lblMessage.Text = "❌ Thêm thất bại!";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "❌ Lỗi: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        private void ClearForm()
        {
            // SỬA LỖI 6: Dùng các ID textbox 'add_' mới
            add_txttd.Text = "";
            add_txtha.Text = "";
            add_txttg.Text = "";
            add_txtndang.Text = "";
            add_txtnd.Text = "";
            add_txttt.Text = "";
        }

        protected void gvNEWS_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvNEWS.EditIndex = e.NewEditIndex;
            LoadData();
        }

        protected void gvNEWS_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvNEWS.EditIndex = -1;
            LoadData();
        }

        // SỬA LỖI 7: Sửa tên hàm từ 'gvNEW_RowUpdating' thành 'gvNEWS_RowUpdating'
        protected void gvNEWS_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gvNEWS.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvNEWS.Rows[e.RowIndex];

            // Các ID này ('txttd', 'txtnd'...) là đúng vì nó được tìm bên trong GridView
            string tieude = ((TextBox)row.FindControl("txttd")).Text.Trim();
            string noidung = ((TextBox)row.FindControl("txtnd")).Text.Trim();
            string hinhanh = ((TextBox)row.FindControl("txtha")).Text.Trim();
            string tacgia = ((TextBox)row.FindControl("txttg")).Text.Trim();
            string ngaydang = ((TextBox)row.FindControl("txtndang")).Text.Trim();
            string trangthai = ((TextBox)row.FindControl("txttt")).Text.Trim();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // SỬA LỖI 8: Sửa lại tên các cột (TieuDe -> title, MaTin -> idNews, v.v.)
                string query = @"UPDATE NEWS 
                                 SET title=@title, image=@image, content=@content, author=@author, createdDate=@createdDate, status=@status
                                 WHERE idNews=@idNews";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", tieude);
                cmd.Parameters.AddWithValue("@image", hinhanh);
                cmd.Parameters.AddWithValue("@content", noidung);
                cmd.Parameters.AddWithValue("@author", tacgia);
                cmd.Parameters.AddWithValue("@createdDate", ngaydang);
                cmd.Parameters.AddWithValue("@status", trangthai);
                cmd.Parameters.AddWithValue("@idNews", id);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    gvNEWS.EditIndex = -1;
                    LoadData();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "❌ Lỗi cập nhật: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void gvNEWS_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int maTin = Convert.ToInt32(gvNEWS.DataKeys[e.RowIndex].Value);
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // SỬA LỖI 9: Sửa 'MaTin' thành 'idNews'
                string sql = "DELETE FROM NEWS WHERE idNews = @idNews";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idNews", maTin);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        protected void gvNEWS_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvNEWS.PageIndex = e.NewPageIndex;
            LoadData();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            LoadData(keyword);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadData();
        }
    }
}