using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;

namespace CNPMCK.Models.ViewModels
{
    public class PhanHoiHoatDongVM
    {
        [Required]
        public int HoatDongId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung phản hồi")]
        public string NoiDung { get; set; }

        // Danh sách hoạt động để dropdown
        public List<SelectListItem> HoatDongs { get; set; }
    }
}