using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class DanhSachSinhVienHoatDongVM
    {
        public int HoatDongId { get; set; }
        public string TenHoatDong { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string DiaDiem { get; set; }

        public List<SinhVienThamGiaVM> SinhVienList { get; set; }
    }
    public class SinhVienThamGiaVm
    {
        public string MSSV { get; set; }
        public string HoTen { get; set; }
        public string Lop { get; set; }
        public string TrangThai { get; set; }
        public DateTime? NgayDangKy { get; set; }
    }
}