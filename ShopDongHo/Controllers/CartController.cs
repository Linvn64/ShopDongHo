using Microsoft.AspNetCore.Mvc;
using ShopDongHo.Data;
using ShopDongHo.Helpers;
using ShopDongHo.ViewModels;
using System.Reflection.Metadata;

namespace ShopDongHo.Controllers
{
    public class CartController : Controller
    {
        private readonly ShopDongHoDbContext db;

        public CartController(ShopDongHoDbContext context)
        {
            db = context;
        }
        const string CartSessionKey = "CartSession";
        public List<CartItem> Cart => HttpContext.Session.Get<List<CartItem>>(CartSessionKey) ?? new List<CartItem>(0);
        public IActionResult Index()
        {
            return View(Cart);
        }

        public IActionResult AddToCart(int id, int quantity = 1)
        {
            var gioHang = Cart; 
            var item = gioHang.SingleOrDefault(p=>p.MaSp == id);
            if(item == null)
            {
                var hangHoas = db.SanPhams.SingleOrDefault(p=>p.MaSp == id);
                if(hangHoas == null)
                {
                   
                   return Redirect("/404");
                }
                item = new CartItem
                { 
                    MaSp = hangHoas.MaSp,
                    Hinh = hangHoas.ImageUrl,
                    TenSp = hangHoas.TenSanPham,
                    DonGia = (double)hangHoas.DonGia ,
                    SoLuong = quantity
                };
                gioHang.Add(item);
            }
            else
            {
                item.SoLuong += quantity;
            }

            HttpContext.Session.Set(CartSessionKey, gioHang);
            return RedirectToAction("index");
        }

        public IActionResult RemoveCart(int id)
        {
            var gioHang = Cart;
            var item = gioHang.SingleOrDefault(p => p.MaSp == id);
            if (item != null)
            {
                gioHang.Remove(item);
                HttpContext.Session.Set(CartSessionKey, gioHang);
            }
            return RedirectToAction("Index"); 
        }
    }
}
