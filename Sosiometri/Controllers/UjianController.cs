using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Sosiometri.Filters;
using Sosiometri.Models;
using Sosiometri.Service;
using Sosiometri.ViewModels;

namespace Sosiometri.Controllers
{
    public class UjianController : Controller
    {
        private UjianService ujianService = new UjianService();
        //
        // GET: /Ujian/

        public ActionResult Index()
        {
            var items = ujianService.GetAllAngkatan();
            return View(items);
        }

        public ActionResult Blok(int angkatanId)
        {
            t_angkatan angkatan = ujianService.GetAngkatanById(angkatanId);
            @ViewBag.angkatan = angkatan;


            var items = ujianService.GetAllBlok(angkatan.id);
            return View(items);
        }

        public ActionResult Materi(int blokId)
        {
            var blok = ujianService.GetBlok(blokId);
            ViewBag.blok = blok;
            var materis = ujianService.GetAllMateri(blokId);
            return View(materis);
        }


        [SessionExpire]
        public ActionResult Ujian(int materiId)
        {
            t_materi materi = ujianService.GetMateri(materiId);

            ViewBag.materi = materi;
            t_ujian existing = ujianService.GetUjianByAngkatanMateriId(materi.t_blok.id_angkatan.Value, materi.id);
            Ujian item = new Ujian();
            if (existing != null)
            {
                item.id = existing.id;
                item.id_angkatan = existing.id_angkatan.Value;
                item.id_materi = existing.id_materi.Value;
                item.JamMulai = existing.mulai.HasValue ? existing.mulai.Value.ToString("HH:mm") : string.Empty;
                item.JamSelesai = existing.selesai.HasValue ? existing.selesai.Value.ToString("HH:mm") : string.Empty;
                item.Mulai = existing.mulai;
                item.Selesai = existing.selesai;
            }
            return View(item);
        }

        [SessionExpire]
        [HttpPost]
        public ActionResult Ujian(int materiId, Ujian item)
        {
            t_materi materi = ujianService.GetMateri(materiId);
            try
            {
                ModelState.Clear();

                ViewBag.materi = materi;
                if (ModelState.IsValid)
                {

                    if (item != null)
                    {
                        int hh = 0, mm = 0;
                        if (string.Format("{0}", item.JamMulai).Contains(':'))
                        {
                            string[] temp = item.JamMulai.Split(':');
                            int.TryParse(temp[0], out hh);
                            int.TryParse(temp[1], out mm);
                            item.Mulai = item.Mulai.Value.AddHours(hh).AddMinutes(mm);
                        }

                        hh = 0; mm = 0;
                        if (string.Format("{0}", item.JamSelesai).Contains(':'))
                        {
                            string[] temp = item.JamSelesai.Split(':');
                            int.TryParse(temp[0], out hh);
                            int.TryParse(temp[1], out mm);
                            item.Selesai = item.Selesai.Value.AddHours(hh).AddMinutes(mm);
                        }

                        if (item.Selesai < item.Mulai)
                        {
                            ModelState.AddModelError(string.Empty, "Range tanggal mulai dan tanggal selesai salah. pastikan Tanggal Selesai lebih besar dari Tanggal Mulai");
                        }
                    }

                    int id = item.id;
                    t_ujian existing = ujianService.GetUjianByAngkatanMateriId(materi.t_blok.id_angkatan.Value, materi.id);
                    if (existing != null)
                    {

                        existing.mulai = item.Mulai;
                        existing.selesai = item.Selesai;
                        string blok;
                        if (!ujianService.ExistSchedule(materi.id_blok.Value, existing, out blok, existing.id))
                        {
                            ujianService.Update(existing);
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, string.Format("Range tanggal mulai dan tanggal selesai sudah digunakan oleh {0}", blok));
                            return View(item);
                        }
                    }
                    else
                    {
                        t_ujian ujian = new t_ujian();
                        ujian.id_materi = materi.id;
                        ujian.id_angkatan = materi.t_blok.id_angkatan;
                        ujian.mulai = item.Mulai;
                        ujian.selesai = item.Selesai;
                        string blok;
                        if (!ujianService.ExistSchedule(materi.id_blok.Value, ujian, out blok))
                        {
                            ujianService.Add(ujian);
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, string.Format("Range tanggal mulai dan tanggal selesai sudah digunakan oleh {0}", blok));
                            return View(item);
                        }
                    }
                    return RedirectToAction("Materi", new { blokId = materi.t_blok.id });
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }
            return View(item);
        }

        //
        // GET: /Ujian/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /Ujian/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Ujian/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Ujian/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /Ujian/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /Ujian/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Ujian/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
