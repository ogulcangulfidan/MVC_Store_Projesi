using Microsoft.AspNetCore.Mvc;
using Repositories;
using Services.Contracts;

namespace MVC_Store.Components
{
    public class ProductSummaryViewComponent:ViewComponent
    {
        //Servicten almak daha iyi eğer iş kralları işletiliyorsa yanlış veri çekebiliriz.
        private readonly IServiceManager _serviceManager;
        public ProductSummaryViewComponent(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public string Invoke()
        {
            return _serviceManager.ProductService.GetAllProduct(false).Count().ToString();
        }
    }
}
