using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models.ViewModels;
using CNPMCK.Models;

namespace CNPMCK.Controllers
{
    public class NhanPhanHoiController : Controller
    {
        // GET: NhanPhanHoi
        public ActionResult Index()
        {
            return View();
        }
        private readonly QLDRLEntities8 db = new QLDRLEntities8();

        public ActionResult DanhSachPhanHoi(
            int? hoatDongId,
            int? hocKy,
            string namHoc)
        {
            var query = db.PhanHois
                .Include("SinhVien.Lop")
                .Include("HoatDong")
                // ✅ CHỈ PHẢN HỒI THUỘC HOẠT ĐỘNG ĐỦ ĐIỀU KIỆN
                .Where(p => p.HoatDong != null && p.HoatDong.TrangThai == "Đủ điều kiện")
                .AsQueryable();

            // 🔎 Lọc theo hoạt động
            if (hoatDongId.HasValue)
                query = query.Where(p => p.HoatDongId == hoatDongId);

            // 🔎 Lọc theo học kỳ
            if (hocKy.HasValue)
                query = query.Where(p => p.HoatDong.HocKy == hocKy);

            // 🔎 Lọc theo năm học
            if (!string.IsNullOrEmpty(namHoc))
                query = query.Where(p => p.HoatDong.NamHoc == namHoc);

            var model = query
                .OrderByDescending(p => p.NgayGui)
                .Select(p => new PhanHoiCTSVVM
                {
                    PhanHoiId = p.PhanHoiId,

                    MSSV = p.SinhVien.MSSV,
                    HoTenSinhVien = p.SinhVien.HoTen,
                    TenLop = p.SinhVien.Lop.Ten,

                    NoiDung = p.NoiDung,
                    NgayGui = p.NgayGui,

                    HoatDongId = p.HoatDongId,
                    TenHoatDong = p.HoatDong.Ten,
                    HocKy = p.HoatDong.HocKy,
                    NamHoc = p.HoatDong.NamHoc
                })
                .ToList();

            // ✅ Dropdown CHỈ HOẠT ĐỘNG ĐỦ ĐIỀU KIỆN
            ViewBag.HoatDongList = new SelectList(
                db.HoatDongs
                  .Where(h => h.TrangThai == "Đủ điều kiện")
                  .OrderByDescending(h => h.NgayBatDau),
                "HoatDongId",
                "Ten",
                hoatDongId
            );

            ViewBag.HocKy = hocKy;
            ViewBag.NamHoc = namHoc;

            return View(model);
        }

    }
}