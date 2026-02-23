using System;
using System.Collections.Generic;

namespace ShopDongHo.Data;

public partial class TaiKhoan
{
    public int MaTaiKhoan { get; set; }

    public int MaNguoiDung { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public string? VaiTro { get; set; }

    public virtual NguoiDung MaNguoiDungNavigation { get; set; } = null!;
}
