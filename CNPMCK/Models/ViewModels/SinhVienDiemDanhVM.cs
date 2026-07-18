using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class SinhVienDiemDanhVM
    {
        public int DangKyId { get; set; }  // ID bản ghi đăng ký
        public string MSSV { get; set; }
        public string HoTen { get; set; }
        public string Lop { get; set; }
        public bool DaDiemDanh { get; set; }  // trạng thái điểm danh
        public string AnhDaiDien { get; set; }
    }
}