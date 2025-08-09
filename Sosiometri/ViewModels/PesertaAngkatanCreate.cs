using Sosiometri.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Sosiometri.ViewModels
{
    public class PesertaAngkatanCreate
    {
        public Nullable<int> id_angkatan { get; set; }

        [Display(Name = "Generasi")]
        public String generasi { get; set; }

        [Display(Name = "Status")]
        public String status { get; set; }

        public IEnumerable<int> SelectedPeserta { get; set; }
        public IEnumerable<t_participant> Pesertas { get; set; }
    }

}