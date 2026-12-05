<%@ Page Title="Thống kê & Báo cáo" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ThongKe.aspx.cs" Inherits="AdminThongKe" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<div class="wrap" style="padding-bottom:48px;">
    <div class="subnav">
        <a class="on" href="ThongKe.aspx">📊 Thống kê</a>
        <a href="SoatVe.aspx">📷 Soát vé QR</a>
        <a href="Phim.aspx">🎬 Quản lý Phim</a>
        <a href="SuatChieu.aspx">🕒 Suất chiếu</a>
        <a href="Menus.aspx">📂 Danh mục Menu</a>
        <a href="Don.aspx">🎫 Đơn đặt vé</a>
        <a href="BapNuoc.aspx">🍿 Bắp nước</a>
        <a href="TaiKhoan.aspx">👥 Tài khoản</a>
    </div>

    <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:12px; margin:20px 0 12px;">
        <h2 class="sec" style="margin:0;">📊 Dashboard Thống kê Doanh thu &amp; Hoạt động Rạp</h2>
        <div style="display:flex; align-items:center; gap:8px; flex-wrap:wrap;">
            <asp:TextBox ID="txtTuNgay" runat="server" TextMode="Date" title="Từ ngày" style="padding:6px 8px;" />
            <asp:TextBox ID="txtDenNgay" runat="server" TextMode="Date" title="Đến ngày" style="padding:6px 8px;" />
            <asp:Button ID="btnLoc" runat="server" Text="Lọc số liệu" CssClass="btn sm ghost" OnClick="btnLoc_Click" />
            <asp:Button ID="btnExportCsv" runat="server" Text="⬇ Xuất báo cáo Excel (.CSV)" CssClass="btn sm" OnClick="btnExportCsv_Click" />
        </div>
    </div>

    <!-- KPI CARDS -->
    <div style="display:grid; grid-template-columns:repeat(auto-fit, minmax(185px, 1fr)); gap:14px; margin-bottom:24px;">
        <div class="panel" style="padding:16px; border-left:4px solid #3b82f6;">
            <div class="muted" style="font-size:12px; text-transform:uppercase;">Tổng doanh thu</div>
            <div style="font-size:22px; font-weight:800; color:#3b82f6; margin-top:6px;"><asp:Literal ID="litTongDoanhThu" runat="server" Text="0đ" /></div>
        </div>
        <div class="panel" style="padding:16px; border-left:4px solid var(--r);">
            <div class="muted" style="font-size:12px; text-transform:uppercase;">Doanh thu tiền vé</div>
            <div style="font-size:22px; font-weight:800; color:var(--r); margin-top:6px;"><asp:Literal ID="litDoanhThuVe" runat="server" Text="0đ" /></div>
        </div>
        <div class="panel" style="padding:16px; border-left:4px solid #f59e0b;">
            <div class="muted" style="font-size:12px; text-transform:uppercase;">Doanh thu bắp nước</div>
            <div style="font-size:22px; font-weight:800; color:#f59e0b; margin-top:6px;"><asp:Literal ID="litDoanhThuBap" runat="server" Text="0đ" /></div>
        </div>
        <div class="panel" style="padding:16px; border-left:4px solid var(--grn);">
            <div class="muted" style="font-size:12px; text-transform:uppercase;">Tổng vé đã bán</div>
            <div style="font-size:22px; font-weight:800; color:var(--grn); margin-top:6px;"><asp:Literal ID="litTongVe" runat="server" Text="0" /></div>
        </div>
        <div class="panel" style="padding:16px; border-left:4px solid #8b5cf6;">
            <div class="muted" style="font-size:12px; text-transform:uppercase;">Thành viên đăng ký</div>
            <div style="font-size:22px; font-weight:800; color:#8b5cf6; margin-top:6px;"><asp:Literal ID="litTongKhach" runat="server" Text="0" /></div>
        </div>
        <div class="panel" style="padding:16px; border-left:4px solid #14b8a6;">
            <div class="muted" style="font-size:12px; text-transform:uppercase;">Tỷ lệ lấp đầy ghế</div>
            <div style="font-size:22px; font-weight:800; color:#14b8a6; margin-top:6px;"><asp:Literal ID="litTyLeLapDay" runat="server" Text="0%" /></div>
        </div>
    </div>

    <!-- BIỂU ĐỒ TRỰC QUAN -->
    <div style="display:grid; grid-template-columns:repeat(auto-fit, minmax(360px, 1fr)); gap:18px; margin-bottom:28px;">
        <div class="panel" style="padding:18px;">
            <h3 style="margin:0 0 14px; font-size:16px;">🎬 Top phim có doanh thu cao nhất</h3>
            <asp:Literal ID="litChartPhim" runat="server" />
        </div>
        <div class="panel" style="padding:18px;">
            <h3 style="margin:0 0 14px; font-size:16px;">📅 Doanh thu theo ngày gần đây</h3>
            <asp:Literal ID="litChartNgay" runat="server" />
        </div>
    </div>

    <!-- NHẬT KÝ HOẠT ĐỘNG ADMIN (AUDIT LOG) -->
    <h2 class="sec">🛡️ Nhật ký hoạt động Quản trị viên (Audit Log)</h2>
    <table class="tbl">
        <tr>
            <th style="width:155px;">Thời gian</th>
            <th style="width:130px;">Quản trị viên</th>
            <th style="width:180px;">Hành động</th>
            <th>Chi tiết thao tác</th>
        </tr>
        <asp:Repeater ID="rptLog" runat="server">
            <ItemTemplate>
                <tr>
                    <td class="muted"><%# Eval("ThoiGian", "{0:HH:mm:ss dd/MM/yyyy}") %></td>
                    <td><strong><%#: Eval("Username") %></strong></td>
                    <td><span class="badge b-hot" style="position:static;"><%#: Eval("HanhDong") %></span></td>
                    <td><%#: Eval("ChiTiet") %></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
    <asp:Literal ID="litLogEmpty" runat="server" />
</div>
</asp:Content>
