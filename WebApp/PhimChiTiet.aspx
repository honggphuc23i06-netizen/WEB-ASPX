<%@ Page Title="Chi tiết phim" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="PhimChiTiet.aspx.cs" Inherits="PhimChiTiet" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<style>
/* CSS scoped trực tiếp đảm bảo hiển thị đẹp tức thì không bị cache trình duyệt */
.booking {
    display: grid;
    grid-template-columns: 1fr 350px;
    gap: 28px;
    align-items: start;
}
@media (max-width: 960px) {
    .booking {
        grid-template-columns: 1fr;
    }
}
.sec-step {
    display: flex;
    align-items: center;
    gap: 12px;
    margin-bottom: 14px;
}
.step-badge {
    background: #e50914;
    color: #fff;
    font-size: 11px;
    font-weight: 900;
    padding: 4px 10px;
    border-radius: 4px;
    letter-spacing: 1px;
}
.sec-title {
    margin: 0;
    font-size: 18px;
    font-weight: 800;
    text-transform: uppercase;
    color: #fff;
}
.seatbox {
    background: #18181c;
    border: 1px solid #2a2a32;
    border-radius: 10px;
    padding: 24px;
    overflow-x: auto;
}
.screen {
    width: 75%;
    margin: 0 auto 30px;
    text-align: center;
    color: #fff;
    letter-spacing: 8px;
    font-size: 13px;
    font-weight: 700;
    padding-top: 14px;
    border-top: 4px solid #e50914;
    border-radius: 50% 50% 0 0/16px 16px 0 0;
    background: linear-gradient(rgba(229,9,20,.22), transparent);
    box-shadow: 0 -4px 20px rgba(229,9,20,.18);
}
.seats-matrix {
    display: flex;
    flex-direction: column;
    gap: 6px;
}
.srow {
    display: flex;
    gap: 7px;
    justify-content: center;
    align-items: center;
}
.rl {
    width: 22px;
    color: #888;
    font-size: 13px;
    font-weight: 700;
    text-align: center;
}
.seat {
    width: 34px;
    height: 32px;
    border-radius: 6px 6px 3px 3px;
    border: 1px solid #444452;
    font-size: 11px;
    color: #ccc;
    background: #2b2b36;
    cursor: pointer;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    padding: 0;
    transition: all .15s ease;
}
.seat.thuong {
    background: #2b2b36;
    border-color: #444452;
    color: #ccc;
}
.seat.vip {
    background: #463410;
    border-color: #d4af37;
    color: #ffd700;
    font-weight: 600;
}
.seat.doi {
    width: 58px;
    background: #4c1737;
    border-color: #ff4081;
    color: #ffb6c1;
    font-weight: 600;
}
.seat:hover {
    outline: 2px solid #e50914;
    transform: translateY(-2px);
}
.seat.sel {
    background: #e50914 !important;
    border-color: #ff4d58 !important;
    color: #fff !important;
    font-weight: 800;
    box-shadow: 0 0 12px rgba(229,9,20,.7);
    transform: scale(1.08);
}
.seat.taken {
    background: #191920 !important;
    border-color: #2a2a35 !important;
    color: #555 !important;
    cursor: not-allowed !important;
    opacity: .6;
    transform: none !important;
    outline: none !important;
    text-decoration: line-through;
}
.legend {
    display: flex;
    gap: 20px;
    justify-content: center;
    margin-top: 24px;
    font-size: 13px;
    color: #888;
    flex-wrap: wrap;
    border-top: 1px dashed #2a2a34;
    padding-top: 16px;
}
.legend span {
    display: inline-flex;
    align-items: center;
    gap: 6px;
}
.legend .seat {
    width: 20px;
    height: 18px;
    cursor: default;
    pointer-events: none;
    transform: none !important;
}

/* ===== KHỐI TÓM TẮT ĐẶT VÉ (SIDEBAR) ===== */
.booking-sidebar {
    position: sticky;
    top: 85px;
}
.summary-card {
    background: #18181c;
    border: 1px solid #2e2e38;
    border-radius: 10px;
    padding: 22px;
    box-shadow: 0 8px 30px rgba(0,0,0,0.5);
}
.summary-header {
    border-bottom: 2px solid #e50914;
    padding-bottom: 12px;
    margin-bottom: 16px;
}
.summary-header h3 {
    margin: 0;
    font-size: 17px;
    font-weight: 900;
    letter-spacing: 1px;
    text-transform: uppercase;
    color: #fff;
    display: flex;
    align-items: center;
    gap: 8px;
}
.film-summary-box {
    background: #22222a;
    border: 1px solid #33333f;
    border-radius: 8px;
    padding: 12px 14px;
    margin-bottom: 16px;
}
.film-name {
    font-size: 16px;
    font-weight: 800;
    color: #fff;
    text-transform: uppercase;
    margin-bottom: 6px;
    line-height: 1.3;
}
.film-meta {
    display: flex;
    flex-direction: column;
    gap: 4px;
    font-size: 13px;
    color: #aaa;
}
.summary-block {
    background: #131317;
    border: 1px solid #262630;
    border-radius: 8px;
    padding: 12px 14px;
    margin-bottom: 14px;
}
.block-title {
    font-size: 12px;
    font-weight: 800;
    color: #e50914;
    text-transform: uppercase;
    letter-spacing: 0.5px;
    margin-bottom: 10px;
    border-bottom: 1px solid #22222a;
    padding-bottom: 6px;
}
.summary-row {
    display: flex;
    justify-content: space-between;
    align-items: center;
    font-size: 13px;
    margin-bottom: 7px;
}
.summary-row:last-child {
    margin-bottom: 0;
}
.row-label {
    color: #999;
}
.row-value {
    color: #fff;
    font-weight: 600;
    text-align: right;
}
.row-value.seat-names {
    color: #ff4081;
    font-weight: 800;
    max-width: 170px;
    word-break: break-word;
}
.row-value.price-text {
    color: #fff;
    font-weight: 700;
}
.snacks-list-box {
    background: #0d0d10;
    border: 1px solid #1f1f26;
    border-radius: 6px;
    padding: 8px 10px;
    font-size: 12px;
    max-height: 100px;
    overflow-y: auto;
}
.snack-empty-text {
    color: #666;
    font-style: italic;
}
.snack-item-line {
    display: flex;
    justify-content: space-between;
    color: #ddd;
    margin-bottom: 4px;
}
.snack-item-line:last-child {
    margin-bottom: 0;
}
.snack-item-name {
    color: #fff;
}
.snack-item-sub {
    color: #e50914;
    font-weight: 600;
}
.summary-total-block {
    background: linear-gradient(135deg, #251016, #1c1822);
    border: 1px solid #4a1520;
    border-radius: 8px;
    padding: 14px 16px;
    margin-bottom: 16px;
}
.total-row {
    display: flex;
    justify-content: space-between;
    align-items: center;
}
.total-title {
    font-size: 13px;
    font-weight: 800;
    color: #ff9999;
    letter-spacing: 0.5px;
    text-transform: uppercase;
}
.total-value {
    font-size: 24px;
    font-weight: 900;
    color: #e50914;
    text-shadow: 0 0 12px rgba(229, 9, 20, 0.5);
}
.btn-booking-pay {
    width: 100%;
    background: #e50914;
    color: #fff;
    border: none;
    border-radius: 6px;
    padding: 14px 16px;
    font-size: 14px;
    font-weight: 900;
    letter-spacing: 1px;
    text-transform: uppercase;
    cursor: pointer;
    box-shadow: 0 4px 18px rgba(229, 9, 20, 0.5);
    transition: all 0.2s;
}
.btn-booking-pay:hover {
    background: #f40612;
    transform: translateY(-2px);
    box-shadow: 0 6px 22px rgba(229, 9, 20, 0.7);
}
.booking-notes {
    background: #111115;
    border: 1px dashed #2a2a35;
    border-radius: 6px;
    padding: 12px;
    margin-top: 16px;
    display: flex;
    flex-direction: column;
    gap: 6px;
}
.note-item {
    font-size: 11px;
    color: #888;
    line-height: 1.4;
}

/* Concession cards */
.concession-booking-box {
    background: #18181c;
    border: 1px solid #2a2a32;
    border-radius: 10px;
    padding: 20px;
}
.concession-grid {
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(260px, 1fr));
    gap: 16px;
}
.concession-card {
    background: #131317;
    border: 1px solid #262630;
    border-radius: 8px;
    overflow: hidden;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    transition: border-color .2s;
}
.concession-card:hover {
    border-color: #444;
}
.concession-img-wrap {
    position: relative;
    width: 100%;
    height: 130px;
    background: #111;
    overflow: hidden;
}
.concession-img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    transition: transform .3s;
}
.concession-card:hover .concession-img {
    transform: scale(1.04);
}
.concession-tag {
    position: absolute;
    top: 8px;
    left: 8px;
    background: rgba(0,0,0,.75);
    color: #eee;
    font-size: 10px;
    font-weight: 700;
    padding: 2px 8px;
    border-radius: 3px;
    text-transform: uppercase;
    border: 1px solid #444;
}
.concession-tag.tag-combo {
    background: rgba(229,9,20,.85);
    color: #fff;
    border-color: #e50914;
}
.concession-discount {
    position: absolute;
    top: 8px;
    right: 8px;
    background: #e50914;
    color: #fff;
    font-size: 10px;
    font-weight: 800;
    padding: 2px 6px;
    border-radius: 3px;
}
.concession-body {
    padding: 12px 14px 14px;
    display: flex;
    flex-direction: column;
    flex: 1;
    justify-content: space-between;
}
.concession-name {
    font-size: 14px;
    font-weight: 700;
    color: #fff;
    margin-bottom: 4px;
    line-height: 1.3;
}
.concession-desc {
    font-size: 12px;
    color: #888;
    margin-bottom: 12px;
    line-height: 1.4;
    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
    overflow: hidden;
}
.concession-footer {
    display: flex;
    justify-content: space-between;
    align-items: center;
    border-top: 1px solid #22222a;
    padding-top: 10px;
}
.concession-price {
    display: flex;
    flex-direction: column;
}
.price-old {
    font-size: 11px;
    color: #777;
    text-decoration: line-through;
}
.price-current {
    font-size: 15px;
    font-weight: 800;
    color: #e50914;
}
.snack-stepper {
    display: inline-flex;
    align-items: center;
    background: #222228;
    border: 1px solid #33333e;
    border-radius: 6px;
    overflow: hidden;
}
.snack-btn {
    width: 28px;
    height: 28px;
    background: transparent;
    border: none;
    color: #fff;
    font-size: 15px;
    font-weight: 700;
    cursor: pointer;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    transition: background .15s;
}
.snack-btn:hover {
    background: #e50914;
}
.snack-qty-input {
    width: 32px;
    height: 28px;
    background: transparent;
    border: none;
    color: #fff;
    font-size: 13px;
    font-weight: 700;
    text-align: center;
    padding: 0;
    outline: none;
    pointer-events: none;
}

/* ===== PHÒNG CHIẾU 3D & GÓC NHÌN TỪ GHẾ (POV 3D) ===== */
.view3d-toolbar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    flex-wrap: wrap;
    gap: 10px;
    margin-bottom: 14px;
    padding: 10px 14px;
    background: var(--card);
    border: 1px solid var(--line);
    border-radius: 10px;
}
.view3d-pills {
    display: flex;
    gap: 6px;
    flex-wrap: wrap;
    align-items: center;
}
.pill-3d {
    padding: 6px 12px;
    border-radius: 999px;
    border: 1px solid var(--line);
    background: var(--card2);
    color: var(--txt);
    font-size: 12px;
    font-weight: 700;
    cursor: pointer;
    transition: all .15s;
}
.pill-3d:hover, .pill-3d.active {
    background: var(--r);
    border-color: var(--r);
    color: #fff;
}
.seatbox.mode-3d {
    perspective: 1100px;
    overflow: hidden;
    background: radial-gradient(ellipse at 50% 0%, rgba(229,9,20,.16), transparent 65%), #0c0c10;
    cursor: grab;
}
.seatbox.mode-3d:active { cursor: grabbing; }
.stage-3d {
    transform-style: preserve-3d;
    transition: transform .35s cubic-bezier(.2,.8,.2,1);
}
.seatbox.mode-3d .screen {
    transform: translateZ(34px) rotateX(-12deg);
    box-shadow: 0 18px 45px rgba(229,9,20,.45), 0 0 25px rgba(255,255,255,.18);
    border-radius: 50% / 14px;
}
.seatbox.mode-3d .seats-matrix {
    transform-style: preserve-3d;
}
.seatbox.mode-3d .srow {
    transform-style: preserve-3d;
    transform: translateZ(calc(var(--row-idx, 0) * 11px));
    transition: transform .3s ease;
}
.seatbox.mode-3d .seat {
    box-shadow: 0 4px 10px rgba(0,0,0,.55);
}
.seatbox.mode-3d .seat.sel {
    transform: translateZ(10px) scale(1.1);
}
.pov-panel {
    margin-top: 16px;
    padding: 16px;
    border-radius: 12px;
    background: var(--card);
    border: 1px solid var(--line);
}
.pov-head {
    display: flex;
    justify-content: space-between;
    align-items: center;
    flex-wrap: wrap;
    gap: 8px;
    margin-bottom: 12px;
}
.pov-stage {
    position: relative;
    height: 175px;
    border-radius: 10px;
    background: radial-gradient(ellipse at 50% 15%, rgba(229,9,20,.22), #050508 72%);
    border: 1px solid #262630;
    overflow: hidden;
    perspective: 520px;
    display: flex;
    align-items: center;
    justify-content: center;
}
.pov-screen-3d {
    width: 68%;
    height: 92px;
    border-radius: 8px;
    background: linear-gradient(135deg, #1b1b26 0%, #3a0b12 48%, #101828 100%);
    border: 2px solid rgba(255,255,255,.35);
    box-shadow: 0 0 40px rgba(229,9,20,.45), inset 0 0 30px rgba(255,255,255,.12);
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    color: #fff;
    font-weight: 800;
    letter-spacing: 2px;
    font-size: 13px;
    text-align: center;
    transition: transform .35s cubic-bezier(.2,.8,.2,1), width .35s;
}
.pov-screen-3d small {
    font-size: 11px;
    letter-spacing: 0.5px;
    color: #ffd700;
    margin-top: 4px;
    font-weight: 600;
}
.pov-seats-fg {
    position: absolute;
    bottom: 0;
    left: 0;
    right: 0;
    height: 26px;
    background: repeating-linear-gradient(90deg, #181820 0 28px, #0b0b0f 28px 36px);
    opacity: .85;
    border-top: 1px solid #2c2c38;
}
.pov-meta {
    display: flex;
    gap: 16px;
    flex-wrap: wrap;
    margin-top: 10px;
    font-size: 12.5px;
    color: var(--mut);
}
.pov-meta b { color: var(--txt); }
</style>

<div class="wrap" style="padding-bottom: 60px;">
    <asp:Literal ID="litInfo" runat="server" />

    <h2 class="sec">Chọn suất chiếu</h2>
    <asp:Literal ID="litSuat" runat="server" />

    <asp:Panel ID="pnlSeat" runat="server" Visible="false">
        <div class="booking" style="margin-top: 30px;">
            <div class="booking-main">
                
                <!-- BƯỚC 1: SƠ ĐỒ CHỌN GHẾ -->
                <div class="sec-step">
                    <span class="step-badge">BƯỚC 1</span>
                    <h2 class="sec-title">Chọn ghế ngồi trong phòng chiếu</h2>
                </div>

                <div class="view3d-toolbar">
                    <div class="view3d-pills">
                        <button type="button" id="btnMode2D" class="pill-3d">🪑 Sơ đồ 2D</button>
                        <button type="button" id="btnMode3D" class="pill-3d active">🧊 Phòng chiếu 3D</button>
                    </div>
                    <div class="view3d-pills">
                        <select id="smartSeatCount" class="pill-3d" style="padding:5px 10px;" title="Số ghế cần gợi ý">
                            <option value="1">1 ghế</option>
                            <option value="2" selected>2 ghế</option>
                            <option value="3">3 ghế</option>
                            <option value="4">4 ghế</option>
                        </select>
                        <button type="button" id="btnSmartSeat" class="pill-3d" style="border-color:#ffd700; color:#ffd700;">✨ Gợi ý ghế đẹp nhất</button>
                    </div>
                    <div class="view3d-pills" id="controls3D">
                        <button type="button" class="pill-3d" data-rx="32" data-ry="0">Góc chuẩn 3D</button>
                        <button type="button" class="pill-3d" data-rx="44" data-ry="-14">Nghiêng trái</button>
                        <button type="button" class="pill-3d" data-rx="44" data-ry="14">Nghiêng phải</button>
                        <button type="button" class="pill-3d" data-rx="18" data-ry="0">Nhìn gần màn hình</button>
                    </div>
                </div>
                <div id="gapWarningBox" style="display:none; margin-bottom:12px; padding:10px 14px; border-radius:8px; background:rgba(245,158,11,.14); border:1px solid #f59e0b; color:#fbbf24; font-size:13px;"></div>
                
                <div class="seatbox mode-3d" id="seatBox3D">
                    <div class="stage-3d" id="stage3D" style="transform: rotateX(32deg) rotateY(0deg);">
                        <div class="screen">MÀN HÌNH CHIẾU</div>
                        <div class="seats-matrix">
                            <asp:Literal ID="litGhe" runat="server" />
                        </div>
                    </div>
                    
                    <div class="legend">
                        <span><i class="seat thuong"></i> Ghế thường</span>
                        <span><i class="seat vip"></i> Ghế VIP (+20%)</span>
                        <span><i class="seat doi"></i> Ghế đôi (x2)</span>
                        <span><i class="seat sel"></i> Đang chọn</span>
                        <span><i class="seat taken"></i> Đã đặt</span>
                    </div>
                </div>

                <!-- MÔ PHỎNG GÓC NHÌN 3D TỪ GHẾ NGỒI (POV) -->
                <div class="pov-panel" id="povPanel">
                    <div class="pov-head">
                        <strong style="font-size:14px;">👁️ Mô phỏng góc nhìn 3D từ ghế tới màn hình</strong>
                        <span id="povSeatBadge" class="badge b-hot" style="position:static;">Bấm vào ghế bất kỳ để xem góc nhìn</span>
                    </div>
                    <div class="pov-stage">
                        <div class="pov-screen-3d" id="povScreen">
                            <span>ZANEPN CINEMA · MÀN HÌNH CHÍNH</span>
                            <small id="povScreenNote">Hãy chọn 1 ghế trên sơ đồ để mô phỏng tầm nhìn</small>
                        </div>
                        <div class="pov-seats-fg"></div>
                    </div>
                    <div class="pov-meta">
                        <span>📍 Vị trí: <b id="povPos">--</b></span>
                        <span>📐 Góc nhìn: <b id="povAngle">--</b></span>
                        <span>✨ Đánh giá: <b id="povScore">--</b></span>
                    </div>
                </div>

                <!-- BƯỚC 2: CHỌN BẮP NƯỚC & COMBO ĐI KÈM -->
                <div class="sec-step" style="margin-top: 35px;">
                    <span class="step-badge">BƯỚC 2</span>
                    <h2 class="sec-title">Chọn bắp nước &amp; Combo đi kèm (Tùy chọn)</h2>
                </div>

                <div class="concession-booking-box">
                    <div class="concession-grid">
                        <asp:Literal ID="litConcessions" runat="server" />
                    </div>
                </div>
            </div>

            <!-- BẢNG TÓM TẮT ĐẶT VÉ (STICKY SIDEBAR) -->
            <aside class="summary booking-sidebar">
                <div class="summary-card">
                    <!-- TIÊU ĐỀ -->
                    <div class="summary-header">
                        <h3>🎟️ TÓM TẮT ĐẶT VÉ</h3>
                    </div>

                    <!-- THÔNG TIN PHIM & SUẤT CHIẾU -->
                    <asp:Literal ID="litSumHead" runat="server" />

                    <!-- KHỐI 1: THÔNG TIN VÉ -->
                    <div class="summary-block">
                        <div class="block-title">
                            <span>🎟️ Vé xem phim</span>
                        </div>
                        <div class="summary-row">
                            <span class="row-label">Ghế đã chọn:</span>
                            <span id="sumSeats" class="row-value seat-names">—</span>
                        </div>
                        <div class="summary-row">
                            <span class="row-label">Số lượng vé:</span>
                            <span id="sumQty" class="row-value">0 vé</span>
                        </div>
                        <div class="summary-row">
                            <span class="row-label">Tiền vé:</span>
                            <span id="sumSeatTotal" class="row-value price-text">0đ</span>
                        </div>
                    </div>

                    <!-- KHỐI 2: BẮP NƯỚC ĐI KÈM -->
                    <div class="summary-block">
                        <div class="block-title">
                            <span>🍿 Bắp nước &amp; Combo</span>
                        </div>
                        <div id="sumSnacksList" class="snacks-list-box">
                            <div class="snack-empty-text">Chưa chọn bắp nước</div>
                        </div>
                        <div class="summary-row" style="margin-top: 8px;">
                            <span class="row-label">Tiền bắp nước:</span>
                            <span id="sumSnackTotal" class="row-value price-text">0đ</span>
                        </div>
                    </div>

                    <!-- KHỐI 3: TỔNG THANH TOÁN -->
                    <div class="summary-total-block">
                        <div class="total-row">
                            <span class="total-title">TỔNG TẠM TÍNH</span>
                            <span id="sumGrandTotal" class="total-value">0đ</span>
                        </div>
                    </div>

                    <asp:HiddenField ID="hfGhe" runat="server" />
                    <asp:HiddenField ID="hfBapNuoc" runat="server" />
                    
                    <asp:Label ID="lblMsg" runat="server" CssClass="msg" style="display: block; margin: 10px 0;" />

                    <asp:Button ID="btnDat" runat="server" Text="TIẾP TỤC THANH TOÁN ➔" CssClass="btn-booking-pay" OnClick="btnDat_Click" />

                    <!-- GHI CHÚ CHÍNH SÁCH -->
                    <div class="booking-notes">
                        <div class="note-item">🔒 Tối đa 8 ghế mỗi lần đặt.</div>
                        <div class="note-item">⏱️ Đơn vé được giữ chỗ 15 phút để hoàn tất thanh toán.</div>
                        <div class="note-item">⚡ Hệ thống kiểm tra chống trùng ghế tức thì.</div>
                    </div>
                </div>
            </aside>
        </div>
    </asp:Panel>

    <!-- KHU VỰC ĐÁNH GIÁ & BÌNH LUẬN PHIM (1-5 SAO) -->
    <div class="panel" style="margin-top:32px; padding:22px;">
        <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:10px; margin-bottom:14px;">
            <h2 class="sec" style="margin:0;">⭐ Đánh giá &amp; Bình luận khán giả</h2>
            <div style="font-size:15px; font-weight:700; color:#ffd700;"><asp:Literal ID="litRatingSummary" runat="server" /></div>
        </div>

        <asp:Panel ID="pnlReviewForm" runat="server" Visible="false" style="margin-bottom:20px; padding-bottom:18px; border-bottom:1px dashed var(--line);">
            <asp:Label ID="lblReviewMsg" runat="server" CssClass="msg" style="display:block; margin-bottom:10px;" />
            <div style="display:flex; gap:10px; align-items:center; flex-wrap:wrap; margin-bottom:10px;">
                <label style="font-weight:700;">Chấm điểm phim:</label>
                <asp:DropDownList ID="ddlSoSao" runat="server" style="padding:7px 10px;">
                    <asp:ListItem Value="5" Selected="True">★★★★★ (5 sao - Tuyệt vời)</asp:ListItem>
                    <asp:ListItem Value="4">★★★★☆ (4 sao - Rất hay)</asp:ListItem>
                    <asp:ListItem Value="3">★★★☆☆ (3 sao - Ổn)</asp:ListItem>
                    <asp:ListItem Value="2">★★☆☆☆ (2 sao - Bình thường)</asp:ListItem>
                    <asp:ListItem Value="1">★☆☆☆☆ (1 sao - Chưa hay)</asp:ListItem>
                </asp:DropDownList>
            </div>
            <asp:TextBox ID="txtBinhLuan" runat="server" TextMode="MultiLine" Rows="2" MaxLength="500" placeholder="Chia sẻ cảm nhận của bạn về bộ phim này..." style="width:100%; padding:10px; border-radius:6px; margin-bottom:10px;" />
            <asp:Button ID="btnGuiDanhGia" runat="server" Text="Gửi đánh giá" CssClass="btn sm" OnClick="btnGuiDanhGia_Click" />
        </asp:Panel>

        <asp:Literal ID="litReviewLoginPrompt" runat="server" />
        <asp:Literal ID="litReviews" runat="server" />
    </div>
</div>

<script>
(function () {
    var hfGhe = document.getElementById('<%= hfGhe.ClientID %>');
    var hfBap = document.getElementById('<%= hfBapNuoc.ClientID %>');
    if (!hfGhe) return;

    var selSeats = {}; // id -> { name, price }
    var selSnacks = {}; // id -> { name, price, qty }

    function fmt(n) {
        return (n || 0).toLocaleString('vi-VN') + 'đ';
    }

    function update() {
        // 1. Cập nhật ghế
        var seatIds = [], seatNames = [], seatTotal = 0;
        for (var k in selSeats) {
            seatIds.push(k);
            seatNames.push(selSeats[k].name);
            seatTotal += selSeats[k].price;
        }
        hfGhe.value = seatIds.join(',');

        var elSumSeats = document.getElementById('sumSeats');
        var elSumQty = document.getElementById('sumQty');
        var elSumSeatTotal = document.getElementById('sumSeatTotal');
        
        if (elSumSeats) elSumSeats.textContent = seatNames.join(', ') || '—';
        if (elSumQty) elSumQty.textContent = seatIds.length + ' vé';
        if (elSumSeatTotal) elSumSeatTotal.textContent = fmt(seatTotal);

        // 2. Cập nhật bắp nước (tạo DOM an toàn, tránh chèn HTML trực tiếp)
        var snackPairs = [], snackTotal = 0;
        var elSumSnacksList = document.getElementById('sumSnacksList');
        if (elSumSnacksList) elSumSnacksList.textContent = '';

        for (var sid in selSnacks) {
            var item = selSnacks[sid];
            if (item.qty > 0) {
                snackPairs.push(sid + ':' + item.qty);
                var sub = item.price * item.qty;
                snackTotal += sub;
                if (elSumSnacksList) {
                    var line = document.createElement('div');
                    line.className = 'snack-item-line';
                    var nameSpan = document.createElement('span');
                    nameSpan.className = 'snack-item-name';
                    nameSpan.textContent = item.qty + 'x ' + item.name;
                    var subSpan = document.createElement('span');
                    subSpan.className = 'snack-item-sub';
                    subSpan.textContent = fmt(sub);
                    line.appendChild(nameSpan);
                    line.appendChild(subSpan);
                    elSumSnacksList.appendChild(line);
                }
            }
        }
        hfBap.value = snackPairs.join(',');

        var elSumSnackTotal = document.getElementById('sumSnackTotal');
        if (elSumSnacksList && snackPairs.length === 0) {
            var emptyDiv = document.createElement('div');
            emptyDiv.className = 'snack-empty-text';
            emptyDiv.textContent = 'Chưa chọn bắp nước';
            elSumSnacksList.appendChild(emptyDiv);
        }
        if (elSumSnackTotal) elSumSnackTotal.textContent = fmt(snackTotal);

        // 3. Tổng cộng
        var grandTotal = seatTotal + snackTotal;
        var elGrandTotal = document.getElementById('sumGrandTotal');
        if (elGrandTotal) elGrandTotal.textContent = fmt(grandTotal);
    }

    // Khởi tạo bậc thang 3D cho từng hàng ghế (A=0 .. H=7) & điều khiển góc xoay 3D
    var rows3D = document.querySelectorAll('.seats-matrix .srow');
    rows3D.forEach(function (row, idx) {
        row.style.setProperty('--row-idx', idx);
    });

    var seatBox3D = document.getElementById('seatBox3D');
    var stage3D = document.getElementById('stage3D');
    var btn2D = document.getElementById('btnMode2D');
    var btn3D = document.getElementById('btnMode3D');
    var ctrl3D = document.getElementById('controls3D');
    var rx = 32, ry = 0;

    function apply3DTransform() {
        if (!stage3D || !seatBox3D) return;
        if (seatBox3D.classList.contains('mode-3d')) {
            stage3D.style.transform = 'rotateX(' + rx + 'deg) rotateY(' + ry + 'deg)';
        } else {
            stage3D.style.transform = 'none';
        }
    }

    if (btn2D && btn3D && seatBox3D) {
        btn2D.addEventListener('click', function () {
            seatBox3D.classList.remove('mode-3d');
            btn2D.classList.add('active');
            btn3D.classList.remove('active');
            if (ctrl3D) ctrl3D.style.display = 'none';
            apply3DTransform();
        });
        btn3D.addEventListener('click', function () {
            seatBox3D.classList.add('mode-3d');
            btn3D.classList.add('active');
            btn2D.classList.remove('active');
            if (ctrl3D) ctrl3D.style.display = 'flex';
            apply3DTransform();
        });
    }

    document.querySelectorAll('#controls3D [data-rx]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            rx = parseInt(btn.getAttribute('data-rx'), 10) || 32;
            ry = parseInt(btn.getAttribute('data-ry'), 10) || 0;
            apply3DTransform();
        });
    });

    // Kéo chuột xoay phòng chiếu 3D
    if (seatBox3D) {
        var dragging = false, startX = 0, startY = 0, baseRx = 32, baseRy = 0;
        seatBox3D.addEventListener('mousedown', function (e) {
            if (!seatBox3D.classList.contains('mode-3d') || e.target.closest('button')) return;
            dragging = true;
            startX = e.clientX;
            startY = e.clientY;
            baseRx = rx;
            baseRy = ry;
        });
        window.addEventListener('mousemove', function (e) {
            if (!dragging) return;
            ry = Math.max(-24, Math.min(24, baseRy + (e.clientX - startX) * 0.12));
            rx = Math.max(10, Math.min(52, baseRx - (e.clientY - startY) * 0.12));
            apply3DTransform();
        });
        window.addEventListener('mouseup', function () { dragging = false; });
    }

    function updateSeatPOV(seatName) {
        if (!seatName) return;
        var rowChar = seatName.charAt(0).toUpperCase();
        var colNum = parseInt(seatName.substring(1), 10) || 5;
        var rowIdx = Math.max(0, Math.min(7, rowChar.charCodeAt(0) - 65)); // A=0 .. H=7

        var povScreen = document.getElementById('povScreen');
        var povBadge = document.getElementById('povSeatBadge');
        var povNote = document.getElementById('povScreenNote');
        var povPos = document.getElementById('povPos');
        var povAngle = document.getElementById('povAngle');
        var povScore = document.getElementById('povScore');

        var tiltY = (5.5 - colNum) * 2.6; // Lệch trái/phải
        var tiltX = (2.5 - rowIdx) * 3.5; // Hàng đầu ngước lên, hàng sau nhìn ngang/xuống
        var scale = 1.16 - (rowIdx * 0.055);
        if (povScreen) {
            povScreen.style.transform = 'rotateX(' + tiltX.toFixed(1) + 'deg) rotateY(' + tiltY.toFixed(1) + 'deg) scale(' + scale.toFixed(2) + ')';
        }
        if (povBadge) povBadge.textContent = 'Đang xem từ ghế ' + seatName;

        var distText = rowIdx <= 1 ? 'Gần màn hình (ngước nhẹ)' : (rowIdx <= 5 ? 'Khoảng cách vàng lý tưởng' : 'Toàn cảnh hàng cao');
        var sideText = Math.abs(colNum - 5.5) <= 2 ? 'Chính diện trung tâm' : (colNum < 5.5 ? 'Lệch trái nhẹ' : 'Lệch phải nhẹ');
        var scoreText = (rowIdx >= 3 && rowIdx <= 6 && Math.abs(colNum - 5.5) <= 2.5)
            ? '98/100 · Điểm vàng IMAX'
            : (rowIdx <= 1 ? '76/100 · Gần màn hình' : '88/100 · Tầm nhìn tốt');

        if (povNote) povNote.textContent = distText + ' · ' + sideText;
        if (povPos) povPos.textContent = 'Hàng ' + rowChar + ' · Ghế ' + colNum;
        if (povAngle) povAngle.textContent = sideText + ' (' + Math.abs(tiltY).toFixed(0) + '°)';
        if (povScore) povScore.textContent = scoreText;
    }

    function checkSingleSeatGap() {
        var box = document.getElementById('gapWarningBox');
        if (!box) return;
        var isolated = [];
        document.querySelectorAll('.seats-matrix .srow').forEach(function (row) {
            var seats = Array.prototype.slice.call(row.querySelectorAll('.seat'));
            var hasSelInRow = seats.some(function (s) { return s.classList.contains('sel'); });
            if (!hasSelInRow) return;
            for (var i = 0; i < seats.length; i++) {
                var s = seats[i];
                if (s.classList.contains('taken') || s.classList.contains('sel')) continue;
                var leftBlocked = (i === 0) || seats[i - 1].classList.contains('taken') || seats[i - 1].classList.contains('sel');
                var rightBlocked = (i === seats.length - 1) || seats[i + 1].classList.contains('taken') || seats[i + 1].classList.contains('sel');
                var touchesSel = (i > 0 && seats[i - 1].classList.contains('sel')) || (i < seats.length - 1 && seats[i + 1].classList.contains('sel'));
                if (leftBlocked && rightBlocked && touchesSel) {
                    isolated.push(s.getAttribute('data-name') || '?');
                }
            }
        });
        if (isolated.length > 0) {
            box.textContent = '💡 Gợi ý chọn ghế thông minh: Bạn đang để trống 1 ghế lẻ (' + isolated.join(', ') + ') kẹp giữa hàng. Bạn nên dịch sang 1 ghế để tránh ghế trống đơn độc.';
            box.style.display = 'block';
        } else {
            box.style.display = 'none';
        }
    }

    // Nút "Gợi ý ghế đẹp nhất" (ưu tiên cụm ghế liền kề quanh điểm vàng IMAX hàng E-F giữa rạp)
    var btnSmart = document.getElementById('btnSmartSeat');
    if (btnSmart) {
        btnSmart.addEventListener('click', function () {
            var countEl = document.getElementById('smartSeatCount');
            var need = countEl ? (parseInt(countEl.value, 10) || 2) : 2;
            var rowPriority = ['E', 'F', 'D', 'G', 'C', 'H', 'B', 'A'];
            var bestBlock = null;
            var bestScore = 1e9;

            document.querySelectorAll('.seats-matrix .srow').forEach(function (row) {
                var rl = row.querySelector('.rl');
                var rChar = rl ? rl.textContent.trim().toUpperCase() : 'A';
                var rRank = rowPriority.indexOf(rChar);
                if (rRank < 0) rRank = 9;
                var seats = Array.prototype.slice.call(row.querySelectorAll('.seat'));

                for (var i = 0; i <= seats.length - need; i++) {
                    var block = [];
                    var ok = true;
                    for (var k = 0; k < need; k++) {
                        if (seats[i + k].tagName !== 'BUTTON' || seats[i + k].classList.contains('taken')) {
                            ok = false;
                            break;
                        }
                        block.push(seats[i + k]);
                    }
                    if (!ok) continue;
                    var centerIdx = i + (need - 1) / 2;
                    var distFromCenter = Math.abs(centerIdx - (seats.length - 1) / 2);
                    var score = rRank * 10 + distFromCenter;
                    if (score < bestScore) {
                        bestScore = score;
                        bestBlock = block;
                    }
                }
            });

            if (!bestBlock) {
                alert('Không tìm thấy cụm ' + need + ' ghế liền kề còn trống trong phòng chiếu này.');
                return;
            }

            // Xóa ghế đang chọn cũ và chọn cụm ghế đẹp nhất
            Object.keys(selSeats).forEach(function (k) { delete selSeats[k]; });
            document.querySelectorAll('.seatbox button.seat.sel').forEach(function (b) { b.classList.remove('sel'); });

            bestBlock.forEach(function (b) {
                var id = b.getAttribute('data-id');
                selSeats[id] = {
                    name: b.getAttribute('data-name'),
                    price: parseInt(b.getAttribute('data-price'), 10) || 0
                };
                b.classList.add('sel');
            });

            updateSeatPOV(bestBlock[Math.floor(bestBlock.length / 2)].getAttribute('data-name'));
            update();
            checkSingleSeatGap();
        });
    }

    // Sự kiện click chọn ghế
    document.querySelectorAll('.seatbox button.seat').forEach(function (b) {
        b.addEventListener('click', function () {
            var id = b.getAttribute('data-id');
            var sName = b.getAttribute('data-name');
            updateSeatPOV(sName);
            if (selSeats[id]) {
                delete selSeats[id];
                b.classList.remove('sel');
            } else {
                if (Object.keys(selSeats).length >= 8) {
                    alert('Bạn chỉ có thể chọn tối đa 8 ghế trong một đơn đặt vé.');
                    return;
                }
                selSeats[id] = {
                    name: sName,
                    price: parseInt(b.getAttribute('data-price'), 10) || 0
                };
                b.classList.add('sel');
            }
            update();
            checkSingleSeatGap();
        });
    });

    // Sự kiện tăng giảm bắp nước
    document.querySelectorAll('.snack-stepper .snack-btn').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var spId = btn.getAttribute('data-id');
            var input = document.getElementById('snack_qty_' + spId);
            if (!input) return;

            var cur = parseInt(input.value, 10) || 0;
            var isPlus = btn.classList.contains('plus');
            if (isPlus) {
                if (cur >= 20) { alert('Tối đa 20 phần mỗi món.'); return; }
                cur += 1;
            } else {
                if (cur > 0) cur -= 1;
            }
            input.value = cur;

            if (cur > 0) {
                selSnacks[spId] = {
                    name: input.getAttribute('data-name'),
                    price: parseInt(input.getAttribute('data-price'), 10) || 0,
                    qty: cur
                };
            } else {
                delete selSnacks[spId];
            }
            update();
        });
    });

    update();
})();
</script>
</asp:Content>
