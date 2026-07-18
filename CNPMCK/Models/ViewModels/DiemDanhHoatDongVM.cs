using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class DiemDanhHoatDongVM
    {
        public DiemDanhHoatDongVM()
        {
            DanhSachSinhVien = new List<SinhVienDiemDanhVM>();
        }
        public int HoatDongId { get; set; }
        public string TenHoatDong { get; set; }
        public List<SinhVienDiemDanhVM> DanhSachSinhVien { get; set; }
    }
}