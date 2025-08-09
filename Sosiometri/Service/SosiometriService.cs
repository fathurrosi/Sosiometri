using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.UnitWork;
using Sosiometri.Util;
using Sosiometri.ViewModels;

namespace Sosiometri.Service
{
    public class SosiometriService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();

        public t_angkatan GetAngkatan(int id)
        {
            return unitOfWork.AngkatanRepository.GetByID(id);
        }

        public List<Angkatan> GetAllAngkatan()
        {
            return unitOfWork.NilaiKelompokRepository.GetAngkatanList();
        }
        public List<t_kelompok> GetAllKelompok()
        {
            return unitOfWork.KelompokRepository.Get().ToList();
        }


        public t_angkatan GetAngkatanById(int angkatanId)
        {
            return unitOfWork.AngkatanRepository.GetByID(angkatanId);
        }

        public List<t_kelompok> GetKelompoks(List<int> kelompokIdList)
        {
            return unitOfWork.KelompokRepository.Get(t => kelompokIdList.Contains(t.id)).ToList();
        }


        public List<t_unsur> GetUnsurByAngkatan(int angkatanId)
        {
            return unitOfWork.UnsurRepository.Get(t => t.id_angkatan == angkatanId).ToList();
        }

        public List<t_materi> GetMateriByAngkatan(int angkatanId)
        {
            return unitOfWork.MateriRepository.GetAllMateriByAgkatan(angkatanId);

        }


        public List<t_sub_unsur> GetSubUnsurByAngkatan(int angkatanId)
        {
            List<int> keys = unitOfWork.UnsurRepository.Get(t => t.id_angkatan == angkatanId).Select(t => t.id).ToList();
            return unitOfWork.SubUnsurRepository.Get(t => keys.Contains(t.id_unsur.Value)).ToList();
        }

        internal t_participant GetPeserta(string username)
        {
            return unitOfWork.PesertaRepository.GetByUsername(username);
        }
        internal List<t_participant> GetPesertaByAngkatan(int angkatanId)
        {
            return unitOfWork.PesertaRepository.GetPesertaByAngkatan(angkatanId);
        }
        internal t_kelompok GetKelompokByPeserta(List<int> kelompokIdList, int participantID)
        {
            return unitOfWork.PesertaRepository.GetKelompok(kelompokIdList, participantID);
        }

        internal List<t_participant> GetPesertaByKelompok(int id_kelompok, int participantID)
        {
            return unitOfWork.PesertaRepository.GetPesertaByKelompok(id_kelompok, participantID);
        }

        public List<Ujian> GetUjian(int angkatanId)
        {
            return unitOfWork.UjianRepository.GetUjian(angkatanId);
        }

        //internal List<t_participant_nilai> GetJawaban(int angkatanId, int kelompokId, int penilai)
        //{
        //    return unitOfWork.JawabanRepository.Get(t => t.id_angkatan == angkatanId && t.id_kelompok == kelompokId && t.penilai == penilai).ToList();
        //}

        internal List<t_participant_nilai> GetJawaban(int angkatanId, int unsurId, int materiId)
        {
            //List<int> id_ujianList = unitOfWork.UjianRepository.Get(t => t.id_materi == id_materi).Select(t => t.id).Distinct().ToList();
            //return unitOfWork.JawabanRepository.Get(t => t.id_angkatan == angkatanId &&
            //    (id_unsur > 0 ? t.id_unsur == id_unsur : true) &&
            //    (id_ujianList.Count >0 ? id_ujianList.Contains( t.id_ujian.Value) : true)
            //    ).ToList();

            return unitOfWork.JawabanRepository.GetJawaban(angkatanId, unsurId, materiId);
        }

        internal List<NilaiPeserta> GetPesertaTidakHadir(int angkatanId, int materiId)
        {
            return unitOfWork.NilaiKelompokRepository.GetPesertaTidakHadir(angkatanId, materiId);
        }

        internal List<NilaiPeserta> GetNilaiSosiometriUnsur(int angkatanId)
        {
            return unitOfWork.NilaiKelompokRepository.GetNilaiSosiometriUnsur(angkatanId);
        }

        internal List<NilaiPeserta> GetNilaiSosiometriKelompok(int angkatanId)
        {
            return unitOfWork.NilaiKelompokRepository.GetNilaiSosiometriKelompok(angkatanId);
        }

        internal List<t_participant_nilai> GetNilaiTertinggi(int angkatanId)
        {
            return unitOfWork.JawabanRepository.GetNilaiTertinggiAngkatan(angkatanId);
        }

        internal int GetTotalPesertaTertinggiAngkatan(int angkatanId)
        {
            return unitOfWork.JawabanRepository.GetTotalPesertaTertinggiAngkatan(angkatanId);
        }
        public List<DataBarChart> GetGrafikNilaiKelompok(int angkatanId)
        {
            return unitOfWork.NilaiKelompokRepository.GetGrafikNilaiKelompok(angkatanId);
        }
        public void GenerateNilaiSosiometri(int angkatanId)
        {
            t_angkatan angkatan = GetAngkatan(angkatanId);

            List<t_unsur> unsurList = GetUnsurByAngkatan(angkatanId);
            List<t_participant> pesertaAngkatanList = GetPesertaByAngkatan(angkatanId);
            List<t_kelompok> kelompokList = angkatan.t_kelompok.ToList();

            t_bobot bobotAngkatan = angkatan.t_bobot.FirstOrDefault();
            if (bobotAngkatan == null)
            {
                throw new Exception("Bobot kelompok belom diset");
            }

            List<t_participant_nilai_kelompok> nilaiKelompokList = new List<t_participant_nilai_kelompok>();
            List<t_participant_nilai_unsur> nilaiUnsurList = new List<t_participant_nilai_unsur>();
            t_participant_nilai_kelompok nilaiKelompok;
            t_participant_nilai_unsur nilaiUnsur;
            List<t_participant_nilai> jawabans = GetJawaban(angkatanId, 0);
            List<int> KelompokIdList = jawabans.Select(t => t.id_kelompok.Value).Distinct().ToList();
            foreach (int kId in KelompokIdList)
            {
                List<int> PesertaIdList = jawabans.Where(t => t.id_kelompok == kId).Select(t => t.id_participant.Value).Distinct().ToList();
                if (PesertaIdList.Count == 0)
                {
                    continue;
                }
                foreach (int pId in PesertaIdList)
                {
                    t_participant participant = pesertaAngkatanList.Where(t => t.id == pId).FirstOrDefault();
                    List<int> unsurIdLIst = jawabans.Where(t => t.id_participant == pId && t.id_kelompok == kId).Select(t => t.id_unsur.Value).Distinct().ToList();
                    List<decimal> NILAI_SOSIOMETRI_LIST = new List<decimal>();
                    foreach (int uId in unsurIdLIst)
                    {
                        /*************************************************
                         * hitung nilai sosiometri unsur
                         ***************************************************/
                        #region "hitung nilai sosiometri unsur"
                        int id_ujian = jawabans.Where(t => t.id_participant == pId && t.id_unsur == uId && t.id_kelompok == kId).Select(t => t.id_ujian.Value).FirstOrDefault();
                        List<int> abcList = jawabans.Where(t => t.id_participant == pId && t.id_unsur == uId && t.id_kelompok == kId).Select(t => t.id_sub_unsur.Value).Distinct().ToList();
                        nilaiUnsur = new t_participant_nilai_unsur();
                        nilaiUnsur.jumlah_peserta = PesertaIdList.Count;
                        nilaiUnsur.jumlah_sub_unsur = abcList.Count;
                        nilaiUnsur.id_unsur = uId;
                        nilaiUnsur.id_participant = pId;
                        nilaiUnsur.id_angkatan = angkatanId;
                        nilaiUnsur.id_ujian = id_ujian;
                        nilaiUnsur.id_kelompok = kId;
                        //jumlah pernilai
                        nilaiUnsur.nilai1 = jawabans.Where(t => t.id_participant == pId && t.id_unsur == uId && t.id_kelompok == kId && t.nilai == 5).Count();
                        nilaiUnsur.nilai2 = jawabans.Where(t => t.id_participant == pId && t.id_unsur == uId && t.id_kelompok == kId && t.nilai == 4).Count();
                        nilaiUnsur.nilai3 = jawabans.Where(t => t.id_participant == pId && t.id_unsur == uId && t.id_kelompok == kId && t.nilai == 3).Count();
                        nilaiUnsur.nilai4 = jawabans.Where(t => t.id_participant == pId && t.id_unsur == uId && t.id_kelompok == kId && t.nilai == 2).Count();
                        nilaiUnsur.nilai5 = jawabans.Where(t => t.id_participant == pId && t.id_unsur == uId && t.id_kelompok == kId && t.nilai == 1).Count();

                        //rumus : =(( (5*(G23+L23+Q23)) + (4*(F23+K23+P23)) + (3*(E23+J23+O23)) + (2*(D23+I23+N23)) + (1*(C23+H23+M23)) )/3)/9
                        decimal nilaiTotal = (5 * nilaiUnsur.nilai5) + (4 * nilaiUnsur.nilai4) + (3 * nilaiUnsur.nilai3) + (2 * nilaiUnsur.nilai2) + (1 * nilaiUnsur.nilai1);
                        nilaiUnsur.skor_unsur = (nilaiTotal / (decimal)nilaiUnsur.jumlah_sub_unsur) / (decimal)(nilaiUnsur.jumlah_peserta - 1);
                        t_unsur unsurItem = unsurList.Where(t => t.id == uId).FirstOrDefault();
                        nilaiUnsur.bobot_unsur = unsurItem == null ? 0 : (decimal)unsurItem.bobot.Value / 100;

                        nilaiUnsur.nilai_sosiometri_unsur = nilaiUnsur.skor_unsur * nilaiUnsur.bobot_unsur;
                        if (nilaiUnsur.skor_unsur <= 0 || nilaiUnsur.nilai_sosiometri_unsur <= 0)
                        {
                            decimal temp = nilaiUnsur.bobot_unsur;
                        }

                        nilaiUnsurList.Add(nilaiUnsur);
                        #endregion
                        NILAI_SOSIOMETRI_LIST.Add(nilaiUnsur.nilai_sosiometri_unsur);
                    }

                    /*************************************************
                     * hitung nilai sosiometri kelas
                     ***************************************************/
                    #region "hitung nilai sosiometri kelas"
                    nilaiKelompok = new t_participant_nilai_kelompok();
                    nilaiKelompok.bobot_kelompok = 0;
                    nilaiKelompok.id_kelompok = kId;
                    nilaiKelompok.id_angkatan = angkatanId;
                    t_kelompok kelompok = kelompokList.Where(t => t.id == kId).FirstOrDefault();
                    if (bobotAngkatan != null)
                    {
                        decimal bk =
                            kelompok.tipe_kelompok == 3 ? bobotAngkatan.bobot_kelompok_besar.Value :
                            kelompok.tipe_kelompok == 2 ? bobotAngkatan.bobot_kelompok_sedang.Value :
                            kelompok.tipe_kelompok == 1 ? bobotAngkatan.bobot_kelompok_kecil.Value :
                            0;
                        //dalam persen
                        nilaiKelompok.bobot_kelompok = bk / 100;
                    }

                    //rumus : =((C27+R27+AG27)/3)*$G$3
                    nilaiKelompok.jumlah_nilai_sosiometri_unsur = NILAI_SOSIOMETRI_LIST.Sum();
                    nilaiKelompok.jumlah_unsur = NILAI_SOSIOMETRI_LIST.Count;

                    decimal NILAI_SOSIOMETRI_KELAS_PESERTA = (nilaiKelompok.jumlah_nilai_sosiometri_unsur / (decimal)nilaiKelompok.jumlah_unsur) * nilaiKelompok.bobot_kelompok;
                    nilaiKelompok.id_participant = pId;

                    nilaiKelompok.nilai_sosiometri_kelompok = NILAI_SOSIOMETRI_KELAS_PESERTA;
                    nilaiKelompok.id_kelompok = kelompok.id;
                    nilaiKelompokList.Add(nilaiKelompok);
                    #endregion
                }


            }

            nilaiUnsurList.ForEach(t =>
            {

                var existItem = unitOfWork.NilaiUnsurRepository.Get(e => e.id_angkatan == t.id_angkatan && e.id_kelompok == t.id_kelompok &&
                    e.id_participant == t.id_participant && e.id_ujian == t.id_ujian && e.id_unsur == t.id_unsur).FirstOrDefault();
                if (existItem != null)
                {
                    existItem.skor_unsur = t.skor_unsur;
                    existItem.nilai_sosiometri_unsur = t.nilai_sosiometri_unsur;
                    existItem.bobot_unsur = t.bobot_unsur;
                    existItem.jumlah_peserta = t.jumlah_peserta;
                    existItem.nilai1 = t.nilai1;
                    existItem.nilai2 = t.nilai2;
                    existItem.nilai3 = t.nilai3;
                    existItem.nilai4 = t.nilai4;
                    existItem.nilai5 = t.nilai5;
                    existItem.jumlah_sub_unsur = t.jumlah_sub_unsur;
                    existItem.updated_date = DateTime.Now;
                    existItem.updated_by = Utilities.GetCurrentUsername();
                    unitOfWork.NilaiUnsurRepository.Update(existItem);
                }
                else
                {
                    t.created_date = DateTime.Now;
                    t.created_by = Utilities.GetCurrentUsername();
                    unitOfWork.NilaiUnsurRepository.Insert(t);
                }
            });
            //unitOfWork.Save();

            nilaiKelompokList.ForEach(t =>
            {
                var existItem = unitOfWork.NilaiKelompokRepository.Get(e => e.id_angkatan == t.id_angkatan && e.id_kelompok == t.id_kelompok
                    && e.id_participant == t.id_participant).FirstOrDefault();
                if (existItem != null)
                {
                    existItem.bobot_kelompok = t.bobot_kelompok;
                    existItem.jumlah_nilai_sosiometri_unsur = t.jumlah_nilai_sosiometri_unsur;
                    existItem.jumlah_unsur = t.jumlah_unsur;
                    existItem.nilai_sosiometri_kelompok = t.nilai_sosiometri_kelompok;
                    existItem.updated_date = DateTime.Now;
                    existItem.updated_by = Utilities.GetCurrentUsername();
                    unitOfWork.NilaiKelompokRepository.Update(existItem);
                }
                else
                {
                    t.created_date = DateTime.Now;
                    t.created_by = Utilities.GetCurrentUsername();
                    unitOfWork.NilaiKelompokRepository.Insert(t);
                }
            });
            unitOfWork.Save();
        }

        /// <summary>
        /// jika selectedKelompokId==0 maka yang di ambil adalah jawaban perangkatan bukan perkelompok
        /// </summary>
        /// <param name="angkatanId"></param>
        /// <param name="selectedKelompokId"></param>
        /// <returns></returns>
        internal List<t_participant_nilai> GetJawaban(int angkatanId, int selectedKelompokId)
        {
            return unitOfWork.JawabanRepository.Get(t => t.id_angkatan == angkatanId &&
               (selectedKelompokId > 0 ? t.id_kelompok == selectedKelompokId : true)).ToList();

            //return unitOfWork.JawabanRepository.GetJawaban(angkatanId, kelompokId);
        }

        internal void Simpan(List<t_participant_nilai> jList, int angkatanId, int kelompokId, int penilai)
        {
            foreach (t_participant_nilai item in jList)
            {
                t_participant_nilai existing = unitOfWork.JawabanRepository.Get(t =>
                    t.id_angkatan == item.id_angkatan &&
                    t.id_kelompok == item.id_kelompok &&
                    t.id_participant == item.id_participant &&
                    t.id_sub_unsur == item.id_sub_unsur &&
                    t.id_ujian == item.id_ujian &&
                    t.id_unsur == item.id_unsur &&
                    t.penilai == item.penilai).FirstOrDefault();
                if (existing != null)
                {
                    existing.penilai = item.nilai;
                    existing.updated_date = DateTime.Now;
                    unitOfWork.JawabanRepository.Update(existing);
                }
                else
                {
                    unitOfWork.JawabanRepository.Insert(item);
                }
            }


            int? ujianId = jList.Select(t => t.id_ujian).FirstOrDefault();
            t_participant_ujian ujian = unitOfWork.PersertaUjianRepository.Get(t => t.id_participant == penilai && t.id_ujian == ujianId).FirstOrDefault();
            if (ujian == null)
            {
                unitOfWork.PersertaUjianRepository.Insert(new t_participant_ujian() { status = 1, id_participant = penilai, id_ujian = ujianId });
            }
            unitOfWork.Save();

        }
    }
}