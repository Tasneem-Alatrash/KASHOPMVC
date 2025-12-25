using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using KASHOP.Data;
using KASHOP.Models;
using KASHOP.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;

namespace KASHOP.Areas.Admin.Controllers
{   
    
    [Area("Admin")]
    public class ProductsController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
            // var products = _context.Products.Join(_context.Categories, p => p.CategoryId, c => c.Id,
            // (p,c)=> new
            // {
            //     p.Id , p.Name , p.Description, p.Price , p.Image , CategoryName = c.Name
            // });
            var products = _context.Products.Include(p => p.Category).ToList();
            var ProductsVM = new List<ProductsViewModel>();
            foreach(var item in products)
            {
                var vm = new ProductsViewModel()
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Price = item.Price,
                    ImageUrl = $"{Request.Scheme}://{Request.Host}/Images/{item.Image}",
                    CategoryName = item.Category.Name
                };
               ProductsVM.Add(vm);
            }
            return View(ProductsVM);
        }
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(new Product());
        }
        public IActionResult Store(Product request, IFormFile file)
        {
            ViewBag.Categories = _context.Categories.ToList();
            ModelState.Remove("file");
            if (!ModelState.IsValid)
            {
                return View("Create", request);
            }
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("Image", "please upload an  image");
                return View("Create", request);
            }
            var allowedExtensions = new[] { ".jpg", ".webp" , ".png" , ".jpeg" };
            var extension = Path.GetExtension(file.FileName).ToLower();
       
            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("Image", "only .jpg and .webp files are allowed ");
                return View("Create", request);
            }
            if(file.Length > 2 * 1024 * 1024) // if file size is greater than 2MB
            {
                ModelState.AddModelError("Image", "image size must be less than 2MB");
                return View("Create", request);
            }

            if (file != null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                request.Image = fileName;
                _context.Products.Add(request);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            
            return View("Create", request);
        }
        public IActionResult Remove(int id)
        {
            var product = _context.Products.Find(id);
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", product.Image);
            System.IO.File.Delete(FilePath);
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }
        public IActionResult Update(Product request , IFormFile? file)
        {
            var product = _context.Products.Find(request.Id);
            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.Quantity = request.Quantity;
            product.CategoryId = request.CategoryId;
            if(file !=null && file.Length > 0)
            {
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", product.Image);
                System.IO.File.Delete(oldFilePath);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                product.Image = fileName;
            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}