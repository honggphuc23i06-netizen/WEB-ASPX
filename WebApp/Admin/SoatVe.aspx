<%@ Page Title="Cổng Soát Vé QR" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="SoatVe.aspx.cs" Inherits="AdminSoatVe" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<div class="wrap" style="padding-bottom:48px;">
    <div class="subnav">
        <a href="ThongKe.aspx">📊 Thống kê</a>
        <a class="on" href="SoatVe.aspx">📷 Soát vé QR</a>
        <a href="Phim.aspx">🎬 Quản lý Phim</a>
        <a href="SuatChieu.aspx">🕒 Suất chiếu</a>
        <a href="Menus.aspx">📂 Danh mục Menu</a>
        <a href="Don.aspx">🎫 Đơn đặt vé</a>
        <a href="BapNuoc.aspx">🍿 Bắp nước</a>
        <a href="TaiKhoan.aspx">👥 Tài khoản</a>
    </div>

    <h2 class="sec">📷 Cổng Soát Vé Điện Tử (QR Check-in tại cửa rạp)</h2>
    <div class="panel" style="padding:20px; margin-bottom:20px;">
        <p class="muted" style="margin:0 0 12px;">Nhập hoặc quét mã QR vé (hỗ trợ các định dạng: <code>1</code>, <code>ZNP-1</code>, hoặc chuỗi QR <code>ZANEPN-CINEMA-TICKET-#1</code>).</p>
        <div style="display:flex; gap:10px; flex-wrap:wrap; align-items:center;">
            <asp:TextBox ID="txtMaVe" runat="server" placeholder="Nhập hoặc quét mã vé (VD: ZNP-1)..." style="flex:1; min-width:240px; padding:10px 14px; font-size:15px;" />
            <asp:Button ID="btnKiemTra" runat="server" Text="🔍 Kiểm tra vé" CssClass="btn" OnClick="btnKiemTra_Click" />
        </div>
        <asp:Label ID="lblMsg" runat="server" CssClass="msg full" style="display:block; margin-top:12px;" />

        <asp:Panel ID="pnlKetQua" runat="server" Visible="false" style="margin-top:18px; padding:18px; border-radius:10px; border:1px solid var(--line); background:var(--card2);">
            <asp:HiddenField ID="hfMaDonCheck" runat="server" />
            <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:10px; margin-bottom:12px;">
                <strong style="font-size:18px;">🎫 Vé #ZNP-<asp:Literal ID="litMaDon" runat="server" /></strong>
                <asp:Literal ID="litBadgeTrangThai" runat="server" />
            </div>
            <div style="display:grid; grid-template-columns:repeat(auto-fit, minmax(210px, 1fr)); gap:12px; font-size:14px;">
                <div><span class="muted">Khách hàng:</span><br /><strong><asp:Literal ID="litKhach" runat="server" /></strong></div>
                <div><span class="muted">Phim:</span><br /><strong><asp:Literal ID="litPhim" runat="server" /></strong></div>
                <div><span class="muted">Phòng &amp; Suất chiếu:</span><br /><strong><asp:Literal ID="litSuat" runat="server" /></strong></div>
                <div><span class="muted">Ghế ngồi:</span><br /><strong style="color:var(--r);"><asp:Literal ID="litGhe" runat="server" /></strong></div>
                <div><span class="muted">Bắp nước:</span><br /><strong><asp:Literal ID="litBap" runat="server" /></strong></div>
                <div><span class="muted">Tổng tiền:</span><br /><strong style="color:var(--grn);"><asp:Literal ID="litTien" runat="server" /></strong></div>
            </div>
            <div style="margin-top:16px;">
                <asp:Button ID="btnCheckIn" runat="server" Text="✅ XÁC NHẬN CHECK-IN VÀO RẠP" CssClass="btn" OnClick="btnCheckIn_Click" Visible="false" />
            </div>
        </asp:Panel>
    </div>

    <h2 class="sec">✅ Danh sách vé đã Check-in vào rạp gần đây</h2>
    <table class="tbl">
        <tr>
            <th>Mã vé</th>
            <th>Khách hàng</th>
            <th>Phim &amp; Suất chiếu</th>
            <th>Ghế</th>
            <th>Thời gian Check-in</th>
        </tr>
        <asp:Repeater ID="rptChecked" runat="server">
            <ItemTemplate>
                <tr>
                    <td><strong>#ZNP-<%# Eval("MaDon") %></strong></td>
                    <td><%#: Eval("TenDangNhap") %></td>
                    <td><strong><%#: Eval("TenPhim") %></strong><br /><span class="muted"><%#: Eval("TenPhong") %> · <%# Eval("GioBatDau", "{0:HH:mm dd/MM/yyyy}") %></span></td>
                    <td><span class="badge b-hot" style="position:static;"><%#: Eval("DanhSachGhe") %></span></td>
                    <td style="color:var(--grn); font-weight:700;"><%# Eval("ThoiGianCheckIn", "{0:HH:mm:ss dd/MM/yyyy}") %></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
    <asp:Literal ID="litEmpty" runat="server" />
</div>
</asp:Content>
