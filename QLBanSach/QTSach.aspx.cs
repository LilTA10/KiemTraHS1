using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace QLBanSach
{
    public partial class QTSach : System.Web.UI.Page
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["MSSQL"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            string keyword = txtTimKiem.Text.Trim();
            string sql = @"
                SELECT MaSach, TenSach, Dongia, MaCD, Hinh, KhuyenMai, NgayCapNhat
                FROM Sach
                WHERE (@Keyword = '' OR TenSach LIKE N'%' + @Keyword + '%')
                ORDER BY MaSach DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Keyword", keyword);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        lblThongBao.Text = "Tìm kiếm không có kết quả nào";
                        gvSach.DataSource = null;
                        gvSach.DataBind();
                    }
                    else
                    {
                        lblThongBao.Text = string.Empty;
                        gvSach.DataSource = dt;
                        gvSach.DataBind();
                    }
                }
            }
        }

        protected void btnTraCuu_Click(object sender, EventArgs e)
        {
            gvSach.PageIndex = 0;
            gvSach.EditIndex = -1;
            BindGrid();
        }

        protected void gvSach_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSach.PageIndex = e.NewPageIndex;
            gvSach.EditIndex = -1;
            BindGrid();
        }

        protected void gvSach_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvSach.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvSach_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvSach.EditIndex = -1;
            BindGrid();
        }

        protected void gvSach_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int maSach = Convert.ToInt32(gvSach.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvSach.Rows[e.RowIndex];

            string tenSach = ((TextBox)row.FindControl("txtEditTenSach")).Text.Trim();
            string giaText = ((TextBox)row.FindControl("txtEditDongia")).Text.Trim();
            bool khuyenMai = ((CheckBox)row.FindControl("chkEditKhuyenMai")).Checked;

            if (string.IsNullOrEmpty(tenSach) || !int.TryParse(giaText, out int donGia) || donGia <= 0)
            {
                lblThongBao.Text = "Tên sách không được rỗng và đơn giá phải là số nguyên > 0.";
                return;
            }

            string sql = @"
                UPDATE Sach
                SET TenSach = @TenSach,
                    Dongia = @Dongia,
                    KhuyenMai = @KhuyenMai,
                    NgayCapNhat = GETDATE()
                WHERE MaSach = @MaSach";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenSach", tenSach);
                cmd.Parameters.AddWithValue("@Dongia", donGia);
                cmd.Parameters.AddWithValue("@KhuyenMai", khuyenMai);
                cmd.Parameters.AddWithValue("@MaSach", maSach);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            gvSach.EditIndex = -1;
            BindGrid();
        }

        protected void gvSach_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int maSach = Convert.ToInt32(gvSach.DataKeys[e.RowIndex].Value);

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Sach WHERE MaSach = @MaSach", conn))
            {
                cmd.Parameters.AddWithValue("@MaSach", maSach);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            BindGrid();
        }

        protected void gvSach_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            {
                if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowState.HasFlag(DataControlRowState.Normal))
                {
                    LinkButton btnXoa = e.Row.FindControl("btnXoa") as LinkButton;
                    if (btnXoa != null)
                    {
                        var drv = e.Row.DataItem as System.Data.DataRowView;
                        string tenSach = drv != null ? drv["TenSach"].ToString() : "sách này";
                        tenSach = tenSach.Replace("'", "\\'");
                        btnXoa.OnClientClick = $"return confirm('Bạn có chắc muốn xoá \"{tenSach}\" không?');";
                    }
                }
            }
        }
    }
}
