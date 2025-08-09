using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Sosiometri.Models;

namespace Sosiometri.ViewModels
{
    public class NilaiPeserta
    {
        public int KelompokId { get; set; }
        public string NamaKelompok { get; set; }

        public int UnsurId { get; set; }
        public string NamaUnsur { get; set; }
        public decimal BobotUnsur { get; set; }

        public int MateriId { get; set; }
        public string NameMateri { get; set; }

        public int PesertaId { get; set; }
        [Display(Name = "Nama Peserta")]
        public string NamaPeserta { get; set; }
        [Display(Name = "Nilai Sosiometeri")]
        public decimal Nilai { get; set; }
        public override string ToString()
        {
            return string.Format("{0:n3}", Nilai);
        }


    }
    public class NilaiSosiometri
    {
        public NilaiSosiometri()
        {
            NilaiPesertaList = new List<NilaiPeserta>();
            UnsurList = new List<t_unsur>();
            MateriList = new List<t_materi>();
        }
        public int AngkatanId { get; set; }
        public int KelompokId { get; set; }
        public int UnsurId { get; set; }
        public int MateriId { get; set; }
        public List<t_unsur> UnsurList { get; set; }
        public List<t_materi> MateriList { get; set; }
        public List<t_kelompok> KelompokList { get; set; }
        public List<NilaiPeserta> NilaiPesertaList { get; set; }

        //private List<NilaiPeserta> _NilaiPesertaList;

        //public List<NilaiPeserta> NilaiPesertaList
        //{
        //    get
        //    {
        //        if (_NilaiPesertaList != null && _NilaiPesertaList.Count > 0)
        //            return _NilaiPesertaList.OrderByDescending(t => t.Nilai).ToList();
        //        return _NilaiPesertaList;
        //    }
        //    set { _NilaiPesertaList = value; }
        //}


    }
}