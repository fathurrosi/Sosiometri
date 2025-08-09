using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.UnitWork;
using Sosiometri.Util;

namespace Sosiometri.Service
{
    public class PesertaService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();

        public List<t_participant> GetAllParticipant()
        {
            return unitOfWork.PesertaRepository.GetAllParticipant();
        }

        public int Delete(int id)
        {
            int result = 0;
            try
            {
                var participant = unitOfWork.PesertaRepository.GetByID(id);
                if (participant != null)
                {
                    unitOfWork.PesertaRepository.Delete(participant);
                    unitOfWork.Save();
                    result = 1;
                }
                else result = 0;
            }
            catch (Exception)
            {
                result = -1;
            }
            return result;
        }

        public t_participant GetPeserta(int id)
        {
            return unitOfWork.PesertaRepository.GetByID(id);
        }

        public t_participant GetByUsername(string username)
        {
            return unitOfWork.PesertaRepository.GetByUsername(username);
        }

        public void AddPeserta(t_participant peserta)
        {
            peserta.created_by = Utilities.GetCurrentUsername();
            peserta.created_date = DateTime.Now;
            unitOfWork.PesertaRepository.Insert(peserta);
            unitOfWork.Save();
        }
        public void UpdatePeserta(t_participant peserta)
        {
            peserta.updated_by = Utilities.GetCurrentUsername();
            peserta.updated_date = DateTime.Now;
            unitOfWork.PesertaRepository.Update(peserta);
            unitOfWork.Save();
        }

        public void TambahPeserta(t_participant peserta)
        {
            peserta.created_by = Utilities.GetCurrentUsername();
            peserta.created_date = DateTime.Now;
            unitOfWork.PesertaRepository.Insert(peserta);
            unitOfWork.Save();
        }
    }
}