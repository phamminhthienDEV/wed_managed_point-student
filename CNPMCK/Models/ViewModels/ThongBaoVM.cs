using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class ThongBaoVM
    {
        public int ThongBaoId { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayGui { get; set; }
        public bool DaXem { get; set; }
    }
}