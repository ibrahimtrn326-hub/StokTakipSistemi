using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;

namespace StokTakipSistemi.Controllers
{
    public class UrunController : Controller
    {
        private readonly AppDbContext _context;

        public UrunController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string arama, int? kategoriId)
        {
            var urunler = _context.Urunler
                .Include(x => x.Kategori)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                urunler = urunler
                    .Where(x => x.UrunAdi.Contains(arama));
            }

            if (kategoriId.HasValue)
            {
                urunler = urunler
                    .Where(x => x.KategoriID == kategoriId.Value);
            }

            ViewBag.Kategoriler = _context.Kategoriler.ToList();

            return View(urunler.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Kategoriler = _context.Kategoriler.ToList();

            return View();
        }

        [HttpPost]
    
        public IActionResult Create(Urun urun)
        {
            _context.Urunler.Add(urun);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var urun = _context.Urunler.Find(id);

            if (urun == null)
            {
                return NotFound();
            }

            ViewBag.Kategoriler = _context.Kategoriler.ToList();

            return View(urun);
        }

        [HttpPost]
        public IActionResult Edit(Urun urun)
        {
            _context.Urunler.Update(urun);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var urun = _context.Urunler
                .Include(x => x.Kategori)
                .FirstOrDefault(x => x.UrunID == id);

            if (urun == null)
            {
                return NotFound();
            }

            return View(urun);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int UrunID)
        {
            var urun = _context.Urunler.Find(UrunID);

            if (urun == null)
            {
                return NotFound();
            }

            _context.Urunler.Remove(urun);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var urun = _context.Urunler
                .Include(x => x.Kategori)
                .FirstOrDefault(x => x.UrunID == id);

            if (urun == null)
            {
                return NotFound();
            }

            return View(urun);
        }
    }
}