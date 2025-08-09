using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.UnitWork;

namespace Sosiometri.Service
{
    public class BobotService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();


        public t_bobot GetByID(int id)
        {
            return unitOfWork.BobotRepository.GetByID(id);
        }

        public List<t_bobot> GetBobotByAngkatan(int id_angkatan)
        {
            return unitOfWork.BobotRepository.Get(t => t.id_angkatan == id_angkatan).ToList();
        }


        public List<t_bobot> GetAll()
        {
            return unitOfWork.BobotRepository.Get().ToList();
        }

        public t_angkatan GetAngkatanById(int angkatanId)
        {
            return unitOfWork.AngkatanRepository.GetByID(angkatanId);
        }

        public List<t_angkatan> GetAllAngkatan()
        {
            return unitOfWork.AngkatanRepository.Get().ToList();
        }


        internal void Add(t_bobot item)
        {
            unitOfWork.BobotRepository.Insert(item);
            unitOfWork.Save();
        }

        internal void Update(t_bobot item)
        {
            unitOfWork.BobotRepository.Update(item);
            unitOfWork.Save();
        }

        internal void Delete(int id)
        {
            unitOfWork.BobotRepository.Delete(id);
            unitOfWork.Save();
        }

    }
}