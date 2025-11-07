using LTWeb09.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09.Controllers
{
    public class HomeController : Controller
    {
        private Model1 db = new Model1();
        public ActionResult Index()
        {
            // Truyền dữ liệu cho Layout
            ViewBag.ChuDes = db.ChuDes.ToList();
            ViewBag.NhaXuatBans = db.NhaXuatBans.ToList();
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        // Tạo Partial Action để tái sử dụng nếu cần
        public ActionResult MenuLeft()
        {
            ViewBag.ChuDes = db.ChuDes.ToList();
            ViewBag.NhaXuatBans = db.NhaXuatBans.ToList();
            return PartialView();
        }
    }
}