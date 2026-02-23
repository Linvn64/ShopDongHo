using Microsoft.AspNetCore.Mvc;
using ShopDongHo.Data;
using ShopDongHo.ViewModels;

namespace ShopDongHo.ViewComponents
{
    public class MenuLoaiViewComponent : ViewComponent
    {
        private ShopDongHoDbContext db;

        public MenuLoaiViewComponent(ShopDongHoDbContext context) => db = context; 
     
        
        public IViewComponentResult Invoke()
        {
            var list = 
                db.DanhMucSanPhams.Select( dm => new MenuLoaiVM
                {
                    IdDanhMuc = dm.IdDanhMuc,
                    TenDanhMuc = dm.TenDanhMuc, 
                    SoLuong = dm.SanPhams.Count
                }).OrderBy(p => p.TenDanhMuc);

            return View(list); 
        }
    }

   
}
