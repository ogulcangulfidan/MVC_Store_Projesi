using Entites.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Entites.DTO
{
    public record ProductDto
    {
        //Record dtypelar Imuttable(Değiştirilemez).
        //Burada Propertylerimizin Değişmeyeceğini garanti etmek için init Özelliğini kullanıyoruz.
        //Tek sorumluluk(Single Responsibility özelliğini ihlal etmemek için Requied (Data Annotation) yapılarını entity lerimizden aldık.Dto Da kullandık.)
        public int ProductId { get; init; }
        [Required(ErrorMessage = "Ürün Adı Boş Geçilemez")]
        public string ProductName { get; init; }

        [Required(ErrorMessage = "Fiyat Alanı Boş Geçilemez")]
        public decimal Price { get; init; }

        public string? Summary { get; init; } = string.Empty;
        public string? ImageUrl { get; set; }//İlk önce dosya uüklenip sonra url atanıcak bu yüzden bu alan set kalıcak.

       

        public int? CategoryId { get; init; } //Foreign Key
    }
}
