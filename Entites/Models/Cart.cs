using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entites.Models
{
    public class Cart
    {
        public List<CartLine> Lines { get; set; }
        public Cart()
        {
            Lines = new List<CartLine>();
        }

        public void AddItem(Product product,int quantity)
        {
            CartLine? line=Lines.Where(l=>l.Product.ProductId.Equals(product.ProductId)).FirstOrDefault();
            if (line is null)
            {
                Lines.Add(new CartLine { Product = product, Quantity = quantity });
            }
            else
            {
                line.Quantity += quantity;
            }
        }

        public void RemoveItem(Product product) => Lines.RemoveAll(l => l.Product.ProductId.Equals(product.ProductId));
        public decimal TotalPrice()
        {
            decimal total = 0;
            foreach (var item in Lines)
            {
                total += (item.Product.Price * item.Quantity);
            }
            return total;
        }

        public void clearCart() => Lines.Clear();
    }
}
