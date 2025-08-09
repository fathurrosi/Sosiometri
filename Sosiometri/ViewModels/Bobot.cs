using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sosiometri.ViewModels
{
    public class Bobot
    {
        [HiddenInput]
        public Nullable<int> id_angkatan { get; set; }
        [HiddenInput]
        public Nullable<int> id { get; set; }


        [Display(Name = "Bobot Kelompok Kecil")]
        public int bobot_kelompok_kecil { get; set; }
        [Display(Name = "Bobot Kelompok Sedang")]
        public int bobot_kelompok_sedang { get; set; }
        [Display(Name = "Bobot Kelompok Besar")]
        public int bobot_kelompok_besar { get; set; }

    }
}