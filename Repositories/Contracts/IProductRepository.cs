using Entites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    public interface IProductRepository:IRepositoryBase<Product>
    {
        IQueryable<Product> GetAll(bool trackChanges);
        Product? GetOneProduct(int id, bool trackChanges);

        bool AnyProduct(string ProductName);
        void DeleteOneProduct(Product model);
        void UpdateProduct(Product product);
    }
}
