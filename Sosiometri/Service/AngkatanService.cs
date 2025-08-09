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
    public class AngkatanService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();

        public List<t_angkatan> GetAllAngkatan()
        {
            return unitOfWork.AngkatanRepository.Get().ToList();
        }

        public t_angkatan GetAngkatan(int id)
        {
            return unitOfWork.AngkatanRepository.GetByID(id);
        }

        public void AddAngkatan(t_angkatan angkatan)
        {
            unitOfWork.AngkatanRepository.Insert(angkatan);
            unitOfWork.Save();
        }

        public void UpdateAngkatan(t_angkatan angkatan)
        {
            unitOfWork.AngkatanRepository.Update(angkatan);
            unitOfWork.Save();
        }

        public void DeleteAngkatan(int id)
        {
            var angkatan = unitOfWork.AngkatanRepository.GetByID(id);
            unitOfWork.AngkatanRepository.Delete(angkatan);
            unitOfWork.Save();
        }

        public List<t_participant_angkatan> GetAllPesertaAngkatan(int angkatanId)
        {
            return unitOfWork.PesertaAngkatanRepository.Get(pesertaAngkatan => pesertaAngkatan.id_angkatan == angkatanId).ToList();
        }

        public void AddAllPesertaAngkatan(PesertaAngkatanCreate pesertaAngkatanCreate)
        {
            foreach (var item in pesertaAngkatanCreate.SelectedPeserta)
            {
                t_participant_angkatan pesertaAngkatan = new t_participant_angkatan()
                {
                    id_angkatan = pesertaAngkatanCreate.id_angkatan,
                    id_participant = item
                };

                unitOfWork.PesertaAngkatanRepository.Insert(pesertaAngkatan);
            }

            unitOfWork.Save();
        }

        public void AddPesertaAngkatan(t_participant_angkatan pesertaAngkatan)
        {
            unitOfWork.PesertaAngkatanRepository.Insert(pesertaAngkatan);
            unitOfWork.Save();
        }

        public void DeletePesertaAngkatan(int id)
        {
            var pesertaAngkatan = unitOfWork.PesertaAngkatanRepository.GetByID(id);
            unitOfWork.PesertaAngkatanRepository.Delete(pesertaAngkatan);
            unitOfWork.Save();
        }

        public List<String> GetAllGenerasi()
        {
            return unitOfWork.PesertaRepository.GetAllGenerasi();
        }

        public List<String> GetAllStatus()
        {
            return unitOfWork.PesertaRepository.GetAllStatus();
        }

        public List<t_participant> GetPesertaNotInAngkatan(string generasi, string status)
        {
            return unitOfWork.PesertaRepository.GetPesertaNotInAngkatan(generasi, status);
        }

        public void Dispose()
        {
            unitOfWork.Dispose();
        }

    }
}