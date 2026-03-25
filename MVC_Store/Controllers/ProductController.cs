using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Entites.Models;
using Repositories;
using Repositories.Contracts;
using Services.Contracts;

namespace MVC_Store.Controllers
{
    public class ProductController : Controller
    {
        private readonly IServiceManager _serviceManager;
        public ProductController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public IActionResult Index()
        {
            var products = _serviceManager.ProductService.GetAllProduct(false);
            return View(products);
        }

        public IActionResult Get([FromRoute(Name ="id")] int id) {
            var product = _serviceManager.ProductService.GetOneProduct(id, false);
            return View(product);
        }

        //public IEnumerable<Product> Index()
        //{
        //    //var context = new RepositoryContext(
        //    //    new DbContextOptionsBuilder<RepositoryContext>().UseSqlite("Data Source=C:\\MVC\\Product2.db").Options);
        //    //return context.Products;
        //    //return new List<Product> { 
        //    //new Product{ProductId=1,ProductName="Iphone" ,Price=2_000},
        //    //new Product{ProductId=2,ProductName="IPad",Price=5_000},
        //    //new Product{ProductId=3,ProductName="Computer",Price=10_000}
        //    //};
        //    return _context.Products;
        //}
    }
}
