using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sosiometri.ViewModels
{
    public class Ujian
    {
        [HiddenInput]
        public int id_angkatan { get; set; }
        [HiddenInput]
        public int id_materi { get; set; }

        public string NameMateri { get; set; }

        [HiddenInput]
        public int id { get; set; }

        [Required(ErrorMessage = "Field Mulai harus diisi")]
        [Display(Name = "Tanggal Mulai")]
        public DateTime? Mulai { get; set; }

        [Required(ErrorMessage = "Field Selesai harus diisi")]
        [Display(Name = "Tanggal Selesai")]
        public DateTime? Selesai { get; set; }

        [Required(ErrorMessage = "Field Jam Selesai harus diisi")]
        [Display(Name = "Jam Selesai")]
        public string JamSelesai { get; set; }

        [Required(ErrorMessage = "Field Jam Mulai harus diisi")]
        [Display(Name = "Jam Mulai")]
        public string JamMulai { get; set; }
    }
}