using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KASHOP.Data;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.Areas.User.Controllers
{
    
    public class HomeController : Controller
    {   
         ApplicationDbContext _context = new ApplicationDbContext();
        [Area("User")]
        public IActionResult Index()
        {
            ViewBag.Categories = _context.Categories.ToList();      
            return View();
        }
    }
}