using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models;
using CNPMCK.Models.ViewModels;

namespace CNPMCK.Controllers
{
    public class ThongBaoController : Controller
    {
        // GET: ThongBao
        QLDRLEntities8 db = new QLDRLEntities8();
        [HttpGet]
        public ActionResult GuiThongBao()
        {
            if (Session["VaiTro"]?.ToString() != "PhongCTSV")
                return new HttpStatusCodeResult(403);

            return View();
        }

        // ===============================
        // XỬ LÝ GỬI
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiThongBao(GuiThongBaoVM model)
        {
            if (Session["VaiTro"]?.ToString() != "PhongCTSV")
                return new HttpStatusCodeResult(403);

            int phongCTSVId = (int)Session["PhongCTSVId"];

            // 1️⃣ Tạo thông báo
            var tb = new ThongBao
            {
                TieuDe = model.TieuDe,
                NoiDung = model.NoiDung,
                NgayGui = DateTime.Now,
                PhongCTSVId = phongCTSVId
            };
            db.ThongBaos.Add(tb);
            db.SaveChanges();

            // 2️⃣ Gửi cho SINH VIÊN
            if (model.GuiSinhVien)
            {
                var sinhViens = db.SinhViens.Select(x => x.SinhVienId).ToList();
                foreach (var id in sinhViens)
                {
                    db.ThongBaoNguoiNhans.Add(new ThongBaoNguoiNhan
                    {
                        ThongBaoId = tb.ThongBaoId,
                        VaiTroId = 1,
                        DoiTuongId = id,
                        DaXem = false
                    });
                }
            }

            // 3️⃣ Gửi cho CỐ VẤN
            if (model.GuiCoVan)
            {
                var coVans = db.CoVanHocTaps.Select(x => x.CoVanHocTapId).ToList();
                foreach (var id in coVans)
                {
                    db.ThongBaoNguoiNhans.Add(new ThongBaoNguoiNhan
                    {
                        ThongBaoId = tb.ThongBaoId,
                        VaiTroId = 2,
                        DoiTuongId = id,
                        DaXem = false
                    });
                }
            }

            // 4️⃣ Gửi cho GIÁM SÁT
            if (model.GuiGiamSat)
            {
                var giamSats = db.NguoiGiamSats.Select(x => x.NguoiGiamSatId).ToList();
                foreach (var id in giamSats)
                {
                    db.ThongBaoNguoiNhans.Add(new ThongBaoNguoiNhan
                    {
                        ThongBaoId = tb.ThongBaoId,
                        VaiTroId = 4,
                        DoiTuongId = id,
                        DaXem = false
                    });
                }
            }

            db.SaveChanges();
            TempData["msg"] = "Đã gửi thông báo thành công!";
            return RedirectToAction("GuiThongBao");
        }
    }
}