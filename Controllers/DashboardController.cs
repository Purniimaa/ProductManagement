using FirstMVC.Data;
using FirstMVC.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace FirstMVC.Controllers
{
    [Authorize]
    public class DashboardController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var products = _context.Products.Select(p => new Productdto //projection
            {
                Id = p.Id,
                ProductName = p.ProductName,
                Description = p.Description, 
                Price = p.Price.ToString(),
                Color = p.Color
            }).ToList();
            return View(products);
        }

        public IActionResult AddToProduct()
        {
            return View("Product");
        }

        public IActionResult Update(int id)
        {
            var data = _context.Products.Select(x => new Productdto
            {
                Id = x.Id,
                ProductName = x.ProductName,
                Description = x.Description,
                Color = x.Color
            }).ToList().
                FirstOrDefault(x => x.Id == id);
            return View("Product",data);
        }
      
        public async Task<IActionResult> CreateProduct(Productdto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.ProductName) || string.IsNullOrEmpty(dto.Description) || string.IsNullOrEmpty(dto.Price) || string.IsNullOrEmpty(dto.Color))
            {
                ViewBag.ErrorMessage = "Please fill all field";
                return View("Product");
            }
            var product = new Models.Product
            {
                ProductName = dto.ProductName,
                Description = dto.Description,
                Price = dto.Price,
                Color = dto.Color
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateProduct(Productdto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.ProductName) || string.IsNullOrEmpty(dto.Description) || string.IsNullOrEmpty(dto.Price) || string.IsNullOrEmpty(dto.Color))
            {
                ViewBag.ErrorMessage = "Please fill all field";
                return View("Update");
            }
            var product = _context.Products.FirstOrDefault(x => x.Id == dto.Id);
            if (product == null)
            {
                return NotFound();
            }
            product.ProductName = dto.ProductName;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Color = dto.Color;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
