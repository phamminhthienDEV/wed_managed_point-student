using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CNPMCK.Models.ViewModels
{

    public class CTSVDashboardVM
    {
        // Thông tin CTSV
        public string TenPhong { get; set; }
        public string Email { get; set; }
        public string DienThoai { get; set; }
        public string Anh { get; set; }
        public HoatDongDangDienRaVM HoatDongDangChon { get; set; }
        // Thống kê
        public int TongHoatDong { get; set; }
        public int HoatDongMoDangKy { get; set; }
        public int HoatDongDangDienRa { get; set; }
        public int HoatDongDaKetThuc { get; set; }

        // FILTER
        public int? HocKy { get; set; }
        public string NamHoc { get; set; }

        public List<SelectListItem> HocKyList { get; set; }
        public List<SelectListItem> NamHocList { get; set; }

        // LIST
        public List<HoatDongDangDienRaVM> HoatDongDangDienRaList { get; set; }
    }

    public class HoatDongDangDienRaVM
    {
        public int HoatDongId { get; set; }
        public string TenHoatDong { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string DiaDiem { get; set; }
        


        // 🔥 DANH SÁCH SINH VIÊN
        public List<SinhVienThamGiaVM> SinhVienList { get; set; }
    }
    public class SinhVienThamGiaVM
    {
        public string MSSV { get; set; }
        public string HoTen { get; set; }
        public string Lop { get; set; }
        public string TrangThai { get; set; }
        public DateTime? NgayDangKy { get; set; }
    }

}