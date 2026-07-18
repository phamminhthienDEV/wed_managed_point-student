using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class HoatDongSinhVienVM
    {
        public int HoatDongId { get; set; }
        public string Ten { get; set; }
        public string NoiDung { get; set; }

        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        public decimal? DiemToiDa { get; set; }

        public string DiaDiem { get; set; }

        public bool DaDangKy { get; set; }
        public bool ConHanDangKy { get; set; }
        public bool ConCho { get; set; }
    }
}