using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Sosiometri.Models;
using Sosiometri.Service;
using Sosiometri.Util;

namespace Sosiometri.Controllers
{
    public class HomeController : Controller
    {
        HomeService service = new HomeService();
        //public ActionResult Logout()
        //{
        //    userService.LoggedOut(Utilities.GetCurrentUsername(), Utilities.GetIPAddress());
        //    return RedirectToAction("Index", "Home");
        //}

        public ActionResult Delete(int id)
        {
            try
            {
                service.Delete(id);
            }
            catch (Exception)
            {

            }
            return RedirectToAction("List");
        }

        [HttpPost]
        public ActionResult Edit(int id, t_news item)
        {
            try
            {
                item.id = id;
                service.Save(item);
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }
            return RedirectToAction("List");
        }

        public ActionResult Edit(int id)
        {
            var item = service.GetByID(id);
            return View(item);
        }

        [HttpPost]
        public ActionResult Create(t_news item)
        {
            try
            {
                service.Save(item);
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Tidak dapat menyimpan. Coba lagi, jika masih ada masalah coba hubungi System Administrator");
            }

            return RedirectToAction("List");
        }

        public ActionResult Create()
        {
            return View();
        }

        public ActionResult News(int id)
        {
            var item = service.GetByID(id);
            return View(item);
        }

        public ActionResult List()
        {
            var items = service.GetAll();
            return View(items);
        }

        public ActionResult Index()
        {
            var items = service.GetBeritaTerbaru();
            return View(items);
        }

        //public ActionResult About()
        //{
        //    ViewBag.Message = "Your app description page.";

        //    return View();
        //}

        //public ActionResult Contact()
        //{
        //    ViewBag.Message = "Your contact page.";

        //    return View();
        //}
    }
}
