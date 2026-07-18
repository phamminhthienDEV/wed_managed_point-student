using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models.ViewModels;
using CNPMCK.Models;

using System.Web.Mvc.Html;
using System.Web.Helpers;

namespace CNPMCK.Controllers
{
    public class QuanLyTaiKhoanController : Controller
    {
        private readonly QLDRLEntities8 db = new QLDRLEntities8 ();

        // ================= GET =================
        public ActionResult Create()
        {
            LoadDropDown();
            return View();
        }

        // ================= POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TaiKhoanCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                LoadDropDown();
                return View(model);
            }

            // 🔴 Trùng username
            if (db.TaiKhoans.Any(x => x.TenDangNhap == model.TenDangNhap))
            {
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại");
                LoadDropDown();
                return View(model);
            }

            // 🔴 Trùng Email
            if (IsEmailExists(model.Email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
                LoadDropDown();
                return View(model);
            }

            // 🔴 Trùng SĐT
            if (IsPhoneExists(model.DienThoai))
            {
                ModelState.AddModelError("DienThoai", "Số điện thoại đã tồn tại");
                LoadDropDown();
                return View(model);
            }

            // ===== SINH VIÊN =====
            if (model.VaiTroId == 1)
            {
                if (string.IsNullOrWhiteSpace(model.MSSV))
                {
                    ModelState.AddModelError("MSSV", "MSSV không được để trống");
                    LoadDropDown();
                    return View(model);
                }

                if (db.SinhViens.Any(x => x.MSSV == model.MSSV))
                {
                    ModelState.AddModelError("MSSV", "MSSV đã tồn tại");
                    LoadDropDown();
                    return View(model);
                }

                if (!model.NgaySinh.HasValue || !Du18Tuoi(model.NgaySinh.Value))
                {
                    ModelState.AddModelError("NgaySinh", "Sinh viên phải đủ 18 tuổi");
                    LoadDropDown();
                    return View(model);
                }

                if (!model.LopId.HasValue)
                {
                    ModelState.AddModelError("LopId", "Vui lòng chọn lớp");
                    LoadDropDown();
                    return View(model);
                }
            }

            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var taiKhoan = new TaiKhoan
                    {
                        TenDangNhap = model.TenDangNhap,
                        MatKhau = model.MatKhau, // ❗ KHÔNG HASH
                        VaiTroId = model.VaiTroId
                    };

                    if (model.VaiTroId == 1)
                    {
                        var sv = new SinhVien
                        {
                            MSSV = model.MSSV,
                            HoTen = model.HoTen,
                            NgaySinh = model.NgaySinh,
                            Email = model.Email,
                            DienThoai = model.DienThoai,
                            LopId = model.LopId.Value
                        };
                        db.SinhViens.Add(sv);
                        db.SaveChanges();
                        taiKhoan.SinhVienId = sv.SinhVienId;
                    }
                    else if (model.VaiTroId == 2)
                    {
                        var cv = new CoVanHocTap
                        {
                            HoTen = model.HoTen,
                            Email = model.Email,
                            DienThoai = model.DienThoai
                        };
                        db.CoVanHocTaps.Add(cv);
                        db.SaveChanges();
                        taiKhoan.CoVanHocTapId = cv.CoVanHocTapId;
                    }
                    else if (model.VaiTroId == 4)
                    {
                        var gs = new NguoiGiamSat
                        {
                            HoTen = model.HoTen,
                            Email = model.Email,
                            DienThoai = model.DienThoai
                        };
                        db.NguoiGiamSats.Add(gs);
                        db.SaveChanges();
                        taiKhoan.NguoiGiamSatId = gs.NguoiGiamSatId;
                    }

                    db.TaiKhoans.Add(taiKhoan);
                    db.SaveChanges();
                    tran.Commit();

                    TempData["Success"] = "Tạo tài khoản thành công";
                    return RedirectToAction("Create");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    ModelState.AddModelError("", ex.Message);
                    LoadDropDown();
                    return View(model);
                }
            }
        }

        // ================= HELPER =================
        private void LoadDropDown()
        {
            ViewBag.VaiTroId = new SelectList(
                db.VaiTroes.Where(x => x.VaiTroId != 3),
                "VaiTroId", "TenVaiTro");

            ViewBag.LopId = new SelectList(db.Lops, "LopId", "Ten");
        }

        private bool Du18Tuoi(DateTime ngaySinh)
        {
            int age = DateTime.Today.Year - ngaySinh.Year;
            if (ngaySinh.Date > DateTime.Today.AddYears(-age)) age--;
            return age >= 18;
        }

        private bool IsEmailExists(string email)
        {
            return db.SinhViens.Any(x => x.Email == email)
                || db.CoVanHocTaps.Any(x => x.Email == email)
                || db.NguoiGiamSats.Any(x => x.Email == email);
        }

        private bool IsPhoneExists(string phone)
        {
            return db.SinhViens.Any(x => x.DienThoai == phone)
                || db.CoVanHocTaps.Any(x => x.DienThoai == phone)
                || db.NguoiGiamSats.Any(x => x.DienThoai == phone);
        }

    }
}
