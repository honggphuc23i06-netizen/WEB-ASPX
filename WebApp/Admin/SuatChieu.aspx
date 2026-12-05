<%@ Page Title="Quản lý suất chiếu" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="SuatChieu.aspx.cs" Inherits="AdminSuatChieu" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<div class="wrap">
    <div class="subnav">
        <a href="ThongKe.aspx">📊 Thống kê</a>
        <a href="SoatVe.aspx">📷 Soát vé QR</a>
        <a href="Phim.aspx">🎬 Quản lý Phim</a>
        <a class="on" href="SuatChieu.aspx">🕒 Suất chiếu</a>
        <a href="Menus.aspx">📂 Danh mục Menu</a>
        <a href="Don.aspx">🎫 Đơn đặt vé</a>
        <a href="BapNuoc.aspx">🍿 Bắp nước</a>
        <a href="TaiKhoan.aspx">👥 Tài khoản</a>
    </div>

    <h2 class="sec"><asp:Literal ID="litFormTitle" runat="server" Text="Tạo suất chiếu mới" /></h2>
    <div class="panel formgrid">
        <asp:HiddenField ID="hfEditId" runat="server" />
        <asp:Label ID="lblMsg" runat="server" CssClass="msg full" />
        <div>
            <label>Chọn phim *</label>
            <asp:DropDownList ID="ddlPhim" runat="server" />
        </div>
        <div>
            <label>Phòng chiếu *</label>
            <asp:DropDownList ID="ddlPhong" runat="server" />
        </div>
        <div>
            <label>Thời gian bắt đầu * (vd: 2026-10-10 19:30)</label>
            <asp:TextBox ID="txtGioBatDau" runat="server" TextMode="DateTimeLocal" />
        </div>
        <div>
            <label>Định dạng chiếu</label>
            <asp:DropDownList ID="ddlDinhDang" runat="server">
                <asp:ListItem Value="2D" Selected="True">2D Digital</asp:ListItem>
                <asp:ListItem Value="3D">3D VIP</asp:ListItem>
                <asp:ListItem Value="IMAX">IMAX Laser</asp:ListItem>
            </asp:DropDownList>
        </div>
        <div>
            <label>Giá vé tiêu chuẩn (đ) *</label>
            <asp:TextBox ID="txtGiaVe" runat="server" Text="90000" MaxLength="9" />
        </div>
        <div class="full" style="display:flex; gap:10px; align-items:center;">
            <asp:Button ID="btnThem" runat="server" Text="Thêm suất chiếu" CssClass="btn" OnClick="btnThem_Click" />
            <asp:Button ID="btnHuySua" runat="server" Text="Hủy sửa" CssClass="btn ghost" OnClick="btnHuySua_Click" Visible="false" CausesValidation="false" />
        </div>
    </div>

    <h2 class="sec">Danh sách suất chiếu</h2>
    <table class="tbl">
        <tr>
            <th>Mã</th>
            <th>Tên phim</th>
            <th>Phòng chiếu</th>
            <th>Thời gian bắt đầu</th>
            <th>Định dạng</th>
            <th>Giá vé</th>
            <th>Vé đã đặt</th>
            <th>Thao tác</th>
        </tr>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td>#<%# Eval("MaSuat") %></td>
                    <td><strong><%#: Eval("TenPhim") %></strong></td>
                    <td><%#: Eval("TenPhong") %></td>
                    <td><%# Eval("GioBatDau", "{0:HH:mm - dd/MM/yyyy}") %></td>
                    <td><span class="badge b-hot"><%#: Eval("DinhDang") %></span></td>
                    <td><%# Eval("GiaVe", "{0:N0}") %>đ</td>
                    <td><%# Eval("SoVeDaBan") %> vé</td>
                    <td>
                        <asp:LinkButton runat="server" CommandName="sua" CommandArgument='<%# Eval("MaSuat") %>'
                            CssClass="btn sm ghost" style="color:#3b82f6;">Sửa</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="xoa" CommandArgument='<%# Eval("MaSuat") %>'
                            CssClass="btn sm ghost" style="color:var(--err);"
                            OnClientClick="return confirm('Bạn có chắc muốn xóa suất chiếu này?');">Xóa</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
</asp:Content>
