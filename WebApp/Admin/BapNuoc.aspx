<%@ Page Title="Quản lý bắp nước" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="BapNuoc.aspx.cs" Inherits="AdminBapNuoc" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<div class="wrap">
    <div class="subnav">
        <a href="ThongKe.aspx">📊 Thống kê</a>
        <a href="SoatVe.aspx">📷 Soát vé QR</a>
        <a href="Phim.aspx">🎬 Quản lý Phim</a>
        <a href="SuatChieu.aspx">🕒 Suất chiếu</a>
        <a href="Menus.aspx">📂 Danh mục Menu</a>
        <a href="Don.aspx">🎫 Đơn đặt vé</a>
        <a class="on" href="BapNuoc.aspx">🍿 Bắp nước</a>
        <a href="TaiKhoan.aspx">👥 Tài khoản</a>
    </div>

    <h2 class="sec"><asp:Literal ID="litFormTitle" runat="server" Text="Thêm món bắp nước mới (Bảng PageItems & ProductConcessions)" /></h2>
    <div class="panel formgrid">
        <asp:HiddenField ID="hfEditId" runat="server" />
        <asp:Label ID="lblMsg" runat="server" CssClass="msg full" />
        <div><label>Tên món *</label><asp:TextBox ID="txtTen" runat="server" MaxLength="150" placeholder="VD: Combo Couple Siêu Tiết Kiệm" /></div>
        <div><label>Phân loại</label>
            <asp:DropDownList ID="ddlLoai" runat="server">
                <asp:ListItem Value="Bap">Bắp rang</asp:ListItem>
                <asp:ListItem Value="Nuoc">Nước ngọt</asp:ListItem>
                <asp:ListItem Value="Combo" Selected="True">Combo Tiết Kiệm</asp:ListItem>
            </asp:DropDownList></div>
        <div><label>Giá bán gốc (đ) *</label><asp:TextBox ID="txtGia" runat="server" MaxLength="9" placeholder="VD: 89000" /></div>
        <div><label>Giá khuyến mãi (đ, để trống nếu không giảm)</label><asp:TextBox ID="txtGiaKM" runat="server" MaxLength="9" placeholder="VD: 79000" /></div>
        <div><label>Tải ảnh sản phẩm từ máy (JPG/PNG/WEBP ≤ 2MB)</label><asp:FileUpload ID="fuAnh" runat="server" accept=".jpg,.jpeg,.png,.webp" /></div>
        <div><label>Hoặc đường dẫn ảnh</label><asp:TextBox ID="txtAnh" runat="server" MaxLength="300" placeholder="~/Content/images/combo-bap-nuoc.png" /></div>
        <div class="full"><label>Mô tả chi tiết món</label><asp:TextBox ID="txtMoTa" runat="server" TextMode="MultiLine" Rows="2" placeholder="VD: 1 Bắp phô mai lớn + 2 ly Coca Cola 32oz" /></div>
        <div class="full" style="display:flex; gap:10px; align-items:center;">
            <asp:Button ID="btnThem" runat="server" Text="Thêm món bắp nước" CssClass="btn" OnClick="btnThem_Click" />
            <asp:Button ID="btnHuySua" runat="server" Text="Hủy sửa" CssClass="btn ghost" OnClick="btnHuySua_Click" Visible="false" CausesValidation="false" />
        </div>
    </div>

    <h2 class="sec">Danh sách bắp nước hiện có</h2>
    <table class="tbl">
        <tr><th>Mã</th><th>Hình ảnh</th><th>Tên món</th><th>Loại</th><th>Giá gốc</th><th>Giá KM</th><th>Trạng thái</th><th>Thao tác</th></tr>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><%# Eval("MaSP") %></td>
                    <td><img src='<%# System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl(string.IsNullOrWhiteSpace(Convert.ToString(Eval("DuongDanAnh"))) ? "~/Content/images/combo-bap-nuoc.png" : Convert.ToString(Eval("DuongDanAnh")))) %>' alt='' style='width:46px;height:46px;object-fit:cover;border-radius:4px;border:1px solid #444;' onerror="this.src='<%# ResolveUrl("~/Content/images/combo-bap-nuoc.png") %>'" /></td>
                    <td><strong><%#: Eval("TenSP") %></strong></td>
                    <td><span class="badge b-hot"><%# Db.LoaiSPText(Eval("Loai")) %></span></td>
                    <td><%# Eval("Gia", "{0:N0}") %>đ</td>
                    <td><%# Eval("GiaKM") == DBNull.Value ? "-" : string.Format("<span style='color:var(--grn); font-weight:bold;'>{0:N0}đ</span>", Eval("GiaKM")) %></td>
                    <td><%# Convert.ToBoolean(Eval("An")) ? "<span style='color:var(--mut);'>Đang ẩn</span>" : "<span style='color:var(--grn);'>Đang bán</span>" %></td>
                    <td>
                        <asp:LinkButton runat="server" CommandName="sua" CommandArgument='<%# Eval("MaSP") %>' CssClass="btn sm ghost" style="color:#3b82f6;">Sửa</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="an" CommandArgument='<%# Eval("MaSP") %>' CssClass="btn sm ghost">Ẩn / Bán</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="xoa" CommandArgument='<%# Eval("MaSP") %>' CssClass="btn sm ghost" style="color:var(--err);" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa món này?');">Xóa</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
</asp:Content>
