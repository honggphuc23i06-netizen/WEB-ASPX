<%@ Page Title="Đăng ký tài khoản" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="DangKy.aspx.cs" Inherits="DangKy" %>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <div class="wrap narrow">
        <asp:Panel runat="server" DefaultButton="btnRegister" CssClass="panel">
            <h2>Đăng ký tài khoản</h2>
            <asp:Label ID="lblMsg" runat="server" CssClass="msg" />
            
            <label>Tên đăng nhập</label>
            <asp:TextBox ID="txtUser" runat="server" MaxLength="50" placeholder="Nhập tên đăng nhập..." />
            
            <label>Họ và tên</label>
            <asp:TextBox ID="txtHoTen" runat="server" MaxLength="100" placeholder="Nhập họ và tên của bạn..." />
            
            <label>Email hoặc Số điện thoại</label>
            <asp:TextBox ID="txtEmail" runat="server" MaxLength="50" placeholder="Nhập email hoặc số điện thoại..." />
            
            <label>Mật khẩu</label>
            <div class="password-container">
                <asp:TextBox ID="txtPass" runat="server" TextMode="Password" MaxLength="50" placeholder="Nhập mật khẩu (tối thiểu 6 ký tự)..." />
                <button type="button" class="eye-btn" onclick="toggleRegPass(this)" title="Hiện/Ẩn mật khẩu">
                    <svg class="eye-closed" xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"></path><line x1="1" y1="1" x2="23" y2="23"></line></svg>
                    <svg class="eye-open" xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="display: none;"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg>
                </button>
            </div>
            
            <label>Nhập lại mật khẩu</label>
            <div class="password-container">
                <asp:TextBox ID="txtConfirmPass" runat="server" TextMode="Password" MaxLength="50" placeholder="Xác nhận lại mật khẩu..." />
                <button type="button" class="eye-btn" onclick="toggleRegPass(this)" title="Hiện/Ẩn mật khẩu">
                    <svg class="eye-closed" xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"></path><line x1="1" y1="1" x2="23" y2="23"></line></svg>
                    <svg class="eye-open" xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="display: none;"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg>
                </button>
            </div>
            
            <asp:Button ID="btnRegister" runat="server" Text="Đăng ký" CssClass="btn full" OnClick="btnRegister_Click" />
            
            <p class="hint" style="text-align: center; margin-top: 16px;">
                Đã có tài khoản? <a href="DangNhap.aspx" style="color: var(--r); font-weight: 700;">Đăng nhập ngay</a>
            </p>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        function toggleRegPass(btn) {
            var box = btn.closest('.password-container');
            var inp = box.querySelector('input[type="password"], input[type="text"]');
            var closed = btn.querySelector('.eye-closed');
            var open = btn.querySelector('.eye-open');
            if (inp.type === 'password') {
                inp.type = 'text';
                closed.style.display = 'none';
                open.style.display = 'block';
            } else {
                inp.type = 'password';
                closed.style.display = 'block';
                open.style.display = 'none';
            }
        }
    </script>
</asp:Content>