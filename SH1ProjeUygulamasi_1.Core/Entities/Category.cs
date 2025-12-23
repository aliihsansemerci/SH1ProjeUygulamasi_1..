using System.ComponentModel.DataAnnotations;

namespace SH1ProjeUygulamasi_1.Core.Entities
{
    public class Category : IEntity
    {
        public int Id { get; set; }
        [Display(Name = "Kategori Adı"), StringLength(50), Required(ErrorMessage = "{0} Boş Geçilemez!")]
        public string Name { get; set; }
        [Display(Name = "Kategori Açıklama"), DataType(DataType.MultilineText)]
        public string? Description { get; set; }
        [Display(Name = "Kategori Resmi"), StringLength(100)]
        public string? Image { get; set; }
        [Display(Name = "Ekleme Tarihi"), ScaffoldColumn(false)]  // ScaffoldColumn(false) : sayfa oluşturulurken bu kolon oluşmasın
        public DateTime CreateDate { get; set; }
        [Display(Name = "Durum")]
        public bool IsActive { get; set; }
        public IList<Product>?  Products { get; set; }  // 1 kategoride 1 den çok ürün olabilir. 
    }
}
