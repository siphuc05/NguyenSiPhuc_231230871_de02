using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NSP_231230871_de02.Models;

namespace NSP_231230871_de02.Controllers
{
    public class nspHomeController : Controller
    {
        private readonly ILogger<nspHomeController> _logger;

        public nspHomeController(ILogger<nspHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult nspIndex()
        {
            return View();
        }

        public IActionResult nspPrivacy()
        {
            return View();
        }
        public IActionResult nspAbout()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult nspError()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
