using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Template;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using ShopDongHo.Data;
using ShopDongHo.ViewModels;

namespace ShopDongHo.Controllers
{
    public class HangHoaController : Controller
    {
        private readonly ShopDongHoDbContext db;

        public HangHoaController(ShopDongHoDbContext context) {

            db = context; 
        }

        public IActionResult Index(int? danhmuc)
        {
            // lay tat ca
            var hangHoas = db.SanPhams.AsQueryable();
            // kiem tra xem loai co khong
            if (danhmuc.HasValue)
            {
                hangHoas = hangHoas.Where(p => p.IdDanhMuc == danhmuc.Value);
            }
            var result = hangHoas.Select(p => new HangHoaVM()
            {
                MaSp = p.MaSp,
                TenSp = p.TenSanPham, 
                DonGia = p.DonGia ?? 0, 
                Hinh = p.ImageUrl ?? " ", 
                TenLoai = p.IdDanhMucNavigation.TenDanhMuc

            });
            return View(result);
        }

        public IActionResult Search(string? query)
        {
            var hangHoas = db.SanPhams.AsQueryable(); 
            if (query != null)
            {
                hangHoas = hangHoas.Where(p => p.TenSanPham.Contains(query)); 
            }
            var result = hangHoas.Select(p => new HangHoaVM()
            {
                MaSp = p.MaSp,
                TenSp = p.TenSanPham,
                DonGia = p.DonGia ?? 0,
                Hinh = p.ImageUrl ?? " ",
                TenLoai = p.IdDanhMucNavigation.TenDanhMuc

            });
            return View(result);
        }


        public IActionResult Detail(int id)
        {
            var data = db.SanPhams
                .Include(p => p.IdDanhMucNavigation)
                .Include(p => p.DanhGia)
                .Include(p => p.Khos)
                .SingleOrDefault(p => p.MaSp == id);

            if (data == null)
            {
                return Redirect("/404");
            }

            var result = new ChiTietHangHoaVM
            {
                MaSp = data.MaSp,

                TenSp = data.TenSanPham ?? "",

                DonGia = data.DonGia ?? 0,

                TenLoai = data.IdDanhMucNavigation?.TenDanhMuc ?? "",

                Hinh = data.ImageUrl ?? "",

                MoTaNgan = data.MoTa ?? "",

                SoSao = 5, // check sau,
                SoLuongTon = data.Khos.FirstOrDefault()?.SoLuongTon ?? 0
            };

            return View(result);
        }
    }
}
