using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using Newtonsoft.Json;
using Rotativa.MVC;
using Sosiometri.Filters;
using Sosiometri.Models;
using Sosiometri.Service;
using Sosiometri.Util;
using Sosiometri.ViewModels;

namespace Sosiometri.Controllers
{
    public class SosiometriController : Controller
    {
        JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
        SosiometriService service = new SosiometriService();
        public ActionResult Grafik()
        {
            List<PesertaAngkatan> items = new List<PesertaAngkatan>();
            DashboardService service1 = new DashboardService();
            items = service1.GetJumlahPesertaAngkatan();
            return View(items);
        }

        public ActionResult Print()
        {
            var q = new ActionAsPdf﻿("Grafik");
            return q;
        }
        public ActionResult GrafikNilaiPeserta(int angkatanId)
        {
            var items = service.GetGrafikNilaiKelompok(angkatanId);
            ViewBag.DataBarCharts = JsonConvert.SerializeObject(items.ToArray(), _jsonSetting);
            return View();
        }

        //public static string AssemblyDirectory
        //{
        //    get
        //    {
        //        string codeBase = Assembly.GetExecutingAssembly().CodeBase;
        //        UriBuilder uri = new UriBuilder(codeBase);
        //        string path = Uri.UnescapeDataString(uri.Path);
        //        return Path.GetDirectoryName(path);
        //    }
        //}


        //public static Byte[] HtmlToBytes(string htmlText)
        //{
        //    Byte[] bytes;

        //    using (var ms = new MemoryStream())
        //    {
        //        using (var doc = new Document(PageSize.A4, 10, 10, 10, 10))
        //        {
        //            using (var writer = PdfWriter.GetInstance(doc, ms))
        //            {
        //                writer.CloseStream = false;
        //                doc.Open();
        //                using (var msHtml = new MemoryStream(Encoding.UTF8.GetBytes(htmlText)))
        //                {
        //                    XMLWorkerHelper.GetInstance().ParseXHtml(writer, doc, msHtml, Encoding.UTF8);
        //                }
        //            }
        //        }
        //        bytes = ms.ToArray();
        //    }

        //    return bytes;
        //}

        [HttpPost]
        [ValidateInput(false)]
        public FileResult Export(string hdnHtml)
        {
            string head = @"<head>
                            <meta charset=""utf-8"" />
                            <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"" />
                            <title></title></head>";

            var str = string.Format(@"<!DOCTYPE html><html lang=""en"" >{1}<body>{0}</body></html>", hdnHtml, head);
            //var s = HtmlToBytes(str);
            //var str2 = @"<table border=""1"" style=""width:100%""><tr><td>Jill</td><td>Smith</td><td>50</td></tr><tr><td>Eve</td><td>Jackson</td><td>94</td></tr></table>";
            //s = HtmlToBytes(str2);
            //var str3 = @"<tabl=""width:100%""><tr><td>Jill</td><td>Smith</td><td>50</td></tr><tr><td>Eve</td><td>Jackson</td><td>94</td></tr></table>";
            //s = HtmlToBytes(str3); //NULL HERE with corrupted html

            using (MemoryStream stream = new System.IO.MemoryStream())
            {
                StringReader sr = new StringReader(str);
                Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 20f, 0f);
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();
                var parser = XMLWorkerHelper.GetInstance();
                parser.ParseXHtml(writer, pdfDoc, sr);
                pdfDoc.Close();
                return File(stream.ToArray(), "application/pdf", string.Format("{0:dd MMM yyyy HHmmss}.pdf", DateTime.Now));
            }
        }

        public ActionResult Info()
        {
            string username = Sosiometri.Util.Utilities.GetCurrentUsername();
            if (username.Length == 0)
            {
                return RedirectToAction("Login", "User");
            }
            t_participant p = service.GetPeserta(username);
            @ViewBag.Message = TempData["ErrorMessage"];
            return View(p);
        }

        public ActionResult Angkatan()
        {
            List<Angkatan> items = service.GetAllAngkatan();
            return View(items);
        }

        [HttpPost]
        [SessionExpire]
        public ActionResult TidakHadir(int angkatanId, NilaiSosiometri item)
        {
            t_angkatan angkatan = service.GetAngkatan(angkatanId);
            item.AngkatanId = angkatanId;

            item.MateriList = service.GetMateriByAngkatan(angkatanId);

            //item.KelompokList = angkatan.t_kelompok.ToList();
            var temps = service.GetPesertaTidakHadir(angkatanId, item.MateriId);
            item.NilaiPesertaList = temps.Where(t => t.MateriId == item.MateriId).ToList();
            ViewBag.angkatan = angkatan;
            return View(item);
        }
        public ActionResult TidakHadir(int angkatanId)
        {
            NilaiSosiometri item = new NilaiSosiometri();
            t_angkatan angkatan = service.GetAngkatan(angkatanId);
            item.MateriList = service.GetMateriByAngkatan(angkatanId);

            item.AngkatanId = angkatanId;
            //item.KelompokList = angkatan.t_kelompok.ToList();
            ViewBag.angkatan = angkatan;
            var temps = service.GetPesertaTidakHadir(angkatanId, item.MateriId);
            item.NilaiPesertaList = temps.Where(t => t.MateriId == item.MateriId).ToList();

            return View(item);
        }

        [HttpPost]
        [SessionExpire]
        [ValidateInput(false)]
        public ActionResult NilaiPeserta(int angkatanId, NilaiSosiometri item, string command, string hdnHtml)
        {
            if (command == "hitung")
            {
                service.GenerateNilaiSosiometri(angkatanId);
                t_angkatan angkatan = service.GetAngkatan(angkatanId);
                item.AngkatanId = angkatanId;
                item.UnsurList = angkatan.t_unsur.ToList();
                item.MateriList = service.GetMateriByAngkatan(angkatanId);

                var temps = service.GetNilaiSosiometriUnsur(angkatanId);
                item.NilaiPesertaList = temps.Where(t => (item.MateriId > 0 ? t.MateriId == item.MateriId : true) &&
                    (item.UnsurId > 0 ? t.UnsurId == item.UnsurId : true)).ToList();
                ViewBag.angkatan = angkatan;

                return View(item);
            }
            else if (command == "export")
            {
                return Export(hdnHtml);
            }
            else
            {

                t_angkatan angkatan = service.GetAngkatan(angkatanId);
                item.AngkatanId = angkatanId;
                item.UnsurList = angkatan.t_unsur.ToList();
                item.MateriList = service.GetMateriByAngkatan(angkatanId);

                var temps = service.GetNilaiSosiometriUnsur(angkatanId);
                item.NilaiPesertaList = temps.Where(t => (item.MateriId > 0 ? t.MateriId == item.MateriId : true) &&
                    (item.UnsurId > 0 ? t.UnsurId == item.UnsurId : true)).ToList();
                ViewBag.angkatan = angkatan;

                return View(item);
            }
        }
        public ActionResult NilaiPeserta(int angkatanId)
        {
            NilaiSosiometri item = new NilaiSosiometri();
            item.MateriId = 0;
            item.UnsurId = 0;
            t_angkatan angkatan = service.GetAngkatan(angkatanId);
            item.AngkatanId = angkatanId;
            item.UnsurList = angkatan.t_unsur.ToList();
            item.MateriList = service.GetMateriByAngkatan(angkatanId);
            item.NilaiPesertaList = service.GetNilaiSosiometriUnsur(angkatanId);

            ViewBag.angkatan = angkatan;

            return View(item);
        }

        [HttpPost]
        [SessionExpire]
        [ValidateInput(false)]
        public ActionResult NilaiSosiometriKelas(int angkatanId, NilaiSosiometri item, string command, string hdnHtml)
        {
            if (command == "hitung")
            {
                service.GenerateNilaiSosiometri(angkatanId);
                t_angkatan angkatan = service.GetAngkatan(angkatanId);
                item.AngkatanId = angkatanId;
                item.KelompokList = angkatan.t_kelompok.ToList();
                var temps = service.GetNilaiSosiometriKelompok(angkatanId);
                item.NilaiPesertaList = temps.Where(t => item.KelompokId == 0 ? true : t.KelompokId == item.KelompokId).ToList();
                ViewBag.angkatan = angkatan;
                return View(item);
            }
            else if (command == "export")
            {
                return Export(hdnHtml);
            }
            else
            {
                t_angkatan angkatan = service.GetAngkatan(angkatanId);
                item.AngkatanId = angkatanId;
                item.KelompokList = angkatan.t_kelompok.ToList();
                var temps = service.GetNilaiSosiometriKelompok(angkatanId);
                item.NilaiPesertaList = temps.Where(t => t.KelompokId == item.KelompokId).ToList();
                ViewBag.angkatan = angkatan;
                return View(item);
            }

        }
        public ActionResult NilaiSosiometriKelas(int angkatanId)
        {
            NilaiSosiometri item = new NilaiSosiometri();
            t_angkatan angkatan = service.GetAngkatan(angkatanId);
            item.AngkatanId = angkatanId;
            item.KelompokList = angkatan.t_kelompok.ToList();

            ViewBag.angkatan = angkatan;

            item.NilaiPesertaList = service.GetNilaiSosiometriKelompok(angkatanId);

            return View(item);
        }

        public ActionResult Thanks()
        {
            string username = Sosiometri.Util.Utilities.GetCurrentUsername();
            if (username.Length == 0)
            {
                return RedirectToAction("Login", "User");
            }
            t_participant p = service.GetPeserta(username);
            return View(p);
        }

        #region SOAL UJIAN

        /*
User mengisi sosiometri kelas atau kelompok berdasarkan jadwal ujian pak, 
jadi saat user login maka cek ke table t_ujian, adakah jadwal ujian saat itu 
(cek field mulai dan field selesai), jika ada diperoleh nilai field id_materi, 
nah field id_materi ini merujuk ke table t_kelompok. Di table t_kelompok ada 
field tipe_kelompok yang menunjukkan apakah ini sosiometri kelompok kecil, 
kelompok sedang atau kelompok besar (kelas). Dari table t_kelompok ada field 
id_kelompok yang dirujuk oleh table t_participant_kelompok. Dari table t_participant_kelompok 
inilah diperoleh peserta yang satu kelompok dengan user login.

Sosiometri kelompok bukan 2x tetapi dinamis sesuai dengan jumlah jadwal ujian.
*/
        [SessionExpire]
        public ActionResult Index()
        {
            string username = Sosiometri.Util.Utilities.GetCurrentUsername();
            if (username.Length == 0)
            {
                return RedirectToAction("Login", "User");
            }

            t_participant p = service.GetPeserta(username);
            if (p == null)
            {
                return RedirectToAction("Login", "User");
            }

            t_participant_angkatan p_angkatan = p.t_participant_angkatan.FirstOrDefault();
            t_angkatan angkatan = p_angkatan.t_angkatan;
            if (angkatan == null)
            {
                return RedirectToAction("Login", "User");
            }
            @ViewBag.angkatan = angkatan;

            t_ujian ujian = angkatan.t_ujian.Where(t => t.mulai.Value <= DateTime.Now && DateTime.Now <= t.selesai.Value).OrderBy(t => t.mulai).FirstOrDefault();
            if (ujian == null)
            {
                TempData["ErrorMessage"] = "Saat ini anda tidak ada jadwal untuk mengisi SOSIOMETRI";
                return RedirectToAction("Info", "Sosiometri");
            }

            List<int> kelompokID = ujian.t_materi.t_kelompok.ToList().Select(t => t.id).ToList();

            List<t_participant> participantList = new List<t_participant>();

            t_kelompok kelompok = service.GetKelompokByPeserta(kelompokID, p.id);

            if (kelompok != null)
                participantList = service.GetPesertaByKelompok(kelompok.id, p.id);
            else
            {
                TempData["ErrorMessage"] = "Maaf Anda belom mempunyai KELAS maupun KELOMPOK";

                return RedirectToAction("Info", "Sosiometri");
            }

            List<PaticipantScore> pScoreList = new List<PaticipantScore>();

            List<t_unsur> unsurList = angkatan.t_unsur.ToList();
            List<t_sub_unsur> subUnsurList = service.GetSubUnsurByAngkatan(angkatan.id);
            List<t_participant_nilai> jawabanList = new List<t_participant_nilai>(); //service.GetJawaban(angkatan.id, kelompok.id, p.id);
            PaticipantScore ps = null;
            int counter = 1;
            foreach (t_participant pItem in participantList)
            {
                ps = new PaticipantScore();
                ps.Index = counter;
                ps.ParticipantId = pItem.id;
                ps.PaticipantName = pItem.participant_name;
                ps.JawabanList = jawabanList.Where(t => t.id_participant == pItem.id).ToList();
                // agar urut dari A - Z                
                ps.SubUnsurGroupList = subUnsurList.Select(t => t.nama).Distinct().OrderBy(t => t).ToList();
                ps.AngkatanId = angkatan.id;
                pScoreList.Add(ps);
                counter++;
            }

            LembarSosiometri item = new LembarSosiometri()
            {
                UnsurList = unsurList.OrderBy(t => t.id).ToList(),
                ParticipantList = participantList,
                SubUnsurList = subUnsurList,
                ParticipantScoreList = pScoreList,
                Kelompok = kelompok,
                Ujian = ujian
            };

            return View(item);
        }
        [SessionExpire]
        [HttpPost]
        public ActionResult Index(int angkatanId, LembarSosiometri item, FormCollection form)
        {
            //validasi
            string username = Sosiometri.Util.Utilities.GetCurrentUsername();
            t_angkatan angkatan = service.GetAngkatan(angkatanId);
            t_participant p = service.GetPeserta(username);
            t_participant_angkatan p_angkatan = p.t_participant_angkatan.FirstOrDefault();
            if (p_angkatan.id_angkatan.Value != angkatan.id)
            {
                ModelState.AddModelError(string.Empty, string.Format("Tidak dapat menyimpan. Anda bukan angkatan {0}", angkatan.nama));
            }

            t_ujian ujian = angkatan.t_ujian.Where(t => t.mulai.Value <= DateTime.Now && DateTime.Now <= t.selesai.Value).OrderBy(t => t.mulai).FirstOrDefault();
            if (ujian == null)
            {
                TempData["ErrorMessage"] = "Saat ini anda tidak ada jadwal untuk mengisi SOSIOMETRI";
                return RedirectToAction("Info", "Sosiometri");
            }

            List<int> kelompokID = ujian.t_materi.t_kelompok.ToList().Select(t => t.id).ToList();

            List<t_participant> participantList = new List<t_participant>();

            t_kelompok kelompok = service.GetKelompokByPeserta(kelompokID, p.id);

            if (kelompok != null)
                participantList = service.GetPesertaByKelompok(kelompok.id, p.id);
            else
            {
                TempData["ErrorMessage"] = "Maaf Anda belom mempunyai KELAS maupun KELOMPOK";

                return RedirectToAction("Info", "Sosiometri");
            }


            List<t_unsur> unsurList = angkatan.t_unsur.ToList();
            List<t_sub_unsur> subUnsurList = service.GetSubUnsurByAngkatan(angkatan.id);

            var itemToRemove = participantList.Where(t => t.username == username).FirstOrDefault();
            if (itemToRemove != null) participantList.Remove(itemToRemove);
            List<string> points = subUnsurList.Select(t => t.nama).Distinct().OrderBy(t => t).ToList();
            int totalPoint = points.Count;
            int totalParticipant = participantList.Count;
            int totalUnsur = unsurList.Count;

            // format
            // [participant]_[sub_unsur]_[unsur] --> [{0}_{1}_{2}", peserta.ParticipantId, s, unsur.id]
            //List<Dictionary<string, int>> results = new List<Dictionary<string, int>>();
            List<t_participant_nilai> jList = new List<t_participant_nilai>();
            t_participant_nilai jawab;
            foreach (string key in form.AllKeys)
            {
                if (!key.StartsWith("__"))
                {
                    jawab = new t_participant_nilai();
                    int value = 0;
                    int.TryParse(form[key], out value);
                    jawab.nilai = value;
                    jawab.penilai = p.id;
                    jawab.created_date = DateTime.Now;

                    string[] temps = key.Split('_');
                    int id_particippant = 0;
                    int id_unsur = 0;
                    int id_sub_unsur = 0;
                    string point = temps[1];
                    int.TryParse(temps[0], out id_particippant);
                    int.TryParse(temps[2], out id_unsur);
                    int.TryParse(temps[3], out id_sub_unsur);
                    jawab.id_participant = id_particippant;
                    jawab.id_unsur = id_unsur;
                    jawab.id_sub_unsur = id_sub_unsur;
                    //jawab.tipe_kegiatan = TIPE_KEGIATAN.KELAS.ToString();
                    jawab.id_angkatan = angkatanId;
                    jawab.id_kelompok = kelompok.id;
                    jawab.id_ujian = ujian.id;
                    jList.Add(jawab);
                }
            }

            if (jList.Count != totalParticipant * totalPoint * totalUnsur)
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. harus diisi semua");

                List<PaticipantScore> pScoreList = new List<PaticipantScore>();
                List<t_participant_nilai> jawabanList = jList;// service.GetJawaban(angkatan.id, kelompok.id, p.id);
                PaticipantScore ps = null;
                int counter = 1;
                foreach (t_participant pItem in participantList)
                {
                    ps = new PaticipantScore();
                    ps.Index = counter;
                    ps.ParticipantId = pItem.id;
                    ps.PaticipantName = pItem.participant_name;
                    ps.JawabanList = jawabanList.Where(t => t.id_participant == pItem.id).ToList();
                    // agar urut dari A - Z                    
                    ps.SubUnsurGroupList = subUnsurList.Select(t => t.nama).Distinct().OrderBy(t => t).ToList();
                    ps.AngkatanId = angkatan.id;
                    pScoreList.Add(ps);
                    counter++;
                }

                item.SubUnsurList = subUnsurList;
                item.ParticipantList = participantList;
                item.UnsurList = unsurList.OrderBy(t => t.id).ToList();
                item.ParticipantScoreList = pScoreList;
                item.Kelompok = kelompok;
                item.Ujian = ujian;
            }
            else
            {
                service.Simpan(jList, angkatanId, kelompok.id, p.id);
                return RedirectToAction("Thanks", "Sosiometri");
            }

            @ViewBag.angkatan = angkatan;

            return View(item);
        }
        #endregion
    }
}
