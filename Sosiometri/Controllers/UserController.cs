using Sosiometri.Filters;
using Sosiometri.Models;
using Sosiometri.Service;
using Sosiometri.Util;
using Sosiometri.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net.Http;

namespace Sosiometri.Controllers
{
    public class UserController : Controller
    {
        private UserService userService = new UserService();

        //
        // GET: /User/
        [SessionExpire]
        public ActionResult Index()
        {
            var users = userService.GetAllUser();
            return View(users);
        }

        //
        // GET: /User/Details/5
        [SessionExpire]
        public ActionResult Details(int id)
        {
            //listItemGenders.Add(new SelectListItem
            //{
            //    Text = "Laki-Laki",
            //    Value = "1"
            //});
            //listItemGenders.Add(new SelectListItem
            //{
            //    Text = "Perempuan",
            //    Value = "0"
            //});    
            var user = userService.GetUser(id);
            List<m_role> roles = userService.GetAllRole();
            m_role role = roles.Where(t => t.id == user.id_role).FirstOrDefault();

            string gender = user.gender.HasValue ? user.gender.Value == 1 ? "Laki-Laki" : user.gender.Value == 0 ? "Perempuan" : string.Empty : string.Empty;
            UserView item = new UserView
            {
                id = user.id,
                name = user.name,
                username = user.username,
                email = user.email,
                role = role != null ? role.role : string.Empty,
                place_of_birth = user.place_of_birth,
                date_of_birth = user.date_of_birth,
                id_card_no = user.id_card_no,
                gender = gender,
                address = user.address,
                last_education = user.last_education,
                job = user.job,
                agency_name = user.agency_name,
                phone_no = user.phone_no,
                status = !user.status.HasValue ? "" : user.status.Value == 1 ? "Aktif" : "Tidak Aktif"
            };


            return View(item);
        }

        //
        // GET: /User/Create
        [SessionExpire]
        public ActionResult Create()
        {
            List<m_role> roles = userService.GetAllRole();
            ViewBag.Roles = new SelectList(roles, "id", "role");
            return View();
        }

        //
        // POST: /User/Create
        [SessionExpire]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UserCreate userCreate)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    m_user user = new m_user
                    {
                        name = userCreate.name,
                        username = userCreate.username,
                        password = userCreate.password,
                        email = userCreate.email,
                        id_role = userCreate.id_role,
                        place_of_birth = userCreate.place_of_birth,
                        date_of_birth = userCreate.date_of_birth,
                        id_card_no = userCreate.id_card_no,
                        gender = userCreate.gender,
                        address = userCreate.address,
                        last_education = userCreate.last_education,
                        job = userCreate.job,
                        agency_name = userCreate.agency_name,
                        phone_no = userCreate.phone_no,
                        status = 1
                    };

                    userService.AddUser(user);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }
            return View(userCreate);
        }

        //
        // GET: /User/Edit/5
        [SessionExpire]
        public ActionResult Edit(int id)
        {
            var user = userService.GetUser(id);
            UserEdit userEdit = new UserEdit
            {
                id = user.id,
                name = user.name,
                username = user.username,
                email = user.email,
                id_role = user.id_role,
                place_of_birth = user.place_of_birth,
                date_of_birth = user.date_of_birth,
                id_card_no = user.id_card_no,
                gender = user.gender,
                address = user.address,
                last_education = user.last_education,
                job = user.job,
                agency_name = user.agency_name,
                phone_no = user.phone_no,
                status = user.status
            };
            List<m_role> roles = userService.GetAllRole();
            ViewBag.Roles = new SelectList(roles, "id", "role");
            return View(userEdit);
        }

        //
        // POST: /User/Edit/5
        [SessionExpire]
        [HttpPost]
        public ActionResult Edit(UserEdit userEdit)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    m_user user = new m_user
                    {
                        id = userEdit.id,
                        name = userEdit.name,
                        username = userEdit.username,
                        password = userEdit.password,
                        email = userEdit.email,
                        id_role = userEdit.id_role,
                        place_of_birth = userEdit.place_of_birth,
                        date_of_birth = userEdit.date_of_birth,
                        id_card_no = userEdit.id_card_no,
                        gender = userEdit.gender,
                        address = userEdit.address,
                        last_education = userEdit.last_education,
                        job = userEdit.job,
                        agency_name = userEdit.agency_name,
                        phone_no = userEdit.phone_no,
                        status = userEdit.status
                    };

                    userService.UpdateUser(user);
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }
            return View(userEdit);
        }

        //
        // GET: /User/Delete/5
        [SessionExpire]
        public ActionResult Delete(int id)
        {
            userService.DeleteUser(id);
            return RedirectToAction("Index");
        }

        //
        // POST: /User/Delete/5
        [SessionExpire]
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

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Login login)
        {
            if (ModelState.IsValid)
            {
                //sementara
                string result = string.Empty;
                try
                {
                    string loginURI = ConfigSetting.LoginURI;
                    string PesertaUniqueKey = ConfigSetting.PesertaUniqueKey;
                    string myParameters = "uniquekey=" + PesertaUniqueKey + "&username=" + login.UserName + "&password=" + login.Password;

                    using (var client = new HttpClient())
                    {
                        var uri = new Uri(string.Format("{0}?{1}", loginURI, myParameters));
                        var response = client.GetAsync(uri).Result;
                        var IsOk = response.Content.ReadAsStringAsync();
                        result = IsOk.Result.ToString();
                    }

                    if (result.Contains("unknown username or password"))
                    {
                        ModelState.AddModelError("", "Nama pengguna dan kata sandi salah");
                        return View(login);
                    }
                    else
                    {
                        t_participant p = userService.Login(login.UserName);
                        if (p != null)
                        {
                            Session["UserID"] = string.Empty;
                            Session["Name"] = p.participant_name;
                            Session["UserName"] = p.username;
                            Session["RoleID"] = string.Empty;
                            Session["RoleName"] = string.Empty;


                            //p.t_participant_ujian
                            userService.LoggedIn(Utilities.GetCurrentUsername(), Utilities.GetIPAddress());

                            t_participant_angkatan p_angkatan = p.t_participant_angkatan.FirstOrDefault();
                            if (p_angkatan == null)
                            {
                                ModelState.AddModelError("", "Login gagal. Angkatan anda belom di set oleh administrator. coba hubungi System Administrator untuk lebih jelasnya");
                                return View(login);
                            }

                            return RedirectToAction("Index", "Sosiometri");
                        }
                        else
                        {
                            m_user user = userService.Login(login.UserName, login.Password);
                            if (user != null)
                            {
                                Session["UserID"] = user.id.ToString();
                                Session["Name"] = user.name.ToString();
                                Session["UserName"] = user.username.ToString();
                                Session["RoleID"] = user.id_role.ToString();
                                Session["RoleName"] = user.m_role.role.ToString();

                                userService.LoggedIn(Utilities.GetCurrentUsername(), Utilities.GetIPAddress());

                                //throw new Exception("testing logging for any error happened");
                                return RedirectToAction("Index", "Welcome");
                            }
                            else
                            {
                                ModelState.AddModelError("", "Login gagal. Periksa Nama Pengguna dan Kata Sandi Anda.");
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    // do nothing
                }
            }
            return View(login);
        }

        public ActionResult Logout()
        {
            userService.LoggedOut(Utilities.GetCurrentUsername(), Utilities.GetIPAddress());
            Session.Abandon();
            Session.Clear();
            Session.RemoveAll();
            return RedirectToAction("Index", "Home");
        }
    }
}
