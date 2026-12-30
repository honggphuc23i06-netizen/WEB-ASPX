using System;
using System.ComponentModel;
using System.Data.Linq;
using System.Data.Linq.Mapping;

public partial class CINEMADataContext
{
    public Table<MaGiamGia> MaGiamGias
    {
        get { return this.GetTable<MaGiamGia>(); }
    }

    public Table<DanhGiaPhim> DanhGiaPhims
    {
        get { return this.GetTable<DanhGiaPhim>(); }
    }

    public Table<NhatKyAdmin> NhatKyAdmins
    {
        get { return this.GetTable<NhatKyAdmin>(); }
    }

    public Table<PhanQuyenMenu> PhanQuyenMenus
    {
        get { return this.GetTable<PhanQuyenMenu>(); }
    }
}

public partial class Acount
{
    private DateTime? _NgaySinh;
    private string _GioiTinh;
    private string _DiaChi;
    private int? _DiemTichLuy;
    private string _HangThanhVien;
    private bool? _NotifyVeEmail;
    private bool? _NotifyKhuyenMai;
    private bool? _NotifySinhNhat;

    [Column(Storage = "_NgaySinh", DbType = "Date")]
    public DateTime? NgaySinh
    {
        get { return this._NgaySinh; }
        set
        {
            if (this._NgaySinh != value)
            {
                this.SendPropertyChanging();
                this._NgaySinh = value;
                this.SendPropertyChanged("NgaySinh");
            }
        }
    }

    [Column(Storage = "_GioiTinh", DbType = "NVarChar(10)")]
    public string GioiTinh
    {
        get { return this._GioiTinh; }
        set
        {
            if (this._GioiTinh != value)
            {
                this.SendPropertyChanging();
                this._GioiTinh = value;
                this.SendPropertyChanged("GioiTinh");
            }
        }
    }

    [Column(Storage = "_DiaChi", DbType = "NVarChar(255)")]
    public string DiaChi
    {
        get { return this._DiaChi; }
        set
        {
            if (this._DiaChi != value)
            {
                this.SendPropertyChanging();
                this._DiaChi = value;
                this.SendPropertyChanged("DiaChi");
            }
        }
    }

    [Column(Storage = "_DiemTichLuy", DbType = "Int")]
    public int? DiemTichLuy
    {
        get { return this._DiemTichLuy; }
        set
        {
            if (this._DiemTichLuy != value)
            {
                this.SendPropertyChanging();
                this._DiemTichLuy = value;
                this.SendPropertyChanged("DiemTichLuy");
            }
        }
    }

    [Column(Storage = "_HangThanhVien", DbType = "NVarChar(50)")]
    public string HangThanhVien
    {
        get { return this._HangThanhVien; }
        set
        {
            if (this._HangThanhVien != value)
            {
                this.SendPropertyChanging();
                this._HangThanhVien = value;
                this.SendPropertyChanged("HangThanhVien");
            }
        }
    }

    [Column(Storage = "_NotifyVeEmail", DbType = "Bit")]
    public bool? NotifyVeEmail
    {
        get { return this._NotifyVeEmail; }
        set
        {
            if (this._NotifyVeEmail != value)
            {
                this.SendPropertyChanging();
                this._NotifyVeEmail = value;
                this.SendPropertyChanged("NotifyVeEmail");
            }
        }
    }

    [Column(Storage = "_NotifyKhuyenMai", DbType = "Bit")]
    public bool? NotifyKhuyenMai
    {
        get { return this._NotifyKhuyenMai; }
        set
        {
            if (this._NotifyKhuyenMai != value)
            {
                this.SendPropertyChanging();
                this._NotifyKhuyenMai = value;
                this.SendPropertyChanged("NotifyKhuyenMai");
            }
        }
    }

    [Column(Storage = "_NotifySinhNhat", DbType = "Bit")]
    public bool? NotifySinhNhat
    {
        get { return this._NotifySinhNhat; }
        set
        {
            if (this._NotifySinhNhat != value)
            {
                this.SendPropertyChanging();
                this._NotifySinhNhat = value;
                this.SendPropertyChanged("NotifySinhNhat");
            }
        }
    }
}

public partial class DonDatVe
{
    private string _MaCode;
    private int _TienGiam;
    private bool _DaCheckIn;
    private DateTime? _ThoiGianCheckIn;

    [Column(Storage = "_MaCode", DbType = "VarChar(30)")]
    public string MaCode
    {
        get { return this._MaCode; }
        set
        {
            if (this._MaCode != value)
            {
                this.SendPropertyChanging();
                this._MaCode = value;
                this.SendPropertyChanged("MaCode");
            }
        }
    }

    [Column(Storage = "_TienGiam", DbType = "Int NOT NULL")]
    public int TienGiam
    {
        get { return this._TienGiam; }
        set
        {
            if (this._TienGiam != value)
            {
                this.SendPropertyChanging();
                this._TienGiam = value;
                this.SendPropertyChanged("TienGiam");
            }
        }
    }

    [Column(Storage = "_DaCheckIn", DbType = "Bit NOT NULL")]
    public bool DaCheckIn
    {
        get { return this._DaCheckIn; }
        set
        {
            if (this._DaCheckIn != value)
            {
                this.SendPropertyChanging();
                this._DaCheckIn = value;
                this.SendPropertyChanged("DaCheckIn");
            }
        }
    }

    [Column(Storage = "_ThoiGianCheckIn", DbType = "DateTime")]
    public DateTime? ThoiGianCheckIn
    {
        get { return this._ThoiGianCheckIn; }
        set
        {
            if (this._ThoiGianCheckIn != value)
            {
                this.SendPropertyChanging();
                this._ThoiGianCheckIn = value;
                this.SendPropertyChanged("ThoiGianCheckIn");
            }
        }
    }
}

[Table(Name = "dbo.MaGiamGia")]
public partial class MaGiamGia : INotifyPropertyChanging, INotifyPropertyChanged
{
    private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(string.Empty);

    private string _MaCode;
    private string _MoTa;
    private string _LoaiGiam;
    private int _GiaTri;
    private int _DonToiThieu;
    private int _SoLuotToiDa;
    private int _DaDung;
    private DateTime _HanSuDung;
    private bool _HoatDong;

    [Column(Storage = "_MaCode", DbType = "VarChar(30) NOT NULL", CanBeNull = false, IsPrimaryKey = true)]
    public string MaCode
    {
        get { return this._MaCode; }
        set { if (this._MaCode != value) { this.SendPropertyChanging(); this._MaCode = value; this.SendPropertyChanged("MaCode"); } }
    }

    [Column(Storage = "_MoTa", DbType = "NVarChar(200) NOT NULL", CanBeNull = false)]
    public string MoTa
    {
        get { return this._MoTa; }
        set { if (this._MoTa != value) { this.SendPropertyChanging(); this._MoTa = value; this.SendPropertyChanged("MoTa"); } }
    }

    [Column(Storage = "_LoaiGiam", DbType = "VarChar(15) NOT NULL", CanBeNull = false)]
    public string LoaiGiam
    {
        get { return this._LoaiGiam; }
        set { if (this._LoaiGiam != value) { this.SendPropertyChanging(); this._LoaiGiam = value; this.SendPropertyChanged("LoaiGiam"); } }
    }

    [Column(Storage = "_GiaTri", DbType = "Int NOT NULL")]
    public int GiaTri
    {
        get { return this._GiaTri; }
        set { if (this._GiaTri != value) { this.SendPropertyChanging(); this._GiaTri = value; this.SendPropertyChanged("GiaTri"); } }
    }

    [Column(Storage = "_DonToiThieu", DbType = "Int NOT NULL")]
    public int DonToiThieu
    {
        get { return this._DonToiThieu; }
        set { if (this._DonToiThieu != value) { this.SendPropertyChanging(); this._DonToiThieu = value; this.SendPropertyChanged("DonToiThieu"); } }
    }

    [Column(Storage = "_SoLuotToiDa", DbType = "Int NOT NULL")]
    public int SoLuotToiDa
    {
        get { return this._SoLuotToiDa; }
        set { if (this._SoLuotToiDa != value) { this.SendPropertyChanging(); this._SoLuotToiDa = value; this.SendPropertyChanged("SoLuotToiDa"); } }
    }

    [Column(Storage = "_DaDung", DbType = "Int NOT NULL")]
    public int DaDung
    {
        get { return this._DaDung; }
        set { if (this._DaDung != value) { this.SendPropertyChanging(); this._DaDung = value; this.SendPropertyChanged("DaDung"); } }
    }

    [Column(Storage = "_HanSuDung", DbType = "DateTime NOT NULL")]
    public DateTime HanSuDung
    {
        get { return this._HanSuDung; }
        set { if (this._HanSuDung != value) { this.SendPropertyChanging(); this._HanSuDung = value; this.SendPropertyChanged("HanSuDung"); } }
    }

    [Column(Storage = "_HoatDong", DbType = "Bit NOT NULL")]
    public bool HoatDong
    {
        get { return this._HoatDong; }
        set { if (this._HoatDong != value) { this.SendPropertyChanging(); this._HoatDong = value; this.SendPropertyChanged("HoatDong"); } }
    }

    public event PropertyChangingEventHandler PropertyChanging;
    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void SendPropertyChanging()
    {
        if (this.PropertyChanging != null) this.PropertyChanging(this, emptyChangingEventArgs);
    }

    protected virtual void SendPropertyChanged(string propertyName)
    {
        if (this.PropertyChanged != null) this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
    }
}

[Table(Name = "dbo.DanhGiaPhim")]
public partial class DanhGiaPhim : INotifyPropertyChanging, INotifyPropertyChanged
{
    private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(string.Empty);

    private int _MaDG;
    private long _ID_P;
    private string _Username;
    private byte _SoSao;
    private string _NoiDung;
    private DateTime _NgayTao;

    [Column(Storage = "_MaDG", AutoSync = AutoSync.OnInsert, DbType = "Int NOT NULL IDENTITY", IsPrimaryKey = true, IsDbGenerated = true)]
    public int MaDG
    {
        get { return this._MaDG; }
        set { if (this._MaDG != value) { this.SendPropertyChanging(); this._MaDG = value; this.SendPropertyChanged("MaDG"); } }
    }

    [Column(Storage = "_ID_P", DbType = "BigInt NOT NULL")]
    public long ID_P
    {
        get { return this._ID_P; }
        set { if (this._ID_P != value) { this.SendPropertyChanging(); this._ID_P = value; this.SendPropertyChanged("ID_P"); } }
    }

    [Column(Storage = "_Username", DbType = "VarChar(50) NOT NULL", CanBeNull = false)]
    public string Username
    {
        get { return this._Username; }
        set { if (this._Username != value) { this.SendPropertyChanging(); this._Username = value; this.SendPropertyChanged("Username"); } }
    }

    [Column(Storage = "_SoSao", DbType = "TinyInt NOT NULL")]
    public byte SoSao
    {
        get { return this._SoSao; }
        set { if (this._SoSao != value) { this.SendPropertyChanging(); this._SoSao = value; this.SendPropertyChanged("SoSao"); } }
    }

    [Column(Storage = "_NoiDung", DbType = "NVarChar(500)")]
    public string NoiDung
    {
        get { return this._NoiDung; }
        set { if (this._NoiDung != value) { this.SendPropertyChanging(); this._NoiDung = value; this.SendPropertyChanged("NoiDung"); } }
    }

    [Column(Storage = "_NgayTao", DbType = "DateTime NOT NULL")]
    public DateTime NgayTao
    {
        get { return this._NgayTao; }
        set { if (this._NgayTao != value) { this.SendPropertyChanging(); this._NgayTao = value; this.SendPropertyChanged("NgayTao"); } }
    }

    public event PropertyChangingEventHandler PropertyChanging;
    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void SendPropertyChanging()
    {
        if (this.PropertyChanging != null) this.PropertyChanging(this, emptyChangingEventArgs);
    }

    protected virtual void SendPropertyChanged(string propertyName)
    {
        if (this.PropertyChanged != null) this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
    }
}

[Table(Name = "dbo.NhatKyAdmin")]
public partial class NhatKyAdmin : INotifyPropertyChanging, INotifyPropertyChanged
{
    private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(string.Empty);

    private int _MaLog;
    private string _Username;
    private string _HanhDong;
    private string _ChiTiet;
    private DateTime _ThoiGian;

    [Column(Storage = "_MaLog", AutoSync = AutoSync.OnInsert, DbType = "Int NOT NULL IDENTITY", IsPrimaryKey = true, IsDbGenerated = true)]
    public int MaLog
    {
        get { return this._MaLog; }
        set { if (this._MaLog != value) { this.SendPropertyChanging(); this._MaLog = value; this.SendPropertyChanged("MaLog"); } }
    }

    [Column(Storage = "_Username", DbType = "VarChar(50) NOT NULL", CanBeNull = false)]
    public string Username
    {
        get { return this._Username; }
        set { if (this._Username != value) { this.SendPropertyChanging(); this._Username = value; this.SendPropertyChanged("Username"); } }
    }

    [Column(Storage = "_HanhDong", DbType = "NVarChar(100) NOT NULL", CanBeNull = false)]
    public string HanhDong
    {
        get { return this._HanhDong; }
        set { if (this._HanhDong != value) { this.SendPropertyChanging(); this._HanhDong = value; this.SendPropertyChanged("HanhDong"); } }
    }

    [Column(Storage = "_ChiTiet", DbType = "NVarChar(500)")]
    public string ChiTiet
    {
        get { return this._ChiTiet; }
        set { if (this._ChiTiet != value) { this.SendPropertyChanging(); this._ChiTiet = value; this.SendPropertyChanged("ChiTiet"); } }
    }

    [Column(Storage = "_ThoiGian", DbType = "DateTime NOT NULL")]
    public DateTime ThoiGian
    {
        get { return this._ThoiGian; }
        set { if (this._ThoiGian != value) { this.SendPropertyChanging(); this._ThoiGian = value; this.SendPropertyChanged("ThoiGian"); } }
    }

    public event PropertyChangingEventHandler PropertyChanging;
    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void SendPropertyChanging()
    {
        if (this.PropertyChanging != null) this.PropertyChanging(this, emptyChangingEventArgs);
    }

    protected virtual void SendPropertyChanged(string propertyName)
    {
        if (this.PropertyChanged != null) this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
    }
}

[Table(Name = "dbo.PhanQuyenMenu")]
public partial class PhanQuyenMenu : INotifyPropertyChanging, INotifyPropertyChanged
{
    private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(string.Empty);

    private string _Username;
    private long _ID_MN;
    private bool _ChoPhep;
    private DateTime _NgayCapNhat;

    [Column(Storage = "_Username", DbType = "VarChar(50) NOT NULL", CanBeNull = false, IsPrimaryKey = true)]
    public string Username
    {
        get { return this._Username; }
        set { if (this._Username != value) { this.SendPropertyChanging(); this._Username = value; this.SendPropertyChanged("Username"); } }
    }

    [Column(Storage = "_ID_MN", DbType = "BigInt NOT NULL", IsPrimaryKey = true)]
    public long ID_MN
    {
        get { return this._ID_MN; }
        set { if (this._ID_MN != value) { this.SendPropertyChanging(); this._ID_MN = value; this.SendPropertyChanged("ID_MN"); } }
    }

    [Column(Storage = "_ChoPhep", DbType = "Bit NOT NULL")]
    public bool ChoPhep
    {
        get { return this._ChoPhep; }
        set { if (this._ChoPhep != value) { this.SendPropertyChanging(); this._ChoPhep = value; this.SendPropertyChanged("ChoPhep"); } }
    }

    [Column(Storage = "_NgayCapNhat", DbType = "DateTime NOT NULL")]
    public DateTime NgayCapNhat
    {
        get { return this._NgayCapNhat; }
        set { if (this._NgayCapNhat != value) { this.SendPropertyChanging(); this._NgayCapNhat = value; this.SendPropertyChanged("NgayCapNhat"); } }
    }

    public event PropertyChangingEventHandler PropertyChanging;
    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void SendPropertyChanging()
    {
        if (this.PropertyChanging != null) this.PropertyChanging(this, emptyChangingEventArgs);
    }

    protected virtual void SendPropertyChanged(string propertyName)
    {
        if (this.PropertyChanged != null) this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
    }
}
