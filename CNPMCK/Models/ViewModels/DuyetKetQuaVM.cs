using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class DuyetKetQuaVM
    {
        public int KetQuaId { get; set; }
        public int SinhVienId { get; set; }
        public string MSSV { get; set; }
        public string TenSinhVien { get; set; }
        public int HoatDongId { get; set; }
        public decimal? DiemDat { get; set; }
        public string TenNguoiGiamSat { get; set; }
        public string EmailNguoiGiamSat { get; set; }

        // 🔥 THÊM CÁC NAVIGATION PROPERTY
        public virtual SinhVien SinhVien { get; set; }
        public virtual NguoiGiamSat NguoiGiamSat { get; set; }
        public virtual HoatDong HoatDong { get; set; }
    }
}