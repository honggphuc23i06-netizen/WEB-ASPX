<%@ Page Title="Bắp nước" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="BapNuoc.aspx.cs" Inherits="BapNuoc" %>
<asp:Content ContentPlaceHolderID="main" runat="server">
<div class="wrap" style="padding-top: 30px; padding-bottom: 50px;">

    <div style="margin-bottom: 25px;">
        <h2 style="font-size: 28px; font-weight: 900; text-transform: uppercase; margin: 0 0 5px 0;">BẮP NƯỚC</h2>
        <p class="muted" style="margin: 0; font-size: 14px;">Chọn món rồi thêm vào một đơn vé đang chờ thanh toán của bạn — hoá đơn sẽ gộp chung với vé phim đó.</p>
    </div>

    <asp:Label ID="lblMsg" runat="server" CssClass="msg full" style="display: block; margin-bottom: 15px;" />

    <asp:Literal ID="litDS" runat="server" />

    <div class="panel" style="margin-top: 25px; max-width: 520px;">
        <h2>Thêm vào đơn</h2>
        <div><label>Đi chung với đơn / phim nào?</label>
            <asp:DropDownList ID="ddlDon" runat="server" />
        </div>
        <div style="margin-top: 15px;">
            <asp:Button ID="btnThem" runat="server" Text="Thêm vào đơn" CssClass="btn" OnClick="btnThem_Click" />
        </div>
    </div>

</div>
</asp:Content>
