
using LojaDeRoupaCrud.Areas.Identity.Data;
using LojaDeRoupaCrud.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class FuncionarioController : Controller
{
    private readonly LojaDeRoupaCrudContext _context;

    public FuncionarioController(LojaDeRoupaCrudContext context)
    {
        _context = context;
    }

    // GET: FUNCIONARIOSS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Funcionarios.ToListAsync());
    }

    // GET: FUNCIONARIOSS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var funcionarios = await _context.Funcionarios
            .FirstOrDefaultAsync(m => m.Id == id);
        if (funcionarios == null)
        {
            return NotFound();
        }

        return View(funcionarios);
    }

    // GET: FUNCIONARIOSS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FUNCIONARIOSS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nome,Cargo")] Funcionarios funcionarios)
    {
        if (ModelState.IsValid)
        {
            _context.Add(funcionarios);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(funcionarios);
    }

    // GET: FUNCIONARIOSS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var funcionarios = await _context.Funcionarios.FindAsync(id);
        if (funcionarios == null)
        {
            return NotFound();
        }
        return View(funcionarios);
    }

    // POST: FUNCIONARIOSS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nome,Cargo")] Funcionarios funcionarios)
    {
        if (id != funcionarios.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(funcionarios);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FuncionariosExists(funcionarios.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(funcionarios);
    }

    // GET: FUNCIONARIOSS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var funcionarios = await _context.Funcionarios
            .FirstOrDefaultAsync(m => m.Id == id);
        if (funcionarios == null)
        {
            return NotFound();
        }

        return View(funcionarios);
    }

    // POST: FUNCIONARIOSS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var funcionarios = await _context.Funcionarios.FindAsync(id);
        if (funcionarios != null)
        {
            _context.Funcionarios.Remove(funcionarios);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FuncionariosExists(int? id)
    {
        return _context.Funcionarios.Any(e => e.Id == id);
    }
}
