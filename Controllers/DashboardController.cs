using Microsoft.AspNetCore.Mvc;
using StokTakipSistemi.Data;

namespace StokTakipSistemi.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Toplam ürün sayısı
            var toplamUrun = _context.Urunler.Count();

            // Toplam stok miktarı
            var toplamStok = _context.Urunler
                .Sum(x => x.Stok);

            // Toplam stok değeri
            var stokDegeri = _context.Urunler
                .Sum(x => x.Fiyat * x.Stok);

            // Kritik stok sayısı
            var kritikStok = _context.Urunler
                .Count(x => x.Stok < 10);

            // Grafik için ürünler
            var urunler = _context.Urunler
                .Select(x => new
                {
                    x.UrunAdi,
                    x.Stok
                })
                .ToList();

            // Kritik stoktaki ürünler
            var kritikUrunler = _context.Urunler
                .Where(x => x.Stok < 10)
                .ToList();

            // Son eklenen 5 ürün
            var sonUrunler = _context.Urunler
                .OrderByDescending(x => x.UrunID)
                .Take(5)
                .ToList();

            // Dashboard'a verileri gönder
            ViewBag.ToplamUrun = toplamUrun;
            ViewBag.ToplamStok = toplamStok;
            ViewBag.StokDegeri = stokDegeri;
            ViewBag.KritikStok = kritikStok;

            ViewBag.UrunAdlari = urunler
                .Select(x => x.UrunAdi)
                .ToList();

            ViewBag.StokMiktarlari = urunler
                .Select(x => x.Stok)
                .ToList();

            ViewBag.KritikUrunler = kritikUrunler;

            ViewBag.SonUrunler = sonUrunler;

            return View();
        }
    }
}