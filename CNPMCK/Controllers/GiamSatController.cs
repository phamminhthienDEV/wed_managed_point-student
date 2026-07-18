using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models.ViewModels;
using CNPMCK.Models;

namespace CNPMCK.Controllers
{
    public class GiamSatController : Controller
    {

        private readonly QLDRLEntities8 db = new QLDRLEntities8();

        public ActionResult Index(int? hocKy, string namHoc)
        {
            int giamSatId = (int)Session["NguoiGiamSatId"];
            hocKy = hocKy ?? 1;
            namHoc = string.IsNullOrEmpty(namHoc) ? "2024-2025" : namHoc;

            var giamSat = db.NguoiGiamSats.Find(giamSatId);

            // Lấy danh sách hoạt động mà giám sát phụ trách
            var hoatDongIds = db.GiamSatHoatDongs
                .Where(gs => gs.NguoiGiamSatId == giamSatId)
                .Select(gs => gs.HoatDongId);

            var dsHoatDong = db.HoatDongs
                .Where(hd =>
                    hoatDongIds.Contains(hd.HoatDongId) &&
                    hd.HocKy == hocKy &&
                    hd.NamHoc == namHoc &&
                    hd.TrangThai != "Hủy")
                .Select(hd => new
                {
                    hd,
                    TongSV = db.DangKyHoatDongs
                        .Count(dk => dk.HoatDongId == hd.HoatDongId && dk.TrangThai == "Đã đăng ký"),
                    DaDuyet = db.KetQuaGiamSats
                        .Count(kq => kq.HoatDongId == hd.HoatDongId && kq.NguoiGiamSatId == giamSatId && kq.TrangThai == "Đã duyệt")
                })
                .OrderByDescending(x => x.hd.NgayBatDau)
                .Select(x => new HoatDongGSItem
                {
                    HoatDongId = x.hd.HoatDongId,
                    TenHoatDong = x.hd.Ten,
                    NgayBatDau = x.hd.NgayBatDau,
                    NgayKetThuc = x.hd.NgayKetThuc,
                    DiaDiem = x.hd.DiaDiem != null ? x.hd.DiaDiem.TenDiaDiem : "Chưa cập nhật",
                    DiemToiDa = x.hd.DiemToiDa,
                    SoLuongSV = x.TongSV,
                    TrangThaiCham = x.TongSV == 0 ? "Chưa có SV" :
                                    x.DaDuyet == x.TongSV ? "Hoàn thành" :
                                    "Đang giám sát"
                })
                .ToList();

            // Lấy 5 thông báo mới nhất
            var thongBaoGS = db.ThongBaoNguoiNhans
                .Where(tbnn => tbnn.VaiTro.TenVaiTro == "GiamSat" && tbnn.DoiTuongId == giamSatId)
                .OrderByDescending(tbnn => tbnn.ThongBao.NgayGui)
                .Select(tbnn => new ThongBaoGS
                {
                    TieuDe = tbnn.ThongBao.TieuDe,
                    NoiDung = tbnn.ThongBao.NoiDung,
                    NgayGui = tbnn.ThongBao.NgayGui ?? DateTime.MinValue,

                    DaXem = tbnn.DaXem ?? false


                })
                .Take(5)
                .ToList();

            // Gán dữ liệu vào ViewModel
            var vm = new GiamSatDashboardVM
            {
                HocKy = hocKy.Value,
                NamHoc = namHoc,
                HoatDongs = dsHoatDong,
                ThongBaoGS = thongBaoGS,

                HoTenGiamSat = giamSat.HoTen,
                AnhGiamSat = giamSat.Anh,
                Email = giamSat.Email,
                DienThoai = giamSat.DienThoai
            };

            return View(vm);
        }

    }
}