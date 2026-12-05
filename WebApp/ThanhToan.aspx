<%@ Page Title="Thanh toán đơn hàng" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ThanhToan.aspx.cs" Inherits="ThanhToan" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<style>
/* CSS scoped cho trang Thanh Toán */
.checkout-header-banner {
    background: linear-gradient(135deg, #7a0008, #e50914, #7a0008);
    padding: 20px;
    text-align: center;
    margin: 20px 0 30px 0;
    border-radius: 8px;
    box-shadow: 0 4px 20px rgba(229, 9, 20, 0.4);
}
.checkout-header-banner h1 {
    margin: 0;
    color: #fff;
    font-size: 24px;
    font-weight: 900;
    letter-spacing: 1.5px;
    text-transform: uppercase;
}
.checkout-sub-text {
    color: #ffd9dc;
    font-size: 13px;
    margin-top: 4px;
}
.checkout-container {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 28px;
    max-width: 1080px;
    margin: 0 auto;
    align-items: start;
}
@media (max-width: 900px) {
    .checkout-container {
        grid-template-columns: 1fr;
    }
}
.checkout-box {
    background: #18181c;
    border: 1px solid #2a2a32;
    border-radius: 10px;
    overflow: hidden;
    box-shadow: 0 4px 20px rgba(0,0,0,0.4);
}
.checkout-box-head {
    background: #e50914;
    color: #fff;
    padding: 13px 20px;
    font-weight: 800;
    font-size: 15px;
    text-transform: uppercase;
    letter-spacing: 0.5px;
    display: flex;
    justify-content: space-between;
    align-items: center;
}
.order-id-badge {
    background: rgba(0,0,0,0.25);
    padding: 3px 8px;
    border-radius: 4px;
    font-size: 12px;
}
.invoice-details {
    padding: 20px;
}
.invoice-film-title {
    font-size: 17px;
    font-weight: 800;
    color: #fff;
    margin-bottom: 12px;
    text-transform: uppercase;
}
.invoice-row {
    display: flex;
    justify-content: space-between;
    margin-bottom: 8px;
    font-size: 13px;
    color: #bbb;
}
.invoice-row b, .invoice-row strong {
    color: #fff;
}
.invoice-divider {
    border-top: 1px dashed #2a2a34;
    margin: 14px 0;
}
.invoice-total-row {
    display: flex;
    justify-content: space-between;
    align-items: center;
    font-size: 18px;
    font-weight: 900;
    padding-top: 8px;
}
.invoice-total-val {
    color: #e50914;
    font-size: 24px;
}
.pm-item {
    background: #202028;
    padding: 12px 16px;
    border-radius: 6px;
    cursor: pointer;
    display: flex;
    align-items: center;
    gap: 12px;
    color: #eee;
    border: 1px solid #33333f;
    transition: all .2s;
    font-size: 13px;
    font-weight: 600;
}
.pm-item:hover {
    border-color: #e50914;
    background: #252530;
}
.pm-item.active {
    border-color: #e50914;
    background: rgba(229, 9, 20, 0.12);
    color: #fff;
}
.guide-card {
    background: #131317;
    border: 1px solid #282834;
    border-radius: 8px;
    padding: 14px;
    margin-top: 16px;
    font-size: 12px;
    line-height: 1.5;
}
.guide-card h4 {
    margin: 0 0 6px 0;
    color: #e50914;
    font-size: 13px;
    text-transform: uppercase;
}
.bank-info-grid {
    display: grid;
    grid-template-columns: auto 1fr;
    gap: 4px 12px;
    margin-top: 8px;
    font-size: 12px;
}
.bank-info-grid span {
    color: #888;
}
.bank-info-grid b {
    color: #fff;
}
</style>

<div class="wrap thanh-toan-page" style="padding-bottom: 60px;">
    
    <!-- BANNER TIÊU ĐỀ -->
    <div class="checkout-header-banner">
        <h1>XÁC NHẬN THANH TOÁN ĐƠN VÉ</h1>
        <div class="checkout-sub-text">
            Mã giao dịch: <b>ZNP-<%= maDon %></b> ·
            <span id="holdTimerBadge" class="hold-timer-badge">⏱ Giữ ghế còn lại: <b id="holdTimerText">--:--</b></span> ·
            Bảo mật SSL 256-bit
        </div>
    </div>
    <script type="text/javascript">
        (function () {
            var sec = <%= soGiayConLai %>;
            var el = document.getElementById('holdTimerText');
            var badge = document.getElementById('holdTimerBadge');
            function tick() {
                if (!el) return;
                if (sec <= 0) {
                    el.textContent = '00:00';
                    alert('Đã hết thời gian giữ ghế 15 phút. Đơn vé sẽ được hủy tự động.');
                    window.location.href = '<%= ResolveUrl("~/LichSuDat.aspx") %>';
                    return;
                }
                var m = Math.floor(sec / 60);
                var s = sec % 60;
                el.textContent = (m < 10 ? '0' : '') + m + ':' + (s < 10 ? '0' : '') + s;
                if (badge && sec <= 120) badge.classList.add('urgent');
                sec--;
                setTimeout(tick, 1000);
            }
            tick();
        })();
    </script>

    <div class="checkout-container">
        
        <!-- BÊN TRÁI: THÔNG TIN VÉ & MÃ QR CODE THANH TOÁN -->
        <div class="checkout-box">
            <div class="checkout-box-head">
                <span>🎟️ Thông Tin Vé &amp; Hóa Đơn</span>
                <span class="order-id-badge">#ZNP-<%= maDon %></span>
            </div>
            
            <div class="invoice-details">
                <div class="invoice-film-title">
                    🎬 <asp:Literal ID="litTenPhim" runat="server" />
                </div>

                <div class="invoice-row">
                    <span>Suất chiếu:</span>
                    <strong><asp:Literal ID="litSuatChieu" runat="server" /></strong>
                </div>

                <div class="invoice-row">
                    <span>Phòng chiếu:</span>
                    <strong><asp:Literal ID="litPhong" runat="server" /></strong>
                </div>

                <div class="invoice-row">
                    <span>Ghế ngồi:</span>
                    <strong style="color: #ff4081;"><asp:Literal ID="litSoLuong" runat="server" /></strong>
                </div>

                <asp:PlaceHolder ID="phBapNuoc" runat="server" Visible="false">
                <div class="invoice-row">
                    <span>Bắp nước:</span>
                    <strong style="color: #ffd700;"><asp:Literal ID="litBapNuocDaChon" runat="server" /></strong>
                </div>
                </asp:PlaceHolder>

                <div class="invoice-divider"></div>

                <div class="invoice-row">
                    <span>Tiền vé xem phim:</span>
                    <b><asp:Literal ID="litTienVe" runat="server" /></b>
                </div>

                <asp:PlaceHolder ID="phTienBapNuoc" runat="server" Visible="false">
                <div class="invoice-row">
                    <span>Tiền bắp nước &amp; combo:</span>
                    <b><asp:Literal ID="litTienBapNuoc" runat="server" /></b>
                </div>
                </asp:PlaceHolder>

                <div class="invoice-row">
                    <span>Phí tiện ích dịch vụ:</span>
                    <b>10.000đ</b>
                </div>

                <asp:PlaceHolder ID="phGiamGia" runat="server" Visible="false">
                <div class="invoice-row">
                    <span>Giảm giá Voucher (<asp:Literal ID="litMaVoucher" runat="server" />):</span>
                    <b style="color: #3ddc84;">-<asp:Literal ID="litTienGiam" runat="server" /></b>
                </div>
                </asp:PlaceHolder>

                <!-- NHẬP MÃ GIẢM GIÁ (VOUCHER) -->
                <div style="margin:14px 0; padding:12px; border:1px dashed var(--line); border-radius:8px; background:rgba(255,255,255,.02);">
                    <div style="font-size:12px; color:var(--mut); margin-bottom:6px;">🎁 Mã khuyến mãi (VD: <b>ZANEPN10</b>, <b>SINHVIEN20</b>, <b>GIAM30K</b>):</div>
                    <div style="display:flex; gap:8px;">
                        <asp:TextBox ID="txtVoucher" runat="server" MaxLength="30" placeholder="Nhập mã giảm giá..." style="flex:1; padding:7px 10px; border-radius:6px;" />
                        <asp:Button ID="btnApDungVoucher" runat="server" Text="Áp dụng" CssClass="btn sm" OnClick="btnApDungVoucher_Click" />
                    </div>
                    <asp:Label ID="lblVoucherMsg" runat="server" style="display:block; margin-top:6px; font-size:12px;" />
                </div>

                <div class="invoice-divider"></div>

                <div class="invoice-total-row">
                    <span style="color: #fff;">TỔNG THANH TOÁN:</span>
                    <span class="invoice-total-val"><asp:Literal ID="litTongCong" runat="server" /></span>
                </div>
                
                <!-- KHU VỰC QUÉT MÃ QR CODE THANH TOÁN -->
                <div style="text-align: center; margin-top: 22px; border-top: 1px dashed #2a2a34; padding-top: 18px;">
                    <div style="background: #fff; display: inline-block; padding: 10px; border-radius: 8px; box-shadow: 0 4px 18px rgba(0,0,0,0.5);">
                        <img src="https://api.qrserver.com/v1/create-qr-code/?size=150x150&data=ZANEPN-PAY-ZNP-<%= maDon %>-<%= tongCongFinal %>VND" 
                             onerror="this.src='Content/images/qrcode.png'" 
                             alt="QR Code Thanh Toán" 
                             style="width: 140px; height: 140px; display: block;" />
                    </div>

                    <p style="color: #bbb; font-size: 13px; margin: 10px 0 12px 0;">Quét mã QR bằng ứng dụng Ngân hàng hoặc Ví điện tử</p>
                    
                    <div style="display: flex; justify-content: center; gap: 8px; align-items: center; flex-wrap: wrap;">
                        <span style="background: #ae1153; color: #fff; padding: 3px 8px; border-radius: 4px; font-size: 11px; font-weight: bold;">MoMo</span>
                        <span style="background: #0068ff; color: #fff; padding: 3px 8px; border-radius: 4px; font-size: 11px; font-weight: bold;">ZaloPay</span>
                        <span style="background: #00377b; color: #fff; padding: 3px 8px; border-radius: 4px; font-size: 11px; font-weight: bold;">VNPay</span>
                        <span style="background: #006b3f; color: #fff; padding: 3px 8px; border-radius: 4px; font-size: 11px; font-weight: bold;">Vietcombank</span>
                    </div>
                </div>
            </div>
        </div>

        <!-- BÊN PHẢI: CHỌN PHƯƠNG THỨC THANH TOÁN & NÚT XÁC NHẬN -->
        <div class="checkout-box" style="display: flex; flex-direction: column; justify-content: space-between;">
            <div>
                <div class="checkout-box-head">
                    <span>💳 Chọn Phương Thức Thanh Toán</span>
                </div>

                <div style="padding: 20px;">
                    <div class="payment-methods" style="display: flex; flex-direction: column; gap: 10px;">
                        
                        <label class="pm-item active" onclick="switchPayment('momo', this)">
                            <input type="radio" name="payment" value="momo" checked="checked" />
                            <span>📱 Ví Điện Tử MoMo (Khuyên dùng)</span>
                        </label>

                        <label class="pm-item" onclick="switchPayment('zalopay', this)">
                            <input type="radio" name="payment" value="zalopay" />
                            <span>📱 Ví Điện Tử ZaloPay</span>
                        </label>

                        <label class="pm-item" onclick="switchPayment('bank', this)">
                            <input type="radio" name="payment" value="bank" />
                            <span>🏦 Chuyển khoản Vietcombank / VNPay-QR</span>
                        </label>

                        <label class="pm-item" onclick="switchPayment('card', this)">
                            <input type="radio" name="payment" value="card" />
                            <span>💳 Thẻ Quốc tế (Visa / Mastercard / JCB)</span>
                        </label>

                        <label class="pm-item" onclick="switchPayment('counter', this)">
                            <input type="radio" name="payment" value="counter" />
                            <span>🎟️ Thanh toán tiền mặt tại quầy vé</span>
                        </label>
                    </div>

                    <!-- KHỐI HƯỚNG DẪN CHI TIẾT THEO PHƯƠNG THỨC ĐANG CHỌN -->
                    <div id="guide_momo" class="guide-card">
                        <h4>Hướng dẫn thanh toán qua Ví MoMo</h4>
                        <div>1. Mở ứng dụng MoMo trên điện thoại của bạn.</div>
                        <div>2. Chọn tính năng <b>"Quét mã QR"</b> và quét mã bên trái.</div>
                        <div>3. Kiểm tra số tiền đúng bằng <b><%= tongCongFinal.ToString("N0") %>đ</b> rồi xác nhận.</div>
                    </div>

                    <div id="guide_zalopay" class="guide-card" style="display: none;">
                        <h4>Hướng dẫn thanh toán qua Ví ZaloPay</h4>
                        <div>1. Mở ứng dụng ZaloPay hoặc ví Zalo trên điện thoại.</div>
                        <div>2. Quét mã QR code trên màn hình.</div>
                        <div>3. Nhập mã khuyến mãi (nếu có) và nhấn Hoàn tất.</div>
                    </div>

                    <div id="guide_bank" class="guide-card" style="display: none;">
                        <h4>Thông tin Chuyển khoản Ngân hàng</h4>
                        <div class="bank-info-grid">
                            <span>Ngân hàng:</span> <b>Vietcombank (Chi nhánh Đồng Tháp)</b>
                            <span>Số tài khoản:</span> <b style="color: #2ecc71; font-size: 14px;">1020 3040 50</b>
                            <span>Chủ tài khoản:</span> <b>ZANEPN CINEMA VIETNAM</b>
                            <span>Số tiền:</span> <b style="color: #e50914;"><%= tongCongFinal.ToString("N0") %>đ</b>
                            <span>Nội dung CK:</span> <b style="background: #252530; padding: 2px 6px; border-radius: 3px; color: #ffd700;">ZNP-<%= maDon %></b>
                        </div>
                    </div>

                    <div id="guide_card" class="guide-card" style="display: none;">
                        <h4>Nhập thông tin thẻ Visa / Mastercard</h4>
                        <div style="display: flex; flex-direction: column; gap: 8px; margin-top: 8px;">
                            <input type="text" placeholder="Số thẻ (16 chữ số in trên thẻ)" maxlength="19" style="width: 100%; padding: 8px 10px; border-radius: 4px; border: 1px solid #333; background: #0e0e12; color: #fff;" />
                            <div style="display: flex; gap: 8px;">
                                <input type="text" placeholder="Họ và tên chủ thẻ" style="flex: 2; padding: 8px 10px; border-radius: 4px; border: 1px solid #333; background: #0e0e12; color: #fff;" />
                                <input type="text" placeholder="MM/YY" maxlength="5" style="flex: 1; padding: 8px 10px; border-radius: 4px; border: 1px solid #333; background: #0e0e12; color: #fff;" />
                                <input type="password" placeholder="CVV" maxlength="3" style="flex: 1; padding: 8px 10px; border-radius: 4px; border: 1px solid #333; background: #0e0e12; color: #fff;" />
                            </div>
                        </div>
                    </div>

                    <div id="guide_counter" class="guide-card" style="display: none;">
                        <h4>Thanh toán tiền mặt tại quầy vé</h4>
                        <div style="color: #f39c12;">⚠️ Vui lòng ghi nhớ mã đặt vé <b>ZNP-<%= maDon %></b> và có mặt tại quầy vé của rạp trước giờ chiếu tối thiểu 15 phút để thanh toán và nhận vé in.</div>
                    </div>

                </div>
            </div>

            <!-- PHẦN CHỐT TIỀN & NÚT THANH TOÁN -->
            <div style="padding: 20px; border-top: 1px solid #2a2a32; background: #131317;">
                <div style="margin-bottom: 12px; display: flex; justify-content: space-between; align-items: flex-end;">
                    <span style="color: #bbb; font-size: 13px;">Tổng tiền thanh toán:</span>
                    <div style="color: #e50914; font-size: 24px; font-weight: 900;"><asp:Literal ID="litTongCongBot" runat="server" /></div>
                </div>

                <asp:Button ID="btnThanhToanNgay" runat="server" Text="XÁC NHẬN THANH TOÁN NGAY ➔" CssClass="btn full red-btn" OnClick="btnThanhToanNgay_Click" style="width: 100%; background: #e50914; color: #fff; font-weight: 900; padding: 15px; border: none; border-radius: 6px; font-size: 14px; cursor: pointer; text-transform: uppercase; letter-spacing: 0.8px; box-shadow: 0 4px 18px rgba(229, 9, 20, 0.4);" />
                
                <p style="text-align: center; color: #888; font-size: 12px; margin-top: 10px; margin-bottom: 0;">
                    🔒 Giao dịch được bảo vệ và mã hóa an toàn 100%
                </p>
            </div>
        </div>
    </div>

    <!-- KHU VỰC THÊM BẮP NƯỚC BỔ SUNG (NẾU MUỐN) -->
    <asp:PlaceHolder ID="phCombo" runat="server" Visible="false">
    <div class="checkout-box" style="max-width: 1080px; margin: 30px auto 0 auto;">
        <div class="checkout-box-head">
            <span>🍿 Bắp Nước &amp; Combo Khuyến Mãi — Thêm Ngay Vào Đơn Này!</span>
        </div>
        <div style="padding: 20px;">
            <asp:Literal ID="litCombo" runat="server" />
            <div style="text-align: right; margin-top: 12px;">
                <asp:Button ID="btnThemBapNuoc" runat="server" Text="Thêm Bắp Nước Vào Đơn Hàng" CssClass="btn red-btn" OnClick="btnThemBapNuoc_Click" style="font-weight: bold; padding: 10px 20px;" />
            </div>
        </div>
    </div>
    </asp:PlaceHolder>
</div>

<script>
function switchPayment(type, el) {
    // Ẩn tất cả các hướng dẫn
    document.getElementById('guide_momo').style.display = 'none';
    document.getElementById('guide_zalopay').style.display = 'none';
    document.getElementById('guide_bank').style.display = 'none';
    document.getElementById('guide_card').style.display = 'none';
    document.getElementById('guide_counter').style.display = 'none';

    // Hiện hướng dẫn đang chọn
    var target = document.getElementById('guide_' + type);
    if (target) target.style.display = 'block';

    // Đổi class active cho label
    document.querySelectorAll('.pm-item').forEach(function(item) {
        item.classList.remove('active');
    });
    if (el) el.classList.add('active');
}
</script>
</asp:Content>
