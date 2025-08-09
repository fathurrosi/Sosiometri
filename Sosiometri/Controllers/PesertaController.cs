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
    public class PesertaController : Controller
    {
        //
        // GET: /Peserta/

        private PesertaService pesertaService = new PesertaService();

        [SessionExpire]
        public ActionResult Index()
        {
            var items = pesertaService.GetAllParticipant();
            return View(items);
        }

        //
        // GET: /Peserta/Details/5
        [SessionExpire]
        public ActionResult Delete(int id)
        {
            pesertaService.Delete(id);
            return RedirectToAction("Index");
        }

        //
        // GET: /Peserta/Details/5
        [SessionExpire]
        public ActionResult Details(int id)
        {
            var item = pesertaService.GetPeserta(id);
            PesertaEdit peserta = new PesertaEdit()
            {
                id = item.id,
                username = item.username,
                generation = item.generation,
                participant_name = item.participant_name,
                title_ahead = item.title_ahead,
                title_behind = item.title_behind,
                image_url = item.image_url,
                job = item.job,
                agency_name = item.agency_name,
                agency_address = item.agency_address,
                agency_phone_no = item.agency_phone_no,
                nip = item.nip,
                POSITION = item.position,
                section = item.section,
                rank_position = item.rank_position,
                place_of_birth = item.place_of_birth,
                date_of_birth = item.date_of_birth,
                id_card_no = item.id_card_no,
                address = item.address,
                phone_no = item.phone_no,
                email = item.email,
                gender = item.gender,
                religion = item.religion,
                clan = item.clan,
                STATUS = item.status
            };
            return View(peserta);
        }

        //
        // GET: /Peserta/Edit/5
        [SessionExpire]
        public ActionResult Edit(int id)
        {
            var item = pesertaService.GetPeserta(id);
            PesertaEdit peserta = new PesertaEdit()
            {
                id = item.id,
                username = item.username,
                generation = item.generation,
                participant_name = item.participant_name,
                title_ahead = item.title_ahead,
                title_behind = item.title_behind,
                image_url = item.image_url,
                job = item.job,
                agency_name = item.agency_name,
                agency_address = item.agency_address,
                agency_phone_no = item.agency_phone_no,
                nip = item.nip,
                POSITION = item.position,
                section = item.section,
                rank_position = item.rank_position,
                place_of_birth = item.place_of_birth,
                date_of_birth = item.date_of_birth,
                id_card_no = item.id_card_no,
                address = item.address,
                phone_no = item.phone_no,
                email = item.email,
                gender = item.gender,
                religion = item.religion,
                clan = item.clan,
                STATUS = item.status
            };

            return View(peserta);
        }
        [SessionExpire]
        [HttpPost]
        public ActionResult Edit(PesertaEdit pesertaEdit)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    t_participant peserta = new t_participant()
                    {
                        id = pesertaEdit.id,
                        username = pesertaEdit.username,
                        generation = pesertaEdit.generation,
                        participant_name = pesertaEdit.participant_name,
                        title_ahead = pesertaEdit.title_ahead,
                        title_behind = pesertaEdit.title_behind,
                        image_url = pesertaEdit.image_url,
                        job = pesertaEdit.job,
                        agency_name = pesertaEdit.agency_name,
                        agency_address = pesertaEdit.agency_address,
                        agency_phone_no = pesertaEdit.agency_phone_no,
                        nip = pesertaEdit.nip,
                        position = pesertaEdit.POSITION,
                        section = pesertaEdit.section,
                        rank_position = pesertaEdit.rank_position,
                        place_of_birth = pesertaEdit.place_of_birth,
                        date_of_birth = pesertaEdit.date_of_birth,
                        id_card_no = pesertaEdit.id_card_no,
                        address = pesertaEdit.address,
                        phone_no = pesertaEdit.phone_no,
                        email = pesertaEdit.email,
                        gender = pesertaEdit.gender,
                        religion = pesertaEdit.religion,
                        clan = pesertaEdit.clan,
                        status = pesertaEdit.STATUS
                    };

                    pesertaService.UpdatePeserta(peserta);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }
            return View(pesertaEdit);
        }

        //
        // GET: /Peserta/Create
        [SessionExpire]
        public ActionResult Create()
        {
            //List<m_role> roles = PesertaService.GetAllRole();
            //ViewBag.Roles = new SelectList(roles, "id", "role");
            return View();
        }

        [SessionExpire]
        [HttpPost]
        public ActionResult Create(PesertaEdit pesertaEdit)
        {
            try
            {
                t_participant exiting = pesertaService.GetByUsername(pesertaEdit.username);
                if (exiting == null)
                {
                    if (ModelState.IsValid)
                    {




                        t_participant peserta = new t_participant()
                        {
                            id = pesertaEdit.id,
                            username = pesertaEdit.username,
                            generation = pesertaEdit.generation,
                            participant_name = pesertaEdit.participant_name,
                            title_ahead = pesertaEdit.title_ahead,
                            title_behind = pesertaEdit.title_behind,
                            image_url = pesertaEdit.image_url,
                            job = pesertaEdit.job,
                            agency_name = pesertaEdit.agency_name,
                            agency_address = pesertaEdit.agency_address,
                            agency_phone_no = pesertaEdit.agency_phone_no,
                            nip = pesertaEdit.nip,
                            position = pesertaEdit.POSITION,
                            section = pesertaEdit.section,
                            rank_position = pesertaEdit.rank_position,
                            place_of_birth = pesertaEdit.place_of_birth,
                            date_of_birth = pesertaEdit.date_of_birth,
                            id_card_no = pesertaEdit.id_card_no,
                            address = pesertaEdit.address,
                            phone_no = pesertaEdit.phone_no,
                            email = pesertaEdit.email,
                            gender = pesertaEdit.gender,
                            religion = pesertaEdit.religion,
                            clan = pesertaEdit.clan,
                            status = pesertaEdit.STATUS
                        };

                        pesertaService.TambahPeserta(peserta);
                        return RedirectToAction("Index");

                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Username sudah ada. Silahkan pilih Username yang lain");
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }
            return View(pesertaEdit);

        }

    }
}
