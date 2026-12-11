using GestaoEmpregados.Data;
using GestaoEmpregados.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoEmpregados.Controllers;

[Authorize(Roles = IdentitySeed.AdministratorRole)]
public class ServicosController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var servicos = await context.Servicos.AsNoTracking()
            .OrderBy(servico => servico.Nome)
            .ToListAsync();
        return View(servicos);
    }

    public IActionResult Create() => View(new Servico());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,ValorHora,Activo")] Servico servico)
    {
        servico.Nome = servico.Nome.Trim();
        if (await context.Servicos.AnyAsync(item => item.Nome == servico.Nome))
            ModelState.AddModelError(nameof(servico.Nome), "Já existe um serviço com este nome.");

        if (!ModelState.IsValid)
            return View(servico);

        context.Servicos.Add(servico);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var servico = await context.Servicos.FindAsync(id);
        return servico is null ? NotFound() : View(servico);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,ValorHora,Activo")] Servico servico)
    {
        if (id != servico.Id) return NotFound();

        servico.Nome = servico.Nome.Trim();
        if (await context.Servicos.AnyAsync(item => item.Id != id && item.Nome == servico.Nome))
            ModelState.AddModelError(nameof(servico.Nome), "Já existe um serviço com este nome.");

        if (!ModelState.IsValid)
            return View(servico);

        var existing = await context.Servicos.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Nome = servico.Nome;
        existing.ValorHora = servico.ValorHora;
        existing.Activo = servico.Activo;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var servico = await context.Servicos.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
        return servico is null ? NotFound() : View(servico);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var servico = await context.Servicos.FindAsync(id);
        if (servico is null) return RedirectToAction(nameof(Index));

        context.Servicos.Remove(servico);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
