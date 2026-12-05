<%@ Page Title="Đơn đặt vé" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Don.aspx.cs" Inherits="AdminDon" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<div class="wrap">
    <div class="subnav">
        <a href="ThongKe.aspx">📊 Thống kê</a>
        <a href="SoatVe.aspx">📷 Soát vé QR</a>
        <a href="Phim.aspx">🎬 Quản lý Phim</a>
        <a href="SuatChieu.aspx">🕒 Suất chiếu</a>
        <a href="Menus.aspx">📂 Danh mục Menu</a>
        <a class="on" href="Don.aspx">🎫 Đơn đặt vé</a>
        <a href="BapNuoc.aspx">🍿 Bắp nước</a>
        <a href="TaiKhoan.aspx">👥 Tài khoản</a>
    </div>

    <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap:15px; margin: 24px 0;">
        <div class="panel" style="padding:16px; text-align:center; border-left:4px solid var(--r);">
            <div style="color:var(--mut); font-size:12px; text-transform:uppercase;">Tổng đơn đặt</div>
            <div style="font-size:24px; font-weight:bold; margin-top:6px;"><asp:Label ID="lblTongDon" runat="server" Text="0" /></div>
        </div>
        <div class="panel" style="padding:16px; text-align:center; border-left:4px solid var(--grn);">
            <div style="color:var(--mut); font-size:12px; text-transform:uppercase;">Đã thanh toán</div>
            <div style="font-size:24px; font-weight:bold; color:var(--grn); margin-top:6px;"><asp:Label ID="lblDaTT" runat="server" Text="0" /></div>
        </div>
        <div class="panel" style="padding:16px; text-align:center; border-left:4px solid var(--gld);">
            <div style="color:var(--mut); font-size:12px; text-transform:uppercase;">Chờ thanh toán</div>
            <div style="font-size:24px; font-weight:bold; color:var(--gld); margin-top:6px;"><asp:Label ID="lblChoTT" runat="server" Text="0" /></div>
        </div>
        <div class="panel" style="padding:16px; text-align:center; border-left:4px solid var(--err);">
            <div style="color:var(--mut); font-size:12px; text-transform:uppercase;">Đã hủy</div>
            <div style="font-size:24px; font-weight:bold; color:var(--err); margin-top:6px;"><asp:Label ID="lblDaHuy" runat="server" Text="0" /></div>
        </div>
        <div class="panel" style="padding:16px; text-align:center; border-left:4px solid #3b82f6;">
            <div style="color:var(--mut); font-size:12px; text-transform:uppercase;">Doanh thu thực tế</div>
            <div style="font-size:22px; font-weight:bold; color:#3b82f6; margin-top:6px;"><asp:Label ID="lblDoanhThu" runat="server" Text="0đ" /></div>
        </div>
    </div>

    <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:1rem; flex-wrap:wrap; gap:12px;">
        <h2 class="sec" style="margin:0;">Danh sách Đơn đặt vé (Bảng DonDatVe)</h2>
        <div style="display:flex; align-items:center; gap:8px; flex-wrap:wrap;">
            <asp:TextBox ID="txtTimDon" runat="server" placeholder="Tìm mã đơn, user, tên phim..." style="min-width:200px; padding:7px 10px;" />
            <asp:TextBox ID="txtTuNgay" runat="server" TextMode="Date" title="Từ ngày" style="padding:6px 8px;" />
            <asp:TextBox ID="txtDenNgay" runat="server" TextMode="Date" title="Đến ngày" style="padding:6px 8px;" />
            <asp:DropDownList ID="ddlTrangThai" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTrangThai_SelectedIndexChanged" style="min-width:165px;">
                <asp:ListItem Value="">-- Tất cả trạng thái --</asp:ListItem>
                <asp:ListItem Value="ChoThanhToan">Chờ thanh toán</asp:ListItem>
                <asp:ListItem Value="DaThanhToan">Đã thanh toán</asp:ListItem>
                <asp:ListItem Value="DaHuy">Đã hủy</asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="btnLoc" runat="server" Text="🔍 Lọc" CssClass="btn sm" OnClick="btnLoc_Click" />
            <asp:Button ID="btnResetLoc" runat="server" Text="Đặt lại" CssClass="btn sm ghost" OnClick="btnResetLoc_Click" />
        </div>
    </div>

    <asp:Label ID="lblMsg" runat="server" CssClass="msg full" style="display:block; margin-bottom:12px;" />

    <table class="tbl">
        <tr>
            <th>Mã đơn</th>
            <th>Khách hàng</th>
            <th>Phim & Suất chiếu</th>
            <th>Ghế ngồi</th>
            <th>Bắp nước</th>
            <th>Tổng tiền</th>
            <th>Trạng thái</th>
            <th>Thao tác</th>
        </tr>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><strong>#<%# Eval("MaDon") %></strong></td>
                    <td>
                        <strong><%#: Eval("TenDangNhap") %></strong><br />
                        <span class="muted" style="font-size:11px;"><%# Eval("ThoiGianDat", "{0:HH:mm dd/MM/yyyy}") %></span>
                    </td>
                    <td>
                        <strong><%#: Eval("TenPhim") %></strong><br />
                        <span class="muted"><%#: Eval("TenPhong") %> · <%# Eval("GioBatDau", "{0:HH:mm dd/MM/yyyy}") %></span>
                    </td>
                    <td><span class="badge b-hot"><%#: Eval("DanhSachGhe") %></span></td>
                    <td><%# Eval("DanhSachBapNuoc") == DBNull.Value || string.IsNullOrEmpty(Eval("DanhSachBapNuoc").ToString()) ? "<span class='muted'>-</span>" : Db.H(Eval("DanhSachBapNuoc")) %></td>
                    <td><strong style="color:var(--grn);"><%# Eval("TongTien", "{0:N0}") %>đ</strong></td>
                    <td><span class="status st-<%# Eval("TrangThai") %>"><%# Db.TrangThaiText(Eval("TrangThai")) %></span></td>
                    <td>
                        <asp:LinkButton runat="server" CommandName="pay" CommandArgument='<%# Eval("MaDon") %>'
                            Visible='<%# Eval("TrangThai").ToString() == "ChoThanhToan" %>' CssClass="btn sm">Duyệt TT</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="cancel" CommandArgument='<%# Eval("MaDon") %>'
                            Visible='<%# Eval("TrangThai").ToString() == "ChoThanhToan" %>' CssClass="btn sm ghost"
                            OnClientClick="return confirm('Bạn có chắc muốn hủy đơn này và giải phóng ghế?');">Hủy đơn</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
</asp:Content>
