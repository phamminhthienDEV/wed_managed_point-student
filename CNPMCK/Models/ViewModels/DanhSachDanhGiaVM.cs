using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class DanhSachDanhGiaVM
    {
        public int HoatDongId { get; set; }
        public string TenHoatDong { get; set; }
        public decimal? DiemToiDa { get; set; }   
        public List<DanhGiaSinhVienVM> DanhSachSinhVien { get; set; }
    }
}