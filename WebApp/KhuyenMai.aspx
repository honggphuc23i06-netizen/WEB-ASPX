<%@ Page Title="Khuyến Mãi & Ưu Đãi" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="KhuyenMai.aspx.cs" Inherits="KhuyenMai" %>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <style>
        .promo-poster { position: relative; overflow: hidden; background: #18181c; }
        .promo-poster img { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; transition: transform .35s ease; }
        .card:hover .promo-poster img { transform: scale(1.04); }
        .promo-poster:after { content: ""; position: absolute; inset: 0; background: linear-gradient(180deg,rgba(0,0,0,.25),transparent 42%,rgba(0,0,0,.38)); pointer-events: none; }
        .promo-poster .badge, .promo-poster .age { z-index: 1; }
        .promo-tab.active { background: var(--r) !important; border-color: var(--r) !important; color: #fff !important; }
        .promo-code-pill { background: #1c1c24; border: 1px dashed var(--r); color: #ffd700; font-size: 20px; font-weight: 900; letter-spacing: 2px; padding: 10px 16px; border-radius: 8px; margin: 14px 0; display: inline-block; }
    </style>
    <div class="wrap" style="padding-top: 30px; padding-bottom: 50px;">
        <div class="sec-head">
            <div>
                <span class="eyebrow">Ưu đãi hấp dẫn</span>
                <h2>Khuyến Mãi & Ưu Đãi Đặc Biệt</h2>
            </div>
            <div class="note">Khám phá hàng loạt voucher giảm giá vé xem phim, combo bắp nước và các ưu đãi dành riêng mỗi ngày.</div>
        </div>

        <!-- Banner nổi bật đầu trang -->
        <div class="promo" style="border-radius: 10px; margin-top: 20px; margin-bottom: 35px; text-align: left; padding: 40px; display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 20px;">
            <div>
                <span class="badge" style="position: static; display: inline-block; margin-bottom: 10px;">ĐÃI LỚN HÀNG THÁNG</span>
                <h2 style="font-size: 32px; margin: 0 0 10px;">THỨ 4 HÀNG TUẦN - VÉ CHỈ TỪ 59.000Đ</h2>
                <p style="color: #ddd; max-width: 600px; margin: 0; font-weight: normal; font-size: 14px; text-transform: none;">
                    Thỏa sức thưởng thức mọi bộ phim bom tấn đỉnh cao tại tất cả các cụm rạp ZANEPN Cinema với mức giá không thể tuyệt vời hơn.
                </p>
            </div>
            <div style="display: flex; gap: 10px;">
                <button type="button" class="btn white" onclick="openPromoModal('THỨ 4 HÀNG TUẦN - VÉ CHỈ TỪ 59.000Đ', 'ZNPWED59', 'Áp dụng cho mọi suất chiếu 2D vào ngày Thứ 4 hàng tuần tại hệ thống rạp ZANEPN Cinema.', 'Default.aspx#phim', '🎬 Đặt vé ngay')">🎟️ Nhận Mã Ưu Đãi</button>
                <a href="Default.aspx#phim" class="btn ghost">Đặt Vé Ngay</a>
            </div>
        </div>

        <!-- Bộ lọc tab khuyến mãi -->
        <div style="display: flex; gap: 10px; margin-bottom: 25px; flex-wrap: wrap; border-bottom: 1px solid var(--line); padding-bottom: 15px;">
            <button type="button" class="btn sm outline promo-tab active" style="background: var(--card2);" onclick="filterPromos('all', this)">Tất Cả</button>
            <button type="button" class="btn sm outline promo-tab" style="background: var(--card2);" onclick="filterPromos('ticket', this)">Vé Xem Phim</button>
            <button type="button" class="btn sm outline promo-tab" style="background: var(--card2);" onclick="filterPromos('combo', this)">Bắp Nước (Combo)</button>
            <button type="button" class="btn sm outline promo-tab" style="background: var(--card2);" onclick="filterPromos('vip', this)">Thành Viên VIP</button>
            <button type="button" class="btn sm outline promo-tab" style="background: var(--card2);" onclick="filterPromos('event', this)">Sự Kiện Đặc Biệt</button>
        </div>

        <!-- Lưới danh sách các ưu đãi -->
        <div class="grid" id="promoGrid">
            <!-- Card 1 -->
            <div class="card promo-card" data-cat="ticket">
                <div class="poster poster-1 promo-poster" style="height: 220px;">
                    <asp:Image runat="server" ImageUrl="~/Content/images/giam-gia-dac-biec-hoc-sinh-sinh-vien.png" AlternateText="Ưu đãi giảm giá cho học sinh, sinh viên" />
                    <span class="badge b-new">VÉ XEM PHIM</span>
                    <span class="age" style="position: absolute; top: 10px; right: 10px;">Hạn: 30/10/2026</span>
                </div>
                <div class="cinfo">
                    <p class="genre" style="color: var(--r);">GIẢM GIÁ ĐẶC BIỆT</p>
                    <h3 style="margin: 0 0 8px; font-size: 18px; text-transform: uppercase;">Học Sinh - Sinh Viên Giảm 20% Mỗi Ngày</h3>
                    <p class="blurb">Đồng giá vé và ưu đãi đặc quyền dành riêng cho học sinh, sinh viên và giảng viên khi xuất trình thẻ tại quầy hoặc trực tuyến.</p>
                    <div style="display: flex; gap: 10px; margin-top: 15px;">
                        <button type="button" class="btn sm full" style="text-align: center;" onclick="openPromoModal('Học Sinh - Sinh Viên Giảm 20%', 'ZNPHSSV20', 'Xuất trình thẻ HSSV/giảng viên hoặc nhập mã khi thanh toán để nhận ưu đãi giảm 20% giá vé.', 'Default.aspx#phim', '🎬 Chọn phim ngay')">Chi Tiết &amp; Nhận Mã</button>
                    </div>
                </div>
            </div>

            <!-- Card 2 -->
            <div class="card promo-card" data-cat="combo">
                <div class="poster poster-3 promo-poster" style="height: 220px;">
                    <asp:Image runat="server" ImageUrl="~/Content/images/combo-bap-nuoc.png" AlternateText="Combo bắp nước Zanepn Cinema" />
                    <span class="badge b-3d">BẮP NƯỚC</span>
                    <span class="age" style="position: absolute; top: 10px; right: 10px;">Hạn: 15/11/2026</span>
                </div>
                <div class="cinfo">
                    <p class="genre" style="color: var(--r);">COMBO TIẾT KIỆM</p>
                    <h3 style="margin: 0 0 8px; font-size: 18px; text-transform: uppercase;">Combo ZANEPN FAMILY - Tiết Kiệm 35%</h3>
                    <p class="blurb">Bao gồm 1 bắp lớn phô mai, 1 bắp caramel và 3 nước ngọt lớn. Thỏa sức xem phim cùng gia đình mà không lo về giá.</p>
                    <div style="display: flex; gap: 10px; margin-top: 15px;">
                        <button type="button" class="btn sm full" style="text-align: center;" onclick="openPromoModal('Combo ZANEPN FAMILY - Tiết Kiệm 35%', 'ZNPFAM35', 'Áp dụng cho Combo Bắp Nước khi đặt kèm vé trực tuyến hoặc mua bổ sung ở mục Bắp Nước.', 'BapNuoc.aspx', '🍿 Đặt bắp nước ngay')">Chi Tiết &amp; Nhận Mã</button>
                    </div>
                </div>
            </div>

            <!-- Card 3 -->
            <div class="card promo-card" data-cat="vip">
                <div class="poster poster-2 promo-poster" style="height: 220px;">
                    <asp:Image runat="server" ImageUrl="~/Content/images/nhan-doi-diem-thanh-tich-cho-ngay-sinh-nhat.png" AlternateText="Ưu đãi nhân đôi điểm ngày sinh nhật" />
                    <span class="badge" style="background: #7c3aed;">THÀNH VIÊN VIP</span>
                    <span class="age" style="position: absolute; top: 10px; right: 10px;">Dài Hạn</span>
                </div>
                <div class="cinfo">
                    <p class="genre" style="color: var(--r);">ĐẶC QUYỀN HẠNG THẺ</p>
                    <h3 style="margin: 0 0 8px; font-size: 18px; text-transform: uppercase;">Nhân Đôi Điểm Tích Lũy Ngày Sinh Nhật</h3>
                    <p class="blurb">Tất cả thành viên VIP khi phát sinh giao dịch vé xem phim trong tháng sinh nhật sẽ được nhân đôi điểm thưởng vào tài khoản.</p>
                    <div style="display: flex; gap: 10px; margin-top: 15px;">
                        <button type="button" class="btn sm full" style="text-align: center;" onclick="openPromoModal('Nhân Đôi Điểm Sinh Nhật VIP', 'ZNPBDAYX2', 'Cập nhật ngày sinh trong hồ sơ tài khoản cá nhân để hệ thống tự động nhân đôi điểm thưởng trong tháng sinh nhật.', 'TaiKhoan.aspx', '👤 Xem thẻ thành viên')">Chi Tiết &amp; Nhận Mã</button>
                    </div>
                </div>
            </div>

            <!-- Card 4 -->
            <div class="card promo-card" data-cat="event">
                <div class="poster poster-4 promo-poster" style="height: 220px;">
                    <asp:Image runat="server" ImageUrl="~/Content/images/cosplay-dem-hoi-bung-chay.png" AlternateText="Sự kiện đêm hội cosplay" />
                    <span class="badge" style="background: #0284c7;">SỰ KIỆN ĐẶC BIỆT</span>
                    <span class="age" style="position: absolute; top: 10px; right: 10px;">Hạn: 20/10/2026</span>
                </div>
                <div class="cinfo">
                    <p class="genre" style="color: var(--r);">CÔNG CHIẾU ĐẶC BIỆT</p>
                    <h3 style="margin: 0 0 8px; font-size: 18px; text-transform: uppercase;">Đêm Hội Cosplay Phim Bom Tấn Sci-Fi</h3>
                    <p class="blurb">Tham gia sự kiện công chiếu đặc biệt, hóa thân thành nhân vật yêu thích, nhận quà tặng poster giới hạn của phim.</p>
                    <div style="display: flex; gap: 10px; margin-top: 15px;">
                        <button type="button" class="btn sm full" style="text-align: center;" onclick="openPromoModal('Đêm Hội Cosplay Sci-Fi', 'ZNPCOSPLAY', 'Check-in cùng trang phục cosplay tại sảnh rạp vào đêm công chiếu để nhận poster giới hạn và bắp rang miễn phí.', 'Default.aspx#phim', '🎬 Xem lịch chiếu')">Chi Tiết &amp; Nhận Mã</button>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="promoModal" class="cinema-modal-overlay" style="display: none;" onclick="if (event.target === this) closePromoModal();">
        <div class="cinema-modal-box" style="max-width: 460px;">
            <h3 id="pmTitle">Ưu đãi ZANEPN Cinema</h3>
            <p id="pmDesc" style="margin-bottom: 10px;"></p>
            <div class="promo-code-pill" id="pmCode">ZNP</div>
            <div id="pmCopyMsg" style="font-size: 12px; color: #2ecc71; min-height: 18px; margin-bottom: 12px;"></div>
            <div class="cinema-modal-actions" style="flex-wrap: wrap;">
                <button type="button" class="btn sm outline" onclick="copyPromoCode()">📋 Sao chép mã</button>
                <a id="pmAction" href="Default.aspx#phim" class="btn sm">🎬 Sử dụng ngay</a>
                <button type="button" class="btn sm ghost" onclick="closePromoModal()">Đóng</button>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function filterPromos(cat, btn) {
            document.querySelectorAll('.promo-tab').forEach(function (t) { t.classList.remove('active'); });
            if (btn) btn.classList.add('active');
            document.querySelectorAll('.promo-card').forEach(function (card) {
                card.style.display = (cat === 'all' || card.getAttribute('data-cat') === cat) ? '' : 'none';
            });
        }
        function openPromoModal(title, code, desc, url, ctaText) {
            document.getElementById('pmTitle').textContent = title;
            document.getElementById('pmCode').textContent = code;
            document.getElementById('pmDesc').textContent = desc;
            document.getElementById('pmCopyMsg').textContent = '';
            var act = document.getElementById('pmAction');
            act.href = url;
            act.textContent = ctaText;
            document.getElementById('promoModal').style.display = 'flex';
        }
        function closePromoModal() {
            var m = document.getElementById('promoModal');
            if (m) m.style.display = 'none';
        }
        function copyPromoCode() {
            var code = document.getElementById('pmCode').textContent;
            var msg = document.getElementById('pmCopyMsg');
            if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(code).then(function () {
                    msg.textContent = '✓ Đã sao chép mã ' + code + '!';
                });
            } else {
                msg.textContent = 'Mã ưu đãi của bạn: ' + code;
            }
        }
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape') closePromoModal();
        });
    </script>
</asp:Content>
