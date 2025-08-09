using Sosiometri.Models;
using Sosiometri.UnitWork;
using Sosiometri.Util;
using Sosiometri.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sosiometri.Service
{
    public class KelompokService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();
        public List<String> GetAllGenerasi()
        {
            return unitOfWork.PesertaRepository.GetAllGenerasi();
        }

        public List<String> GetAllStatus()
        {
            return unitOfWork.PesertaRepository.GetAllStatus();
        }

        public List<t_angkatan> GetAllAngkatan()
        {
            return unitOfWork.AngkatanRepository.Get().ToList();
        }

        public t_angkatan GetAngkatan(int id)
        {
            return unitOfWork.AngkatanRepository.GetByID(id);
        }

        public List<t_blok> GetAllBlok(int angkatanId)
        {
            return unitOfWork.BlokRepository.Get(blok => blok.id_angkatan == angkatanId).ToList();
        }

        public t_blok GetBlok(int id)
        {
            return unitOfWork.BlokRepository.GetByID(id);
        }

        public void AddBlok(t_blok blok)
        {
            unitOfWork.BlokRepository.Insert(blok);
            unitOfWork.Save();
        }

        public void UpdateBlok(t_blok blok)
        {
            unitOfWork.BlokRepository.Update(blok);
            unitOfWork.Save();
        }

        public void DeleteBlok(int id)
        {
            var blok = unitOfWork.BlokRepository.GetByID(id);
            unitOfWork.BlokRepository.Delete(blok);
            unitOfWork.Save();
        }

        public List<t_materi> GetAllMateri(int blokId)
        {
            return unitOfWork.MateriRepository.Get(materi => materi.id_blok == blokId).OrderBy(t => t.id).ToList();
        }

        public t_materi GetMateri(int id)
        {
            return unitOfWork.MateriRepository.GetByID(id);
        }

        public void AddMateri(t_materi materi)
        {
            unitOfWork.MateriRepository.Insert(materi);
            unitOfWork.Save();
        }

        public void UpdateMateri(t_materi materi)
        {
            unitOfWork.MateriRepository.Update(materi);
            unitOfWork.Save();
        }

        public void DeleteMateri(int id)
        {
            var materi = unitOfWork.MateriRepository.GetByID(id);
            unitOfWork.MateriRepository.Delete(materi);
            unitOfWork.Save();
        }

        public List<t_kelompok> GetAllKelompok(int materiId)
        {
            return unitOfWork.KelompokRepository.Get(kelompok => kelompok.id_materi == materiId).ToList();
        }

        public t_kelompok GetKelompok(int id)
        {
            return unitOfWork.KelompokRepository.GetByID(id);
        }

        public void AddKelompok(t_kelompok kelompok)
        {
            unitOfWork.KelompokRepository.Insert(kelompok);
            unitOfWork.Save();
        }

        public void UpdateKelompok(t_kelompok kelompok)
        {
            unitOfWork.KelompokRepository.Update(kelompok);
            unitOfWork.Save();
        }

        public void DeleteKelompok(int id)
        {
            var kelompok = unitOfWork.KelompokRepository.GetByID(id);
            unitOfWork.KelompokRepository.Delete(kelompok);
            unitOfWork.Save();
        }

        public List<t_participant_kelompok> GetAllPesertaKelompok(int kelompokId)
        {
            return unitOfWork.PesertaKelompokRepository.Get(pesertaKelompok => pesertaKelompok.id_kelompok == kelompokId).ToList();
        }

        public void AddAllPesertaKelompok(PesertaKelompokCreate pesertaKelompokCreate)
        {
            foreach (var item in pesertaKelompokCreate.SelectedPeserta)
            {
                t_participant_kelompok pesertaKelompok = new t_participant_kelompok()
                {
                    id_kelompok = pesertaKelompokCreate.id_kelompok,
                    id_participant = item
                };

                unitOfWork.PesertaKelompokRepository.Insert(pesertaKelompok);
            }

            unitOfWork.Save();
        }

        public void AddPesertaKelompok(t_participant_kelompok pesertaKelompok)
        {
            unitOfWork.PesertaKelompokRepository.Insert(pesertaKelompok);
            unitOfWork.Save();
        }

        public void DeletePesertaKelompok(int id)
        {
            var pesertaKelompok = unitOfWork.PesertaKelompokRepository.GetByID(id);
            unitOfWork.PesertaKelompokRepository.Delete(pesertaKelompok);
            unitOfWork.Save();
        }

        public List<t_participant> GetPesertaNotInKelompok(int id_angkatan, int id_kelompok, string generasi, string status)
        {
            return unitOfWork.PesertaRepository.GetPesertaNotInKelompok(id_angkatan, id_kelompok, generasi, status);
        }

        public void Dispose()
        {
            unitOfWork.Dispose();
        }

    }
}