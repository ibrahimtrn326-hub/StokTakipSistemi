using Microsoft.AspNetCore.Mvc;
using StokTakipSistemi.Data;
using StokTakipSistemi.Models;

namespace StokTakipSistemi.Controllers
{
    public class KategoriController : Controller
    {
        private readonly AppDbContext _context;

        public KategoriController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var kategoriler = _context.Kategoriler.ToList();

            return View(kategoriler);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
       
        public IActionResult Create(Kategori kategori)
        {
            _context.Kategoriler.Add(kategori);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var kategori = _context.Kategoriler.Find(id);

            if (kategori != null)
            {
                _context.Kategoriler.Remove(kategori);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}