using System;
using System.Collections.Generic;

namespace ShopDongHo.Data;

public partial class ThanhToan
{
    public int IdThanhToan { get; set; }

    public int? MaDonHang { get; set; }

    public string? PhuongThuc { get; set; }

    public string? TrangThai { get; set; }

    public DateTime? ThoiGianThanhToan { get; set; }

    public virtual DonHang? MaDonHangNavigation { get; set; }
}
