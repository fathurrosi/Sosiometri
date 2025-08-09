using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;

namespace Sosiometri.ViewModels
{
    public class PesertaAngkatan
    {
        public int JumlahPeserta { get; set; }
        public DateTime Periode { get; set; }
        public string NamaAngkatan { get; set; }
    }
    public class Dashboard
    {
        public Dashboard()
        {
            //TotalAngkatan = 7;
            PesertaAngkatanList = new List<PesertaAngkatan>();
            ppsList = new List<ProgressPelaksaanSosiomteri>();
            blokList = new List<t_blok>();
        }

        public List<t_blok> blokList{ get; set; }
        public int JumlahAngkatan { get; set; }
        public int JumlahPeserta { get; set; }
        public int JumlahMateri { get; set; }
        public decimal NilaiTerbaik { get; set; }

        public List<PesertaAngkatan> PesertaAngkatanList { get; set; }
        public List<ProgressPelaksaanSosiomteri> ppsList { get; set; }
    }
}