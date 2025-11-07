using LTWeb09.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09.Controllers
{
    public class KhachHangController : Controller
    {
        private Model1 db = new Model1();

        // GET: DangNhap
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(string taiKhoan, string matKhau)
        {
            var kh = db.KhachHangs
                .FirstOrDefault(k => k.TaiKhoan == taiKhoan && k.MatKhau == matKhau);

            if (kh != null)
            {
                Session["KhachHang"] = kh;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
                return View();
            }
        }

        // GET: DangKy
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(KhachHang kh)
        {
            if (ModelState.IsValid)
            {
                db.KhachHangs.Add(kh);
                db.SaveChanges();
                return RedirectToAction("DangNhap");
            }
            return View(kh);
        }

        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}