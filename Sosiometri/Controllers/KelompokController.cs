using Sosiometri.Filters;
using Sosiometri.Models;
using Sosiometri.Service;
using Sosiometri.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;

namespace Sosiometri.Controllers
{
    [SessionExpire]
    public class KelompokController : Controller
    {
        private KelompokService kelompokService = new KelompokService();

        [HttpPost]
        [ValidateInput(false)]
        public FileResult Export(string hdnHtml)
        {
            string head = @"<head>
                            <meta charset=""utf-8"" />
                            <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"" />
                            <title></title></head>";

            var str = string.Format(@"<!DOCTYPE html><html lang=""en"" >{1}<body>{0}</body></html>", hdnHtml.Replace("<input class=\"form-control input-sm\" aria-controls=\"mydatatable\" type=\"search\" placeholder=\"\">", "<input class=\"form-control input-sm\" aria-controls=\"mydatatable\" type=\"search\" placeholder=\"\" />"), head);
            //var s = HtmlToBytes(str);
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
        //
        // GET: /Kelompok/

        public ActionResult Index()
        {
            var angkatans = kelompokService.GetAllAngkatan();
            return View(angkatans);
        }

        //
        //
        // GET: /Kelompok/Blok/5

        public ActionResult Blok(int angkatanId)
        {
            var angkatan = kelompokService.GetAngkatan(angkatanId);
            ViewBag.angkatan = angkatan;
            var bloks = kelompokService.GetAllBlok(angkatanId);
            return View(bloks);
        }

        //
        // GET: /Kelompok/BlokCreate

        public ActionResult BlokCreate(int angkatanId)
        {
            var angkatan = kelompokService.GetAngkatan(angkatanId);
            ViewBag.angkatan = angkatan;

            return View();
        }

        //
        // POST: /Kelompok/BlokCreate

        [HttpPost]
        public ActionResult BlokCreate(int angkatanId, t_blok blok)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    blok.id_angkatan = angkatanId;
                    kelompokService.AddBlok(blok);
                    return RedirectToAction("Blok", new { angkatanId = angkatanId });
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var angkatan = kelompokService.GetAngkatan(angkatanId);
            ViewBag.angkatan = angkatan;

            return View(blok);
        }

        //
        // GET: /Kelompok/BlokEdit/5

        public ActionResult BlokEdit(int angkatanId, int id)
        {
            var blok = kelompokService.GetBlok(id);
            ViewBag.angkatan = blok.t_angkatan;
            return View(blok);
        }

        //
        // POST: /Kelompok/BlokEdit/5

        [HttpPost]
        public ActionResult BlokEdit(int angkatanId, int id, t_blok blok)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    blok.id_angkatan = angkatanId;
                    kelompokService.UpdateBlok(blok);
                    return RedirectToAction("Blok", new { angkatanId = angkatanId });
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var angkatan = kelompokService.GetAngkatan(angkatanId);
            ViewBag.angkatan = angkatan;

            return View(blok);
        }

        //
        // GET: /Kelompok/BlokDelete/5

        public ActionResult BlokDelete(int angkatanId, int id)
        {
            kelompokService.DeleteBlok(id);
            return RedirectToAction("Blok", new { angkatanId = angkatanId });
        }

        //
        // GET: /Kelompok/Materi/5

        public ActionResult Materi(int blokId)
        {
            var blok = kelompokService.GetBlok(blokId);
            ViewBag.blok = blok;
            var materis = kelompokService.GetAllMateri(blokId);
            return View(materis);
        }

        //
        // GET: /Kelompok/MateriCreate

        public ActionResult MateriCreate(int blokId)
        {
            var blok = kelompokService.GetBlok(blokId);
            ViewBag.blok = blok;
            return View();
        }

        //
        // POST: /kelompok/MateriCreate

        [HttpPost]
        public ActionResult MateriCreate(int blokId, t_materi materi)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    materi.id_blok = blokId;
                    kelompokService.AddMateri(materi);
                    return RedirectToAction("Materi", new { blokId = blokId });
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var blok = kelompokService.GetBlok(blokId);
            ViewBag.blok = blok;

            return View(materi);
        }

        //
        // GET: /Kelompok/MateriEdit/5

        public ActionResult MateriEdit(int blokId, int id)
        {
            var materi = kelompokService.GetMateri(id);
            ViewBag.blok = materi.t_blok;
            return View(materi);
        }

        //
        // POST: /Kelompok/MateriEdit/5

        [HttpPost]
        public ActionResult MateriEdit(int blokId, int id, t_materi materi)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    kelompokService.UpdateMateri(materi);
                    return RedirectToAction("Materi", new { blokId = blokId });
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var blok = kelompokService.GetBlok(blokId);
            ViewBag.blok = blok;

            return View(materi);
        }

        //
        // GET: /Kelompok/MateriDelete/5

        public ActionResult MateriDelete(int blokId, int id)
        {
            kelompokService.DeleteMateri(id);
            return RedirectToAction("Materi", new { blokId = blokId });
        }

        //
        // GET: /Kelompok/Kelompok/5

        public ActionResult Kelompok(int materiId)
        {
            var materi = kelompokService.GetMateri(materiId);
            ViewBag.materi = materi;
            var kelompoks = kelompokService.GetAllKelompok(materiId);
            return View(kelompoks);
        }

        //
        // GET: /Kelompok/KelompokCreate

        public ActionResult KelompokCreate(int materiId)
        {
            var materi = kelompokService.GetMateri(materiId);
            ViewBag.materi = materi;
            return View();
        }

        //
        // POST: /kelompok/KelompokCreate

        [HttpPost]
        public ActionResult KelompokCreate(int materiId, t_kelompok kelompok)
        {
            var materi = kelompokService.GetMateri(materiId);
            try
            {
                if (ModelState.IsValid)
                {
                    kelompok.id_angkatan = materi.t_blok.id_angkatan;
                    kelompok.id_materi = materiId;
                    kelompokService.AddKelompok(kelompok);
                    return RedirectToAction("Kelompok", new { materiId = materiId });
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }


            ViewBag.materi = materi;

            return View(kelompok);
        }

        //
        // GET: /Kelompok/KelompokEdit/5

        public ActionResult KelompokEdit(int materiId, int id)
        {
            var kelompok = kelompokService.GetKelompok(id);
            ViewBag.materi = kelompok.t_materi;
            return View(kelompok);
        }

        //
        // POST: /Kelompok/KelompokEdit/5

        [HttpPost]
        public ActionResult KelompokEdit(int materiId, int id, t_kelompok kelompok)
        {
            var materi = kelompokService.GetMateri(materiId);
            try
            {
                if (ModelState.IsValid)
                {
                    kelompok.id_angkatan = materi.t_blok.id_angkatan;
                    kelompok.id_materi = materiId;

                    kelompokService.UpdateKelompok(kelompok);
                    return RedirectToAction("Kelompok", new { materiId = materiId });
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            ViewBag.materi = materi;

            return View(kelompok);
        }

        //
        // GET: /Kelompok/KelompokDelete/5

        public ActionResult KelompokDelete(int materiId, int id)
        {
            kelompokService.DeleteKelompok(id);
            return RedirectToAction("kelompok", new { materiId = materiId });
        }

        //
        // GET: /Kelompok/Peserta/5

        public ActionResult Peserta(int kelompokId)
        {
            var kelompok = kelompokService.GetKelompok(kelompokId);
            ViewBag.kelompok = kelompok;
            var pesertaKelompoks = kelompokService.GetAllPesertaKelompok(kelompokId);
            return View(pesertaKelompoks);
        }

        //
        // GET: /Kelompok/PesertaCreate
        public ActionResult PesertaCreate(int kelompokId)
        {
            var kelompok = kelompokService.GetKelompok(kelompokId);
            ViewBag.kelompok = kelompok;



            List<String> generaris = kelompokService.GetAllGenerasi();
            ViewBag.Generasis = new SelectList(generaris);

            List<String> statuses = kelompokService.GetAllStatus();
            ViewBag.Statuses = new SelectList(statuses);

            var pesertas = kelompokService.GetPesertaNotInKelompok(kelompok.id_angkatan.Value, kelompokId, "", "");

            PesertaKelompokCreate pesertaKelompokCreate = new PesertaKelompokCreate()
            {
                id_kelompok = kelompokId,
                Pesertas = pesertas
            };

            return View(pesertaKelompokCreate);
        }

        //
        // POST: /Kelompok/PesertaCreate
        [HttpPost]
        public ActionResult PesertaCreate(int kelompokId, PesertaKelompokCreate pesertaKelompokCreate)
        {
            try
            {
                if (ModelState.IsValid && pesertaKelompokCreate.SelectedPeserta != null)
                {
                    kelompokService.AddAllPesertaKelompok(pesertaKelompokCreate);
                    return RedirectToAction("Peserta", new { kelompokId = kelompokId });
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var kelompok = kelompokService.GetKelompok(kelompokId);
            ViewBag.kelompok = kelompok;

            List<String> generaris = kelompokService.GetAllGenerasi();
            ViewBag.Generasis = new SelectList(generaris);

            List<String> statuses = kelompokService.GetAllStatus();
            ViewBag.Statuses = new SelectList(statuses);

            var pesertas = kelompokService.GetPesertaNotInKelompok(kelompok.id_angkatan.Value, kelompokId, pesertaKelompokCreate.generasi, pesertaKelompokCreate.status);

            pesertaKelompokCreate.id_kelompok = kelompokId;
            pesertaKelompokCreate.Pesertas = pesertas;

            return View(pesertaKelompokCreate);
        }

        //
        // GET: /Kelompok/PesertaDelete/5

        public ActionResult PesertaDelete(int kelompokId, int id)
        {
            kelompokService.DeletePesertaKelompok(id);
            return RedirectToAction("Peserta", new { kelompokId = kelompokId });
        }

    }
}
