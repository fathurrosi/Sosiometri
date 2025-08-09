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
    public class UnsurController : Controller
    {
        private UnsurService unsurService = new UnsurService();
        //private SubUnsurService subUnsurService = new SubUnsurService();
        //
        // GET: /Unsur/

        public ActionResult Index()
        {
            var items = unsurService.GetAngkatan();
            return View(items);
        }

        [SessionExpire]
        public ActionResult Unsur(int angkatanId)
        {
            var angkatan = unsurService.GetAngkatanById(angkatanId);
            ViewBag.angkatan = angkatan;
            var items = unsurService.GetAllUnsurByAngkatan(angkatan.id);
            return View(items);
        }

        public ActionResult Delete(int angkatanId, int id)
        {
            try
            {
                unsurService.Delete(id);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Unsur tidak bisa dihapus. Mohon sub unsur dihapus terlebih dahulu!");
            }
            ViewBag.ModelState = ModelState;
            return RedirectToAction("Unsur", new { angkatanId = angkatanId });
        }



        public ActionResult Edit(int angkatanId, int id)
        {
            var item = unsurService.GetByID(id);
            ViewBag.angkatan = item.t_angkatan;

            Unsur unsur = new Unsur()
            {
                Deskripsi = item.deskripsi,
                Nama = item.nama,
                id = item.id,
                id_angkatan = item.id_angkatan,
                Bobot = item.bobot.HasValue ? item.bobot.Value : 0
            };

            return View(unsur);
        }

        [HttpPost]
        public ActionResult Edit(int angkatanId, int id, Unsur unsur)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    int bobot = 0;
                    var temp = unsurService.GetTotalBobot(angkatanId);

                    id = unsur.id.HasValue ? unsur.id.Value : 0;

                    t_unsur existing = unsurService.GetByID(id);
                    bobot = (temp.HasValue ? temp.Value : 0) - (existing.bobot.HasValue ? existing.bobot.Value : 0);
                    if (bobot + unsur.Bobot > 100)
                    {
                        ModelState.AddModelError(string.Empty, "Bobot tidak boleh lebih dari 100");
                    }
                    else
                    {
                        existing.deskripsi = unsur.Deskripsi;
                        existing.nama = unsur.Nama;

                        existing.id_angkatan = angkatanId;
                        existing.bobot = unsur.Bobot;

                        unsurService.Update(existing);
                        return RedirectToAction("Unsur", new { angkatanId = angkatanId });
                    }
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var angkatan = unsurService.GetAngkatanById(angkatanId);
            ViewBag.angkatan = angkatan;

            return View(unsur);
        }

        [SessionExpire]
        public ActionResult Create(int angkatanId)
        {
            var angkatan = unsurService.GetAngkatanById(angkatanId);
            ViewBag.angkatan = angkatan;

            return View();
        }

        [SessionExpire]
        [HttpPost]
        public ActionResult Create(int angkatanId, Unsur item)
        {
            try
            {
                //var errors = ModelState.Values.SelectMany(v => v.Errors);
                if (ModelState.IsValid)
                {
                    int bobot = 0;
                    var temp = unsurService.GetTotalBobot(angkatanId);
                    bobot = temp.HasValue ? temp.Value : 0;
                    if (bobot + item.Bobot > 100)
                    {
                        ModelState.AddModelError(string.Empty, "Bobot tidak boleh lebih dari 100");
                    }
                    else
                    {
                        t_unsur unsur = new t_unsur();
                        unsur.id = item.id.HasValue ? item.id.Value : 0;
                        unsur.deskripsi = item.Deskripsi;
                        unsur.nama = item.Nama;

                        unsur.id_angkatan = angkatanId;
                        unsur.bobot = item.Bobot;

                        unsurService.AddUnsur(unsur);
                        return RedirectToAction("Unsur", new { angkatanId = angkatanId });
                    }

                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var angkatan = unsurService.GetAngkatanById(angkatanId);
            ViewBag.angkatan = angkatan;

            return View(item);
        }


        #region SUBUNSUR
        [SessionExpire]
        public ActionResult SubUnsur(int unsurId)
        {
            var unsurItem = unsurService.GetByID(unsurId);
            ViewBag.unsur = unsurItem;
            var angkatan = unsurService.GetAngkatanById(unsurItem.id_angkatan.Value);
            ViewBag.angkatan = angkatan;
            var items = unsurService.GetAllSubunsur(unsurId);
            return View(items);
        }

        [SessionExpire]
        public ActionResult SubCreate(int unsurId)
        {
            var unsur = unsurService.GetByID(unsurId);
            ViewBag.unsur = unsur;

            var angkatan = unsurService.GetAngkatanById(unsur.id_angkatan.Value);
            ViewBag.angkatan = angkatan;

            return View();
        }

        [SessionExpire]
        [HttpPost]
        public ActionResult SubCreate(int unsurId, SubUnsur item)
        {
            try
            {
                // kasih validasi B B C nya tidak boleh sama
                //var errors = ModelState.Values.SelectMany(v => v.Errors);
                if (ModelState.IsValid)
                {
                    t_sub_unsur t = new t_sub_unsur()
                    {
                        deskripsi = item.Deskripsi,
                        nama = item.Nama,
                        id = item.id.HasValue ? item.id.Value : 0,
                        id_unsur = unsurId
                    };

                    if (unsurService.IsExistSubUnsurName(unsurId, item.Nama))
                    {
                        ModelState.AddModelError(string.Empty, string.Format("Tidak dapat menyimpan. Sub Unsur dengan Nama : {0} sudah ada!<br /> Coba lagi, jika masih ada masalah coba hubungi System Administrator", item.Nama));
                    }
                    else
                    {
                        unsurService.AddSubUnsur(t);
                        return RedirectToAction("SubUnsur", new { unsurId = unsurId });
                    }

                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var unsur = unsurService.GetByID(unsurId);
            ViewBag.unsur = unsur;

            var angkatan = unsurService.GetAngkatanById(unsur.id_angkatan.Value);
            ViewBag.angkatan = angkatan;

            return View(item);
        }

        public ActionResult SubDelete(int unsurId, int id)
        {
            unsurService.SubDelete(id);
            return RedirectToAction("SubUnsur", new { unsurId = unsurId });
        }

        [SessionExpire]
        public ActionResult SubEdit(int unsurId, int id)
        {
            var existing = unsurService.GetSubByID(id);

            var unsur = unsurService.GetByID(unsurId);
            ViewBag.unsur = unsur;

            var angkatan = unsurService.GetAngkatanById(unsur.id_angkatan.Value);
            ViewBag.angkatan = angkatan;

            SubUnsur item = new SubUnsur()
            {
                id = existing.id,
                Nama = existing.nama,
                Deskripsi = existing.deskripsi,
                id_unsur = existing.id_unsur
            };

            return View(item);
        }

        [SessionExpire]
        [HttpPost]
        public ActionResult SubEdit(int unsurId, int id, SubUnsur item)
        {
            try
            {
                t_sub_unsur existing = unsurService.GetSubByID(id);
                if (ModelState.IsValid)
                {

                    existing.deskripsi = item.Deskripsi;
                    existing.nama = item.Nama;
                    existing.id_unsur = unsurId;


                    if (unsurService.IsExistSubUnsurName(unsurId, id, item.Nama))
                    {
                        ModelState.AddModelError(string.Empty, string.Format("Tidak dapat menyimpan. Sub Unsur dengan Nama : '{0}' sudah ada!", item.Nama));
                    }
                    else
                    {
                        unsurService.SubUpdate(existing);
                        return RedirectToAction("SubUnsur", new { unsurId = unsurId });
                    }
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            var unsur = unsurService.GetByID(unsurId);
            ViewBag.unsur = unsur;

            var angkatan = unsurService.GetAngkatanById(unsur.id_angkatan.Value);
            ViewBag.angkatan = angkatan;

            return View(item);
        }


        #endregion

    }
}
