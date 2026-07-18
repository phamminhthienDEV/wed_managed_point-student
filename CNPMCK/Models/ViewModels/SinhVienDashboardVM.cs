using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class SinhVienDashboardVM
    {
        public int SinhVienId { get; set; }
        public string MSSV { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string Email { get; set; }
        public string DienThoai { get; set; }
        public string TenLop { get; set; }
        public string Anh { get; set; }

   
        public int HocKy { get; set; }
        public string NamHoc { get; set; }
        public decimal? TongDiemRenLuyen { get; set; }
        public string TrangThaiRenLuyen { get; set; }

     
        public int SoHoatDongDaThamGia { get; set; }
        public List<HoatDongDaThamGiaVM> DanhSachHoatDong { get; set; }
        public List<ThongBaoVM> ThongBaos { get; set; }

    }
}