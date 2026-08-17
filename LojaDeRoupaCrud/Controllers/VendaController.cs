using LojaDeRoupaCrud.Areas.Identity.Data;
using LojaDeRoupaCrud.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class VendaController : Controller
{
    private readonly LojaDeRoupaCrudContext _context;

    public VendaController(LojaDeRoupaCrudContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Vendas.Include(v => v.Produto).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var venda = await _context.Vendas
            .Include(v => v.Produto)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (venda == null) return NotFound();

        return View(venda);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarSelects();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Cliente,ProdutoId,Funcionario,Quantidade")] Venda venda)
    {
        if (ModelState.IsValid)
        {
            _context.Add(venda);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await CarregarSelects(venda.Cliente, venda.ProdutoId, venda.Funcionario);
        return View(venda);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var venda = await _context.Vendas.FindAsync(id);
        if (venda == null) return NotFound();

        await CarregarSelects(venda.Cliente, venda.ProdutoId, venda.Funcionario);
        return View(venda);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Cliente,ProdutoId,Funcionario,Quantidade")] Venda venda)
    {
        if (id != venda.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(venda);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VendaExists(venda.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        await CarregarSelects(venda.Cliente, venda.ProdutoId, venda.Funcionario);
        return View(venda);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var venda = await _context.Vendas
            .Include(v => v.Produto)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (venda == null) return NotFound();

        return View(venda);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var venda = await _context.Vendas.FindAsync(id);
        if (venda != null) _context.Vendas.Remove(venda);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarSelects(string? clienteSelecionado = null, int? produtoSelecionado = null, string? funcionarioSelecionado = null)
    {
        ViewData["Cliente"] = new SelectList(await _context.Clientes.OrderBy(c => c.Nome).ToListAsync(), "Nome", "Nome", clienteSelecionado);
        ViewData["ProdutoId"] = new SelectList(await _context.Produtos.OrderBy(p => p.Nome).ToListAsync(), "Id", "Nome", produtoSelecionado);
        ViewData["Funcionario"] = new SelectList(await _context.Funcionarios.OrderBy(f => f.Nome).ToListAsync(), "Nome", "Nome", funcionarioSelecionado);
    }

    private bool VendaExists(int? id)
    {
        return _context.Vendas.Any(e => e.Id == id);
    }
}
