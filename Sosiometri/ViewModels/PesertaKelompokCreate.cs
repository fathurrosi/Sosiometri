using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Sosiometri.Models;

namespace Sosiometri.ViewModels
{
    public class PesertaKelompokCreate
    {
        public Nullable<int> id_kelompok { get; set; }

        [Display(Name = "Generasi")]
        public String generasi { get; set; }

        [Display(Name = "Status")]
        public String status { get; set; }
        public IEnumerable<int> SelectedPeserta { get; set; }
        public IEnumerable<t_participant> Pesertas { get; set; }
    }
}