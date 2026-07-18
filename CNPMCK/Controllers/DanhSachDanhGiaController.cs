using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web.Mvc;
using CNPMCK.Models;
using CNPMCK.Models.ViewModels;

namespace CNPMCK.Controllers
{
    public class DanhSachDanhGiaController : Controller
    {
                                                                                                                               private readonly QLDRLEntities8 db = new QLDRLEntities8();

        // ===============================
        // 1. CHỌN HOẠT ĐỘNG
        // ===============================
        public ActionResult ChonHoatDong()
        {
            var ds = db.HoatDongs
                .Where(x => x.TrangThai == "Đủ điều kiện")
                .Select(x => new HoatDongVms
                {
                    HoatDongId = x.HoatDongId,
                    Ten = x.Ten,
                    HocKy = x.HocKy,
                    NamHoc = x.NamHoc
                })
                .ToList();

            return View(ds);
        }

        // ===============================
        // 2. DANH SÁCH ĐÁNH GIÁ
        // ===============================
        public ActionResult DSDanhGia(int? hoatDongId)
        {
            if (hoatDongId == null)
                return RedirectToAction("ChonHoatDong");
          
            int id = hoatDongId.Value;

            var hoatDong = db.HoatDongs.Find(id);
            if (hoatDong == null)
                return HttpNotFound("Không tìm thấy hoạt động");
            ViewBag.HoatDong = hoatDong;
            var model = db.KetQuaGiamSats
                .Include(x => x.SinhVien)
                .Include(x => x.NguoiGiamSat)
                .Where(x =>
                    x.HoatDongId == id &&
                    x.TrangThai == "Tạm"
                )
                .Select(x => new DuyetKetQuaVM
                {
                    KetQuaId = x.KetQuaId,
                    SinhVienId = x.SinhVienId,
                    MSSV = x.SinhVien.MSSV,
                    TenSinhVien = x.SinhVien.HoTen,
                    HoatDongId = x.HoatDongId,
                    DiemDat = x.DiemDat,
                    TenNguoiGiamSat = x.NguoiGiamSat.HoTen,
                    EmailNguoiGiamSat = x.NguoiGiamSat.Email
                }).ToList();
        
            return View(model);
        }

        // ===============================
        // 3. DUYỆT KẾT QUẢ
        // ===============================
        [HttpPost]
        public ActionResult DuyetKetQua(int ketQuaId, int hoatDongId)
        {
            var kq = db.KetQuaGiamSats
                .Include(x => x.HoatDong)
                .FirstOrDefault(x => x.KetQuaId == ketQuaId);

            if (kq == null)
                return HttpNotFound();

            if (kq.TrangThai == "Đã duyệt")
                return RedirectToAction("DSDanhGia", new { hoatDongId });

            // ===============================
            // 1️⃣ DUYỆT KẾT QUẢ
            // ===============================
            kq.TrangThai = "Đã duyệt";

            // ===============================
            // 2️⃣ CẬP NHẬT ĐĂNG KÝ
            // ===============================
            var dk = db.DangKyHoatDongs.FirstOrDefault(x =>
                x.SinhVienId == kq.SinhVienId &&
                x.HoatDongId == kq.HoatDongId);

            if (dk != null)
                dk.TrangThai = "Đã tham gia";

            // ===============================
            // 3️⃣ CỘNG ĐIỂM RÈN LUYỆN
            // ===============================
            var diem = db.DiemRenLuyens.FirstOrDefault(x =>
                x.SinhVienId == kq.SinhVienId &&
                x.HocKy == kq.HoatDong.HocKy &&
                x.NamHoc == kq.HoatDong.NamHoc);

            if (diem == null)
            {
                diem = new DiemRenLuyen
                {
                    SinhVienId = kq.SinhVienId,
                    HocKy = kq.HoatDong.HocKy,
                    NamHoc = kq.HoatDong.NamHoc,
                    TongDiem = kq.DiemDat ?? 0,
                    DaChot = false,
                    TrangThai = (kq.DiemDat >= 50) ? "Đạt" : "Không đạt"
                };
                db.DiemRenLuyens.Add(diem);
            }
            else if (diem.DaChot==false)
            {
                diem.TongDiem += kq.DiemDat ?? 0;
                diem.TrangThai = (diem.TongDiem >= 50) ? "Đạt" : "Không đạt";
            }

            // 🔴 LƯU TRƯỚC
            db.SaveChanges();

            // ===============================
            // 4️⃣ KIỂM TRA CÒN "TẠM" KHÔNG
            // ===============================
            bool conTam = db.KetQuaGiamSats.Any(x =>
                x.HoatDongId == hoatDongId &&
                x.TrangThai == "Tạm");

            if (!conTam)
            {
                var hd = db.HoatDongs.Find(hoatDongId);
                if (hd != null)
                {
                    hd.TrangThai = "Đã kết thúc";
                    db.SaveChanges();
                }
            }

            return RedirectToAction("DSDanhGia", new { hoatDongId });
        }
    }
}
