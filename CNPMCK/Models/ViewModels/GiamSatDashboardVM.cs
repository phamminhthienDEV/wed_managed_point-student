using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace CNPMCK.Models.ViewModels
{
    public class GiamSatDashboardVM
    {
        public int TongHoatDong { get; set; }
        public int TongSinhVien { get; set; }
        public int ChuaCham { get; set; }
        public int DaDuyet { get; set; }
        public int HocKy { get; set; }
        public string NamHoc { get; set; }
        public List<HoatDongGSItem> HoatDongs { get; set; }
        // 🔹 THÔNG TIN GIÁM SÁT
        public string HoTenGiamSat { get; set; }
        public string AnhGiamSat { get; set; }
        public string Email { get; set; }
        public string DienThoai { get; set; }
        public List<ThongBaoGS> ThongBaoGS { get; set; }

    }
    public class HoatDongGSItem
    {
        public int HoatDongId { get; set; }
        public string TenHoatDong { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public int SoLuongSV { get; set; }
        public string DiaDiem { get; set; }
        public decimal? DiemToiDa { get; set; }
        public string TrangThaiCham { get; set; }
    }
}