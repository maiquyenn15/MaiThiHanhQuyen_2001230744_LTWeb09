using LTWeb09.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09.Controllers
{
    public class TimKiemController : Controller
    {
        private Model1 db = new Model1();

        [HttpGet]
        public ActionResult Index(string tuKhoa = "", int? maChuDe = null, string gia = "")
        {
            var sach = db.Saches.AsQueryable();

            // 1. Tìm theo từ khóa
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                sach = sach.Where(s => s.TenSach.Contains(tuKhoa));
                ViewBag.TuKhoa = tuKhoa;
            }

            // 2. Lọc theo chủ đề
            if (maChuDe.HasValue)
            {
                sach = sach.Where(s => s.MaChuDe == maChuDe);
                ViewBag.MaChuDe = maChuDe;
            }

            // 3. Lọc theo giá
            if (!string.IsNullOrEmpty(gia))
            {
                switch (gia)
                {
                    case "1": sach = sach.Where(s => s.GiaBan <= 100000); break;
                    case "2": sach = sach.Where(s => s.GiaBan > 100000 && s.GiaBan <= 200000); break;
                    case "3": sach = sach.Where(s => s.GiaBan > 200000 && s.GiaBan <= 400000); break;
                    case "4": sach = sach.Where(s => s.GiaBan > 400000); break;
                }
                ViewBag.Gia = gia;
            }

            ViewBag.ChuDes = db.ChuDes.ToList();
            return View(sach.ToList());
        }
    }
}