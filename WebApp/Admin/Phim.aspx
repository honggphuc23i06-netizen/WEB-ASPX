<%@ Page Title="Quản lý phim" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Phim.aspx.cs" Inherits="AdminPhim" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<div class="wrap">
    <div class="subnav">
        <a href="ThongKe.aspx">📊 Thống kê</a>
        <a href="SoatVe.aspx">📷 Soát vé QR</a>
        <a class="on" href="Phim.aspx">🎬 Quản lý Phim</a>
        <a href="SuatChieu.aspx">🕒 Suất chiếu</a>
        <a href="Menus.aspx">📂 Danh mục Menu</a>
        <a href="Don.aspx">🎫 Đơn đặt vé</a>
        <a href="BapNuoc.aspx">🍿 Bắp nước</a>
        <a href="TaiKhoan.aspx">👥 Tài khoản</a>
    </div>

    <h2 class="sec"><asp:Literal ID="litFormTitle" runat="server" Text="Thêm phim mới (Bảng PageItems & MovieProfiles)" /></h2>
    <div class="panel formgrid">
        <asp:HiddenField ID="hfEditId" runat="server" />
        <asp:Label ID="lblMsg" runat="server" CssClass="msg full" />
        <div><label>Tên phim *</label><asp:TextBox ID="txtTen" runat="server" MaxLength="200" placeholder="VD: Avengers: Secret Wars" /></div>
        <div><label>Thương hiệu / Hãng phim</label><asp:TextBox ID="txtThuongHieu" runat="server" MaxLength="50" placeholder="VD: Marvel, DC, Warner Bros..." /></div>
        <div><label>Thể loại</label><asp:TextBox ID="txtLoai" runat="server" MaxLength="100" placeholder="VD: Vũ trụ Marvel, Hành động..." /></div>
        <div><label>Đạo diễn</label><asp:TextBox ID="txtDaoDien" runat="server" MaxLength="100" placeholder="VD: Anthony & Joe Russo" /></div>
        <div><label>Năm phát hành</label><asp:TextBox ID="txtNam" runat="server" MaxLength="4" placeholder="VD: 2026" /></div>
        <div><label>Thời lượng (phút)</label><asp:TextBox ID="txtTL" runat="server" MaxLength="3" placeholder="VD: 150" /></div>
        <div><label>Nhãn phim</label>
            <asp:DropDownList ID="ddlNhan" runat="server">
                <asp:ListItem Value="">(không nhãn)</asp:ListItem>
                <asp:ListItem>NEW</asp:ListItem>
                <asp:ListItem Selected="True">HOT</asp:ListItem>
                <asp:ListItem>3D</asp:ListItem>
                <asp:ListItem>CLASSIC</asp:ListItem>
            </asp:DropDownList></div>
        <div><label>Độ tuổi</label>
            <asp:DropDownList ID="ddlTuoi" runat="server">
                <asp:ListItem>P</asp:ListItem>
                <asp:ListItem Selected="True">T13</asp:ListItem>
                <asp:ListItem>T16</asp:ListItem>
                <asp:ListItem>T18</asp:ListItem>
            </asp:DropDownList></div>
        <div><label>Màu nền poster</label>
            <asp:DropDownList ID="ddlPoster" runat="server">
                <asp:ListItem>poster-1</asp:ListItem>
                <asp:ListItem>poster-2</asp:ListItem>
                <asp:ListItem>poster-3</asp:ListItem>
                <asp:ListItem>poster-4</asp:ListItem>
            </asp:DropDownList></div>
        <div><label>Tải ảnh poster từ máy (JPG/PNG/WEBP ≤ 2MB)</label><asp:FileUpload ID="fuPoster" runat="server" accept=".jpg,.jpeg,.png,.webp" /></div>
        <div><label>Hoặc nhập đường dẫn ảnh poster</label><asp:TextBox ID="txtPoster" runat="server" MaxLength="300" placeholder="~/Content/images/ten-anh.png" /></div>
        <div class="full"><label>Mô tả nội dung phim (Sumary)</label><asp:TextBox ID="txtMoTa" runat="server" TextMode="MultiLine" Rows="3" /></div>
        <div class="full" style="display:flex; gap:10px; align-items:center;">
            <asp:Button ID="btnThem" runat="server" Text="Thêm phim vào hệ thống" CssClass="btn" OnClick="btnThem_Click" />
            <asp:Button ID="btnHuySua" runat="server" Text="Hủy sửa" CssClass="btn ghost" OnClick="btnHuySua_Click" Visible="false" CausesValidation="false" />
        </div>
    </div>

    <h2 class="sec">Danh sách phim hiện có</h2>
    <table class="tbl">
        <tr><th>Mã</th><th>Tên phim</th><th>Năm</th><th>Nhãn</th><th>Tuổi</th><th>Hiển thị</th><th>Thao tác</th></tr>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><%# Eval("MaPhim") %></td>
                    <td><strong><%#: Eval("TenPhim") %></strong></td>
                    <td><%# Eval("NamPhatHanh") %></td>
                    <td><%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("NhanPhim"))) ? "<span class='muted'>-</span>" : "<span class='badge b-" + System.Text.RegularExpressions.Regex.Replace(Convert.ToString(Eval("NhanPhim")).ToLowerInvariant(), "[^a-z0-9_-]", "") + "'>" + Db.H(Eval("NhanPhim")) + "</span>" %></td>
                    <td><span class="badge b-age"><%#: Eval("DoTuoi") %></span></td>
                    <td><%# Convert.ToBoolean(Eval("An")) ? "<span style='color:var(--mut);'>Đang ẩn</span>" : "<span style='color:var(--grn);'>Đang hiện</span>" %></td>
                    <td>
                        <asp:LinkButton runat="server" CommandName="sua" CommandArgument='<%# Eval("MaPhim") %>' CssClass="btn sm ghost" style="color:#3b82f6;">Sửa</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="an" CommandArgument='<%# Eval("MaPhim") %>' CssClass="btn sm ghost">Ẩn / Hiện</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="xoa" CommandArgument='<%# Eval("MaPhim") %>' CssClass="btn sm ghost" style="color:var(--err);" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa phim này không?');">Xóa</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
</asp:Content>
