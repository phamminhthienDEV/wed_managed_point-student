using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models.ViewModels;
using CNPMCK.Models;

namespace CNPMCK.Controllers
{
   
        public class PhanHoiSVController : Controller
        {
            QLDRLEntities8 db = new QLDRLEntities8();

            // =========================
            // GET: Hiển thị form
            // =========================
            public ActionResult GuiPhanHoi()
            {
                int sinhVienId = (int)Session["SinhVienId"];

                var hoatDongs = db.DangKyHoatDongs
                    .Where(x => x.SinhVienId == sinhVienId && x.TrangThai == "Đã tham gia"&&            // SV đã điểm danh
            x.HoatDong.TrangThai == "Đủ điều kiện")
                    .Select(x => new SelectListItem
                    {
                        Value = x.HoatDongId.ToString(),
                        Text = x.HoatDong.Ten
                    })
                    .Distinct()
                    .ToList();

                var vm = new PhanHoiHoatDongVM
                {
                    HoatDongs = hoatDongs
                };

                return View(vm); // GuiPhanHoi.cshtml
            }

            // =========================
            // POST: Gửi phản hồi
            // =========================
            [HttpPost]
            [ValidateAntiForgeryToken]
            public ActionResult GuiPhanHoi(PhanHoiHoatDongVM model)
            {
                int sinhVienId = (int)Session["SinhVienId"];

                if (!ModelState.IsValid)
                {
                    model.HoatDongs = db.DangKyHoatDongs
                        .Where(x => x.SinhVienId == sinhVienId)
                        .Select(x => new SelectListItem
                        {
                            Value = x.HoatDongId.ToString(),
                            Text = x.HoatDong.Ten
                        })
                        .Distinct()
                        .ToList();

                    return View(model);
                }

                int phongCTSVId = db.HoatDongs
                    .Where(x => x.HoatDongId == model.HoatDongId)
                    .Select(x => x.PhongCTSVId)
                    .First();

                PhanHoi ph = new PhanHoi
                {
                    SinhVienId = sinhVienId,
                    PhongCTSVId = phongCTSVId,
                    HoatDongId = model.HoatDongId,
                    NoiDung = model.NoiDung,
                    NgayGui = DateTime.Now
                };

                db.PhanHois.Add(ph);
                db.SaveChanges();

                TempData["Success"] = "Phản hồi đã được gửi thành công.";
                return RedirectToAction("GuiPhanHoi");
            }
        }

    }

