using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sosiometri.ViewModels
{
    public class Unsur
    {
        [HiddenInput]
        public Nullable<int> id_angkatan { get; set; }
        [HiddenInput]
        public Nullable<int> id { get; set; }

        [Required(ErrorMessage = "Nama Unsur harus diisi")]
        [Display(Name = "Nama")]
        public String Nama { get; set; }

        [Display(Name = "Deskripsi")]
        public String Deskripsi { get; set; }

        [Required(ErrorMessage = "Bobot harus diisi")]
        [Display(Name = "Bobot")]
        public int Bobot { get; set; }

    }

    public class SubUnsur
    {
        [HiddenInput]
        public Nullable<int> id_unsur { get; set; }
        [HiddenInput]
        public Nullable<int> id { get; set; }

        [Required(ErrorMessage = "Nama Sub Unsur harus diisi")]
        [Display(Name = "Nama")]
        public String Nama { get; set; }

        [Display(Name = "Deskripsi")]
        public String Deskripsi { get; set; }
        
    }
}