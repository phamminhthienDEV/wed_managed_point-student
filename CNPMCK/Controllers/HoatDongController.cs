using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models;
using CNPMCK.Models.ViewModels;
using System.Data.Entity;
namespace CNPMCK.Controllers
{
    public class HoatDongController : Controller
    {
        QLDRLEntities8 db = new QLDRLEntities8();
        

        void LoadDiaDiem(HoatDongVM vm)
        {
            vm.DiaDiems = db.DiaDiems.Select(d => new SelectListItem
            {
                Value = d.DiaDiemId.ToString(),
                Text = d.TenDiaDiem
            }).ToList();
        }
        public ActionResult Index(int? hocKy, string namHoc, string trangThai)
        {
            var query = db.HoatDongs.AsQueryable();

            // 🔍 Lọc học kỳ
            if (hocKy.HasValue)
            {
                query = query.Where(h => h.HocKy == hocKy.Value);
            }

            // 🔍 Lọc năm học
            if (!string.IsNullOrEmpty(namHoc))
            {
                query = query.Where(h => h.NamHoc == namHoc);
            }
            // 🔍 Lọc trạng thái
            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(h => h.TrangThai == trangThai);
            }
            var list = query.Select(h => new HoatDongVM
            {
                HoatDongId = h.HoatDongId,
                Ten = h.Ten,
                TrangThai = h.TrangThai,
                HanDangKy = h.HanDangKy,
                SoLuongToiThieu = h.SoLuongToiThieu,
                SoLuongToiDa = h.SoLuongToiDa,
                SoLuongDangKy = h.DangKyHoatDongs.Count(d => d.TrangThai != "Hủy"),
                HocKy = h.HocKy,
                NamHoc = h.NamHoc
            }).ToList();

            // giữ trạng thái filter
            ViewBag.HocKy = hocKy;
            ViewBag.NamHoc = namHoc;

            // danh sách năm học cho dropdown
            ViewBag.DsNamHoc = db.HoatDongs
                .Select(h => h.NamHoc)
                .Distinct()
                .OrderByDescending(x => x)
                .ToList();

            return View(list);
        }


        // ===================== DETAILS =====================
        public ActionResult Details(int id)
        {
            var hd = db.HoatDongs
               .Include(h => h.DiaDiem)
               .FirstOrDefault(h => h.HoatDongId == id);

            if (hd == null)
                return HttpNotFound();

            return View(hd);
        }

        // ===================== CREATE =====================
        public ActionResult Create()
        {
            var vm = new HoatDongVM();
            LoadDiaDiem(vm);
            return View(vm);
        }

        [HttpPost]
        public ActionResult Create(HoatDongVM vm)
        {
            vm.NgayMoDangKy = DateTime.Now;

            // RÀNG BUỘC NGHIỆP VỤ
            if (vm.HanDangKy <= vm.NgayMoDangKy)
                ModelState.AddModelError("HanDangKy",
                    "Hạn đăng ký phải sau ngày mở đăng ký");

            // 1️⃣ SL tối đa phải >= SL tối thiểu
            if (vm.SoLuongToiDa < vm.SoLuongToiThieu)
                ModelState.AddModelError("",
                    "Số lượng tối đa phải lớn hơn hoặc bằng số lượng tối thiểu");

            // 2️⃣ Ngày logic
            if (vm.NgayBatDau < DateTime.Today)
                ModelState.AddModelError("NgayBatDau",
                    "Ngày bắt đầu không được nhỏ hơn hôm nay");

            if (vm.NgayKetThuc <= vm.NgayBatDau)
                ModelState.AddModelError("NgayKetThuc",
                    "Ngày kết thúc phải sau ngày bắt đầu");

            if (vm.NgayMoDangKy >= vm.NgayBatDau)
                ModelState.AddModelError("NgayMoDangKy",
                    "Ngày mở đăng ký phải trước ngày bắt đầu");

            if (vm.HanDangKy <= vm.NgayMoDangKy)
                ModelState.AddModelError("HanDangKy",
                    "Hạn đăng ký phải sau ngày mở đăng ký");

            // 3️⃣ Nếu còn lỗi → trả lại view
            if (!ModelState.IsValid)
            {
                LoadDiaDiem(vm);
                return View(vm);
            }

            var hoatDong = new HoatDong
            {
                Ten = vm.Ten,
                NoiDung = vm.NoiDung,
                NgayBatDau = vm.NgayBatDau,
                NgayKetThuc = vm.NgayKetThuc,
                NgayMoDangKy = vm.NgayMoDangKy,
                HanDangKy = vm.HanDangKy,
                SoLuongToiThieu = vm.SoLuongToiThieu,
                SoLuongToiDa = vm.SoLuongToiDa,
                DiemToiDa = vm.DiemToiDa,
                HocKy = vm.HocKy,
                NamHoc = vm.NamHoc,
                DiaDiemId = vm.DiaDiemId,
                TrangThai = "Mở đăng ký",
                PhongCTSVId = 1
            };

            db.HoatDongs.Add(hoatDong);
            db.SaveChanges();
            return RedirectToAction(
     "PhanCongGiamSat",
     new { hoatDongId = hoatDong.HoatDongId }
 );
        }

        

        // ===================== EDIT =====================
        public ActionResult Edit(int id)
        {
            var hd = db.HoatDongs.Find(id);
            if (hd.TrangThai != "Đóng đăng ký")
                return Content("Chỉ sửa khi đã đóng đăng ký");

            var vm = new HoatDongVM
            {
                HoatDongId = hd.HoatDongId,
                Ten = hd.Ten,
                NoiDung = hd.NoiDung,
                DiaDiemId = hd.DiaDiemId
            };

            LoadDiaDiem(vm);
            return View(vm);
        }

        [HttpPost]
        public ActionResult Edit(HoatDongVM vm)
        {
            var hd = db.HoatDongs.Find(vm.HoatDongId);
            hd.Ten = vm.Ten;
            hd.NoiDung = vm.NoiDung;
            hd.DiaDiemId = vm.DiaDiemId;

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ===================== ĐÓNG ĐĂNG KÝ =====================
        public ActionResult DongDangKy(int id)
        {
            var hd = db.HoatDongs.Find(id);
            hd.TrangThai = "Đóng đăng ký";
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ===================== HỦY HOẠT ĐỘNG =====================
        public ActionResult Huy(int id)
        {
            var hd = db.HoatDongs.Find(id);
            if (hd == null) return HttpNotFound();

            int soLuongDangKy = hd.DangKyHoatDongs
                .Count(d => d.TrangThai != "Hủy");
            if (hd.TrangThai == "Đã kết thúc")
                return Content("Không thể hủy vì hoạt động đã kết thúc");
            // ❗ Điều kiện nghiệp vụ
            if (soLuongDangKy >= hd.SoLuongToiThieu)
                return Content("Không thể hủy vì đã đủ số lượng");

            if (DateTime.Now <= hd.HanDangKy)
                return Content("Chưa hết hạn đăng ký");

            hd.TrangThai = "Hủy";
            db.SaveChanges();

            return RedirectToAction("Index");

        }
        public ActionResult MoDangKy(int id)
        {
            var hd = db.HoatDongs.Find(id);
            if (hd == null)
                return HttpNotFound();

            

            // chỉ mở lại khi chưa bị hủy
            if (hd.TrangThai != "Hủy")
            {
                hd.TrangThai = "Mở đăng ký";
                db.SaveChanges();
            }
            if (DateTime.Now <= hd.HanDangKy)
            {
                hd.TrangThai = "Mở đăng ký";
            }
            else
            {
                return Content("Đã quá hạn đăng ký, không thể mở lại");
            }

            return RedirectToAction("Index");
        }
        public ActionResult PhanCongGiamSat(int hoatDongId)
        {
            var hoatDong = db.HoatDongs.Find(hoatDongId);
            if (hoatDong == null)
                return HttpNotFound();

            ViewBag.HoatDong = hoatDong;

            var dsNguoiGiamSat = db.NguoiGiamSats
                .Select(x => new SelectListItem
                {
                    Value = x.NguoiGiamSatId.ToString(),
                    Text = x.HoTen
                })
                .ToList();

            ViewBag.NguoiGiamSats = dsNguoiGiamSat;

            return View();
        }
        [HttpPost]
        public ActionResult PhanCongGiamSat(int hoatDongId, int nguoiGiamSatId)
        {
            bool daTonTai = db.GiamSatHoatDongs.Any(x =>
                x.HoatDongId == hoatDongId &&
                x.NguoiGiamSatId == nguoiGiamSatId);
                
            if (!daTonTai)
            {
                db.GiamSatHoatDongs.Add(new GiamSatHoatDong
                {
                    HoatDongId = hoatDongId,
                    NguoiGiamSatId = nguoiGiamSatId
                });

                db.SaveChanges();
            }

            return RedirectToAction("Details", new { id = hoatDongId });
        }

    }
}
