using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CNPMCK.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult RedirectByRole()
        {
            var role = Session["VaiTro"]?.ToString();

            if (role == "SinhVien")
                return RedirectToAction("Index", "SinhVien");

            if (role == "PhongCTSV")
                return RedirectToAction("DashboardCTSV", "PhongCTSVs");

            if (role == "GiamSat")
                return RedirectToAction("Index", "GiamSat");

            if (role == "CoVan")
                return RedirectToAction("Lop", "CoVan");

            return RedirectToAction("Login", "Auth");
        }

    }
}