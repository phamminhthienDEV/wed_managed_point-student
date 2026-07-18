using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models;
using CNPMCK.Models.ViewModels;


namespace CNPMCK.Controllers
{
    public class PhongCTSVsController : Controller
    {

        private readonly QLDRLEntities8 db = new QLDRLEntities8();
        
        public ActionResult DashboardCTSV(int? hocKy, string namHoc, int? hoatDongId)
        {
            // ================= CHECK LOGIN =================
            if (Session["PhongCTSVId"] == null)
                return RedirectToAction("Login", "TaiKhoans");

            int phongCTSVId = Convert.ToInt32(Session["PhongCTSVId"]);

            // ================= INIT MODEL =================
            var model = new CTSVDashboardVM
            {
                HocKy = hocKy,
                NamHoc = namHoc
            };

            // ================= THÔNG TIN PHÒNG CTSV =================
            var phong = db.PhongCTSVs.Find(phongCTSVId);
            if (phong == null)
                return Content("Không tìm thấy Phòng CTSV");

            model.TenPhong = phong.Ten;
            model.Email = phong.Email;
            model.DienThoai = phong.DienThoai;
            model.Anh = phong.Anh;

            // ================= QUERY GỐC =================
            var hoatDongsQuery = db.HoatDongs
                .Where(h => h.PhongCTSVId == phongCTSVId);

            // ================= DROPDOWN NĂM HỌC =================
            model.NamHocList = hoatDongsQuery
                .Select(h => h.NamHoc)
                .Distinct()
                .OrderByDescending(n => n)
                .Select(n => new SelectListItem
                {
                    Value = n,
                    Text = n,
                    Selected = (n == namHoc)
                })
                .ToList();

            // ================= DROPDOWN HỌC KỲ =================
            model.HocKyList = hoatDongsQuery
                .Select(h => h.HocKy)
                .Distinct()
                .OrderBy(h => h)
                .Select(h => new SelectListItem
                {
                    Value = h.ToString(),
                    Text = "Học kỳ " + h,
                    Selected = (hocKy == h)
                })
                .ToList();

            // ================= FILTER =================
            if (!string.IsNullOrEmpty(namHoc))
                hoatDongsQuery = hoatDongsQuery.Where(h => h.NamHoc == namHoc);

            if (hocKy.HasValue)
                hoatDongsQuery = hoatDongsQuery.Where(h => h.HocKy == hocKy.Value);

            // ================= STAT =================
            model.TongHoatDong = hoatDongsQuery.Count();
            model.HoatDongMoDangKy = hoatDongsQuery.Count(h => h.TrangThai == "Mở đăng ký");
            model.HoatDongDangDienRa = hoatDongsQuery.Count(h => h.TrangThai == "Đủ điều kiện");
            model.HoatDongDaKetThuc = hoatDongsQuery.Count(h => h.TrangThai == "Đã kết thúc");

            // ================= LIST HOẠT ĐỘNG ĐANG DIỄN RA =================
            model.HoatDongDangDienRaList = hoatDongsQuery
                .Where(h => h.TrangThai == "Đủ điều kiện")
                .Select(h => new HoatDongDangDienRaVM
                {
                    HoatDongId = h.HoatDongId,
                    TenHoatDong = h.Ten,
                    NgayBatDau = h.NgayBatDau,
                    NgayKetThuc = h.NgayKetThuc,
                    DiaDiem = h.DiaDiem != null ? h.DiaDiem.TenDiaDiem : "Chưa cập nhật"
                })
                .ToList();

            // ================= LOAD DANH SÁCH SINH VIÊN (NẾU CLICK) =================
            

            return View(model);
        }
        public ActionResult DanhSachSinhVienHoatDong(int hoatDongId)
        {
            // Lấy thông tin hoạt động
            var hoatDong = db.HoatDongs
                             .Include("DiaDiem")
                             .FirstOrDefault(h => h.HoatDongId == hoatDongId);

            if (hoatDong == null)
                return HttpNotFound("Không tìm thấy hoạt động");

            // Lấy danh sách sinh viên đã đăng ký (không hủy)
            var svList = db.DangKyHoatDongs
                           .Where(dk => dk.HoatDongId == hoatDongId && dk.TrangThai != "Hủy")
                           .Select(dk => new SinhVienThamGiaVM
                           {
                               MSSV = dk.SinhVien.MSSV,
                               HoTen = dk.SinhVien.HoTen,
                               Lop = dk.SinhVien.Lop.Ten,
                               TrangThai = dk.TrangThai,
                               NgayDangKy = dk.NgayDangKy

                           }).ToList();

            // Gửi lên ViewModel
            var model = new DanhSachSinhVienHoatDongVM
            {
                HoatDongId = hoatDong.HoatDongId,
                TenHoatDong = hoatDong.Ten,
                NgayBatDau = hoatDong.NgayBatDau,
                NgayKetThuc = hoatDong.NgayKetThuc,
                DiaDiem = hoatDong.DiaDiem != null ? hoatDong.DiaDiem.TenDiaDiem : "Chưa cập nhật",
                SinhVienList = svList
            };

            return View(model);
        }













        // GET: PhongCTSVs--------------------------------------------------------
        public ActionResult Index()
        {
            return View(db.PhongCTSVs.ToList());
        }

        // GET: PhongCTSVs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PhongCTSV phongCTSV = db.PhongCTSVs.Find(id);
            if (phongCTSV == null)
            {
                return HttpNotFound();
            }
            return View(phongCTSV);
        }

        // GET: PhongCTSVs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PhongCTSVs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PhongCTSVId,Ten,Email,DienThoai,Anh")] PhongCTSV phongCTSV)
        {
            if (ModelState.IsValid)
            {
                db.PhongCTSVs.Add(phongCTSV);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(phongCTSV);
        }

        // GET: PhongCTSVs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PhongCTSV phongCTSV = db.PhongCTSVs.Find(id);
            if (phongCTSV == null)
            {
                return HttpNotFound();
            }
            return View(phongCTSV);
        }

        // POST: PhongCTSVs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PhongCTSVId,Ten,Email,DienThoai,Anh")] PhongCTSV phongCTSV)
        {
            if (ModelState.IsValid)
            {
                db.Entry(phongCTSV).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(phongCTSV);
        }

        // GET: PhongCTSVs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PhongCTSV phongCTSV = db.PhongCTSVs.Find(id);
            if (phongCTSV == null)
            {
                return HttpNotFound();
            }
            return View(phongCTSV);
        }

        // POST: PhongCTSVs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            PhongCTSV phongCTSV = db.PhongCTSVs.Find(id);
            db.PhongCTSVs.Remove(phongCTSV);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
