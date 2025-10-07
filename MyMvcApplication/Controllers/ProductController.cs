using MyMvcApplication.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MyMvcApplication.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 145000 },
            new Product { Id = 2, Name = "Speaker", Price = 50000 },
            new Product { Id = 3, Name = "Bluetooth", Price = 3000 }
        };

        public IActionResult DisplayAllProducts()
        {
            return View(products);
        }

        public IActionResult DisplayProductById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        [HttpGet]
        public IActionResult AddNewProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddNewProduct(Product product)
        {
            if (ModelState.IsValid && !products.Any(p => p.Id == product.Id))
            {
                products.Add(product);
            }
            return RedirectToAction("DisplayAllProducts");
        }

        [HttpGet]
        public IActionResult UpdateProductPrice(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        [HttpPost]
        public IActionResult UpdateProductPrice(Product updatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (product != null)
            {
                product.Name = updatedProduct.Name;
                product.Price = updatedProduct.Price;
            }
            return RedirectToAction("DisplayAllProducts");
        }

        public IActionResult DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null)
                products.Remove(product);

            return RedirectToAction("DisplayAllProducts");
        }
    }
}