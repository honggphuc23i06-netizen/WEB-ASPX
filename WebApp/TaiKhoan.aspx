<%@ Page Title="Quản lý tài khoản cá nhân" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="TaiKhoan.aspx.cs" Inherits="TaiKhoan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="main" Runat="Server">
<div class="account-container">

    <!-- 1. BREADCRUMB -->
    <div class="account-breadcrumb">
        <a href='<%= ResolveUrl("~/Default.aspx") %>'>Trang chủ</a>
        <span class="sep">/</span>
        <span class="cur">Hồ sơ cá nhân &amp; Tài khoản</span>
    </div>

    <!-- 2. HEADING -->
    <h1 class="account-title">QUẢN LÝ TÀI KHOẢN CÁ NHÂN</h1>
    <p class="account-desc">Cập nhật thông tin cá nhân, bảo mật, hạng hội viên và các phương thức thanh toán đã liên kết.</p>

    <!-- HIDDEN FIELD LƯU TAB HIỆN TẠI -->
    <asp:HiddenField ID="hfActiveTab" runat="server" Value="tab-profile" />

    <!-- 3. TOP CARD: USER INFO & NAVIGATION TABS -->
    <div class="account-card nav-card">
        <!-- USER PROFILE HEADER -->
        <div class="user-header">
            <div class="user-avatar">
                <asp:Literal ID="litAvatarInitials" runat="server" Text="TN" />
            </div>
            <div class="user-meta">
                <div class="user-name"><asp:Literal ID="litTopFullName" runat="server" Text="Khách hàng" /></div>
                <div class="user-badge">
                    <span class="crown">👑</span> <asp:Literal ID="litTopBadge" runat="server" Text="VIP Member" />
                </div>
            </div>
        </div>

        <!-- VERTICAL TABS -->
        <div class="tab-list">
            <button type="button" class="tab-item active" id="btn-tab-profile" onclick="selectTab('tab-profile')">
                <span class="tab-icon">👤</span>
                <span class="tab-label">Thông Tin Cá Nhân</span>
            </button>
            <button type="button" class="tab-item" id="btn-tab-card" onclick="selectTab('tab-card')">
                <span class="tab-icon">💳</span>
                <span class="tab-label">Thẻ Thành Viên</span>
            </button>
            <button type="button" class="tab-item" id="btn-tab-password" onclick="selectTab('tab-password')">
                <span class="tab-icon">🛡️</span>
                <span class="tab-label">Đổi Mật Khẩu</span>
            </button>
            <button type="button" class="tab-item" id="btn-tab-wallet" onclick="selectTab('tab-wallet')">
                <span class="tab-icon">👛</span>
                <span class="tab-label">Thanh Toán &amp; Ví</span>
            </button>
            <button type="button" class="tab-item" id="btn-tab-notify" onclick="selectTab('tab-notify')">
                <span class="tab-icon">🔔</span>
                <span class="tab-label">Cài Đặt Thông Báo</span>
            </button>
        </div>
    </div>

    <!-- 4. BOTTOM CARD: TAB CONTENT -->
    <div class="account-card content-card">

        <!-- ==================== TAB 1: THÔNG TIN CÁ NHÂN ==================== -->
        <div id="tab-profile" class="tab-pane active">
            <div class="pane-header">
                <h2 class="pane-title">Thông Tin Cá Nhân</h2>
                <p class="pane-desc">Quản lý thông tin hồ sơ để nhận các ưu đãi sinh nhật và vé xem phim độc quyền.</p>
            </div>

            <asp:Panel ID="pnlMsgProfile" runat="server" Visible="false" CssClass="alert-box">
                <asp:Literal ID="litMsgProfile" runat="server" />
            </asp:Panel>

            <div class="form-grid">
                <!-- HỌ VÀ TÊN -->
                <div class="form-cell">
                    <label class="form-label" for="<%= txtHoTen.ClientID %>">HỌ VÀ TÊN</label>
                    <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-ctrl" placeholder="VD: Trần Nhật Nam" MaxLength="100" />
                </div>

                <!-- ĐỊA CHỈ EMAIL (Khóa, chỉ đọc) -->
                <div class="form-cell">
                    <label class="form-label" for="<%= txtEmail.ClientID %>">ĐỊA CHỈ EMAIL</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-ctrl is-disabled" ReadOnly="true" />
                    <span class="form-help">Email đăng nhập không thể thay đổi trực tiếp.</span>
                </div>

                <!-- SỐ ĐIỆN THOẠI -->
                <div class="form-cell">
                    <label class="form-label" for="<%= txtPhone.ClientID %>">SỐ ĐIỆN THOẠI</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-ctrl" placeholder="VD: 0987 654 321" MaxLength="15" />
                </div>

                <!-- NGÀY SINH -->
                <div class="form-cell">
                    <label class="form-label" for="<%= txtNgaySinh.ClientID %>">NGÀY SINH</label>
                    <asp:TextBox ID="txtNgaySinh" runat="server" TextMode="Date" CssClass="form-ctrl date-ctrl" />
                </div>

                <!-- GIỚI TÍNH -->
                <div class="form-cell full">
                    <label class="form-label">GIỚI TÍNH</label>
                    <div class="gender-options">
                        <label class="gender-radio">
                            <asp:RadioButton ID="rbNam" runat="server" GroupName="grpGender" />
                            <span>Nam</span>
                        </label>
                        <label class="gender-radio">
                            <asp:RadioButton ID="rbNu" runat="server" GroupName="grpGender" />
                            <span>Nữ</span>
                        </label>
                        <label class="gender-radio">
                            <asp:RadioButton ID="rbKhac" runat="server" GroupName="grpGender" />
                            <span>Khác</span>
                        </label>
                    </div>
                </div>

                <!-- ĐỊA CHỈ THƯỜNG TRÚ -->
                <div class="form-cell full">
                    <label class="form-label" for="<%= txtDiaChi.ClientID %>">ĐỊA CHỈ THƯỜNG TRÚ</label>
                    <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-ctrl" placeholder="VD: Quận 1, Thành phố Hồ Chí Minh" MaxLength="250" />
                </div>
            </div>

            <!-- BUTTON LƯU -->
            <div class="form-footer">
                <asp:Button ID="btnLuuProfile" runat="server" Text="💾 Lưu Thay Đổi" CssClass="btn-primary-red" OnClick="btnLuuProfile_Click" />
            </div>
        </div>

        <!-- ==================== TAB 2: THẺ THÀNH VIÊN ==================== -->
        <div id="tab-card" class="tab-pane">
            <div class="pane-header">
                <h2 class="pane-title">Thẻ Thành Viên ZANEPN CINEMA</h2>
                <p class="pane-desc">Xuất trình thẻ thành viên khi mua vé hoặc bắp nước tại rạp để tích điểm và nhận ưu đãi độc quyền.</p>
            </div>

            <!-- DIGITAL MEMBER CARD DESIGN -->
            <div class="digital-card-wrap">
                <div class="vip-cinema-card">
                    <div class="card-glass-glow"></div>
                    <div class="card-top">
                        <div class="card-brand">ZANEPN CINEMA</div>
                        <div class="card-chip">
                            <span class="chip-icon">👑</span> <asp:Literal ID="litCardTier" runat="server" Text="VIP MEMBER" />
                        </div>
                    </div>
                    <div class="card-number">
                        <asp:Literal ID="litCardNumber" runat="server" Text="ZNP-8899-7721" />
                    </div>
                    <div class="card-bottom">
                        <div class="card-holder">
                            <span class="card-sub">CHỦ THẺ</span>
                            <span class="card-val"><asp:Literal ID="litCardHolder" runat="server" Text="TRẦN NHẬT NAM" /></span>
                        </div>
                        <div class="card-since">
                            <span class="card-sub">NGÀY THAM GIA</span>
                            <span class="card-val"><asp:Literal ID="litCardSince" runat="server" Text="12/2026" /></span>
                        </div>
                    </div>
                </div>
            </div>

            <!-- STATS COUNTERS -->
            <div class="stats-grid">
                <div class="stat-box">
                    <div class="stat-icon">💎</div>
                    <div class="stat-value"><asp:Literal ID="litDiemTichLuy" runat="server" Text="250" /></div>
                    <div class="stat-label">Điểm tích lũy</div>
                </div>
                <div class="stat-box">
                    <div class="stat-icon">🎟️</div>
                    <div class="stat-value"><asp:Literal ID="litTongVe" runat="server" Text="0" /></div>
                    <div class="stat-label">Vé phim đã đặt</div>
                </div>
                <div class="stat-box">
                    <div class="stat-icon">🍿</div>
                    <div class="stat-value">10%</div>
                    <div class="stat-label">Ưu đãi giảm bắp nước</div>
                </div>
            </div>
        </div>

        <!-- ==================== TAB 3: ĐỔI MẬT KHẨU ==================== -->
        <div id="tab-password" class="tab-pane">
            <div class="pane-header">
                <h2 class="pane-title">Đổi Mật Khẩu</h2>
                <p class="pane-desc">Để bảo mật tài khoản, vui lòng sử dụng mật khẩu mạnh tối thiểu 6 ký tự.</p>
            </div>

            <asp:Panel ID="pnlMsgPassword" runat="server" Visible="false" CssClass="alert-box">
                <asp:Literal ID="litMsgPassword" runat="server" />
            </asp:Panel>

            <div class="form-grid narrow">
                <div class="form-cell full">
                    <label class="form-label" for="<%= txtMatKhauCu.ClientID %>">MẬT KHẨU HIỆN TẠI</label>
                    <asp:TextBox ID="txtMatKhauCu" runat="server" TextMode="Password" CssClass="form-ctrl" placeholder="Nhập mật khẩu cũ của bạn" />
                </div>
                <div class="form-cell full">
                    <label class="form-label" for="<%= txtMatKhauMoi.ClientID %>">MẬT KHẨU MỚI</label>
                    <asp:TextBox ID="txtMatKhauMoi" runat="server" TextMode="Password" CssClass="form-ctrl" placeholder="Nhập mật khẩu mới (tối thiểu 6 ký tự)" />
                </div>
                <div class="form-cell full">
                    <label class="form-label" for="<%= txtMatKhauMoiXacNhan.ClientID %>">XÁC NHẬN MẬT KHẨU MỚI</label>
                    <asp:TextBox ID="txtMatKhauMoiXacNhan" runat="server" TextMode="Password" CssClass="form-ctrl" placeholder="Nhập lại mật khẩu mới" />
                </div>
            </div>

            <div class="form-footer">
                <asp:Button ID="btnDoiMatKhau" runat="server" Text="🔒 Cập Nhật Mật Khẩu" CssClass="btn-primary-red" OnClick="btnDoiMatKhau_Click" />
            </div>
        </div>

        <!-- ==================== TAB 4: THANH TOÁN & VÍ ==================== -->
        <div id="tab-wallet" class="tab-pane">
            <div class="pane-header">
                <h2 class="pane-title">Thanh Toán &amp; Ví</h2>
                <p class="pane-desc">Quản lý phương thức thanh toán nhanh và theo dõi lịch sử chi tiêu xem phim.</p>
            </div>

            <div class="wallet-summary">
                <div class="wallet-card">
                    <div class="wallet-label">TỔNG CHI TIÊU VÉ XEM PHIM</div>
                    <div class="wallet-amount"><asp:Literal ID="litTongChiTieu" runat="server" Text="0 đ" /></div>
                    <p class="wallet-tip">Mỗi 10.000đ thanh toán nhận 1 điểm tích lũy thành viên VIP.</p>
                </div>
            </div>

            <h3 style="font-size: 16px; margin: 25px 0 15px 0; font-weight: 700; color: #fff;">Phương thức thanh toán hỗ trợ</h3>
            <div class="payment-methods-grid">
                <div class="payment-badge">
                    <span class="pay-dot online"></span>
                    <strong>Ví MoMo</strong>
                    <small>Tự động quét QR</small>
                </div>
                <div class="payment-badge">
                    <span class="pay-dot online"></span>
                    <strong>VNPAY-QR</strong>
                    <small>Hơn 40 ngân hàng</small>
                </div>
                <div class="payment-badge">
                    <span class="pay-dot online"></span>
                    <strong>Thẻ ATM / Visa</strong>
                    <small>Cổng nội địa &amp; Quốc tế</small>
                </div>
                <div class="payment-badge">
                    <span class="pay-dot online"></span>
                    <strong>Tiền mặt tại rạp</strong>
                    <small>Thanh toán nhận vé</small>
                </div>
            </div>

            <div style="margin-top: 30px;">
                <a href='<%= ResolveUrl("~/LichSuDat.aspx") %>' class="btn-link-action">
                    🎟️ Xem toàn bộ vé phim &amp; lịch sử giao dịch →
                </a>
            </div>
        </div>

        <!-- ==================== TAB 5: CÀI ĐẶT THÔNG BÁO ==================== -->
        <div id="tab-notify" class="tab-pane">
            <div class="pane-header">
                <h2 class="pane-title">Cài Đặt Thông Báo</h2>
                <p class="pane-desc">Tùy chỉnh các thông báo bạn muốn nhận về tài khoản cá nhân.</p>
            </div>

            <asp:Panel ID="pnlMsgNotify" runat="server" Visible="false" CssClass="alert-box">
                <asp:Literal ID="litMsgNotify" runat="server" />
            </asp:Panel>

            <div class="notify-list">
                <div class="notify-item">
                    <div class="notify-text">
                        <strong>Thông báo xác nhận vé &amp; Mã QR vào phòng chiếu</strong>
                        <p>Gửi vé điện tử và mã QR qua email ngay sau khi thanh toán thành công.</p>
                    </div>
                    <div class="notify-ctrl">
                        <label class="toggle-switch">
                            <asp:CheckBox ID="chkVeEmail" runat="server" Checked="true" />
                            <span class="slider"></span>
                        </label>
                    </div>
                </div>

                <div class="notify-item">
                    <div class="notify-text">
                        <strong>Khuyến mãi Couple Day &amp; Combo bắp nước</strong>
                        <p>Nhận thông báo ưu đãi giảm giá bắp nước 20% - 27% mỗi tuần.</p>
                    </div>
                    <div class="notify-ctrl">
                        <label class="toggle-switch">
                            <asp:CheckBox ID="chkKhuyenMai" runat="server" Checked="true" />
                            <span class="slider"></span>
                        </label>
                    </div>
                </div>

                <div class="notify-item">
                    <div class="notify-text">
                        <strong>Quà tặng sinh nhật thành viên VIP</strong>
                        <p>Nhận mã vé xem phim miễn phí và combo bắp nước nhân dịp sinh nhật.</p>
                    </div>
                    <div class="notify-ctrl">
                        <label class="toggle-switch">
                            <asp:CheckBox ID="chkSinhNhat" runat="server" Checked="true" />
                            <span class="slider"></span>
                        </label>
                    </div>
                </div>
            </div>

            <div class="form-footer">
                <asp:Button ID="btnLuuNotify" runat="server" Text="💾 Lưu Cài Đặt Thông Báo" CssClass="btn-primary-red" OnClick="btnLuuNotify_Click" />
            </div>
        </div>

    </div>
</div>

<!-- ==================== STYLESHEET DÀNH RIÊNG CHO TRANG TÀI KHOẢN (CHUẨN VIDEO) ==================== -->
<style>
/* Container chính */
.account-container {
    max-width: 980px;
    margin: 0 auto;
    padding: 30px 20px 80px 20px;
    color: #f1f1f4;
    font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif;
}

/* Breadcrumb */
.account-breadcrumb {
    font-size: 13px;
    color: #8c8c9a;
    margin-bottom: 12px;
}
.account-breadcrumb a {
    color: #8c8c9a;
    text-decoration: none;
    transition: color 0.2s;
}
.account-breadcrumb a:hover {
    color: #fff;
}
.account-breadcrumb .sep {
    margin: 0 6px;
    color: #555;
}
.account-breadcrumb .cur {
    color: #b0b0be;
}

/* Tiêu đề trang */
.account-title {
    font-size: 32px;
    font-weight: 900;
    letter-spacing: 0.5px;
    color: #ffffff;
    margin: 0 0 6px 0;
    text-transform: uppercase;
}
.account-desc {
    font-size: 14px;
    color: #8f909e;
    margin: 0 0 28px 0;
}

/* Card chung */
.account-card {
    background: #121216;
    border: 1px solid #24242e;
    border-radius: 16px;
    box-shadow: 0 8px 30px rgba(0, 0, 0, 0.45);
}

/* Top Card: Nav Card */
.nav-card {
    padding: 24px;
    margin-bottom: 24px;
}

/* User header */
.user-header {
    display: flex;
    align-items: center;
    gap: 16px;
    margin-bottom: 22px;
    padding-bottom: 18px;
    border-bottom: 1px solid #1f1f28;
}
.user-avatar {
    width: 56px;
    height: 56px;
    border-radius: 50%;
    background: #e50914;
    color: #fff;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 20px;
    font-weight: 800;
    letter-spacing: 1px;
    box-shadow: 0 4px 15px rgba(229, 9, 20, 0.4);
    flex-shrink: 0;
}
.user-name {
    font-size: 18px;
    font-weight: 700;
    color: #fff;
    line-height: 1.3;
}
.user-badge {
    font-size: 13px;
    font-weight: 600;
    color: #e50914;
    display: flex;
    align-items: center;
    gap: 4px;
    margin-top: 3px;
}
.user-badge .crown {
    font-size: 12px;
}

/* Danh sách Tab dọc */
.tab-list {
    display: flex;
    flex-direction: column;
    gap: 6px;
}
.tab-item {
    display: flex;
    align-items: center;
    gap: 12px;
    width: 100%;
    padding: 12px 18px;
    border-radius: 12px;
    background: transparent;
    border: none;
    color: #a8a8b6;
    font-size: 14px;
    font-weight: 600;
    cursor: pointer;
    text-align: left;
    transition: all 0.25s ease;
}
.tab-item .tab-icon {
    font-size: 16px;
    display: inline-flex;
    width: 20px;
    justify-content: center;
}
.tab-item:hover {
    background: #1b1b22;
    color: #fff;
}
.tab-item.active {
    background: #e50914 !important;
    color: #ffffff !important;
    box-shadow: 0 4px 18px rgba(229, 9, 20, 0.45);
}

/* Bottom Card: Content */
.content-card {
    padding: 32px 36px;
}

/* Header từng Tab */
.pane-header {
    margin-bottom: 26px;
}
.pane-title {
    font-size: 22px;
    font-weight: 800;
    color: #ffffff;
    margin: 0 0 6px 0;
}
.pane-desc {
    font-size: 14px;
    color: #8c8c9a;
    margin: 0;
}

/* Tab panes */
.tab-pane {
    display: none;
}
.tab-pane.active {
    display: block;
    animation: fadeIn 0.3s ease;
}
@keyframes fadeIn {
    from { opacity: 0; transform: translateY(6px); }
    to { opacity: 1; transform: translateY(0); }
}

/* Form Grid */
.form-grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 20px 24px;
}
.form-grid.narrow {
    max-width: 480px;
}
.form-cell {
    display: flex;
    flex-direction: column;
}
.form-cell.full {
    grid-column: 1 / -1;
}

/* Label */
.form-label {
    font-size: 11px;
    font-weight: 700;
    color: #8e8e9c;
    letter-spacing: 0.8px;
    text-transform: uppercase;
    margin-bottom: 8px;
}

/* Input control */
.form-ctrl {
    width: 100%;
    height: 46px;
    padding: 0 16px;
    background: #17171d;
    border: 1px solid #282834;
    border-radius: 8px;
    color: #ffffff;
    font-size: 14px;
    outline: none;
    transition: border-color 0.2s, box-shadow 0.2s;
}
.form-ctrl:focus {
    border-color: #e50914;
    box-shadow: 0 0 0 3px rgba(229, 9, 20, 0.2);
}
.form-ctrl.is-disabled {
    background: #141418;
    color: #727282;
    border-color: #202028;
    cursor: not-allowed;
}
.form-help {
    font-size: 12px;
    color: #6a6a7c;
    margin-top: 6px;
}

/* Radio buttons giới tính */
.gender-options {
    display: flex;
    gap: 24px;
    align-items: center;
    padding-top: 4px;
}
.gender-radio {
    display: inline-flex;
    align-items: center;
    gap: 8px;
    color: #dddddf;
    font-size: 14px;
    cursor: pointer;
}
.gender-radio input[type="radio"] {
    accent-color: #e50914;
    width: 17px;
    height: 17px;
    cursor: pointer;
}

/* Footer & Nút bấm */
.form-footer {
    display: flex;
    justify-content: flex-end;
    margin-top: 30px;
}
.btn-primary-red {
    background: #e50914;
    color: #fff;
    border: none;
    padding: 13px 28px;
    font-size: 14px;
    font-weight: 700;
    border-radius: 10px;
    cursor: pointer;
    box-shadow: 0 4px 16px rgba(229, 9, 20, 0.4);
    transition: all 0.2s;
}
.btn-primary-red:hover {
    background: #ff1e2b;
    transform: translateY(-1px);
    box-shadow: 0 6px 20px rgba(229, 9, 20, 0.55);
}
.btn-primary-red:active {
    transform: translateY(0);
}

/* Thông báo Alert */
.alert-box {
    padding: 12px 18px;
    border-radius: 8px;
    font-size: 14px;
    margin-bottom: 22px;
    display: block;
}
.alert-box.success {
    background: rgba(61, 220, 132, 0.12);
    border: 1px solid rgba(61, 220, 132, 0.4);
    color: #3ddc84;
}
.alert-box.error {
    background: rgba(229, 9, 20, 0.15);
    border: 1px solid rgba(229, 9, 20, 0.45);
    color: #ff6b6b;
}

/* THẺ THÀNH VIÊN CARD */
.digital-card-wrap {
    display: flex;
    justify-content: center;
    margin: 15px 0 35px 0;
}
.vip-cinema-card {
    width: 100%;
    max-width: 440px;
    height: 230px;
    border-radius: 18px;
    background: linear-gradient(135deg, #1f1f28 0%, #111116 50%, #2b080a 100%);
    border: 1px solid rgba(229, 9, 20, 0.35);
    box-shadow: 0 15px 35px rgba(0, 0, 0, 0.6), inset 0 1px 0 rgba(255, 255, 255, 0.1);
    padding: 24px 28px;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    position: relative;
    overflow: hidden;
}
.card-glass-glow {
    position: absolute;
    top: -50px;
    right: -50px;
    width: 180px;
    height: 180px;
    background: radial-gradient(circle, rgba(229, 9, 20, 0.3) 0%, transparent 70%);
    pointer-events: none;
}
.card-top {
    display: flex;
    justify-content: space-between;
    align-items: center;
}
.card-brand {
    font-size: 18px;
    font-weight: 900;
    letter-spacing: 1.5px;
    color: #e50914;
}
.card-chip {
    background: rgba(229, 9, 20, 0.2);
    border: 1px solid rgba(229, 9, 20, 0.4);
    padding: 4px 10px;
    border-radius: 20px;
    font-size: 11px;
    font-weight: 700;
    color: #fff;
}
.card-number {
    font-family: "Courier New", Courier, monospace;
    font-size: 22px;
    font-weight: 700;
    letter-spacing: 3px;
    color: #f0f0f5;
    text-shadow: 0 2px 4px rgba(0,0,0,0.5);
    margin: 15px 0;
}
.card-bottom {
    display: flex;
    justify-content: space-between;
}
.card-sub {
    display: block;
    font-size: 9px;
    color: #888899;
    letter-spacing: 0.8px;
    margin-bottom: 2px;
}
.card-val {
    font-size: 13px;
    font-weight: 700;
    color: #fff;
    letter-spacing: 0.5px;
}

/* Thống kê thành viên */
.stats-grid {
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    gap: 16px;
    margin-top: 20px;
}
.stat-box {
    background: #17171e;
    border: 1px solid #242430;
    border-radius: 12px;
    padding: 20px;
    text-align: center;
}
.stat-icon {
    font-size: 24px;
    margin-bottom: 6px;
}
.stat-value {
    font-size: 26px;
    font-weight: 800;
    color: #fff;
}
.stat-label {
    font-size: 12px;
    color: #888899;
    margin-top: 4px;
}

/* Thanh toán & Ví */
.wallet-summary {
    background: linear-gradient(135deg, #1a1a24 0%, #15151b 100%);
    border: 1px solid #292938;
    border-radius: 14px;
    padding: 24px;
    margin-bottom: 20px;
}
.wallet-label {
    font-size: 11px;
    font-weight: 700;
    color: #8f909e;
    letter-spacing: 1px;
}
.wallet-amount {
    font-size: 32px;
    font-weight: 900;
    color: #3ddc84;
    margin: 8px 0;
}
.wallet-tip {
    font-size: 13px;
    color: #8c8c9a;
    margin: 0;
}
.payment-methods-grid {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
    gap: 14px;
}
.payment-badge {
    background: #17171e;
    border: 1px solid #252532;
    border-radius: 10px;
    padding: 16px;
    display: flex;
    flex-direction: column;
    position: relative;
}
.payment-badge strong {
    font-size: 14px;
    color: #fff;
    margin-bottom: 4px;
}
.payment-badge small {
    font-size: 12px;
    color: #7a7a8c;
}
.pay-dot.online {
    position: absolute;
    top: 14px;
    right: 14px;
    width: 8px;
    height: 8px;
    border-radius: 50%;
    background: #3ddc84;
    box-shadow: 0 0 6px rgba(61, 220, 132, 0.8);
}
.btn-link-action {
    display: inline-flex;
    align-items: center;
    background: #1e1e28;
    border: 1px solid #333344;
    color: #fff;
    padding: 12px 20px;
    border-radius: 8px;
    font-size: 14px;
    font-weight: 600;
    transition: all 0.2s;
}
.btn-link-action:hover {
    background: #e50914;
    border-color: #e50914;
    color: #fff;
}

/* Cài đặt thông báo */
.notify-list {
    display: flex;
    flex-direction: column;
    gap: 16px;
}
.notify-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 18px 20px;
    background: #17171e;
    border: 1px solid #242432;
    border-radius: 12px;
}
.notify-text strong {
    display: block;
    font-size: 15px;
    color: #fff;
    margin-bottom: 4px;
}
.notify-text p {
    font-size: 13px;
    color: #88889a;
    margin: 0;
}
.toggle-switch {
    position: relative;
    display: inline-block;
    width: 46px;
    height: 24px;
}
.toggle-switch input {
    opacity: 0;
    width: 0;
    height: 0;
}
.slider {
    position: absolute;
    cursor: pointer;
    top: 0; left: 0; right: 0; bottom: 0;
    background-color: #2a2a36;
    transition: .3s;
    border-radius: 24px;
}
.slider:before {
    position: absolute;
    content: "";
    height: 18px;
    width: 18px;
    left: 3px;
    bottom: 3px;
    background-color: white;
    transition: .3s;
    border-radius: 50%;
}
.toggle-switch input:checked + .slider {
    background-color: #e50914;
}
.toggle-switch input:checked + .slider:before {
    transform: translateX(22px);
}

/* Responsive */
@media (max-width: 768px) {
    .account-title { font-size: 24px; }
    .form-grid { grid-template-columns: 1fr; }
    .stats-grid { grid-template-columns: 1fr; }
    .content-card { padding: 22px 18px; }
    .form-footer { justify-content: stretch; }
    .btn-primary-red { width: 100%; text-align: center; }
}
</style>

<!-- ==================== JAVASCRIPT ĐIỀU HƯỚNG TABS ==================== -->
<script type="text/javascript">
function selectTab(tabId) {
    // 1. Cập nhật HiddenField
    var hf = document.getElementById('<%= hfActiveTab.ClientID %>');
    if (hf) hf.value = tabId;

    // 2. Chuyển class active trên các nút tab
    var buttons = document.querySelectorAll('.tab-item');
    buttons.forEach(function(btn) {
        btn.classList.remove('active');
    });
    var curBtn = document.getElementById('btn-' + tabId);
    if (curBtn) curBtn.classList.add('active');

    // 3. Ẩn hiện nội dung các tab pane
    var panes = document.querySelectorAll('.tab-pane');
    panes.forEach(function(pane) {
        pane.classList.remove('active');
    });
    var targetPane = document.getElementById(tabId);
    if (targetPane) targetPane.classList.add('active');
}

// Khôi phục tab khi trang load (ví dụ sau khi bấm PostBack lưu dữ liệu)
document.addEventListener("DOMContentLoaded", function() {
    var hf = document.getElementById('<%= hfActiveTab.ClientID %>');
    var curTab = (hf && hf.value) ? hf.value : 'tab-profile';
    selectTab(curTab);
});
</script>

</asp:Content>
