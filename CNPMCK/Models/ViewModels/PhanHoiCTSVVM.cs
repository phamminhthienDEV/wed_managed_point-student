using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class PhanHoiCTSVVM
    {
        public int PhanHoiId { get; set; }

        // Sinh viên
        public string MSSV { get; set; }
        public string HoTenSinhVien { get; set; }
        public string TenLop { get; set; }

        // Nội dung phản hồi
        public string NoiDung { get; set; }
        public DateTime? NgayGui { get; set; }

        // Hoạt động
        public int? HoatDongId { get; set; }
        public string TenHoatDong { get; set; }

        // Học kỳ
        public int HocKy { get; set; }
        public string NamHoc { get; set; }
    }
}