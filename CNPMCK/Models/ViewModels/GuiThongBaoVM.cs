using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPMCK.Models.ViewModels
{
    public class GuiThongBaoVM
    {
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }

        public bool GuiSinhVien { get; set; }
        public bool GuiCoVan { get; set; }
        public bool GuiGiamSat { get; set; }
    }
}