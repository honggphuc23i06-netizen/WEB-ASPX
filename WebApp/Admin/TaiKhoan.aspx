<%@ Page Title="Quản lý Tài khoản" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="TaiKhoan.aspx.cs" Inherits="AdminTaiKhoan" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<style>
.pq-panel { background: #14141a; border: 1px solid #2c2c38; border-radius: 10px; padding: 20px; margin-bottom: 22px; }
.pq-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(280px, 1fr)); gap: 18px; margin: 14px 0 18px; }
.pq-box { background: #1a1a22; border: 1px solid #282834; border-radius: 8px; padding: 14px 16px; }
.pq-box h4 { margin: 0 0 10px; font-size: 13px; text-transform: uppercase; letter-spacing: .6px; color: #f4f4f6; }
.pq-cbl { width: 100%; border-collapse: collapse; }
.pq-cbl td { padding: 5px 0; }
.pq-cbl label { display: inline-flex !important; align-items: center; gap: 8px; margin: 0 !important; color: #e2e2ea; font-size: 13.5px; cursor: pointer; }
.pq-cbl input[type=checkbox] { width: 16px; height: 16px; accent-color: var(--r); cursor: pointer; }
</style>
<div class="wrap" style="padding-bottom:48px;">
    <%= RenderAdminSubnav() %>

    <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:12px; margin:20px 0 12px;">
        <h2 class="sec" style="margin:0;">👥 Quản lý Tài khoản &amp; Phân quyền Menu (Bảng Acounts &amp; PhanQuyenMenu)</h2>
        <div style="display:flex; gap:8px; align-items:center; flex-wrap:wrap;">
            <asp:TextBox ID="txtTim" runat="server" placeholder="Tìm username, họ tên, email, SĐT..." style="min-width:240px; padding:7px 10px;" />
            <asp:Button ID="btnTim" runat="server" Text="🔍 Tìm" CssClass="btn sm" OnClick="btnTim_Click" />
            <asp:Button ID="btnReset" runat="server" Text="Tất cả" CssClass="btn sm ghost" OnClick="btnReset_Click" />
        </div>
    </div>

    <asp:Label ID="lblMsg" runat="server" CssClass="msg full" style="display:block; margin-bottom:12px;" />

    <!-- PANEL PHÂN QUYỀN TÀI KHOẢN ĐẾN TỪNG MENU -->
    <asp:Panel ID="pnlPhanQuyen" runat="server" Visible="false" CssClass="pq-panel">
        <asp:HiddenField ID="hfTargetUser" runat="server" />
        <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:10px; border-bottom:1px solid #2a2a36; padding-bottom:12px;">
            <div>
                <h3 style="margin:0; font-size:17px; color:#fff;">🔑 Phân quyền truy cập từng Menu cho tài khoản: <span style="color:var(--r);"><asp:Literal ID="litTargetUser" runat="server" /></span></h3>
                <div class="muted" style="font-size:12.5px; margin-top:4px;">Tick chọn các menu được phép hiển thị và truy cập. Tài khoản có ít nhất 1 menu Quản trị sẽ vào được đúng các mục được cấp quyền.</div>
            </div>
        </div>

        <div class="pq-grid">
            <div class="pq-box">
                <h4>🛡️ Nhóm 1: Menu Quản trị (/Admin/)</h4>
                <asp:CheckBoxList ID="cblAdminMenus" runat="server" CssClass="pq-cbl" RepeatLayout="Table" />
            </div>
            <div class="pq-box">
                <h4>🧭 Nhóm 2: Menu Khách hàng (Thanh điều hướng)</h4>
                <asp:CheckBoxList ID="cblUserMenus" runat="server" CssClass="pq-cbl" RepeatLayout="Table" />
            </div>
        </div>

        <div style="display:flex; gap:10px; flex-wrap:wrap; align-items:center;">
            <asp:Button ID="btnLuuQuyenMenu" runat="server" Text="💾 Lưu phân quyền Menu" CssClass="btn sm" OnClick="btnLuuQuyenMenu_Click" />
            <asp:Button ID="btnResetQuyenMenu" runat="server" Text="↺ Đặt lại theo vai trò mặc định" CssClass="btn sm ghost" OnClick="btnResetQuyenMenu_Click" OnClientClick="return confirm('Xóa phân quyền tùy chỉnh và đặt lại theo vai trò mặc định của tài khoản này?');" />
            <asp:Button ID="btnDongPhanQuyen" runat="server" Text="Đóng" CssClass="btn sm ghost" OnClick="btnDongPhanQuyen_Click" CausesValidation="false" />
        </div>
    </asp:Panel>

    <table class="tbl">
        <tr>
            <th>Tên đăng nhập</th>
            <th>Họ và tên</th>
            <th>Liên hệ</th>
            <th>Điểm / Hạng</th>
            <th>Đơn đã mua</th>
            <th>Quyền hạn / Menu</th>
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
                    <td>
                        <%# Convert.ToInt32(Eval("Permission")) == 1 ? "<span class='badge b-hot' style='position:static;'>Admin</span>" : "<span class='muted'>Khách hàng</span>" %>
                        <div class="muted" style="font-size:11.5px; margin-top:4px;"><%#: Eval("MenuSummary") %></div>
                    </td>
                    <td><%# Convert.ToBoolean(Eval("BiKhoa")) ? "<span style='color:var(--err);font-weight:bold;'>Đã khóa</span>" : "<span style='color:var(--grn);font-weight:bold;'>Hoạt động</span>" %></td>
                    <td style="white-space:nowrap;">
                        <asp:LinkButton runat="server" CommandName="menu" CommandArgument='<%# Eval("Username") %>' CssClass="btn sm ghost" style="color:#f59e0b;">🔑 Quyền Menu</asp:LinkButton>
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
