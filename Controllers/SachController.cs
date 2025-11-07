using LTWeb09.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09.Controllers
{
    public class SachController : Controller
    {
        private Model1 db = new Model1();

        // GET: Sach
        public ActionResult Index()
        {
            var sachList = db.Saches.ToList();
            return View(sachList);
        }

        // Xem chi tiết sách
        public ActionResult ChiTiet(int id)
        {
            var sach = db.Saches
                .Include("ChuDe")
                .Include("NhaXuatBan")
                .Include("ThamGias.TacGia")
                .FirstOrDefault(s => s.MaSach == id);

            if (sach == null)
            {
                return HttpNotFound();
            }

            // Lấy sách cùng chủ đề (khác sách hiện tại)
            ViewBag.SachCungChuDe = db.Saches
                .Where(s => s.MaChuDe == sach.MaChuDe && s.MaSach != sach.MaSach)
                .Take(4)
                .ToList();

            // Lấy sách cùng nhà xuất bản
            ViewBag.SachCungNXB = db.Saches
                .Where(s => s.MaNXB == sach.MaNXB && s.MaSach != sach.MaSach)
                .Take(4)
                .ToList();

            return View(sach);
        }
    }
}