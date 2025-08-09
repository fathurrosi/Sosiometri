using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.ViewModels;

namespace Sosiometri.Repository
{
    public class MateriRepository : GenericRepository<t_materi>
    {
        public MateriRepository(SosiometriEntities context)
            : base(context)
        {
        }

        public List<t_materi> GetAllMateriByAgkatan(int angkatanId)
        {
            List<t_materi> items = (from t in context.t_materi
                                    join b in context.t_blok on t.id_blok equals b.id
                                    where b.id_angkatan == angkatanId
                                    select t).ToList();
            return items;
        }

        public List<t_blok> GetProgressPelaksanaBlok()
        {
            var ujianLost = (from t in context.t_ujian
                             select t).ToList();
            t_ujian jadwal = ujianLost.OrderByDescending(t => t.mulai).FirstOrDefault();

            var temps = (from t in context.t_blok
                         select t).ToList();

            return temps.Where(t => (jadwal == null ? true : t.id_angkatan == jadwal.id_angkatan)).ToList();
        }

        public List<ProgressPelaksaanSosiomteri> GetProgressPelaksaanSosiomteri()
        {
            /*
SELECT b.id IdBlok ,b.nama AS NamaBlok, m.id IdMateri, m.nama AS  NamaMateri, u.mulai, u.selesai FROM t_materi m
JOIN t_blok b ON m.id_blok = b.id
LEFT JOIN t_ujian u ON u.id_materi = m.id
WHERE  u.mulai IS NOT NULL OR u.selesai IS NOT NULL
ORDER BY u.mulai ASC , u.selesai ASC 

            
SELECT  * FROM t_ujian
ORDER BY mulai desc
             */

            var ujianLost = (from t in context.t_ujian
                             select t).ToList();
            t_ujian jadwal = ujianLost.OrderByDescending(t => t.mulai).FirstOrDefault();

            List<ProgressPelaksaanSosiomteri> results = new List<ProgressPelaksaanSosiomteri>();
            var temps = (from m in context.t_materi
                         join b in context.t_blok on m.id_blok equals b.id

                         select new
                         {
                             b.id_angkatan,
                             IdMateri = m.id,
                             NamaMateri = m.nama,
                             IdBlok = b.id,
                             NamaBlok = b.nama
                         }).ToList();

            var items = temps.Where(t => (jadwal == null ? true : t.id_angkatan == jadwal.id_angkatan)).ToList();
            items.ForEach(t =>
            {
                var ujianItem = ujianLost.Where(e => e.id_materi == t.IdMateri).FirstOrDefault();

                results.Add(
                new ProgressPelaksaanSosiomteri()
                {
                    IdBlok = t.IdBlok,
                    NamaBlok = t.NamaBlok,
                    IdMateri = t.IdMateri,
                    NamaMateri = t.NamaMateri,
                    Mulai = (ujianItem != null ? ujianItem.mulai : (DateTime?)null),
                    Selesai = (ujianItem != null ? ujianItem.selesai : (DateTime?)null)
                });
            });
            return results;
        }
    }
}