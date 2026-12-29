<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="QTSach.aspx.cs" Inherits="QLBanSach.QTSach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
<style>
        .book-grid {
            border-collapse: collapse;
            background-color: #ffffff;
        }
        .book-header-grid th {
            background-color: #134e5e !important;
            color: #f8fafc !important;
            text-align: center;
            vertical-align: middle;
            border-color: #0e3a46 !important;
        }
        .book-row:hover {
            background-color: #f3f9f8;
        }
        .book-cover {
            width: 65px;
            height: 85px;
            object-fit: cover;
            border-radius: 4px;
            border: 1px solid #d5e5e8;
        }
        .pager-row {
            background-color: #e6f4f1 !important;
            text-align: center;
            padding: 8px;
        }
        .pager-row a, .pager-row span {
            color: #134e5e;
            font-weight: 700;
            padding: 3px 8px;
            margin: 0 2px;
            border-radius: 4px;
            text-decoration: none;
        }
        .pager-row span {
            background-color: #134e5e;
            color: #ffffff;
        }
        .btn-search-teal {
            background-color: #1b6b7a;
            border-color: #1b6b7a;
            color: #ffffff;
        }
        .btn-search-teal:hover {
            background-color: #0f4c5c;
            border-color: #0f4c5c;
            color: #ffffff;
        }
        .btn-add-amber {
            background-color: #e09f3e;
            border-color: #e09f3e;
            color: #1f2421;
            font-weight: 600;
        }
        .btn-add-amber:hover {
            background-color: #c98a2e;
            border-color: #c98a2e;
            color: #1f2421;
        }
        .btn-edit-slate {
            background-color: #2a7b88;
            border-color: #2a7b88;
            color: #ffffff;
        }
        .btn-edit-slate:hover {
            background-color: #1d5b65;
            color: #ffffff;
        }
        .btn-delete-coral {
            background-color: #c84b31;
            border-color: #c84b31;
            color: #ffffff;
        }
        .btn-delete-coral:hover {
            background-color: #a63b25;
            color: #ffffff;
        }
        .btn-save-teal {
            background-color: #0f4c5c;
            border-color: #0f4c5c;
            color: #ffffff;
        }
    </style>

    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
        <div class="d-flex align-items-center gap-2">
            <label for="<%= txtTimKiem.ClientID %>" class="fw-semibold mb-0">Tìm sách</label>
            <asp:TextBox ID="txtTimKiem" runat="server" CssClass="form-control" Width="260px"
                placeholder="Nhập sách cần tìm" />
            <asp:Button ID="btnTraCuu" runat="server" Text="Tra cứu" CssClass="btn btn-info text-white"
                OnClick="btnTraCuu_Click" />
        </div>
        <a href="ThemSach.aspx" class="btn btn-success">Thêm sách mới</a>
    </div>

    <asp:Label ID="lblThongBao" runat="server" CssClass="text-danger fw-semibold d-block mb-2" />

    <asp:GridView ID="gvSach" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="MaSach"
        AllowPaging="True"
        PageSize="4"
        CssClass="table table-bordered align-middle text-center"
        HeaderStyle-CssClass="book-header-grid"
        PagerStyle-CssClass="pager-row"
        OnPageIndexChanging="gvSach_PageIndexChanging"
        OnRowEditing="gvSach_RowEditing"
        OnRowCancelingEdit="gvSach_RowCancelingEdit"
        OnRowUpdating="gvSach_RowUpdating"
        OnRowDeleting="gvSach_RowDeleting"
        OnRowDataBound="gvSach_RowDataBound">
        <Columns>
            <asp:TemplateField HeaderText="Tựa sách">
                <ItemTemplate>
                    <%# Eval("TenSach") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtEditTenSach" runat="server" CssClass="form-control"
                        Text='<%# Bind("TenSach") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Ảnh bìa">
                <ItemTemplate>
                    <img src='<%# ResolveUrl("~/Bia_sach/" + Eval("Hinh").ToString().TrimStart('/')) %>'
                         alt='<%# Eval("TenSach") %>' class="book-cover" />
                </ItemTemplate>
                <EditItemTemplate>
                    <img src='<%# ResolveUrl("~/Bia_sach/" + Eval("Hinh").ToString().TrimStart('/')) %>'
                         alt='<%# Eval("TenSach") %>' class="book-cover" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Đơn giá">
                <ItemTemplate>
                    <%# string.Format("{0:N0} đồng", Eval("Dongia")).Replace(",", ".") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtEditDongia" runat="server" CssClass="form-control text-end"
                        Text='<%# Bind("Dongia") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Khuyến mãi">
                <ItemTemplate>
                    <%# Convert.ToBoolean(Eval("KhuyenMai")) ? "X" : "" %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox ID="chkEditKhuyenMai" runat="server"
                        Checked='<%# Bind("KhuyenMai") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Chọn thao tác">
                <ItemTemplate>
                    <asp:LinkButton ID="btnSua" runat="server" CommandName="Edit"
                        CssClass="btn btn-info btn-sm text-white me-1">Sửa</asp:LinkButton>
                    <asp:LinkButton ID="btnXoa" runat="server" CommandName="Delete"
                        CssClass="btn btn-danger btn-sm">Xoá</asp:LinkButton>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:LinkButton ID="btnGhi" runat="server" CommandName="Update"
                        CssClass="btn btn-primary btn-sm me-1">Ghi</asp:LinkButton>
                    <asp:LinkButton ID="btnKhong" runat="server" CommandName="Cancel"
                        CssClass="btn btn-secondary btn-sm">Không</asp:LinkButton>
                </EditItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>

