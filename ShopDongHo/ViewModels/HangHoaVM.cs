namespace ShopDongHo.ViewModels
{
    public class HangHoaVM
    {
        public int MaSp { get; set; }
        public string TenSp { get; set; }
        public decimal DonGia { get; set; }
        public string TenLoai { get; set; }
        public string Hinh { get; set; }
        public string MoTaNgan { get; set; }

    }

    public class ChiTietHangHoaVM
    {
        public int MaSp { get; set; }
        public string TenSp { get; set; }
        public decimal DonGia { get; set; }
        public string TenLoai { get; set; }
        public string Hinh { get; set; }
        public string MoTaNgan { get; set; }
        public string ChiTiet { get; set; }
        public int SoSao { get; set; }
        public int SoLuongTon { get; set; }
    }

}
