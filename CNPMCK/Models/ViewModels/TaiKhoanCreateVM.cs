using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class TaiKhoanCreateVM
    {
        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        public int VaiTroId { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string HoTen { get; set; }

        // ===== SINH VIÊN (KHÔNG REQUIRED CỨNG) =====
        public string MSSV { get; set; }

        public DateTime? NgaySinh { get; set; }

        public int? LopId { get; set; }

        // ===== DÙNG CHUNG =====
        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Điện thoại không được để trống")]
        [RegularExpression(@"^(0[0-9]{9})$", ErrorMessage = "Số điện thoại không hợp lệ")]
        public string DienThoai { get; set; }

        // ===== TÀI KHOẢN =====
        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        public string TenDangNhap { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [MinLength(4, ErrorMessage = "Mật khẩu tối thiểu 4 ký tự")]
        public string MatKhau { get; set; }

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [Compare("MatKhau", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string XacNhanMatKhau { get; set; }
    }
}