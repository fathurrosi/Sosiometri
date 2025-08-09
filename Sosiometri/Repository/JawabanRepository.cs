using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.ViewModels;

namespace Sosiometri.Repository
{
    public class NilaiKelompokRepository : GenericRepository<t_participant_nilai_kelompok>
    {
        public NilaiKelompokRepository(SosiometriEntities context)
            : base(context)
        {
        }

        public List<Angkatan> GetAngkatanList()
        {
            List<Angkatan> results = new List<Angkatan>();
            var items = (from t in context.t_participant_nilai_unsur
                         join a in context.t_angkatan on t.id_angkatan equals a.id
                         group t.nilai_sosiometri_unsur by new { t.id_angkatan }

                             into g
                             select new { id_angkatan = g.Key.id_angkatan, nilai = g.Max() }).OrderByDescending(t => t.nilai).ToList();



            if (items.Count > 0)
            {
                var temps = context.t_angkatan.ToList();


                temps.ForEach(t =>
                {
                    decimal nilai = items.Where(e => e.id_angkatan == t.id).Select(e => e.nilai).FirstOrDefault();
                    results.Add(new Angkatan() { id = t.id, nama = t.nama, periode_mulai = t.periode_mulai, periode_selesai = t.periode_selesai, nilai = nilai });
                });
            }

            return results;
        }

        public List<DataBarChart> GetGrafikNilaiKelompok(int angkatanId)
        {
            List<DataBarChart> results = new List<DataBarChart>();
            //SELECT COUNT(1) AS _x, nilai_sosiometri_kelompok AS _y
            //FROM t_participant_nilai_kelompok
            //GROUP BY _y
            //ORDER BY _y DESC


            //var items = (from t in context.t_participant_nilai_kelompok
            //             where t.id_angkatan == angkatanId
            //             group t.nilai_sosiometri_kelompok by new { t.nilai_sosiometri_kelompok }

            //                 into g
            //                 select new { jumlah = g.Count(), nilai = g.Key.nilai_sosiometri_kelompok }).OrderByDescending(t => t.jumlah).ToList();

            var items = (from t in context.t_participant_nilai_kelompok
                         join p in context.t_participant on t.id_participant equals p.id
                         where t.id_angkatan == angkatanId
                         select new { Nama = p.participant_name, Nilai = t.nilai_sosiometri_kelompok }).ToList();
            if (items != null)
            {
                items.ForEach(t =>
                {
                    //var list = items.Where(e => e.jumlah == t).Select(e => e.nilai).ToList();
                    results.Add(new DataBarChart(string.Format("{0}", t.Nama), (double)t.Nilai));
                });
            }

            // Generate random data

            //var visits = 10;

            //for (int i = 1; i < 30; i++)
            //{
            //    //visits += Math.round((Math.random() < 0.5 ? 1 : -1) * Math.random() * 10);
            //    //visits = i;
            //    //data.push({
            //    //    date: new Date(2018, 0, i),
            //    //    name: "name" + i,
            //    //    value: visits
            //    //});

            //    results.Add(new DataPoint() { date = new DateTime(2018, 1, i), name = "name" + i.ToString(), value = visits });
            //}


            return results;
        }

        public List<NilaiPeserta> GetPesertaTidakHadir(int angkatanId, int materiId)
        {
            var list = (from t in context.t_participant_nilai
                        join u in context.t_ujian on t.id_ujian equals u.id

                        select new { t.penilai, t.id_kelompok, u.id_materi }).Distinct().ToList();

            List<NilaiPeserta> results = new List<NilaiPeserta>();
            var items = (from tpk in context.t_participant_kelompok
                         join k in context.t_kelompok on tpk.id_kelompok equals k.id
                         join p in context.t_participant on tpk.id_participant equals p.id
                         join m in context.t_materi on k.id_materi equals m.id
                         select new
                         {
                             NamaPeserta = p.participant_name,
                             NamaKelompok = k.nama,
                             id_kelompok = tpk.id_kelompok.Value,
                             id_participant = tpk.id_participant.Value,
                             k.id_materi,
                             NamaMateri = m.nama
                         }).ToList();

            if (items.Count > 0)
            {
                items.ForEach(t =>
                {
                    // jika tidak pernah menjawab
                    if (list.Where(e => e.id_kelompok == t.id_kelompok && e.id_materi == t.id_materi && e.penilai == t.id_participant).Count() == 0)
                    {
                        // masukan ke daftar bolos
                        results.Add(new NilaiPeserta()
                        {
                            KelompokId = t.id_kelompok,
                            PesertaId = t.id_participant,
                            NamaPeserta = t.NamaPeserta,
                            NamaKelompok = t.NamaKelompok,
                            MateriId = t.id_materi.Value,
                            NameMateri = t.NamaMateri
                        });
                    }
                });
            }
            return results;
        }


        public List<NilaiPeserta> GetNilaiSosiometriUnsur(int angkatanId)
        {
            List<NilaiPeserta> results = new List<NilaiPeserta>();
            var items = (from t in context.t_participant_nilai_unsur
                         join p in context.t_participant on t.id_participant equals p.id
                         join k in context.t_kelompok on t.id_kelompok equals k.id
                         join u in context.t_unsur on t.id_unsur equals u.id
                         join x in context.t_ujian on t.id_ujian equals x.id
                         select new
                         {
                             Nilai = t.nilai_sosiometri_unsur,
                             NamaPeserta = p.participant_name,
                             NamaKelompok = k.nama,
                             t.id_participant,
                             t.id_kelompok,

                             UnsurId = t.id_unsur,
                             NamaUnsur = u.nama,
                             BobotUnsur = t.bobot_unsur,
                             MateriId = x.t_materi == null ? 0 : x.t_materi.id,
                             NameMateri = x.t_materi == null ? "" : x.t_materi.nama
                         }).ToList();

            if (items.Count > 0)
            {
                items.ForEach(t =>
                {
                    results.Add(new NilaiPeserta()
                    {
                        KelompokId = t.id_kelompok,
                        Nilai = t.Nilai,
                        PesertaId = t.id_participant,
                        NamaPeserta = t.NamaPeserta,
                        NamaKelompok = t.NamaKelompok,
                        UnsurId = t.UnsurId,
                        NamaUnsur = t.NamaUnsur,
                        BobotUnsur = t.BobotUnsur,
                        MateriId = t.MateriId,
                        NameMateri = t.NameMateri
                    });
                });
            }
            return results;
        }
        public List<NilaiPeserta> GetNilaiSosiometriKelompok(int angkatanId)
        {
            List<NilaiPeserta> results = new List<NilaiPeserta>();
            var items = (from t in context.t_participant_nilai_kelompok
                         join p in context.t_participant on t.id_participant equals p.id
                         join k in context.t_kelompok on t.id_kelompok equals k.id
                         select new
                         {
                             Nilai = t.nilai_sosiometri_kelompok,
                             NamaPeserta = p.participant_name,
                             NamaKelompok = k.nama,
                             t.id_participant,
                             t.id_kelompok
                         }).ToList();



            if (items.Count > 0)
            {
                items.ForEach(t =>
                {
                    results.Add(new NilaiPeserta()
                    {
                        KelompokId = t.id_kelompok,
                        Nilai = t.Nilai,
                        PesertaId = t.id_participant,
                        NamaPeserta = t.NamaPeserta,
                        NamaKelompok = t.NamaKelompok
                    });
                });
            }
            return results;
        }
    }
    public class NilaiUnsurRepository : GenericRepository<t_participant_nilai_unsur>
    {
        public NilaiUnsurRepository(SosiometriEntities context)
            : base(context)
        {
        }

        public decimal GetNilaiTerbaik()
        {
            //SELECT MAX( nilai_sosiometri_unsur) FROM t_participant_nilai_unsur
            return context.t_participant_nilai_unsur.Max(t => t.nilai_sosiometri_unsur);
        }


    }
    public class JawabanRepository : GenericRepository<t_participant_nilai>
    {
        public JawabanRepository(SosiometriEntities context)
            : base(context)
        {
        }

        public int GetTotalPesertaTertinggiAngkatan(int angkatanId)
        {
            //            SELECT SUM(nilai) nilai, id_ujian,id_participant,id_unsur, id_angkatan FROM t_participant_nilai
            //GROUP BY id_ujian,id_participant,id_unsur,id_angkatan
            //ORDER BY nilai DESC 

            var items = (from t in context.t_participant_nilai
                         where t.id_angkatan == angkatanId
                         group t.nilai by new { t.id_ujian, t.id_kelompok, t.id_participant, t.id_unsur, t.id_angkatan }

                             into g
                             select new { id_ujian = g.Key.id_ujian, id_kelompok = g.Key.id_kelompok, id_participant = g.Key.id_participant, id_unsur = g.Key.id_unsur, id_angkatan = g.Key.id_angkatan, nilai = g.Sum() }).OrderByDescending(t => t.nilai).ToList();
            var item = items.FirstOrDefault();
            if (item != null)
            {
                var results = (from t in context.t_participant_nilai
                               where t.id_angkatan == item.id_angkatan &&
                               t.id_ujian == item.id_ujian &&
                               t.id_kelompok == item.id_kelompok &&
                               t.id_unsur == item.id_unsur
                               select new { t.id_participant }).Distinct().ToList();

                return results.Count;
            }
            else return 0;
        }

        public List<t_participant_nilai> GetNilaiTertinggiAngkatan(int angkatanId)
        {
            //            SELECT SUM(nilai) nilai, id_ujian,id_participant,id_unsur, id_angkatan FROM t_participant_nilai
            //GROUP BY id_ujian,id_participant,id_unsur,id_angkatan
            //ORDER BY nilai DESC 

            var items = (from t in context.t_participant_nilai
                         where t.id_angkatan == angkatanId
                         group t.nilai by new { t.id_ujian, t.id_kelompok, t.id_participant, t.id_unsur, t.id_angkatan }
                             into g
                             select new { id_ujian = g.Key.id_ujian, id_kelompok = g.Key.id_kelompok, id_participant = g.Key.id_participant, id_unsur = g.Key.id_unsur, id_angkatan = g.Key.id_angkatan, nilai = g.Sum() }).OrderByDescending(t => t.nilai).ToList();

            var item = items.FirstOrDefault();
            if (item != null)
            {
                var results = (from t in context.t_participant_nilai
                               where t.id_angkatan == item.id_angkatan &&
                               t.id_ujian == item.id_ujian &&
                                    t.id_kelompok == item.id_kelompok &&
                               t.id_participant == item.id_participant &&
                               t.id_unsur == item.id_unsur
                               select t).ToList();

                return results;
            }
            else return new List<t_participant_nilai>();
        }

        public List<t_participant_nilai> GetJawaban(int angkatanId, int id_unsur, int id_materi)
        {
            var items = (from t in context.t_participant_nilai
                         join u in context.t_ujian on t.id_ujian equals u.id
                         where t.id_angkatan == angkatanId &&
                         (id_unsur > 0 ? t.id_unsur == id_unsur : true) &&
                         (id_materi > 0 ? u.id_materi == id_materi : true)
                         select t).Distinct().ToList();

            return items;
        }

        /// <summary>
        ///  hanya untuk mendapatkan nilai yang kelompoknya sudah diset di participant kelompok
        /// </summary>
        /// <param name="angkatanId"></param>
        /// <param name="kelompokId"></param>
        /// <returns></returns>
        public List<t_participant_nilai> GetJawaban(int angkatanId, int kelompokId)
        {

            var items = (from t in context.t_participant_nilai
                         join k in context.t_kelompok on t.id_angkatan equals k.id_angkatan
                         join ak in context.t_participant_kelompok on k.id equals ak.id_kelompok
                         where t.id_angkatan == angkatanId && (kelompokId > 0 ? t.id_kelompok == kelompokId : true)
                         select t).Distinct().ToList();

            return items;
        }
    }
}