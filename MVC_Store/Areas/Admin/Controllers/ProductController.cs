using Entites.DTO;
using Entites.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Contracts;
using System.Threading.Tasks;

namespace MVC_Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IServiceManager _productmanager;

        public ProductController(IServiceManager productmanager)
        {
            _productmanager = productmanager;
        }
        
        public IActionResult Index()
        {
            var products = _productmanager.ProductService.GetAllProduct(false);
            return View(products);
        }

        public IActionResult Create()
        {

            ViewBag.Categories = GetSelectList();
            return View();
        }

        private SelectList GetSelectList()
        {
            var categories = _productmanager.CategoryService.GetAllCategories(false);
            return new SelectList(categories, "CategoryId", "CategoryName");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] ProductDtoForInsertion productDto,IFormFile file)//Formdan gelirekn file isimli dosya gelmeyeceği için arıca belirttik
        {
           
            if (ModelState.IsValid) {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", file.FileName);//Path biligsi verdik.

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                productDto.ImageUrl = String.Concat("/img/", file.FileName);
                _productmanager.ProductService.CreateProductByDifferentName(productDto);
                return RedirectToAction("Index");
            }
            return View(productDto);
            
        }

        public IActionResult Update([FromRoute(Name ="id")] int id)
        {
            ViewBag.Categories = GetSelectList();
            var product = _productmanager.ProductService.GetOneProductDtoForUpdate(id, false);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromForm] ProductDtoForUpdate product,IFormFile file)
        {
           

            if (ModelState.IsValid)
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", file.FileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                product.ImageUrl = String.Concat("/img/", file.FileName);
                _productmanager.ProductService.UpdateOneProduct(product);
                return RedirectToAction("Index");
            }
            ViewBag.Categories= GetSelectList();
            return View(product);
           
        }

        public IActionResult Delete([FromRoute(Name ="id")] int id)
        {
            _productmanager.ProductService.DeleteOneProduct(id);
            return RedirectToAction("Index");
        }

        
    }
}
