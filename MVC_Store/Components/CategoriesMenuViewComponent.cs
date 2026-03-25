using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Services.Contracts;

namespace MVC_Store.Components
{
    public class CategoriesMenuViewComponent:ViewComponent
    {
        private IServiceManager _serviceManager;

        public CategoriesMenuViewComponent(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public IViewComponentResult Invoke() {

            var categories = _serviceManager.CategoryService.GetAllCategories(false);
            return View(categories);
        
        }
    }
}
