using LTWeb09.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09.Controllers
{
    public class DeSachController : Controller
    {
        private Model1 db = new Model1();

        // GET: DeSachTheoCD?maCD=1
        public ActionResult TheoCD(int maCD)
        {
            var chuDe = db.ChuDes.Find(maCD);
            if (chuDe == null)
            {
                return HttpNotFound();
            }

            var sachList = db.Saches
                .Where(s => s.MaChuDe == maCD)
                .ToList();

            ViewBag.TenChuDe = chuDe.TenChuDe;
            return View(sachList);
        }
    }
}