using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CNPMCK.Models.ViewModels
{
    public class PhanCongGiamSatVM
    {
        public int HoatDongId { get; set; }
        public List<int> NguoiGiamSatIds { get; set; }
        public IEnumerable<SelectListItem> DsNguoiGiamSat { get; set; }
    }
}