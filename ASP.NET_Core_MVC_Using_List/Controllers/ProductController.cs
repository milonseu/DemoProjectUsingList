using ASP.NET_Core_MVC_Using_List.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_Core_MVC_Using_List.Controllers
{
    public class ProductController : Controller
    {

        static List<Product> products = new List<Product>
        {
            new Product{Id=1,Name="Laptop", Price=80000.0},
            new Product{Id=2,Name="Mouse", Price=800.0},
            new Product{Id=3,Name="Keyboard", Price=1000.0},
        };

        //Read
        public IActionResult Index()
        {
            return View(products);
        }

        //Create(get)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        //Create (Post)
        [HttpPost]
        public IActionResult Create(Product product)
        {
            product.Id = products.Max(p => p.Id)+1;
            products.Add(product);
            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var item = products.FirstOrDefault(p => p.Id == id);
            if (item != null)
            {
                products.Remove(item);
            }
            return RedirectToAction("Index");
        }

        // EDIT (GET)
        public IActionResult Edit(int id)
        {
            var item = products.FirstOrDefault(p => p.Id == id);
            return View(item);
        }


        // EDIT (POST)
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            var item = products.FirstOrDefault(p => p.Id == product.Id);
            if (item != null)
            {
                item.Name = product.Name;
                item.Price = product.Price;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Search(string searchText)
        {
            var result = products
            .Where(p => p.Name.Contains(searchText ?? ""))
            .ToList();


            return View("Index", result);
        }
    }
}
