using System.ComponentModel.DataAnnotations;

namespace StokTakipSistemi.Models
{
    public class Urun
    {
        public int UrunID { get; set; }

        [Required(ErrorMessage = "Ürün adı boş bırakılamaz.")]
        public string UrunAdi { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
        public decimal Fiyat { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stok 0 veya daha büyük olmalıdır.")]
        public int Stok { get; set; }

        public int? KategoriID { get; set; }

        public Kategori Kategori { get; set; }
    }
}