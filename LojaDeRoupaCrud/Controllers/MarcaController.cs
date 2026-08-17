using LojaDeRoupaCrud.Areas.Identity.Data;
using LojaDeRoupaCrud.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class MarcaController : Controller
{
    private readonly LojaDeRoupaCrudContext _context;

    public MarcaController(LojaDeRoupaCrudContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Marcas.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var marca = await _context.Marcas.FirstOrDefaultAsync(m => m.Id == id);
        if (marca == null) return NotFound();

        return View(marca);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nome")] Marca marca)
    {
        if (ModelState.IsValid)
        {
            _context.Add(marca);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(marca);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var marca = await _context.Marcas.FindAsync(id);
        if (marca == null) return NotFound();

        return View(marca);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nome")] Marca marca)
    {
        if (id != marca.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(marca);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MarcaExists(marca.Id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(marca);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var marca = await _context.Marcas.FirstOrDefaultAsync(m => m.Id == id);
        if (marca == null) return NotFound();

        return View(marca);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var marca = await _context.Marcas
            .Include(m => m.Produtos)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (marca != null)
        {
            if (marca.Produtos.Any())
            {
                ModelState.AddModelError(string.Empty, "Não é possível excluir uma marca que possui produtos cadastrados.");
                return View("Delete", marca);
            }

            _context.Marcas.Remove(marca);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool MarcaExists(int? id)
    {
        return _context.Marcas.Any(e => e.Id == id);
    }
}
