<%@ Page Title="Quản lý Tài khoản" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="TaiKhoan.aspx.cs" Inherits="AdminTaiKhoan" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<div class="wrap" style="padding-bottom:48px;">
    <div class="subnav">
        <a href="ThongKe.aspx">📊 Thống kê</a>
        <a href="SoatVe.aspx">📷 Soát vé QR</a>
        <a href="Phim.aspx">🎬 Quản lý Phim</a>
        <a href="SuatChieu.aspx">🕒 Suất chiếu</a>
        <a href="Menus.aspx">📂 Danh mục Menu</a>
        <a href="Don.aspx">🎫 Đơn đặt vé</a>
        <a href="BapNuoc.aspx">🍿 Bắp nước</a>
        <a class="on" href="TaiKhoan.aspx">👥 Tài khoản</a>
    </div>

    <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:12px; margin:20px 0 12px;">
        <h2 class="sec" style="margin:0;">👥 Quản lý Tài khoản &amp; Phân quyền (Bảng Acounts)</h2>
        <div style="display:flex; gap:8px; align-items:center; flex-wrap:wrap;">
            <asp:TextBox ID="txtTim" runat="server" placeholder="Tìm username, họ tên, email, SĐT..." style="min-width:240px; padding:7px 10px;" />
            <asp:Button ID="btnTim" runat="server" Text="🔍 Tìm" CssClass="btn sm" OnClick="btnTim_Click" />
            <asp:Button ID="btnReset" runat="server" Text="Tất cả" CssClass="btn sm ghost" OnClick="btnReset_Click" />
        </div>
    </div>

    <asp:Label ID="lblMsg" runat="server" CssClass="msg full" style="display:block; margin-bottom:12px;" />

    <table class="tbl">
        <tr>
            <th>Tên đăng nhập</th>
            <th>Họ và tên</th>
            <th>Liên hệ</th>
            <th>Điểm / Hạng</th>
            <th>Đơn đã mua</th>
            <th>Quyền hạn</th>
            <th>Trạng thái</th>
            <th>Thao tác</th>
        </tr>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><strong><%#: Eval("Username") %></strong></td>
                    <td><%#: Eval("Fullname") %></td>
                    <td>
                        <div><%#: Eval("Email") %></div>
                        <div class="muted" style="font-size:12px;"><%#: Eval("Phone") %></div>
                    </td>
                    <td>
                        <strong><%# Eval("DiemTichLuy", "{0:N0}") %> điểm</strong><br />
                        <span class="muted" style="font-size:12px;"><%#: Eval("HangThanhVien") %></span>
                    </td>
                    <td><%# Eval("SoDon") %> đơn</td>
                    <td><%# Convert.ToInt32(Eval("Permission")) == 1 ? "<span class='badge b-hot' style='position:static;'>Admin</span>" : "<span class='muted'>Khách hàng</span>" %></td>
                    <td><%# Convert.ToBoolean(Eval("BiKhoa")) ? "<span style='color:var(--err);font-weight:bold;'>Đã khóa</span>" : "<span style='color:var(--grn);font-weight:bold;'>Hoạt động</span>" %></td>
                    <td>
                        <asp:LinkButton runat="server" CommandName="lock" CommandArgument='<%# Eval("Username") %>' CssClass="btn sm ghost"
                            OnClientClick="return confirm('Thay đổi trạng thái khóa của tài khoản này?');">
                            <%# Convert.ToBoolean(Eval("BiKhoa")) ? "Mở khóa" : "Khóa" %>
                        </asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="role" CommandArgument='<%# Eval("Username") %>' CssClass="btn sm ghost" style="color:#3b82f6;"
                            OnClientClick="return confirm('Thay đổi quyền hạn (Admin / Khách hàng) của tài khoản này?');">
                            Đổi quyền
                        </asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
</asp:Content>
