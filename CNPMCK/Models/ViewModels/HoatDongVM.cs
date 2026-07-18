using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CNPMCK.Models.ViewModels
{
    public class HoatDongVM
    {
        // ================== ID ==================
        public int HoatDongId { get; set; }

        // ================== TÊN ==================
        [Required(ErrorMessage = "Tên hoạt động không được để trống")]
        [StringLength(150, MinimumLength = 10,
            ErrorMessage = "Tên hoạt động phải từ 10 đến 150 ký tự")]
        public string Ten { get; set; }

        // ================== TRẠNG THÁI ==================
        public string TrangThai { get; set; }

        // ================== HẠN ĐĂNG KÝ ==================
        [Required(ErrorMessage = "Phải chọn hạn đăng ký")]
        [DataType(DataType.Date)]
        public DateTime HanDangKy { get; set; }

        // ================== SỐ LƯỢNG ==================
        [Required(ErrorMessage = "Nhập số lượng tối thiểu")]
        [Range(1, 500, ErrorMessage = "Số lượng tối thiểu từ 1 đến 500")]
        public int SoLuongToiThieu { get; set; }

        [Required(ErrorMessage = "Nhập số lượng tối đa")]
        [Range(1, 1000, ErrorMessage = "Số lượng tối đa từ 1 đến 1000")]
        public int SoLuongToiDa { get; set; }

        // Chỉ hiển thị – không cho nhập
        [Range(0, int.MaxValue)]
        public int SoLuongDangKy { get; set; }

        // ================== ĐỊA ĐIỂM ==================
        [Required(ErrorMessage = "Vui lòng chọn địa điểm")]
        public int? DiaDiemId { get; set; }

        public IEnumerable<SelectListItem> DiaDiems { get; set; }

        // ================== NỘI DUNG ==================
        [Required(ErrorMessage = "Nội dung không được để trống")]
        [MinLength(20, ErrorMessage = "Nội dung tối thiểu 20 ký tự")]
        public string NoiDung { get; set; }

        // ================== NGÀY ==================
        [Required(ErrorMessage = "Phải chọn ngày bắt đầu")]
        [DataType(DataType.Date)]
        public DateTime NgayBatDau { get; set; }

        [Required(ErrorMessage = "Phải chọn ngày kết thúc")]
        [DataType(DataType.Date)]
        public DateTime NgayKetThuc { get; set; }

        [Display(Name = "Ngày mở đăng ký")]
        public DateTime NgayMoDangKy { get; set; }


        // ================== HỌC KỲ ==================
        [Required(ErrorMessage = "Nhập học kỳ")]
        [Range(1, 3, ErrorMessage = "Học kỳ chỉ từ 1 đến 3")]
        public int HocKy { get; set; }

        // ================== NĂM HỌC ==================
        [Required(ErrorMessage = "Nhập năm học")]
        [RegularExpression(@"^\d{4}-\d{4}$",
            ErrorMessage = "Năm học đúng định dạng: 2024-2025")]
        public string NamHoc { get; set; }

        public List<int> NguoiGiamSatIds { get; set; }
        public IEnumerable<SelectListItem> DsNguoiGiamSat { get; set; }

        // ================== ĐIỂM TỐI ĐA ==================
        [Required(ErrorMessage = "Nhập điểm tối đa")]
        [Range(0, 100, ErrorMessage = "Điểm tối đa từ 0 đến 100")]
        [Display(Name = "Điểm tối đa")]
        public decimal DiemToiDa { get; set; }

    }
}