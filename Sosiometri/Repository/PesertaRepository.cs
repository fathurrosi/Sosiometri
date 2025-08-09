using Sosiometri.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.ViewModels;

namespace Sosiometri.Repository
{
    public class PesertaAngkatanRepository : GenericRepository<t_participant_angkatan>
    {
        public PesertaAngkatanRepository(SosiometriEntities context)
            : base(context)
        {
        }

        public List<PesertaAngkatan> GetPesertAngkatan()
        {

            //var items = (from t in context.t_participant_nilai_unsur
            //           join a in context.t_angkatan on t.id_angkatan equals a.id
            //           group t.nilai_sosiometri_unsur by new { t.id_angkatan }

            //               into g
            //               select new { id_angkatan = g.Key.id_angkatan, nilai = g.Max() }).OrderByDescending(t => t.nilai).ToList();

            List<t_angkatan> angkatans = context.t_angkatan.ToList();
            List<PesertaAngkatan> results = new List<PesertaAngkatan>();
            var items = (from t in context.t_participant_angkatan
                         group t.id_participant by new { t.id_angkatan }
                             into a
                             select new { JumlangPeserta = a.Count(), id_angkatan = a.Key.id_angkatan }
                                         ).ToList();

            angkatans.ForEach(t =>
            {
                int jumlahAngkatan = items.Where(e => e.id_angkatan == t.id).Select(e => e.JumlangPeserta).FirstOrDefault();
                results.Add(new PesertaAngkatan() { NamaAngkatan = t.nama, Periode = t.periode_mulai.Value, JumlahPeserta = jumlahAngkatan });
            });
            return results;
        }
    }

    public class PesertaRepository : GenericRepository<t_participant>
    {
        public PesertaRepository(SosiometriEntities context)
            : base(context)
        {
        }

        public List<String> GetAllGenerasi()
        {
            return context.t_participant.OrderBy(p => p.generation).Select(p => p.generation).Distinct().OrderBy(p => p).ToList();
        }

        public List<String> GetAllStatus()
        {
            return context.t_participant.OrderBy(p => p.status).Select(p => p.status).Distinct().OrderBy(p => p).ToList();
        }

        public List<t_participant> GetPesertaByAngkatan(int angkatanId)
        {
            List<t_participant> items = (from p in context.t_participant
                                         join pk in context.t_participant_angkatan on p.id equals pk.id_participant
                                         where pk.id_angkatan == angkatanId
                                         select p).ToList();

            return items;
        }

        public t_kelompok GetKelompok(List<int> kelompokIdList, int participantID)
        {
            t_kelompok kelompok = (from p in context.t_kelompok
                                   join pk in context.t_participant_kelompok on p.id equals pk.id_kelompok
                                   where kelompokIdList.Contains(pk.id_kelompok.Value) && pk.id_participant == participantID
                                   select p).FirstOrDefault();

            return kelompok;
        }

        public List<t_participant> GetPesertaByKelompok(int id_kelompok, int participantID)
        {
            List<t_participant> items = (from p in context.t_participant
                                         join pk in context.t_participant_kelompok on p.id equals pk.id_participant
                                         where pk.id_kelompok.Value == id_kelompok && pk.id_participant != participantID
                                         select p).ToList();

            return items;
        }

        public List<t_participant> GetPesertaNotInAngkatan(string generasi, string status)
        {
            //return context.t_participant.Where(p => (generasi == "" ? true : p.generation == generasi)
            //    && (status == "" ? true : p.status == status)
            //    && !context.t_participant_angkatan.Select(pk => pk.id_participant).Contains(p.id)).OrderBy(p => p.participant_name).ToList();
            string fG = string.Format("{0}", generasi);
            string fS = string.Format("{0}", status);
            List<int> keys = context.t_participant_angkatan.Select(pk => pk.id_participant.Value).Distinct().ToList();
            return context.t_participant.Where(t => (fG == "" ? true : t.generation == fG)
                && (fS == "" ? true : t.status == fS)
                && (!keys.Contains(t.id))
                ).ToList();

        }

        public List<t_participant> GetPesertaNotInKelompok(int id_angkatan, int id_kelompok, string generasi, string status)
        {
            string fG = string.Format("{0}", generasi);
            string fS = string.Format("{0}", status);
            //List<int> keys = context.t_participant_kelompok.Where(t => t.id_kelompok.Value == id_kelompok).Select(pk => pk.id_participant.Value).Distinct().ToList();
            List<int> keys = context.t_participant_kelompok.Select(pk => pk.id_participant.Value).Distinct().ToList();

            List<t_participant> items = (from p in context.t_participant
                                         join t in context.t_participant_angkatan on p.id equals t.id_participant.Value
                                         where t.id_angkatan == id_angkatan
                                         && (fG == "" ? true : p.generation == fG)
                                         && (fS == "" ? true : p.status == fS)
                                         && (!keys.Contains(p.id))
                                         select p).ToList();

            //return context.t_participant.Where(p => !context.t_participant_kelompok.Select(pk => pk.id_participant).Contains(p.id)).OrderBy(p => p.participant_name).ToList();

            return items;
        }

        public List<t_participant> GetAllParticipant()
        {
            return context.t_participant.ToList();
        }

        public t_participant GetByUsername(string username)
        {
            return context.t_participant.Where(t => t.username == username).FirstOrDefault();
        }
    }
}