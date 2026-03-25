using Entites.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Services.Contracts;

namespace MVC_Store.Pages
{
    public class CartModel : PageModel
    {
        private readonly IServiceManager _servicemanager;
        public Cart Cart { get; set; } //Ioc Kaydý yapýlacak.
        public CartModel(IServiceManager serviceManager,Cart cart)
        {
            _servicemanager = serviceManager;
            Cart= cart;
            
        }
       
        public string ReturnUrl { get; set; } = "/";//Hangi url den gelineceðini söylüyoruz...

        public void OnGet(string returnurl)
        {
            ReturnUrl = returnurl ?? "/";//EðerReturn url var ise bunu bizim return urlimiize at yoksa kök ü referans al.;
        }

        public IActionResult OnPost(int productId,string returnurl)
        {
            var product = _servicemanager.ProductService.GetOneProduct(productId, false);
            if (product is not null)
            {
                Cart.AddItem(product,1);
            }
            return Page();
        }

        public IActionResult OnPostRemove(int id,string returnurl)
        {
            Cart.RemoveItem(Cart.Lines.First(l => l.Product.ProductId.Equals(id)).Product);
            return Page();
        }
    }
}
