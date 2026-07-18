using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models.ViewModels;
using CNPMCK.Models;

namespace CNPMCK.Controllers
{
    public class SinhVienController : Controller
    {
        public ActionResult Index(int? hocKy, string namHoc)
        {
            QLDRLEntities8 db = new QLDRLEntities8();

            int sinhVienId = (int)Session["SinhVienId"];

            // =========================
            // Mặc định học kỳ
            // =========================
            int hk = hocKy ?? 1;
            string nh = namHoc ?? "2024-2025";

            // =========================
            // 1. Thông tin sinh viên
            // =========================
            var sv = db.SinhViens
                .Where(x => x.SinhVienId == sinhVienId)
                .Select(x => new
                {
                    x.SinhVienId,
                    x.MSSV,
                    x.HoTen,
                    x.NgaySinh,
                    x.Email,
                    x.DienThoai,
                    x.Anh,
                    TenLop = x.Lop.Ten
                })
                .FirstOrDefault();

            if (sv == null)
                return HttpNotFound();

            // =========================
            // 2. Điểm rèn luyện (ĐÃ CHỐT)
            // =========================
            var diemRL = db.DiemRenLuyens
                .Where(x => x.SinhVienId == sinhVienId
                         && x.HocKy == hk
                         && x.NamHoc == nh
                         && x.DaChot == false)
                .FirstOrDefault();

            // =========================
            // 3. Số hoạt động đã tham gia
            // =========================
            int soHoatDong = db.DangKyHoatDongs
                .Count(x => x.SinhVienId == sinhVienId
                         && x.TrangThai == "Đã tham gia"
                         && x.HoatDong.HocKy == hk
                         && x.HoatDong.NamHoc == nh);

            // =========================
            // 4. Danh sách hoạt động đã tham gia
            // =========================
            var dsHoatDong = db.DangKyHoatDongs
                .Where(x => x.SinhVienId == sinhVienId
                         && x.TrangThai == "Đã tham gia"
                         && x.HoatDong.HocKy == hk
                         && x.HoatDong.NamHoc == nh)
                .Select(x => new HoatDongDaThamGiaVM
                {
                    TenHoatDong = x.HoatDong.Ten,
                    NgayBatDau = x.HoatDong.NgayBatDau,
                    NgayKetThuc = x.HoatDong.NgayKetThuc,
                    TrangThai = x.TrangThai
                })
                .ToList();
            var thongBao = db.ThongBaoNguoiNhans
    .Where(x => x.VaiTroId == 1              // 1 = SinhVien
             && x.DoiTuongId == sinhVienId)
    .OrderByDescending(x => x.ThongBao.NgayGui)
    .Select(x => new ThongBaoVM
    {
        ThongBaoId = x.ThongBaoId,
        TieuDe = x.ThongBao.TieuDe,
        NoiDung = x.ThongBao.NoiDung,
        NgayGui = x.ThongBao.NgayGui ?? DateTime.Now,
        DaXem = x.DaXem ?? false
    })
    .Take(5) // lấy 5 thông báo mới nhất
    .ToList();

            // =========================
            // 5. Đổ ViewModel
            // =========================
            SinhVienDashboardVM vm = new SinhVienDashboardVM
            {
                SinhVienId = sv.SinhVienId,
                MSSV = sv.MSSV,
                HoTen = sv.HoTen,
                NgaySinh = sv.NgaySinh,
                Email = sv.Email,
                DienThoai = sv.DienThoai,
                TenLop = sv.TenLop,
                Anh = sv.Anh,

                HocKy = hk,
                NamHoc = nh,

                TongDiemRenLuyen = diemRL?.TongDiem,
                TrangThaiRenLuyen = diemRL?.TrangThai,

                SoHoatDongDaThamGia = soHoatDong,
                DanhSachHoatDong = dsHoatDong,
                ThongBaos = thongBao
            };

            return View(vm);
        }


    }
}