using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models;
using CNPMCK.Models.ViewModels;

namespace CNPMCK.Controllers
{
    public class DangKiHoatDongController : Controller
    {
        private readonly QLDRLEntities8 db = new QLDRLEntities8();

        // ===============================
        // DANH SÁCH HOẠT ĐỘNG
        // ===============================
        public ActionResult Index()
        {
            int sinhVienId = (int)Session["SinhVienId"];

            var model = db.HoatDongs
                .Where(h => h.TrangThai == "Mở đăng ký"&& h.HanDangKy>=DateTime.Now)
                .Select(h => new HoatDongSinhVienVM
                {
                    HoatDongId = h.HoatDongId,
                    Ten = h.Ten,
                    NgayBatDau = h.NgayBatDau,
                    NgayKetThuc = h.NgayKetThuc,
                    DiemToiDa = h.DiemToiDa,

                    DaDangKy = db.DangKyHoatDongs.Any(d =>
                        d.HoatDongId == h.HoatDongId &&
                        d.SinhVienId == sinhVienId &&
                        d.TrangThai != "Hủy"),

                    ConHanDangKy = h.HanDangKy >= DateTime.Now,

                    ConCho = db.DangKyHoatDongs.Count(d =>
                        d.HoatDongId == h.HoatDongId &&
                        d.TrangThai != "Hủy") < h.SoLuongToiDa
                })
                .ToList();

            return View(model); // IEnumerable
        }

        // ===============================
        // CHI TIẾT
        // ===============================
        public ActionResult Details(int id)
        {
            int sinhVienId = (int)Session["SinhVienId"];

            var model = db.HoatDongs
                .Where(h => h.HoatDongId == id)
                .Select(h => new HoatDongSinhVienVM
                {
                    HoatDongId = h.HoatDongId,
                    Ten = h.Ten,
                    NoiDung = h.NoiDung,
                    NgayBatDau = h.NgayBatDau,
                    NgayKetThuc = h.NgayKetThuc,
                    DiemToiDa = h.DiemToiDa,
                    DiaDiem = h.DiaDiem.TenDiaDiem,

                    DaDangKy = db.DangKyHoatDongs.Any(d =>
                        d.HoatDongId == id &&
                        d.SinhVienId == sinhVienId &&
                        d.TrangThai != "Hủy"),

                    ConHanDangKy = h.HanDangKy >= DateTime.Now,

                    ConCho = db.DangKyHoatDongs.Count(d =>
                        d.HoatDongId == id &&
                        d.TrangThai != "Hủy") < h.SoLuongToiDa
                })
                .FirstOrDefault();

            if (model == null)
                return HttpNotFound();

            return View(model); // Object đơn
        }

        // ===============================
        // ĐĂNG KÝ
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(int hoatDongId)
        {
            int sinhVienId = (int)Session["SinhVienId"];

            var hoatDong = db.HoatDongs.Find(hoatDongId);
            if (hoatDong == null)
                return HttpNotFound();

            var dangKy = db.DangKyHoatDongs
                .FirstOrDefault(d => d.HoatDongId == hoatDongId
                                  && d.SinhVienId == sinhVienId);

            if (dangKy == null)
            {
                db.DangKyHoatDongs.Add(new DangKyHoatDong
                {
                    HoatDongId = hoatDongId,
                    SinhVienId = sinhVienId,
                    TrangThai = "Đã đăng ký",
                    NgayDangKy = DateTime.Now
                });
            }
            else if (dangKy.TrangThai == "Hủy")
            {
                dangKy.TrangThai = "Đã đăng ký";
                dangKy.NgayDangKy = DateTime.Now;
            }

            // ✅ LƯU TRƯỚC
            db.SaveChanges();

            // ✅ ĐẾM LẠI SAU KHI ĐÃ LƯU
            int soLuongHienTai = db.DangKyHoatDongs.Count(d =>
                d.HoatDongId == hoatDongId &&
                d.TrangThai != "Hủy");

            // ✅ CẬP NHẬT TRẠNG THÁI
            if (soLuongHienTai >= hoatDong.SoLuongToiDa)
            {
                hoatDong.TrangThai = "Đủ điều kiện";
                db.SaveChanges();
            }

            return RedirectToAction("Details", new { id = hoatDongId });
        }


        // ===============================
        // HỦY ĐĂNG KÝ
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HuyDangKy(int hoatDongId)
        {
            if (Session["SinhVienId"] == null)
                return RedirectToAction("Login", "Auth");

            int sinhVienId = (int)Session["SinhVienId"];

            var dk = db.DangKyHoatDongs
                .FirstOrDefault(d =>
                    d.HoatDongId == hoatDongId &&
                    d.SinhVienId == sinhVienId &&
                    d.TrangThai != "Hủy");

            if (dk == null)
                return RedirectToAction("Details", new { id = hoatDongId });

            var hoatDong = db.HoatDongs.Find(hoatDongId);
            if (hoatDong == null)
                return HttpNotFound();

            // ❌ KHÔNG CHO HỦY NẾU ĐÃ ĐỦ ĐIỀU KIỆN
            if (hoatDong.TrangThai == "Đủ điều kiện")
            {
                TempData["Error"] = "Hoạt động đã đủ điều kiện, không thể hủy đăng ký.";
                return RedirectToAction("Details", new { id = hoatDongId });
            }

            // ❌ KHÔNG CHO HỦY NẾU QUÁ HẠN ĐĂNG KÝ
            if (DateTime.Now > hoatDong.HanDangKy)
            {
                TempData["Error"] = "Đã quá hạn đăng ký, không thể hủy.";
                return RedirectToAction("Details", new { id = hoatDongId });
            }

            // ✅ ĐƯỢC HỦY
            dk.TrangThai = "Hủy";
            db.SaveChanges();

            TempData["Success"] = "Đã hủy đăng ký hoạt động thành công.";
            return RedirectToAction("Details", new { id = hoatDongId });
        }
    }
}