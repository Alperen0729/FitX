using FitX.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FitX.Controllers
{
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> About()
        {
            return View();
        }

        public async Task<IActionResult> Courses()
        {
            return View();
        }

        public async Task<IActionResult> Blogs()
        {
            return View();
        }

        public async Task<IActionResult> OurFeatures()
        {
            return View();
        }

        public async Task<IActionResult> OurTeam()
        {
            return View();
        }

        public async Task<IActionResult> Testimonial()
        {
            return View();
        }

        public async Task<IActionResult> Contact()
        {
            return View();
        }

    }
}
