using System;
using System.Collections.Generic;

namespace ShopDongHo.Data;

public partial class SanPham
{
    public int MaSp { get; set; }

    public string? TenSanPham { get; set; }

    public decimal? DonGia { get; set; }

    public int? IdDanhMuc { get; set; }

    public double? DuongKinhMat { get; set; }

    public string? ChatLieuDay { get; set; }

    public DateTime? NgayTao { get; set; }
    public string? ImageUrl { get; set; }

    public string? MoTa { get; set; }
    //extenstion did not add before by scaffold


    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();

    public virtual ICollection<DanhGia> DanhGia { get; set; } = new List<DanhGia>();

    public virtual DanhMucSanPham? IdDanhMucNavigation { get; set; }

    public virtual ICollection<Kho> Khos { get; set; } = new List<Kho>();
}
