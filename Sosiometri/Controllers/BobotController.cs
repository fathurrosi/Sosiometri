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
    public class BobotController : Controller
    {
        private BobotService bobotService = new BobotService();
        //
        // GET: /Bobot/

        public ActionResult Index()
        {
            var items = bobotService.GetAllAngkatan();
            return View(items);
        }

        public ActionResult Delete(int angkatanId, int id)
        {
            bobotService.Delete(id);
            return RedirectToAction("Bobot", new { angkatanId = angkatanId });
        }


        public ActionResult Bobot(int angkatanId)
        {
            t_angkatan angkatan = bobotService.GetAngkatanById(angkatanId);
            @ViewBag.angkatan = angkatan;

            var items = bobotService.GetBobotByAngkatan(angkatanId);
            return View(items);
        }



        public ActionResult Edit(int angkatanId, int id)
        {
            var item = bobotService.GetByID(id);
            ViewBag.angkatan = item.t_angkatan;

            Bobot Bobot = new Bobot()
            {
                bobot_kelompok_besar = item.bobot_kelompok_besar.HasValue ? item.bobot_kelompok_besar.Value : 0,
                bobot_kelompok_kecil = item.bobot_kelompok_kecil.HasValue ? item.bobot_kelompok_kecil.Value : 0,
                bobot_kelompok_sedang = item.bobot_kelompok_sedang.HasValue ? item.bobot_kelompok_sedang.Value : 0,
                id_angkatan = item.id_angkatan
            };

            return View(Bobot);
        }

        [HttpPost]
        public ActionResult Edit(int angkatanId, int id, Bobot bobot)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    t_bobot existing = bobotService.GetByID(id);
                    if (bobot.bobot_kelompok_besar + bobot.bobot_kelompok_kecil + bobot.bobot_kelompok_sedang != 100)
                    {
                        ModelState.AddModelError(string.Empty, "Total bobot ( kecil + sedang + besar ) harus mencapai 100");
                    }
                    else
                    {
                        existing.bobot_kelompok_besar = bobot.bobot_kelompok_besar;
                        existing.bobot_kelompok_kecil = bobot.bobot_kelompok_kecil;

                        existing.id_angkatan = angkatanId;
                        existing.bobot_kelompok_sedang = bobot.bobot_kelompok_sedang;


                        bobotService.Update(existing);
                        return RedirectToAction("Bobot", new { angkatanId = angkatanId });
                    }
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var angkatan = bobotService.GetAngkatanById(angkatanId);
            ViewBag.angkatan = angkatan;

            return View(bobot);
        }

        [SessionExpire]
        public ActionResult Create(int angkatanId)
        {
            var angkatan = bobotService.GetAngkatanById(angkatanId);
            ViewBag.angkatan = angkatan;

            return View();
        }

        [SessionExpire]
        [HttpPost]
        public ActionResult Create(int angkatanId, Bobot item)
        {
            try
            {
                //var errors = ModelState.Values.SelectMany(v => v.Errors);
                if (ModelState.IsValid)
                {

                    if (item.bobot_kelompok_besar + item.bobot_kelompok_kecil + item.bobot_kelompok_sedang != 100)
                    {
                        ModelState.AddModelError(string.Empty, "Total bobot ( kecil + sedang + besar ) harus mencapai 100");
                    }
                    else
                    {
                        t_bobot Bobot = new t_bobot();
                        Bobot.id = item.id.HasValue ? item.id.Value : 0;
                        Bobot.bobot_kelompok_sedang = item.bobot_kelompok_sedang;
                        Bobot.bobot_kelompok_kecil = item.bobot_kelompok_kecil;

                        Bobot.id_angkatan = angkatanId;
                        Bobot.bobot_kelompok_besar = item.bobot_kelompok_besar;

                        bobotService.Add(Bobot);
                        return RedirectToAction("Bobot", new { angkatanId = angkatanId });
                    }

                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var angkatan = bobotService.GetAngkatanById(angkatanId);
            ViewBag.angkatan = angkatan;

            return View(item);
        }

    }
}
