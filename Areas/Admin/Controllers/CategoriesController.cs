using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KASHOP.Data;
using KASHOP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace KASHOP.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }
        public IActionResult Create()
        {
            return View(new Category());
        }
        public IActionResult Store(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", category);
            }
            _context.Categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Remove(int id)
        {
            var cat = _context.Categories.Find(id);
            _context.Categories.Remove(cat);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var cat = _context.Categories.Find(id);
            return View(cat);
        }
        public IActionResult Update(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", category);
            }
            var cat = _context.Categories.Find(category.Id);
            cat.Name = category.Name;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}