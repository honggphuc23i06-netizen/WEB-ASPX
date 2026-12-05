<%@ Page Title="Đặt Vé Thành Công" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="DatVeThanhCong.aspx.cs" Inherits="DatVeThanhCong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="Server">
    <div class="wrap success-page" style="max-width: 950px; padding-top: 30px; padding-bottom: 60px;">
        <div class="success-circle">✓</div>
        <div class="success-title">ĐẶT VÉ &amp; THANH TOÁN THÀNH CÔNG!</div>
        <div class="success-sub">Cảm ơn quý khách đã lựa chọn dịch vụ của <span class="red-text">ZANEPN CINEMA</span>. Chúc quý khách xem phim vui vẻ!</div>

        <div class="ticket-3d-scene" id="ticketScene">
            <div class="ticket-3d-flipper" id="ticketFlipper">
                <div class="ticket-3d-face ticket-3d-front">
                    <div class="e-ticket-card" style="box-shadow: 0 8px 30px rgba(0,0,0,0.6); border: 1px solid #333;">
            <div class="ticket-header" style="background: #1f1f26; padding: 14px 20px; display: flex; justify-content: space-between; align-items: center; border-bottom: 1px solid #2a2a32;">
                <span><span class="badge-red" style="background: #e50914; color: #fff; font-weight: 900; padding: 4px 10px; border-radius: 4px; font-size: 11px;">E-TICKET</span> Mã Đặt Vé: <b style="color:#fff; font-size: 16px;">ZNP-<asp:Literal ID="litMaDon" runat="server" /></b></span>
                <span class="green-text" style="color: #2ecc71; font-weight: bold; font-size: 13px;">✓ Đã thanh toán</span>
            </div>
            
            <div class="ticket-body" style="padding: 24px; display: flex; gap: 25px; flex-wrap: wrap;">
                <div class="ticket-info" style="flex: 1; min-width: 260px;">
                    <span class="lbl-ten" style="color: #e50914; font-size: 11px; font-weight: 800; text-transform: uppercase;">TÊN PHIM</span>
                    <div class="film-title" style="font-size: 22px; font-weight: 800; color: #fff; margin: 4px 0 16px 0; text-transform: uppercase;"><asp:Literal ID="litTenPhim" runat="server" /></div>
                    
                    <div class="row-info" style="display: grid; grid-template-columns: 1fr 1fr; gap: 15px; margin-bottom: 14px;">
                        <div>
                            <span class="muted" style="color: #888; font-size: 12px;">Suất Chiếu</span>
                            <p style="margin: 3px 0 0 0; color: #fff; font-weight: 600;">🕒 <asp:Literal ID="litSuatChieu" runat="server" /></p>
                        </div>
                        <div>
                            <span class="muted" style="color: #888; font-size: 12px;">Phòng Chiếu</span>
                            <p style="margin: 3px 0 0 0; color: #fff; font-weight: 600;">🎥 <asp:Literal ID="litPhong" runat="server" /></p>
                        </div>
                    </div>

                    <div class="row-info" style="display: grid; grid-template-columns: 1fr 1fr; gap: 15px; margin-bottom: 14px;">
                        <div>
                            <span class="muted" style="color: #888; font-size: 12px;">Ghế Đã Chọn</span>
                            <p style="margin: 3px 0 0 0;"><span class="seat-badge" style="background: #e50914; color: #fff; padding: 3px 8px; border-radius: 4px; font-size: 13px; font-weight: bold;"><asp:Literal ID="litDanhSachGhe" runat="server" /></span></p>
                        </div>
                        <div>
                            <span class="muted" style="color: #888; font-size: 12px;">Phương Thức</span>
                            <p style="margin: 3px 0 0 0; color: #fff; font-weight: 600;">💳 Trực Tuyến / E-Banking</p>
                        </div>
                    </div>

                    <asp:PlaceHolder ID="phBapNuoc" runat="server" Visible="false">
                    <div class="row-info" style="margin-bottom: 14px; padding-top: 10px; border-top: 1px dashed #2a2a32;">
                        <div>
                            <span class="muted" style="color: #888; font-size: 12px;">Bắp Nước Đi Kèm</span>
                            <p style="margin: 3px 0 0 0; color: #ffd700; font-weight: 600;">🍿 <asp:Literal ID="litBapNuoc" runat="server" /></p>
                        </div>
                    </div>
                    </asp:PlaceHolder>

                    <div class="total-row-pay" style="display: flex; justify-content: space-between; align-items: center; border-top: 1px solid #2a2a32; padding-top: 12px; margin-top: 10px;">
                        <span class="muted" style="color:#fff; font-size: 14px; font-weight: 700;">Tổng Tiền Đã Thanh Toán:</span>
                        <span class="price-highlight" style="color: #e50914; font-size: 22px; font-weight: 900;"><asp:Literal ID="litTongTien" runat="server" /></span>
                    </div>
                </div>

                <!-- MÃ QR SOÁT VÉ VÀO RẠP -->
                <div class="ticket-qr" style="width: 170px; text-align: center; border-left: 1px dashed #2a2a32; padding-left: 20px; display: flex; flex-direction: column; justify-content: center; align-items: center;">
                    <div class="qr-big" style="background: #fff; padding: 10px; border-radius: 6px; box-shadow: 0 4px 15px rgba(0,0,0,0.5);">
                        <img src="https://api.qrserver.com/v1/create-qr-code/?size=150x150&data=ZANEPN-CINEMA-TICKET-%23<%= maDon %>" 
                             onerror="this.src='Content/images/qrcode.png'" 
                             alt="QR Code Soát Vé" 
                             style="width: 130px; height: 130px; display: block;" />
                    </div>
                    <p style="color: #aaa; font-size: 11px; margin: 8px 0 0 0; line-height: 1.3;">Quét mã QR tại cửa soát vé vào rạp</p>
                </div>
            </div>

            <div class="ticket-footer-note" style="background: #111a14; color: #2ecc71; padding: 12px 20px; font-size: 12px; border-top: 1px solid #2a2a32;">
                ✓ Vui lòng có mặt tại rạp trước giờ chiếu 15 phút. Xuất trình mã QR trên điện thoại tại cửa soát vé.
            </div>
        </div>
                </div>
                <div class="ticket-3d-face ticket-3d-back">
                    <div class="e-ticket-card" style="box-shadow: 0 8px 30px rgba(0,0,0,0.6); border: 1px solid #e50914; padding: 28px; text-align:center;">
                        <div style="font-size:11px; letter-spacing:2px; color:#e50914; font-weight:800; text-transform:uppercase;">ZANEPN CINEMA · VIP PASS</div>
                        <h3 style="margin:8px 0 14px; color:#fff;">THẺ QUA CỔNG ĐIỆN TỬ 3D</h3>
                        <p style="color:#bbb; font-size:13px; max-width:520px; margin:0 auto 18px; line-height:1.6;">
                            Mã giao dịch <b>ZNP-<%= maDon %></b> đã được xác thực trên hệ thống. Quý khách vui lòng xuất trình mã QR ở mặt trước tại quầy kiểm soát vé hoặc ki-ốt tự động trước giờ chiếu 15 phút.
                        </p>
                        <div style="display:flex; justify-content:center; gap:14px; flex-wrap:wrap; font-size:12px; color:#ddd;">
                            <span style="padding:8px 14px; border:1px solid #333; border-radius:8px; background:#191920;">🍿 Giảm 10% tại quầy bắp nước</span>
                            <span style="padding:8px 14px; border:1px solid #333; border-radius:8px; background:#191920;">📶 Wifi miễn phí: Zanepn_5G</span>
                            <span style="padding:8px 14px; border:1px solid #333; border-radius:8px; background:#191920;">🛡️ Bảo mật vé điện tử 1 lần quét</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="success-actions" style="display: flex; justify-content: center; gap: 15px; margin-top: 30px; flex-wrap: wrap;">
            <button type="button" id="btnFlipTicket" onclick="flipTicket3D();" class="btn outline" style="padding: 12px 24px;">🔄 Lật mặt sau vé 3D</button>
            <button type="button" onclick="window.print();" class="btn outline" style="padding: 12px 24px;">🖨️ In Vé / Lưu PDF</button>
            <a href="Default.aspx" class="btn outline" style="padding: 12px 24px;">🏠 Về Trang Chủ</a>
            <a href="LichSuDat.aspx" class="btn red-btn" style="padding: 12px 24px;">🎫 Quản Lý Vé Của Tôi</a>
        </div>
    </div>
    <style>
        .ticket-3d-scene { perspective: 1300px; }
        .ticket-3d-flipper { position: relative; transform-style: preserve-3d; transition: transform .65s cubic-bezier(.2,.8,.2,1); }
        .ticket-3d-flipper.is-flipped { transform: rotateY(180deg); }
        .ticket-3d-face { backface-visibility: hidden; -webkit-backface-visibility: hidden; }
        .ticket-3d-back { position: absolute; inset: 0; transform: rotateY(180deg); display: flex; align-items: center; justify-content: center; }
        .ticket-3d-back .e-ticket-card { width: 100%; }
        @media print {
            .topbar, .foot, .back-to-top, .success-actions, .success-circle, .success-sub, .ticket-3d-back { display: none !important; }
            .ticket-3d-flipper { transform: none !important; }
            body { background: #fff !important; color: #000 !important; }
            .e-ticket-card { box-shadow: none !important; border: 2px solid #000 !important; }
        }
    </style>
    <script>
        function flipTicket3D() {
            var f = document.getElementById('ticketFlipper');
            if (f) f.classList.toggle('is-flipped');
        }
        (function () {
            var scene = document.getElementById('ticketScene');
            var flipper = document.getElementById('ticketFlipper');
            if (!scene || !flipper) return;
            scene.addEventListener('mousemove', function (e) {
                if (flipper.classList.contains('is-flipped')) return;
                var r = scene.getBoundingClientRect();
                var rx = (0.5 - (e.clientY - r.top) / r.height) * 8;
                var ry = ((e.clientX - r.left) / r.width - 0.5) * 8;
                flipper.style.transform = 'rotateX(' + rx.toFixed(2) + 'deg) rotateY(' + ry.toFixed(2) + 'deg)';
            });
            scene.addEventListener('mouseleave', function () {
                if (!flipper.classList.contains('is-flipped')) flipper.style.transform = '';
            });
        })();
    </script>
</asp:Content>
