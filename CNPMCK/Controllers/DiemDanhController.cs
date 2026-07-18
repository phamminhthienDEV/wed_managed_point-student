using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models.ViewModels;
using CNPMCK.Models;

namespace CNPMCK.Controllers
{
    public class DiemDanhController : Controller
    {
        private readonly QLDRLEntities8 db = new QLDRLEntities8();

        // ================================
        // 1. CHỌN HOẠT ĐỘNG THEO PHÂN CÔNG
        // ================================
        public ActionResult ChonHoatDong()
        {
            if (Session["NguoiGiamSatId"] == null)
                return RedirectToAction("Login", "Auth");

            int giamSatId = (int)Session["NguoiGiamSatId"];

            var dsHoatDong = db.GiamSatHoatDongs
                .Where(gs => gs.NguoiGiamSatId == giamSatId)
                .Where(gs => gs.HoatDong.TrangThai == "Đủ điều kiện")
                .Select(gs => new
                {
                    gs.HoatDong.HoatDongId,
                    gs.HoatDong.Ten
                })
                .ToList();

            ViewBag.HoatDongId = new SelectList(dsHoatDong, "HoatDongId", "Ten");
            return View();
 
        }

        // ================================
        // 2. LOAD DANH SÁCH SINH VIÊN
        // ================================
        public ActionResult Index(int hoatDongId)
        {
            if (Session["NguoiGiamSatId"] == null)
                return RedirectToAction("Login", "Auth");

            int giamSatId = (int)Session["NguoiGiamSatId"];

            // 🔒 Chặn truy cập trái phép
            bool duocPhanCong = db.GiamSatHoatDongs
                .Any(gs => gs.NguoiGiamSatId == giamSatId && gs.HoatDongId == hoatDongId);

            if (!duocPhanCong)
                return new HttpStatusCodeResult(403);

            var hoatDong = db.HoatDongs.Find(hoatDongId);
            if (hoatDong == null)
                return HttpNotFound();

            var dsSV = db.DangKyHoatDongs
                .Where(dk => dk.HoatDongId == hoatDongId && dk.TrangThai == "Đã đăng ký")
                .Select(dk => new SinhVienDiemDanhVM
                {
                    DangKyId = dk.DangKyId,
                    MSSV = dk.SinhVien.MSSV,
                    HoTen = dk.SinhVien.HoTen,
                    Lop = dk.SinhVien.Lop.Ten,
                    AnhDaiDien = dk.SinhVien.Anh,
                    DaDiemDanh = false
                })
                .ToList();

            var vm = new DiemDanhHoatDongVM
            {
                HoatDongId = hoatDongId,
                TenHoatDong = hoatDong.Ten,
                DanhSachSinhVien = dsSV
            };

            return View(vm);
        }

        // ================================
        // 3. LƯU ĐIỂM DANH
        // ================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LuuDiemDanh(DiemDanhHoatDongVM model)
        {
            if (Session["NguoiGiamSatId"] == null)
                return RedirectToAction("Login", "Auth");

            foreach (var sv in model.DanhSachSinhVien)
            {
                if (sv.DaDiemDanh)
                {
                    var dk = db.DangKyHoatDongs.Find(sv.DangKyId);
                    if (dk != null)
                    {
                        dk.TrangThai = "Đã tham gia";
                    }
                }
            }

            db.SaveChanges();
            TempData["ThongBao"] = "✅ Điểm danh thành công";

            return RedirectToAction("Index", new { hoatDongId = model.HoatDongId });
        }
    }
}