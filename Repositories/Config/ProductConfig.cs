using Entites.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            //Config oluşturduğumuz nesnemizin ilgili fieldını zorunlu hale getirdik.
            builder.Property(p => p.ProductName).IsRequired();
            builder.Property(p=>p.Price).IsRequired();

            var Products = new Product[]
            {
                new Product {ProductId=1,ProductName="Laptop",ImageUrl="/img/1.jpg",Price=20000,CategoryId=2},
                new Product{ProductId=2,ProductName="Tablet",ImageUrl="/img/2.jpg",Price=10000,CategoryId=2},
                new Product{ProductId=3,ProductName="Mouse",ImageUrl="/img/3.jpg",Price=500,CategoryId=2},
                new Product{ProductId=4,ProductName="Kulaklık",ImageUrl="/img/4.jpg",Price=700, CategoryId = 2},
                new Product{ProductId=5,ProductName="Tarih Kitabı",ImageUrl="/img/5.jpg",Price=100, CategoryId = 1},
                new Product{ProductId=6,ProductName="Nutuk",ImageUrl="/img/6.jpg",Price=200,CategoryId=1},
            };
            builder.HasData(Products);
        }
    }
}
