using Microsoft.AspNetCore.Mvc;
using SoliCode.Data;
using SoliCode.Models;

namespace SoliCode.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDbcontext _dbcontext;
        public HomeController(MyDbcontext myDbcontext)
        {
            _dbcontext=myDbcontext; 
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(Myuser user)
        {
            if(!ModelState.IsValid)
            {
                return View(user);
            }
            else
            {
                _dbcontext.musers.Add(user);

                _dbcontext.SaveChanges();

                if (user.Role==Roler.Admin)
                {
                    return Redirect("CompanyData");
                }

            }
                

            return View();
        }
        [HttpGet]
        public IActionResult CompanyData()
        {
            return View();
        }
    }
}
