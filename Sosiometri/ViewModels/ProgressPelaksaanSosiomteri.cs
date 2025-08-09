using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sosiometri.ViewModels
{
    public class ProgressPelaksaanSosiomteri
    {
        public int IdBlok { get; set; }
        public string NamaBlok { get; set; }
        public int IdMateri { get; set; }
        public string NamaMateri { get; set; }
        public DateTime? Mulai { get; set; }
        public DateTime? Selesai { get; set; }
    }
}