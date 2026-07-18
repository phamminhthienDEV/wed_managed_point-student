using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class DanhGiaSinhVienVM
    {
        public int SinhVienId { get; set; }
        public string MSSV { get; set; }
        public string HoTen { get; set; }
        public decimal? DiemDat { get; set; }
        public string NhanXet { get; set; }
        public string TrangThai { get; set; }
    }
}