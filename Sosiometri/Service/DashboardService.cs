using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.UnitWork;
using Sosiometri.ViewModels;

namespace Sosiometri.Service
{
    public class DashboardService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();
        public int GetJumlahAngkatan()
        {
            return unitOfWork.AngkatanRepository.Get().Count();
        }

        public int GetJumlahPeserta()
        {
            return unitOfWork.PesertaRepository.Get().Count();
        }

        public List<PesertaAngkatan> GetJumlahPesertaAngkatan()
        {
            return unitOfWork.PesertaAngkatanRepository.GetPesertAngkatan();
        }

        public decimal GetNilaiTerbaik()
        {
            return unitOfWork.NilaiUnsurRepository.GetNilaiTerbaik();
        }

        public int GetJumlahMateri()
        {
            return unitOfWork.MateriRepository.Get().Count();
        }

        public List<t_blok> GetProgressPelaksanaBlok()
        {
            return unitOfWork.MateriRepository.GetProgressPelaksanaBlok();
        }

        public List<ProgressPelaksaanSosiomteri> GetProgressPelaksanaanSosiometri()
        {
            return unitOfWork.MateriRepository.GetProgressPelaksaanSosiomteri();
        }
    }
}