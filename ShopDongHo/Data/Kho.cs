using System;
using System.Collections.Generic;

namespace ShopDongHo.Data;

public partial class Kho
{
    public int IdKho { get; set; }

    public int? MaSp { get; set; }

    public int? SoLuongTon { get; set; }

    public virtual SanPham? MaSpNavigation { get; set; }
}
