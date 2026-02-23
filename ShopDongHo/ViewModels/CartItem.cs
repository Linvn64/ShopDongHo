namespace ShopDongHo.ViewModels
{
    public class CartItem
    {
       
            public int MaSp { get; set; }

            public string TenSp { get; set; }

            public string Hinh { get; set; }

            public double DonGia { get; set; }

            public int SoLuong { get; set; }

            public double ThanhTien => DonGia * SoLuong;
        
    }
}
