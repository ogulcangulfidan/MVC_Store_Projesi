using AutoMapper;
using Entites.DTO;
using Entites.Models;
using Repositories.Contracts;
using Services.Contracts;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductManager : IProductService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        public ProductManager(IRepositoryManager repositoryManager,IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
        }

        public void Add(Product product)
        {
            _repositoryManager.Products.Add(product);
            _repositoryManager.Save();
        }

        public void CreateProductByDifferentName(ProductDtoForInsertion productDto)
        {
            if (_repositoryManager.Products.AnyProduct(productDto.ProductName))
            {
                throw new Exception("Bu Ürün Zaten Sistemde Kayıtlı");
            }
            var eklenecekUrun = _mapper.Map<Product>(productDto);
                //new Product{ Price=productDto.Price,ProductName = productDto.ProductName,CategoryId=productDto.CategoryId };
            Add(eklenecekUrun);
        }

        public void DeleteOneProduct(int id)
        {
            var model = _repositoryManager.Products.GetOneProduct(id,true);
            if (model is not null)
            {
                _repositoryManager.Products.DeleteOneProduct(model);
                _repositoryManager.Save();
            }        
        }

        public IEnumerable<Product> GetAllProduct(bool trackChanges)
        {
            return _repositoryManager.Products.GetAll(trackChanges).ToList();
        }

        public Product? GetOneProduct(int id, bool trackchanges)
        {
            var product=_repositoryManager.Products.GetOneProduct(id, trackchanges);
            if (product is null)
            {
                throw new Exception("Product Nesnesi boş");
            }
            var mappingProduct=_mapper.Map<Product>(product);
            return mappingProduct;
        }

        public ProductDtoForUpdate? GetOneProductDtoForUpdate(int id, bool trackChanges)
        {
            var productUpdate = _repositoryManager.Products.GetOneProduct(id, trackChanges);
            var mappingProduct = _mapper.Map<ProductDtoForUpdate>(productUpdate);
            return mappingProduct;
        }

        public void UpdateOneProduct(ProductDtoForUpdate productDtoUpdate)
        {
            //var model = GetOneProduct(productDtoUpdate.ProductId, true);
            //if (model is null) {
            //    throw new Exception("Maalesef Hata Oluştu");
            //}
            //model.ProductName=productDtoUpdate.ProductName;
            //model.Price=productDtoUpdate.Price;
            //model.CategoryId=productDtoUpdate.CategoryId;
            var product=_mapper.Map<Product>(productDtoUpdate);
            _repositoryManager.Products.UpdateProduct(product);
            _repositoryManager.Save();
        }
    }
}
