using Entites.Models;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class ProductRepository :RepositoryBase<Product>, IProductRepository
    {
        public ProductRepository(RepositoryContext context) : base(context)
        {

        }

        public bool AnyProduct(string ProductName)
        {
            return _context.Products.Any(p => p.ProductName == ProductName);
        }

        public void DeleteOneProduct(Product model)=> Remove(model);

        public IQueryable<Product> GetAll(bool trackChanges) => FindAll(trackChanges);

        //Interface
        public Product? GetOneProduct(int id,bool trackChanges)
        {
            return FindByCondition(p => p.ProductId.Equals(id), trackChanges);
        }

        public void UpdateProduct(Product product)
        {
            Update(product);
        }
    }
}
