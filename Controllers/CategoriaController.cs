using Microsoft.AspNetCore.Mvc;
using TiendaWeb.Data;
using TiendaWeb.Models;
using Microsoft.AspNetCore.Authorization;

namespace TiendaWeb.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly TiendaContext _context;

        public CategoriaController(TiendaContext context)
        {
            _context = context;
        }

      
        public IActionResult Index()
        {
            var categorias = _context.Categorias.ToList();
            return View(categorias);
        }


        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var categoria = _context.Categorias.Find(id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Categoria categoria)
        {
            if (!ModelState.IsValid)
                return View(categoria);

            _context.Categorias.Add(categoria);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

      
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var categoria = _context.Categorias.Find(id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Categoria categoria)
        {
            if (id != categoria.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(categoria);

            var categoriaDb = _context.Categorias.Find(id);

            if (categoriaDb == null)
                return NotFound();

            categoriaDb.Nombre = categoria.Nombre;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var categoria = _context.Categorias.Find(id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var categoria = _context.Categorias.Find(id);

            if (categoria != null)
            {
                _context.Categorias.Remove(categoria);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}