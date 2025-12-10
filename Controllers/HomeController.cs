using MeetingApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace MeetingApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            int Saat = DateTime.Now.Hour;
            var Selamlama = Saat > 12 ? "İyi Günler" : "Günaydın";
            //string Ad = "Can";

            //ViewBag.Selamlama = selamlama;
            //ViewBag.Ad = Ad;

            ViewData["Selamlama"] = Selamlama;
            int UserCountFirst = Repository.Users.Where(i => i.WillAttend == true).Count();
            //ViewData["Ad"] = Ad;

            var meetingInfo = new MeetingInfo()
            {
                Id=1,
                Location="İstanbul, Abc Kongre Merkezi",
                Date=new DateTime(2024, 01, 20, 20, 0, 0),
                NumberOfPeople=UserCountFirst
            };

            return View(meetingInfo);
        }
    }
}
