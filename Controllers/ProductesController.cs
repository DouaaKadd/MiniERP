using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Models;

namespace MiniERP.Controllers;

public class ProductesController : Controller
{
    private readonly AppDbContext _context;

    public ProductesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Productes  (llistat amb cerca opcional)
    public async Task<IActionResult> Index(string? cerca)
    {
        var query = _context.Productes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(cerca))
            query = query.Where(p => p.Nom.Contains(cerca));

        ViewData["Cerca"] = cerca;
        return View(await query.OrderBy(p => p.Nom).ToListAsync());
    }

    // GET: Productes/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var producte = await _context.Productes.FirstOrDefaultAsync(p => p.Id == id);
        if (producte == null) return NotFound();

        return View(producte);
    }

    // GET: Productes/Create
    public IActionResult Create() => View();

    // POST: Productes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Descripcio,Preu,Stock")] Producte producte)
    {
        if (ModelState.IsValid)
        {
            producte.DataAlta = DateTime.Now;
            _context.Add(producte);
            await _context.SaveChangesAsync();
            TempData["Missatge"] = "Producte creat correctament.";
            return RedirectToAction(nameof(Index));
        }
        return View(producte);
    }

    // GET: Productes/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var producte = await _context.Productes.FindAsync(id);
        if (producte == null) return NotFound();

        return View(producte);
    }

    // POST: Productes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Descripcio,Preu,Stock,DataAlta")] Producte producte)
    {
        if (id != producte.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(producte);
                await _context.SaveChangesAsync();
                TempData["Missatge"] = "Producte actualitzat correctament.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Productes.Any(p => p.Id == producte.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(producte);
    }

    // GET: Productes/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var producte = await _context.Productes.FirstOrDefaultAsync(p => p.Id == id);
        if (producte == null) return NotFound();

        return View(producte);
    }

    // POST: Productes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producte = await _context.Productes.FindAsync(id);
        if (producte != null)
        {
            _context.Productes.Remove(producte);
            await _context.SaveChangesAsync();
            TempData["Missatge"] = "Producte eliminat correctament.";
        }
        return RedirectToAction(nameof(Index));
    }
}
