using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class HoatDongDuocPhanCongVM
    {
        public int HoatDongId { get; set; }
        public string TenHoatDong { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        public string TrangThai { get; set; }

        // Thống kê
        public int TongSinhVien { get; set; }
        public int SoDaCham { get; set; }

        // Phục vụ giao diện
        public bool DaHoanThanhCham => TongSinhVien > 0 && SoDaCham == TongSinhVien;
    }
}
