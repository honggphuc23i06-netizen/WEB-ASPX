<%@ Page Title="Quản lý vé của tôi" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="LichSuDat.aspx.cs" Inherits="LichSuDat" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<style>
/* CSS scoped cho trang Lịch Sử Đặt Vé */
.ticket-tabs {
    display: flex;
    gap: 12px;
    margin-bottom: 25px;
    flex-wrap: wrap;
}
.tab-btn {
    display: inline-flex;
    align-items: center;
    gap: 8px;
    padding: 10px 18px;
    border-radius: 6px;
    font-size: 13px;
    font-weight: 700;
    text-decoration: none;
    transition: all .2s;
    border: 1px solid #33333e;
    background: #18181c;
    color: #ccc;
}
.tab-btn:hover {
    border-color: #e50914;
    color: #fff;
}
.tab-btn.active {
    background: #e50914;
    border-color: #e50914;
    color: #fff;
    box-shadow: 0 4px 15px rgba(229, 9, 20, 0.4);
}
.e-ticket-card {
    background: #18181c;
    border: 1px solid #2a2a32;
    border-radius: 10px;
    margin-bottom: 25px;
    overflow: hidden;
    box-shadow: 0 4px 20px rgba(0,0,0,0.4);
    transition: border-color .2s;
}
.e-ticket-card:hover {
    border-color: #444;
}
.ticket-header {
    background: #1f1f26;
    padding: 12px 20px;
    display: flex;
    justify-content: space-between;
    align-items: center;
    border-bottom: 1px solid #2a2a32;
    flex-wrap: wrap;
    gap: 10px;
}
.ticket-body {
    padding: 22px;
    display: flex;
    gap: 25px;
    align-items: center;
    flex-wrap: wrap;
}
.badge-red {
    background: #e50914;
    color: #fff;
    font-size: 11px;
    font-weight: 900;
    padding: 3px 8px;
    border-radius: 4px;
    letter-spacing: 1px;
    margin-right: 8px;
}
.badge-status {
    padding: 4px 12px;
    border-radius: 4px;
    font-size: 12px;
    font-weight: 700;
    letter-spacing: 0.5px;
}
.badge-status.grn {
    background: rgba(46, 204, 113, 0.15);
    color: #2ecc71;
    border: 1px solid #2ecc71;
}
.badge-status.yel {
    background: rgba(243, 156, 18, 0.15);
    color: #f39c12;
    border: 1px solid #f39c12;
}
.badge-status.gry {
    background: rgba(149, 165, 166, 0.15);
    color: #95a5a6;
    border: 1px solid #7f8c8d;
}
.seat-badge {
    background: #e50914;
    color: #fff;
    padding: 3px 10px;
    border-radius: 4px;
    font-size: 13px;
    font-weight: 800;
    letter-spacing: 0.5px;
}
.ticket-footer-note {
    padding: 12px 20px;
    font-size: 12px;
    border-top: 1px solid #2a2a32;
}
.ticket-footer-note.grn {
    background: #111a14;
    color: #2ecc71;
}
.ticket-footer-note.yel {
    background: #1e1910;
    color: #f39c12;
}
.ticket-footer-note.gry {
    background: #141417;
    color: #888;
}
</style>

<div class="wrap" style="padding-top: 30px; padding-bottom: 60px;">
    
    <div style="margin-bottom: 25px;">
        <h1 style="font-size: 28px; font-weight: 900; text-transform: uppercase; margin: 0 0 6px 0; color: #fff;">QUẢN LÝ VÉ CỦA TÔI</h1>
        <p class="muted" style="margin: 0; font-size: 14px;">Tra cứu lịch sử đặt vé, theo dõi trạng thái đơn hàng và lấy mã QR soát vé vào rạp.</p>
    </div>

    <asp:Label ID="lblMsg" runat="server" CssClass="msg full" Visible="false" style="display: block; margin-bottom: 20px;" />

    <!-- BỘ LỌC TRẠNG THÁI (INTERACTIVE TABS) -->
    <div class="ticket-tabs">
        <a href="LichSuDat.aspx?tab=all" class='tab-btn <%= GetTabClass("all") %>'>📋 Tất cả (<asp:Literal ID="litCountAll" runat="server">0</asp:Literal>)</a>
        <a href="LichSuDat.aspx?tab=paid" class='tab-btn <%= GetTabClass("paid") %>'>🎟️ Đã thanh toán (<asp:Literal ID="litCountPaid" runat="server">0</asp:Literal>)</a>
        <a href="LichSuDat.aspx?tab=pending" class='tab-btn <%= GetTabClass("pending") %>'>⏳ Chờ thanh toán (<asp:Literal ID="litCountPending" runat="server">0</asp:Literal>)</a>
        <a href="LichSuDat.aspx?tab=cancelled" class='tab-btn <%= GetTabClass("cancelled") %>'>✖ Đã hủy (<asp:Literal ID="litCountCancelled" runat="server">0</asp:Literal>)</a>
    </div>

    <!-- THÔNG BÁO KHI DANH SÁCH RỖNG -->
    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" style="text-align: center; padding: 60px 20px; background: #18181c; border: 1px dashed #33333f; border-radius: 8px; margin: 20px 0;">
        <div style="font-size: 48px; margin-bottom: 15px;">🎟️</div>
        <h3 style="color: #fff; margin-bottom: 8px;">Không tìm thấy đơn vé nào trong mục này.</h3>
        <p class="muted" style="margin-bottom: 20px; font-size: 14px;">Quý khách có thể khám phá các bộ phim bom tấn đang chiếu và đặt vé ngay hôm nay.</p>
        <a href="Default.aspx#phim" class="btn red-btn">🎬 Khám phá phim đang chiếu</a>
    </asp:Panel>

    <!-- DANH SÁCH ĐƠN ĐẶT VÉ -->
    <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
        <ItemTemplate>
            <div class="e-ticket-card">
                <!-- HEADER CARD -->
                <div class="ticket-header">
                    <div>
                        <span class="badge-red">E-TICKET</span> 
                        <span style="color: #aaa; font-size: 14px;">Mã Đặt Vé:</span> 
                        <b style="color: #fff; font-size: 15px; margin-left: 4px;">ZNP-<%# Eval("MaDon") %></b>
                        <span class="muted" style="font-size: 12px; margin-left: 10px;">🕒 <%# Eval("ThoiGianDat", "{0:HH:mm - dd/MM/yyyy}") %></span>
                    </div>
                    <div>
                        <%# GetTrangThaiBadge(Eval("TrangThai")) %>
                    </div>
                </div>
                
                <!-- BODY CARD -->
                <div class="ticket-body">
                    <!-- POSTER PHIM -->
                    <div style="width: 140px; height: 195px; border-radius: 6px; flex: none; position: relative; border: 1px solid #333; overflow: hidden; background: #111;">
                        <img src='<%# ResolveUrl(Db.PosterPath(Convert.ToString(Eval("TenPhim")), Convert.ToString(Eval("DuongDanPoster")))) %>' 
                             alt='<%# Db.H(Eval("TenPhim")) %>' 
                             onerror="this.src='Content/images/the-avengers.png'" 
                             style="width: 100%; height: 100%; object-fit: cover; display: block;" />
                        <div style="position: absolute; inset: 0; background: linear-gradient(to top, rgba(0,0,0,0.85) 0%, transparent 60%); display: flex; align-items: flex-end; padding: 8px;">
                            <span style="font-size: 11px; font-weight: bold; color: #fff; text-transform: uppercase;"><%# Db.H(Eval("TheLoai")) %></span>
                        </div>
                    </div>

                    <!-- THÔNG TIN VÉ -->
                    <div style="flex: 1; min-width: 250px;">
                        <span style="color: #e50914; font-size: 11px; font-weight: 800; letter-spacing: 1px; text-transform: uppercase;">PHIM CHIẾU RẠP</span>
                        <h2 style="font-size: 22px; font-weight: 800; margin: 4px 0 14px 0; color: #fff; text-transform: uppercase;"><%#: Eval("TenPhim") %></h2>
                        
                        <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 14px; margin-bottom: 12px;">
                            <div>
                                <span class="muted" style="font-size: 12px;">Suất Chiếu</span>
                                <p style="margin: 3px 0 0 0; font-weight: 700; color: #fff; font-size: 14px;">🕒 <%# Eval("GioBatDau", "{0:HH:mm · dddd, dd/MM/yyyy}") %></p>
                            </div>
                            <div>
                                <span class="muted" style="font-size: 12px;">Phòng Chiếu</span>
                                <p style="margin: 3px 0 0 0; font-weight: 700; color: #fff; font-size: 14px;">🎬 <%#: Eval("TenPhong") %></p>
                            </div>
                        </div>

                        <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 14px;">
                            <div>
                                <span class="muted" style="font-size: 12px;">Ghế Đã Đặt</span>
                                <p style="margin: 4px 0 0 0;"><%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("DanhSachGhe"))) ? "<span class='muted' style='font-size:13px;font-style:italic;'>Đã giải phóng ghế</span>" : "<span class='seat-badge'>" + Db.H(Eval("DanhSachGhe")) + "</span>" %></p>
                            </div>
                            <div>
                                <span class="muted" style="font-size: 12px;">Tổng Thanh Toán</span>
                                <p style="margin: 2px 0 0 0; font-size: 19px; font-weight: 900; color: #e50914;"><%# Eval("TongTien", "{0:N0}") %>đ</p>
                            </div>
                        </div>

                        <!-- BẮP NƯỚC NẾU CÓ -->
                        <div runat="server" visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("DanhSachBapNuoc"))) %>' style="margin-top: 12px; padding-top: 8px; border-top: 1px dashed #282830;">
                            <span class="muted" style="font-size: 12px;">🍿 Bắp Nước:</span>
                            <span style="color: #ddd; font-weight: 600; margin-left: 6px; font-size: 13px;"><%#: Eval("DanhSachBapNuoc") %></span>
                        </div>
                    </div>

                    <!-- KHỐI HÀNH ĐỘNG BÊN PHẢI -->
                    <div style="display: flex; flex-direction: column; gap: 10px; min-width: 170px; justify-content: center;">
                        <!-- Nút cho đơn ĐÃ THANH TOÁN -->
                        <a href="DatVeThanhCong.aspx?madon=<%# Eval("MaDon") %>" 
                           class="btn red-btn sm" 
                           style='text-align: center; padding: 11px 16px; font-size: 12px; font-weight: bold; display: <%# Convert.ToString(Eval("TrangThai")) == "DaThanhToan" ? "block" : "none" %>;'>
                            🎟️ Xem Vé &amp; Mã QR
                        </a>

                        <!-- Nút cho đơn CHỜ THANH TOÁN -->
                        <a href="ThanhToan.aspx?madon=<%# Eval("MaDon") %>" 
                           class="btn red-btn sm" 
                           style='text-align: center; padding: 11px 16px; font-size: 12px; font-weight: bold; background: #e50914; display: <%# Convert.ToString(Eval("TrangThai")) == "ChoThanhToan" ? "block" : "none" %>;'>
                            💳 Thanh Toán Ngay
                        </a>

                        <asp:LinkButton runat="server" CommandName="cancel" CommandArgument='<%# Eval("MaDon") %>'
                            Visible='<%# Convert.ToString(Eval("TrangThai")) == "ChoThanhToan" %>' 
                            CssClass="btn outline sm"
                            OnClientClick="return confirm('Bạn có chắc chắn muốn hủy đơn vé này không? Ghế sẽ được giải phóng ngay lập tức cho người khác đặt.');" 
                            style="text-align: center; padding: 9px 14px; color: #ff6b6b; border-color: #ff6b6b; font-size: 12px;">
                            ❌ Hủy đơn vé
                        </asp:LinkButton>

                        <!-- Nhãn cho đơn ĐÃ HỦY -->
                        <span style='text-align: center; color: #888; font-size: 12px; font-style: italic; display: <%# Convert.ToString(Eval("TrangThai")) == "DaHuy" ? "block" : "none" %>;'>
                            Đơn vé đã hủy
                        </span>
                    </div>
                </div>

                <!-- FOOTER CARD GHI CHÚ -->
                <div class='ticket-footer-note <%# GetFooterNoteClass(Eval("TrangThai")) %>'>
                    <%# GetFooterNoteText(Eval("TrangThai")) %>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>
</asp:Content>
