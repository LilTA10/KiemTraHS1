using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;

namespace QLBanSach
{
    public partial class ThemSach : System.Web.UI.Page
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["MSSQL"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadChuDe();
            }
        }

        private void LoadChuDe()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT MaCD, TenCD FROM ChuDe ORDER BY TenCD", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlChuDe.DataSource = dt;
                ddlChuDe.DataTextField = "TenCD";
                ddlChuDe.DataValueField = "MaCD";
                ddlChuDe.DataBind();
            }
        }
        protected void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                if (!FHinh.HasFile)
                {
                    lblKetQua.CssClass = "text-danger fw-semibold d-block mb-3";
                    lblKetQua.Text = "Thêm sách mới thất bại: Vui lòng chọn ảnh bìa.";
                    return;
                }

                string folderPath = Server.MapPath("~/Bia_sach/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string ext = Path.GetExtension(FHinh.FileName).ToLower();
                string[] allowedExt = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (Array.IndexOf(allowedExt, ext) < 0)
                {
                    lblKetQua.CssClass = "text-danger fw-semibold d-block mb-3";
                    lblKetQua.Text = "Thêm sách mới thất bại: Chỉ hỗ trợ file ảnh (.jpg, .jpeg, .png, .gif, .webp).";
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(FHinh.FileName)
                                + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ext;
                FHinh.SaveAs(Path.Combine(folderPath, fileName));

                string sql = @"
                    INSERT INTO Sach (TenSach, Dongia, MaCD, Hinh, KhuyenMai, NgayCapNhat)
                    VALUES (@TenSach, @Dongia, @MaCD, @Hinh, @KhuyenMai, @NgayCapNhat)";

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text.Trim());
                    cmd.Parameters.AddWithValue("@Dongia", Convert.ToInt32(Math.Round(double.Parse(txtDonGia.Text.Trim()))));
                    cmd.Parameters.AddWithValue("@MaCD", Convert.ToInt32(ddlChuDe.SelectedValue));
                    cmd.Parameters.AddWithValue("@Hinh", fileName);
                    cmd.Parameters.AddWithValue("@KhuyenMai", chkKhuyenMai.Checked);
                    cmd.Parameters.AddWithValue("@NgayCapNhat", DateTime.Now);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        lblKetQua.CssClass = "text-success fw-semibold d-block mb-3";
                        lblKetQua.Text = "Thêm sách mới thành công!";
                        txtTenSach.Text = string.Empty;
                        txtDonGia.Text = string.Empty;
                        chkKhuyenMai.Checked = true;
                    }
                    else
                    {
                        lblKetQua.CssClass = "text-danger fw-semibold d-block mb-3";
                        lblKetQua.Text = "Thêm sách mới thất bại!";
                    }
                }
            }
            catch (Exception ex)
            {
                lblKetQua.CssClass = "text-danger fw-semibold d-block mb-3";
                lblKetQua.Text = "Thêm sách mới thất bại: " + ex.Message;
            }
        }
    }
}
