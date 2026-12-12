using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Osni_CRUD.Data;
using Osni_CRUD.Models;

namespace Osni_CRUD.Controllers;

public class AlugueresController : Controller
{
    private readonly ApplicationDbContext _context;

    public AlugueresController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Alugueres
    public IActionResult Index()
    {
        var alugueres = _context.Alugueres.ToList();
        return View(alugueres);
    }

        // GET: /Alugueres/Registar
    [HttpGet]
    public IActionResult Registar()
    {
        return View("Cadastrar", new AluguerModel());
    }

        // POST: /Alugueres/Cadastrar
    [HttpPost]
    public IActionResult Cadastrar(AluguerModel aluguer)
    {
        if (ModelState.IsValid)
        {
            _context.Alugueres.Add(aluguer);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(aluguer);
    }

        // GET: /Alugueres/Editar/5
    [HttpGet]
    public IActionResult Editar(int? id)
    {
        if (id == null || id == 0)
        {
            return NotFound();
        }

        AluguerModel? aluguer = _context.Alugueres.FirstOrDefault(x => x.Id == id);

        if (aluguer == null)
        {
            return NotFound();
        }

        return View(aluguer);
    }

        // GET: /Alugueres/Excluir/5
    [HttpGet]
    public IActionResult Excluir(int? id)
    {
        if (id == null || id == 0)
        {
            return NotFound();
        }

        AluguerModel? aluguer = _context.Alugueres.FirstOrDefault(x => x.Id == id);

        if (aluguer == null)
        {
            return NotFound();
        }

        return View(aluguer);
    }

        // POST: /Alugueres/Excluir
    [HttpPost]
    public IActionResult Excluir(AluguerModel aluguer)
    {
        if (aluguer == null || aluguer.Id == 0)
        {
            return NotFound();
        }

        _context.Alugueres.Remove(aluguer);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    // GET: /Alugueres/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var aluguer = await _context.Alugueres.FirstOrDefaultAsync(a => a.Id == id);
        if (aluguer == null) return NotFound();

        return View(aluguer);
    }

    // GET: /Alugueres/Create
    public IActionResult Create()
    {
        return View(new AluguerModel());
    }

    // POST: /Alugueres/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Cliente,Vendedor,Veiculo,DataAluguer")] AluguerModel aluguer)
    {
        if (!ModelState.IsValid) return View(aluguer);

        _context.Add(aluguer);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Aluguer criado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Alugueres/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var aluguer = await _context.Alugueres.FindAsync(id);
        if (aluguer == null) return NotFound();

        return View(aluguer);
    }

    // POST: /Alugueres/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Cliente,Vendedor,Veiculo,DataAluguer")] AluguerModel aluguer)
    {
        if (id != aluguer.Id) return NotFound();
        if (!ModelState.IsValid) return View(aluguer);

        try
        {
            _context.Update(aluguer);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Alugueres.AnyAsync(a => a.Id == id)) return NotFound();
            throw;
        }

        TempData["Sucesso"] = "Aluguer atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Alugueres/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var aluguer = await _context.Alugueres.FirstOrDefaultAsync(a => a.Id == id);
        if (aluguer == null) return NotFound();

        return View(aluguer);
    }

    // POST: /Alugueres/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var aluguer = await _context.Alugueres.FindAsync(id);
        if (aluguer != null)
        {
            _context.Alugueres.Remove(aluguer);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Aluguer apagado com sucesso.";
        }

        return RedirectToAction(nameof(Index));
    }
}
