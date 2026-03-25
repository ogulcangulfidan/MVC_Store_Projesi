using Entites.DTO;
using Entites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProduct(bool trackChanges);
        Product? GetOneProduct(int id,bool trackchanges);
        void CreateProductByDifferentName(ProductDtoForInsertion productDto);
        void Add(Product productDto);
        void UpdateOneProduct(ProductDtoForUpdate productDtoUpdate);
        void DeleteOneProduct(int id);
        ProductDtoForUpdate? GetOneProductDtoForUpdate(int id, bool trackChanges);
    }
}
