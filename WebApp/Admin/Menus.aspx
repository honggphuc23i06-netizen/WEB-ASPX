<%@ Page Title="Quản lý Danh mục Menu" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Menus.aspx.cs" Inherits="AdminMenus" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<div class="wrap">
    <div class="subnav">
        <a href="ThongKe.aspx">📊 Thống kê</a>
        <a href="SoatVe.aspx">📷 Soát vé QR</a>
        <a href="Phim.aspx">🎬 Quản lý Phim</a>
        <a href="SuatChieu.aspx">🕒 Suất chiếu</a>
        <a class="on" href="Menus.aspx">📂 Danh mục Menu</a>
        <a href="Don.aspx">🎫 Đơn đặt vé</a>
        <a href="BapNuoc.aspx">🍿 Bắp nước</a>
        <a href="TaiKhoan.aspx">👥 Tài khoản</a>
    </div>

    <h2 class="sec"><asp:Literal ID="litFormTitle" runat="server" Text="Thêm Danh mục Menu mới (Bảng Menus)" /></h2>
    <div class="panel formgrid">
        <asp:HiddenField ID="hfEditId" runat="server" />
        <asp:Label ID="lblMsg" runat="server" CssClass="msg full" />
        <div>
            <label>Tên hiển thị (Lable) *</label>
            <asp:TextBox ID="txtLable" runat="server" MaxLength="200" placeholder="VD: Phim Hoạt Hình, Vũ trụ Anime..." />
        </div>
        <div>
            <label>Menu cha (Parent)</label>
            <asp:DropDownList ID="ddlParent" runat="server" />
        </div>
        <div>
            <label>Đường dẫn liên kết (UrlLink)</label>
            <asp:TextBox ID="txtUrl" runat="server" MaxLength="200" placeholder="VD: Default.aspx?cat=anime" />
        </div>
        <div>
            <label>Vị trí hiển thị (Pos)</label>
            <asp:DropDownList ID="ddlPos" runat="server">
                <asp:ListItem Value="1" Selected="True">1 - Header ngang</asp:ListItem>
                <asp:ListItem Value="2">2 - Thể loại / Sidebar</asp:ListItem>
                <asp:ListItem Value="3">3 - Footer</asp:ListItem>
            </asp:DropDownList>
        </div>
        <div>
            <label>Thứ tự hiển thị (OrderKey)</label>
            <asp:TextBox ID="txtOrder" runat="server" Text="1" TextMode="Number" />
        </div>
        <div class="full" style="display:flex; gap:10px; align-items:center;">
            <asp:Button ID="btnThem" runat="server" Text="Thêm Menu vào CSDL" CssClass="btn" OnClick="btnThem_Click" />
            <asp:Button ID="btnHuySua" runat="server" Text="Hủy sửa" CssClass="btn ghost" OnClick="btnHuySua_Click" Visible="false" CausesValidation="false" />
        </div>
    </div>

    <h2 class="sec">Danh sách Menu hiện có trong CSDL (Bảng Menus)</h2>
    <table class="tbl">
        <tr>
            <th>Mã ID</th>
            <th>Tên danh mục (Lable)</th>
            <th>Menu cha (Parent)</th>
            <th>Đường dẫn (UrlLink)</th>
            <th>Thứ tự</th>
            <th>Hiển thị</th>
            <th>Thao tác</th>
        </tr>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td>#<%# Eval("ID_MN") %></td>
                    <td><strong><%#: Eval("Lable") %></strong></td>
                    <td><%# Convert.ToInt64(Eval("Parent")) == 0 ? "<span class='badge b-hot' style='position:static;'>Menu gốc (Hàng ngang)</span>" : "<span class='muted'>Cấp con của #" + Eval("Parent") + "</span>" %></td>
                    <td><code><%#: Eval("UrlLink") %></code></td>
                    <td><%# Eval("OrderKey") %></td>
                    <td><%# Convert.ToBoolean(Eval("Hide")) ? "<span style='color:var(--mut);'>Đang ẩn</span>" : "<span style='color:var(--grn); font-weight:bold;'>Đang hiện</span>" %></td>
                    <td>
                        <asp:LinkButton runat="server" CommandName="sua" CommandArgument='<%# Eval("ID_MN") %>' CssClass="btn sm ghost" style="color:#3b82f6;">Sửa</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="toggle" CommandArgument='<%# Eval("ID_MN") %>' CssClass="btn sm ghost">Ẩn / Hiện</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="xoa" CommandArgument='<%# Eval("ID_MN") %>' CssClass="btn sm ghost" style="color:var(--err);" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa menu này không?');">Xóa</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
</asp:Content>
