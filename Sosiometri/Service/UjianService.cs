using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.UnitWork;

namespace Sosiometri.Service
{
    public class UjianService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();

        public t_ujian GetUjianByAngkatanMateriId(int angkatanId, int materiId)
        {
            return unitOfWork.UjianRepository.Get(t => t.id_angkatan == angkatanId && t.id_materi == materiId).FirstOrDefault();
        }
        public t_ujian GetByID(int id)
        {
            return unitOfWork.UjianRepository.GetByID(id);
        }
        public List<t_ujian> GetAll()
        {
            return unitOfWork.UjianRepository.Get().ToList();
        }

        public t_angkatan GetAngkatanById(int angkatanId)
        {
            return unitOfWork.AngkatanRepository.GetByID(angkatanId);
        }

        public t_blok GetBlok(int blokId)
        {
            return unitOfWork.BlokRepository.GetByID(blokId);
        }

        public List<t_blok> GetAllBlok(int angkatanId)
        {
            return unitOfWork.BlokRepository.Get(blok => blok.id_angkatan == angkatanId).ToList();
        }


        public t_materi GetMateri(int materiId)
        {
            return unitOfWork.MateriRepository.GetByID(materiId);
        }
        public List<t_materi> GetAllMateri(int blokId)
        {
            return unitOfWork.MateriRepository.Get(materi => materi.id_blok == blokId).ToList();
        }


        public List<t_angkatan> GetAllAngkatan()
        {
            return unitOfWork.AngkatanRepository.Get().ToList();
        }
        internal bool ExistSchedule(int id_blok, t_ujian item, out string blok, int id_ujian = 0)
        {
            //return unitOfWork.UjianRepository.Get(t => t.id_angkatan == t.id_angkatan && t.t_materi.id_blok == id_blok &&
            //       ((t.mulai > item.mulai && t.selesai < item.mulai) || (t.mulai < item.selesai && t.selesai > item.selesai))
            //       && (id_ujian > 0 ? t.id != id_ujian : true)
            //       ).ToList().Count() > 0;

            return unitOfWork.UjianRepository.ExistShcedule(id_blok, item, id_ujian, out blok);
        }
        internal void Add(t_ujian item)
        {
            unitOfWork.UjianRepository.Insert(item);
            unitOfWork.Save();
        }
        internal void Update(t_ujian item)
        {
            unitOfWork.UjianRepository.Update(item);
            unitOfWork.Save();
        }

        internal void Delete(int id)
        {
            unitOfWork.UjianRepository.Delete(id);
            unitOfWork.Save();
        }

    }
}