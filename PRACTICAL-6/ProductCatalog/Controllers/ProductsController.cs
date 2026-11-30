using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ProductCatalog.Models;

namespace ProductCatalog.Controllers
{
    public class ProductsController : Controller
    {
        // In-memory data store (static so it survives between requests)
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop",   Category = "Electronics", Price = 55000, Description = "14 inch, 16GB RAM" },
            new Product { Id = 2, Name = "Headphones", Category = "Electronics", Price = 2500, Description = "Wireless over-ear" },
            new Product { Id = 3, Name = "Notebook", Category = "Stationery",  Price = 60,    Description = "200 pages, ruled" }
        };

        // GET: /Products
        public ActionResult Index()
        {
            return View(products);
        }

        // GET: /Products/Details/1   (or /product/1 via custom route)
        public ActionResult Details(int id)
        {
            Product p = products.FirstOrDefault(x => x.Id == id);
            if (p == null)
            {
                return HttpNotFound();
            }
            return View(p);
        }

        // GET: /Products/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: /Products/Create
        [HttpPost]
        public ActionResult Create(Product p)
        {
            if (ModelState.IsValid)
            {
                p.Id = products.Max(x => x.Id) + 1;
                products.Add(p);
                return RedirectToAction("Index");
            }
            return View(p);
        }
    }
}