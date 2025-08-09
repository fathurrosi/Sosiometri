using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.ViewModels;

namespace Sosiometri.Repository
{
    public class UjianRepository : GenericRepository<t_ujian>
    {
        public UjianRepository(SosiometriEntities context)
            : base(context)
        {
        }

        public List<Ujian> GetUjian(int angkatanId)
        {
            List<Ujian> list = new List<Ujian>();
            //        SELECT m.*, u.id, u.id_angkatan FROM t_ujian u
            //INNER JOIN  t_materi m ON m.id = u.id_materi
            var items = (from t in context.t_ujian
                         join m in context.t_materi on t.id_materi equals m.id
                         where t.id_angkatan == angkatanId
                         select new
                         {
                             t.id_materi,
                             id_ujian = t.id,
                             nama_materi = m.nama
                         }).ToList();
            items.ForEach(t =>
            {
                list.Add(new Ujian()
                {
                    id = t.id_ujian,
                    id_angkatan = angkatanId,
                    NameMateri = t.nama_materi
                });
            });

            return list;
        }

        public bool ExistShcedule(int id_blok, t_ujian item, int id_ujian, out string validationMessage)
        {

            var items = (from u in context.t_ujian
                         join m in context.t_materi on u.id_materi equals m.id
                         join b in context.t_blok on m.id_blok equals b.id
                         where m.id_blok != id_blok
                                 && (
                                 (u.mulai > item.mulai && u.selesai < item.mulai) ||
                                 (u.mulai < item.selesai && u.selesai > item.selesai) ||
                                  (item.mulai > u.mulai && item.selesai < u.mulai) ||
                                  (item.mulai < u.selesai && item.selesai > u.selesai)
                                 )
                            && (id_ujian > 0 ? u.id != id_ujian : true)
                         select new
                         {
                             Materi = m.nama,
                             Blok = b.nama,
                             u.mulai,
                             u.selesai
                         }).ToList();

            var t = items.FirstOrDefault();
            if (items.Count > 0)
                validationMessage = string.Format("{0}, Meteri : {1} , Range : [{2:d MMM yyyy HH:mm} - {3:d MMM yyyy HH:mm}]", t.Blok, t.Materi, t.mulai, t.selesai);
            else
            {
                validationMessage = string.Empty;
            }
            return items.Count > 0;

        }
    }
}