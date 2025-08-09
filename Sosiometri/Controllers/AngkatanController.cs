using Sosiometri.Filters;
using Sosiometri.Models;
using Sosiometri.Service;
using Sosiometri.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sosiometri.Controllers
{
    [SessionExpire]
    public class AngkatanController : Controller
    {
        private AngkatanService angkatanService = new AngkatanService();

        //
        // GET: /Angkatan/

        public ActionResult Index()
        {
            var angkatans = angkatanService.GetAllAngkatan();
            return View(angkatans);
        }

        //
        // GET: /Angkatan/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Angkatan/Create

        [HttpPost]
        public ActionResult Create(t_angkatan angkatan)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    angkatanService.AddAngkatan(angkatan);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }
            return View(angkatan);
        }

        //
        // GET: /Angkatan/Edit/5

        public ActionResult Edit(int id)
        {
            var angkatan = angkatanService.GetAngkatan(id);
            return View(angkatan);
        }

        //
        // POST: /Angkatan/Edit/5

        [HttpPost]
        public ActionResult Edit(t_angkatan angkatan)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    angkatanService.UpdateAngkatan(angkatan);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }
            return View(angkatan);
        }

        //
        // GET: /Angkatan/Delete/5

        public ActionResult Delete(int id)
        {
            try
            {
                angkatanService.DeleteAngkatan(id);
            }
            catch (Exception)
            {

            }
            return RedirectToAction("Index");
        }

        //
        // GET: /Angkatan/Peserta/5

        public ActionResult Peserta(int angkatanId)
        {
            var angkatan = angkatanService.GetAngkatan(angkatanId);
            ViewBag.angkatan = angkatan;
            var pesertaAngkatans = angkatanService.GetAllPesertaAngkatan(angkatanId);
            return View(pesertaAngkatans);
        }

        //
        // GET: /Angkatan/PesertaCreate

        public ActionResult PesertaCreate(int angkatanId)
        {
            var angkatan = angkatanService.GetAngkatan(angkatanId);
            ViewBag.angkatan = angkatan;

            List<String> generasis = angkatanService.GetAllGenerasi();
            ViewBag.Generasis = new SelectList(generasis);

            List<String> statuses = angkatanService.GetAllStatus();
            ViewBag.Statuses = new SelectList(statuses);

            var pesertas = angkatanService.GetPesertaNotInAngkatan(string.Empty, string.Empty);
            PesertaAngkatanCreate pesertaAngkatanCreate = new PesertaAngkatanCreate()
            {
                id_angkatan = angkatanId,
                Pesertas = pesertas
            };

            return View(pesertaAngkatanCreate);
        }

        [HttpPost]
        public ActionResult PesertaCreate(int angkatanId, PesertaAngkatanCreate pesertaAngkatanCreate)
        {
            try
            {
                if (ModelState.IsValid && pesertaAngkatanCreate.SelectedPeserta != null)
                {
                    angkatanService.AddAllPesertaAngkatan(pesertaAngkatanCreate);
                    return RedirectToAction("Peserta", new { angkatanId = angkatanId });
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var angkatan = angkatanService.GetAngkatan(angkatanId);
            ViewBag.angkatan = angkatan;

            List<String> generaris = angkatanService.GetAllGenerasi();
            ViewBag.Generasis = new SelectList(generaris);

            List<String> statuses = angkatanService.GetAllStatus();
            ViewBag.Statuses = new SelectList(statuses);

            var pesertas = angkatanService.GetPesertaNotInAngkatan(pesertaAngkatanCreate.generasi, pesertaAngkatanCreate.status);

            //List<PesertaView> pList = new List<PesertaView>();
            //foreach (var item in pesertas)
            //{
            //    pList.Add(new PesertaView(item));
            //}
            pesertaAngkatanCreate.id_angkatan = angkatanId;
            pesertaAngkatanCreate.Pesertas = pesertas;

            return View(pesertaAngkatanCreate);
        }

        //
        // GET: /Angkatan/PesertaDelete/5

        public ActionResult PesertaDelete(int angkatanId, int id)
        {
            angkatanService.DeletePesertaAngkatan(id);
            return RedirectToAction("Peserta", new { angkatanId = angkatanId });
        }

    }
}
