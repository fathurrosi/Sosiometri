using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Sosiometri.Service;
using Sosiometri.Util;
using Sosiometri.ViewModels;

namespace Sosiometri.Controllers
{
    public class WelcomeController : Controller
    {
        DashboardService service = new DashboardService();
        //
        // GET: /Welcome/

        public ActionResult Index()
        {
            //string username = Utilities.GetCurrentUsername();
            //PesertaService peserta = new PesertaService();
            //var item = peserta.GetByUsername(username);

            //ViewBag.Message = item == null ? "Hallo and welcome participant...!" : string.Format("Hallo {0}..!", item.participant_name);
            Dashboard item = new Dashboard();
            item.JumlahAngkatan = service.GetJumlahAngkatan();
            item.JumlahPeserta = service.GetJumlahPeserta();
            item.PesertaAngkatanList = service.GetJumlahPesertaAngkatan();
            item.JumlahMateri = service.GetJumlahMateri();
            item.NilaiTerbaik = service.GetNilaiTerbaik();
            item.ppsList = service.GetProgressPelaksanaanSosiometri();
            item.blokList = service.GetProgressPelaksanaBlok();
            return View(item);
        }

    }
}
