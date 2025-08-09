using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.UnitWork;

namespace Sosiometri.Service
{
    public class UnsurService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();


        public t_unsur GetByID(int id)
        {
            return unitOfWork.UnsurRepository.GetByID(id);
        }
        public List<t_unsur> GetAll()
        {
            return unitOfWork.UnsurRepository.Get().ToList();
        }

        public Nullable<int> GetTotalBobot(int idAngkatan)
        {
            return unitOfWork.UnsurRepository.Get().Where(t => t.id_angkatan == idAngkatan).Sum(t => t.bobot);
        }
        public List<t_sub_unsur> GetAllSubunsur(int unsurId)
        {
            return unitOfWork.UnsurRepository.GetByID(unsurId).t_sub_unsur.ToList();
        }

        public List<t_unsur> GetAllUnsurByAngkatan(int idAngkatan)
        {
            return unitOfWork.UnsurRepository.Get().Where(t => t.id_angkatan == idAngkatan).ToList();
        }

        public t_angkatan GetAngkatanById(int angkatanId)
        {
            return unitOfWork.AngkatanRepository.GetByID(angkatanId);
        }

        public List<t_angkatan> GetAngkatan()
        {
            return unitOfWork.AngkatanRepository.Get().ToList();
        }

        internal void AddUnsur(t_unsur unsur)
        {
            unitOfWork.UnsurRepository.Insert(unsur);
            unitOfWork.Save();
        }

        internal void Update(t_unsur unsur)
        {
            unitOfWork.UnsurRepository.Update(unsur);
            unitOfWork.Save();
        }

        internal void Delete(int id)
        {
            t_unsur item = unitOfWork.UnsurRepository.GetByID(id);
            List<int> keys = item.t_sub_unsur.Select(t => t.id).ToList();
            keys.ForEach(t =>
            {
                unitOfWork.SubUnsurRepository.Delete(t);
            });

            unitOfWork.UnsurRepository.Delete(id);
            unitOfWork.Save();
        }


        #region SUB UNSUR
        internal void AddSubUnsur(t_sub_unsur item)
        {
            unitOfWork.SubUnsurRepository.Insert(item);
            unitOfWork.Save();
        }
        internal void SubUpdate(t_sub_unsur item)
        {
            unitOfWork.SubUnsurRepository.Update(item);
            unitOfWork.Save();
        }
        internal void SubDelete(int id)
        {
            unitOfWork.SubUnsurRepository.Delete(id);
            unitOfWork.Save();
        }
        public bool IsExistSubUnsurName(int id_unsur, string name)
        {
            return unitOfWork.SubUnsurRepository.Get(t => t.nama == name && t.id_unsur == id_unsur).Count() > 0;
        }

        public bool IsExistSubUnsurName(int id_unsur, int id_sub_unsur, string name)
        {
            return unitOfWork.SubUnsurRepository.Get(t => t.nama == name && t.id_unsur == id_unsur && t.id != id_sub_unsur).Count() > 0;
        }
        public t_sub_unsur GetSubByID(int id)
        {
            return unitOfWork.SubUnsurRepository.GetByID(id);
        }
        public List<t_sub_unsur> GetAllSub()
        {
            return unitOfWork.SubUnsurRepository.Get().ToList();
        }
        #endregion
    }
}