using LTWeb09.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09.Controllers
{
    public class SachTheoNXBController : Controller
    {
        private Model1 db = new Model1();

        // GET: SachTheoNXB?MaNXB=1
        public ActionResult Index(int MaNXB)
        {
            var nxb = db.NhaXuatBans.Find(MaNXB);
            if (nxb == null)
            {
                return HttpNotFound();
            }

            var sachList = db.Saches
                .Where(s => s.MaNXB == MaNXB)
                .ToList();

            ViewBag.TenNXB = nxb.TenNXB;
            return View(sachList);
        }
    }
}