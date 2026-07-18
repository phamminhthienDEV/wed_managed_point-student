using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models;
using CNPMCK.Models.ViewModels;

namespace CNPMCK.Controllers
{
    public class DanhGiaKetQuaController : Controller
    {
        private readonly QLDRLEntities8 db = new QLDRLEntities8();

        // ===============================
        // 1️⃣ DANH SÁCH HOẠT ĐỘNG ĐƯỢC PHÂN CÔNG
        // ===============================
        public ActionResult HoatDongDuocPhanCong()
        {
            int gsId = (int)Session["NguoiGiamSatId"];

            var ds = db.GiamSatHoatDongs
                .Where(x => x.NguoiGiamSatId == gsId)
                .Select(x => new HoatDongDuocPhanCongVM
                {
                    HoatDongId = x.HoatDongId,
                    TenHoatDong = x.HoatDong.Ten,
                    NgayBatDau = x.HoatDong.NgayBatDau,
                    NgayKetThuc = x.HoatDong.NgayKetThuc,
                    TrangThai = x.HoatDong.TrangThai,

                    TongSinhVien = db.DangKyHoatDongs.Count(d =>
                        d.HoatDongId == x.HoatDongId &&
                        d.TrangThai == "Đã tham gia"),

                    SoDaCham = db.KetQuaGiamSats.Count(k =>
                        k.HoatDongId == x.HoatDongId &&
                        k.NguoiGiamSatId == gsId)
                })
                .ToList();

            return View(ds);
        }

        // ===============================
        // 2️⃣ DANH SÁCH SINH VIÊN ĐỂ ĐÁNH GIÁ
        // ===============================
      
            public ActionResult DanhSachSinhVien(int hoatDongId)
        {
            int gsId = (int)Session["NguoiGiamSatId"];

            var hoatDong = db.HoatDongs
                .Where(h => h.HoatDongId == hoatDongId)
                .Select(h => new
                {
                    h.Ten,
                    h.DiemToiDa
                })
                .FirstOrDefault();

            if (hoatDong == null)
                return RedirectToAction("HoatDongDuocPhanCong");

            var model = new DanhSachDanhGiaVM
            {
                HoatDongId = hoatDongId,
                TenHoatDong = hoatDong.Ten,
                DiemToiDa = hoatDong.DiemToiDa ?? 0,   // ⭐ FIX lỗi decimal?

                DanhSachSinhVien = db.DangKyHoatDongs
                    .Where(x => x.HoatDongId == hoatDongId &&
                                x.TrangThai == "Đã tham gia")
                    .Select(x => new DanhGiaSinhVienVM
                    {
                        SinhVienId = x.SinhVienId,
                        MSSV = x.SinhVien.MSSV,
                        HoTen = x.SinhVien.HoTen,

                        DiemDat = db.KetQuaGiamSats
                            .Where(k => k.SinhVienId == x.SinhVienId &&
                                        k.HoatDongId == hoatDongId &&
                                        k.NguoiGiamSatId == gsId)
                            .Select(k => k.DiemDat)
                            .FirstOrDefault(),

                        NhanXet = db.KetQuaGiamSats
                            .Where(k => k.SinhVienId == x.SinhVienId &&
                                        k.HoatDongId == hoatDongId &&
                                        k.NguoiGiamSatId == gsId)
                            .Select(k => k.NhanXet)
                            .FirstOrDefault(),
                            TrangThai = db.KetQuaGiamSats
            .Where(k => k.SinhVienId == x.SinhVienId &&
                        k.HoatDongId == hoatDongId &&
                        k.NguoiGiamSatId == gsId)
            .Select(k => k.TrangThai)
            .FirstOrDefault()
                    }).ToList()
            };

            return View(model);
        }



        // ===============================
        // 3️⃣ LƯU ĐÁNH GIÁ
        // ===============================
        [HttpPost]
        public ActionResult LuuDanhGia(DanhGiaSinhVienVM sv, int HoatDongId)
        {
            if (Session["NguoiGiamSatId"] == null)
                return RedirectToAction("Login", "Auth");

            int gsId = (int)Session["NguoiGiamSatId"];

            var hoatDong = db.HoatDongs.FirstOrDefault(h => h.HoatDongId == HoatDongId);
            if (hoatDong == null)
                return RedirectToAction("HoatDongDuocPhanCong");

            // ❌ Không cho chấm khi hoạt động đã kết thúc / hủy
            if (hoatDong.TrangThai == "Hủy" || hoatDong.TrangThai == "Đã kết thúc")
            {
                TempData["Error"] = "❌ Hoạt động đã kết thúc hoặc bị hủy";
                return RedirectToAction("DanhSachSinhVien", new { hoatDongId = HoatDongId });
            }

            var diemToiDa = hoatDong.DiemToiDa ?? 0;

            if (sv.DiemDat < 0 || sv.DiemDat > diemToiDa)
            {
                TempData["Error"] = $"⚠️ Điểm phải từ 0 đến {diemToiDa}";
                return RedirectToAction("DanhSachSinhVien", new { hoatDongId = HoatDongId });
            }

            var kq = db.KetQuaGiamSats.FirstOrDefault(x =>
                x.SinhVienId == sv.SinhVienId &&
                x.HoatDongId == HoatDongId &&
                x.NguoiGiamSatId == gsId);

            // ❌ Không cho sửa nếu đã duyệt
            if (kq != null && kq.TrangThai == "Đã duyệt")
            {
                TempData["Error"] = "❌ Đánh giá đã được duyệt, không thể chỉnh sửa";
                return RedirectToAction("DanhSachSinhVien", new { hoatDongId = HoatDongId });
            }

            if (kq == null)
            {
                kq = new KetQuaGiamSat
                {
                    SinhVienId = sv.SinhVienId,
                    HoatDongId = HoatDongId,
                    NguoiGiamSatId = gsId,
                    TrangThai = "Tạm"
                };
                db.KetQuaGiamSats.Add(kq);
            }

            kq.DiemDat = sv.DiemDat;
            kq.NhanXet = sv.NhanXet;

            db.SaveChanges();

            // ✅ THÔNG BÁO THÀNH CÔNG
            TempData["Success"] = $"✅ Đã lưu đánh giá cho sinh viên {sv.MSSV}";

            return RedirectToAction("DanhSachSinhVien", new { hoatDongId = HoatDongId });
        }
    }
}