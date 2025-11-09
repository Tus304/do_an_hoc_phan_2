using DA_Web_Nang_Cao.src.model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DA_Web_Nang_Cao.src.dangkydangnhap
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT idUsers FROM USERS WHERE userNames = @u AND passwords = @p";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    int userId = Convert.ToInt32(result);

                    // Tạo cookie login
                    HttpCookie cookie = new HttpCookie("loginUser");
                    cookie["idUsers"] = userId.ToString();
                    cookie.Expires = DateTime.Now.AddDays(1);
                    Response.Cookies.Add(cookie);

                    // Merge TempCart nếu có
                    if (Request.Cookies["TempCart"] != null)
                    {
                        JavaScriptSerializer js = new JavaScriptSerializer();
                        var tempCart = js.Deserialize<List<modelItems>>(Request.Cookies["TempCart"].Value);

                        string connStr2 = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                        using (SqlConnection con = new SqlConnection(connStr2))
                        {
                            con.Open();
                            foreach (var item in tempCart)
                            {
                                string insert = @"INSERT INTO ORDERS (quantity,idUsers,idItems) VALUES(@quantity,@idUsers,@idItems)";
                                using (SqlCommand cmdInsert = new SqlCommand(insert, con))
                                {
                                    cmdInsert.Parameters.AddWithValue("@quantity", item.quantity);
                                    cmdInsert.Parameters.AddWithValue("@idUsers", userId);
                                    cmdInsert.Parameters.AddWithValue("@idItems", item.idItem);
                                    cmdInsert.ExecuteNonQuery();
                                }
                            }
                        }

                        // Xóa cookie TempCart
                        HttpCookie delCookie = new HttpCookie("TempCart");
                        delCookie.Expires = DateTime.Now.AddDays(-1);
                        Response.Cookies.Add(delCookie);
                    }

                    Response.Redirect("~/src/pages/home/home.aspx");
                }
                else
                {
                    Response.Write("<script>alert('Sai tên đăng nhập hoặc mật khẩu');</script>");
                }
            }
        }

    }

}

