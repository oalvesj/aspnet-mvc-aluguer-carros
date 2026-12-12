using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Osni_CRUD.Data;
using Osni_CRUD.Models;

namespace Osni_CRUD.Controllers;

[Authorize]
public class AlugueresController : Controller
{
    private readonly ApplicationDbContext _context;

    public AlugueresController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Alugueres?pesquisa=texto&pagina=2
    public IActionResult Index(string pesquisa, int pagina = 1)
    {
        int itensPorPagina = 5;

        var query = _context.Alugueres.AsQueryable();

        if (!string.IsNullOrWhiteSpace(pesquisa))
        {
            string filtro = $"%{pesquisa.Trim()}%";

            query = query.Where(a => EF.Functions.Like(a.Cliente, filtro) ||
                                     EF.Functions.Like(a.Vendedor, filtro) ||
                                     EF.Functions.Like(a.Veiculo, filtro));
        }

        int totalRegistos = query.Count();
        int totalPaginas = (int)Math.Ceiling((double)totalRegistos / itensPorPagina);

        if (pagina < 1)
        {
            pagina = 1;
        }

        if (totalPaginas > 0 && pagina > totalPaginas)
        {
            pagina = totalPaginas;
        }

        var alugueres = query
            .OrderBy(a => a.Id)
            .Skip((pagina - 1) * itensPorPagina)
            .Take(itensPorPagina)
            .ToList();

        ViewBag.PaginaAtual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalRegistos = totalRegistos;
        ViewBag.Pesquisa = pesquisa;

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
    [ValidateAntiForgeryToken]
    public IActionResult Cadastrar(AluguerModel aluguer)
    {
        if (ModelState.IsValid)
        {
            _context.Alugueres.Add(aluguer);
            _context.SaveChanges();

            TempData["Mensagem"] = "Aluguer de veículo cadastrado com sucesso!";
            TempData["TipoMensagem"] = "success";

            return RedirectToAction("Index");
        }

        TempData["Mensagem"] = "Erro ao cadastrar aluguer de veículo.";
        TempData["TipoMensagem"] = "danger";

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

    // POST: /Alugueres/Editar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(AluguerModel aluguer)
    {
        if (ModelState.IsValid)
        {
            _context.Alugueres.Update(aluguer);
            _context.SaveChanges();

            TempData["Mensagem"] = "Aluguer de veículo atualizado com sucesso!";
            TempData["TipoMensagem"] = "success";

            return RedirectToAction("Index");
        }

        TempData["Mensagem"] = "Erro ao editar aluguer de veículo.";
        TempData["TipoMensagem"] = "danger";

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
    [ValidateAntiForgeryToken]
    public IActionResult Excluir(AluguerModel aluguer)
    {
        if (aluguer == null || aluguer.Id == 0)
        {
            TempData["Mensagem"] = "Erro ao excluir aluguer de veículo.";
            TempData["TipoMensagem"] = "danger";

            return RedirectToAction("Index");
        }

        _context.Alugueres.Remove(aluguer);
        _context.SaveChanges();

        TempData["Mensagem"] = "Aluguer de veículo excluído com sucesso!";
        TempData["TipoMensagem"] = "success";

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
}
