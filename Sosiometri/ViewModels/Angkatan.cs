using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sosiometri.ViewModels
{
    public class Angkatan
    {
        public int id { get; set; }

        [Display(Name = "Nama")]
        public string nama { get; set; }

        [Display(Name = "Periode Mulai")]
        public DateTime? periode_mulai { get; set; }

        [Display(Name = "Periode Selesai")]
        public DateTime? periode_selesai { get; set; }
        public decimal nilai { get; set; }
        public string NilaiTertinggi
        {
            get
            {
                return string.Format("{0:n3}", nilai);
            }
        }
    }

}