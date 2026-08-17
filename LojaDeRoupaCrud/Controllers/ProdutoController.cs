using LojaDeRoupaCrud.Areas.Identity.Data;
using LojaDeRoupaCrud.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class ProdutoController : Controller
{
    private readonly LojaDeRoupaCrudContext _context;

    public ProdutoController(LojaDeRoupaCrudContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Produtos.Include(p => p.Marca).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var produtos = await _context.Produtos
            .Include(p => p.Marca)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (produtos == null) return NotFound();

        return View(produtos);
    }

    public async Task<IActionResult> Create()
    {
        ViewData["MarcaId"] = new SelectList(await _context.Marcas.OrderBy(m => m.Nome).ToListAsync(), "Id", "Nome");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nome,MarcaId,Preco,Estoque")] Produtos produtos)
    {
        if (ModelState.IsValid)
        {
            _context.Add(produtos);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["MarcaId"] = new SelectList(await _context.Marcas.OrderBy(m => m.Nome).ToListAsync(), "Id", "Nome", produtos.MarcaId);
        return View(produtos);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var produtos = await _context.Produtos.FindAsync(id);
        if (produtos == null) return NotFound();

        ViewData["MarcaId"] = new SelectList(await _context.Marcas.OrderBy(m => m.Nome).ToListAsync(), "Id", "Nome", produtos.MarcaId);
        return View(produtos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nome,MarcaId,Preco,Estoque")] Produtos produtos)
    {
        if (id != produtos.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(produtos);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProdutosExists(produtos.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewData["MarcaId"] = new SelectList(await _context.Marcas.OrderBy(m => m.Nome).ToListAsync(), "Id", "Nome", produtos.MarcaId);
        return View(produtos);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var produtos = await _context.Produtos
            .Include(p => p.Marca)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (produtos == null) return NotFound();

        return View(produtos);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var produtos = await _context.Produtos.FindAsync(id);
        if (produtos != null) _context.Produtos.Remove(produtos);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProdutosExists(int? id)
    {
        return _context.Produtos.Any(e => e.Id == id);
    }
}
