<%@ Page Title="ZANEPN CINEMA - Đặt vé xem phim đỉnh cao" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>
<asp:Content ContentPlaceHolderID="main" runat="server">

    <!-- HERO BANNER -->
    <section class="hero">
        <video class="hero-trailer" autoplay muted loop playsinline preload="metadata" aria-hidden="true">
            <source src="<%= ResolveUrl("~/Content/Trailer/trailer1.mp4") %>" type="video/mp4" />
        </video>
        <div class="wrap">
            <div class="eyebrow">ZANEPN CINEMA PRESENTS</div>
            <h1>Trải nghiệm<br />điện ảnh<br /><em>đỉnh cao</em></h1>
            <p class="sub">Khám phá những bộ phim mới nhất tại ZANEPN Cinema.</p>
            <div class="cta">
                <a class="btn" href="#phim">XEM PHIM ĐỀ XUẤT</a>
                <a class="btn outline" href="~/LichSuDat.aspx" runat="server">VÉ CỦA TÔI</a>
            </div>
        </div>
        <a class="scroll" href="#phim">↓ Khám phá</a>
    </section>

    <!-- SECTION DANH MỤC 10 PHIM CHIẾU RẠP & ĐỀ XUẤT -->
    <div class="wrap" id="phim">
        <div class="sec-head">
            <div>
                <div class="eyebrow">GỢI Ý CHO BẠN</div>
                <h2>Phim đề xuất</h2>
            </div>
            <span class="note"><asp:Literal ID="litTongPhimNote" runat="server" Text="12" /> bộ phim bom tấn đỉnh cao · Khám phá và đặt vé ngay hôm nay</span>
        </div>

        <!-- Thanh tìm kiếm và bộ lọc thể loại (Giai đoạn 4) -->
        <div class="filter-bar">
            <div class="search-box">
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Nhập tên phim, thể loại hoặc đạo diễn..." CssClass="search-input" />
                <asp:DropDownList ID="ddlSort" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSort_SelectedIndexChanged" CssClass="sort-select">
                    <asp:ListItem Value="">Sắp xếp: Mặc định</asp:ListItem>
                    <asp:ListItem Value="newest">Năm mới nhất</asp:ListItem>
                    <asp:ListItem Value="name">Tên phim A → Z</asp:ListItem>
                    <asp:ListItem Value="duration">Thời lượng dài nhất</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btnSearch" runat="server" Text="🔍 Tìm phim" OnClick="btnSearch_Click" CssClass="btn sm" />
                <asp:LinkButton ID="btnReset" runat="server" Text="Làm mới" OnClick="btnReset_Click" CssClass="btn sm ghost" Visible="false" />
            </div>
            <div class="genre-tags">
                <asp:HyperLink ID="lnkAll" runat="server" NavigateUrl="~/Default.aspx#phim" CssClass="tag-btn">Tất cả (10)</asp:HyperLink>
                <asp:HyperLink ID="lnkMarvel" runat="server" NavigateUrl="~/Default.aspx?cat=marvel#phim" CssClass="tag-btn">Marvel</asp:HyperLink>
                <asp:HyperLink ID="lnkHot" runat="server" NavigateUrl="~/Default.aspx?nhan=HOT#phim" CssClass="tag-btn">Phim HOT 🔥</asp:HyperLink>
                <asp:HyperLink ID="lnk3D" runat="server" NavigateUrl="~/Default.aspx?nhan=3D#phim" CssClass="tag-btn">Định dạng 3D</asp:HyperLink>
                <asp:HyperLink ID="lnkClassic" runat="server" NavigateUrl="~/Default.aspx?nhan=CLASSIC#phim" CssClass="tag-btn">Kinh điển</asp:HyperLink>
            </div>
        </div>

        <asp:Label ID="lblKetQua" runat="server" CssClass="search-result-label" Visible="false" />

        <asp:Panel ID="pnlNoResult" runat="server" Visible="false" CssClass="no-result">
            <p>🎬 Không tìm thấy bộ phim nào phù hợp với yêu cầu tìm kiếm của bạn.</p>
            <a href="Default.aspx#phim" class="btn sm outline">Xem tất cả phim đang chiếu</a>
        </asp:Panel>

        <!-- LƯỚI 10 PHIM HIỂN THỊ TRỰC TIẾP RA TRANG CHỦ -->
        <div class="grid" id="gridPhim">
            <asp:Repeater ID="rptPhim" runat="server">
                <ItemTemplate>
                    <a class="card<%# Extra(Container.ItemIndex) %>" href="PhimChiTiet.aspx?id=<%# Eval("MaPhim") %>">
                        <div class="poster <%# Db.H(Eval("LopPoster")) %>" style="<%# PosterStyle(Eval("TenPhim"), Eval("DuongDanPoster")) %>">
                            <%# Badge(Eval("NhanPhim")) %>
                            <span class="age"><%#: Eval("DoTuoi") %></span>
                            <div class="ptitle"><%#: Eval("TenPhim") %>
                                <small><%# Eval("NamPhatHanh") %> · <%# Eval("ThoiLuong") %> phút</small>
                            </div>
                        </div>
                        <div class="cinfo">
                            <p class="genre"><%#: Eval("TheLoai") %></p>
                            <p class="blurb"><%#: Eval("MoTa") %></p>
                            <span class="btn sm">Đặt vé</span>
                        </div>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <asp:Panel ID="pnlMore" runat="server" CssClass="morewrap">
            <button type="button" id="btnMore" class="btn outline big">Hiện tất cả phim</button>
        </asp:Panel>
    </div>

    <!-- BANNER ƯU ĐÃI (THỨ 4 HÀNG TUẦN) THEO VIDEO -->
    <section class="promo">
        <div class="eyebrow light">ƯU ĐÃI ĐẶC BIỆT</div>
        <h2>THỨ 4 HÀNG TUẦN</h2>
        <p>VÉ CHỈ TỪ 90.000Đ</p>
        <a class="btn white" href="~/KhuyenMai.aspx" runat="server">XEM CHI TIẾT</a>
    </section>

    <!-- 3 TIỆN ÍCH DỊCH VỤ THEO VIDEO -->
    <div class="wrap feats">
        <div class="feat"><div class="ico">🎬</div><h4>PHÒNG CHIẾU HIỆN ĐẠI</h4><p>Hệ thống phòng chiếu 2D, 3D và IMAX chất lượng cao.</p></div>
        <div class="feat"><div class="ico">🔊</div><h4>ÂM THANH ĐỈNH CAO</h4><p>Trải nghiệm âm thanh sống động.</p></div>
        <div class="feat"><div class="ico">💺</div><h4>GHẾ NGỒI CAO CẤP</h4><p>Ghế thường, VIP và ghế đôi thoải mái cho mọi khán giả.</p></div>
    </div>

    <script>
    (function () {
        var btn = document.getElementById('btnMore');
        var grid = document.getElementById('gridPhim');
        if (!btn) return;
        btn.addEventListener('click', function () {
            var open = grid.classList.toggle('open');
            btn.textContent = open ? 'Thu gọn danh sách' : 'Hiện tất cả phim';
            if (!open) document.getElementById('phim').scrollIntoView();
        });
    })();

    // Hiệu ứng thẻ phim 3D Hologram tương tác theo chuyển động chuột
    (function () {
        var cards = document.querySelectorAll('#gridPhim .card');
        cards.forEach(function (card) {
            card.addEventListener('mousemove', function (e) {
                var rect = card.getBoundingClientRect();
                var x = (e.clientX - rect.left) / rect.width;
                var y = (e.clientY - rect.top) / rect.height;
                var rx = (0.5 - y) * 14;
                var ry = (x - 0.5) * 14;
                card.style.setProperty('--mx', (x * 100).toFixed(1) + '%');
                card.style.setProperty('--my', (y * 100).toFixed(1) + '%');
                card.style.transform = 'perspective(900px) rotateX(' + rx.toFixed(2) + 'deg) rotateY(' + ry.toFixed(2) + 'deg) translateY(-6px)';
            });
            card.addEventListener('mouseleave', function () {
                card.style.transform = '';
            });
        });
    })();
    </script>
</asp:Content>