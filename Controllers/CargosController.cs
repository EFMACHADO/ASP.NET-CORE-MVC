using GestaoEmpregados.Data;
using GestaoEmpregados.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoEmpregados.Controllers;

[Authorize(Roles = IdentitySeed.AdministratorRole)]
public class CargosController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var cargos = await context.Cargos.AsNoTracking()
            .OrderBy(cargo => cargo.Nome)
            .ToListAsync();
        return View(cargos);
    }

    public IActionResult Create() => View(new Cargo());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Activo")] Cargo cargo)
    {
        cargo.Nome = cargo.Nome.Trim();
        if (await context.Cargos.AnyAsync(item => item.Nome == cargo.Nome))
            ModelState.AddModelError(nameof(cargo.Nome), "Já existe um cargo com este nome.");

        if (!ModelState.IsValid)
            return View(cargo);

        context.Cargos.Add(cargo);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var cargo = await context.Cargos.FindAsync(id);
        return cargo is null ? NotFound() : View(cargo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Activo")] Cargo cargo)
    {
        if (id != cargo.Id) return NotFound();

        cargo.Nome = cargo.Nome.Trim();
        if (await context.Cargos.AnyAsync(item => item.Id != id && item.Nome == cargo.Nome))
            ModelState.AddModelError(nameof(cargo.Nome), "Já existe um cargo com este nome.");

        if (!ModelState.IsValid)
            return View(cargo);

        var existing = await context.Cargos.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Nome = cargo.Nome;
        existing.Activo = cargo.Activo;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var cargo = await context.Cargos.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
        return cargo is null ? NotFound() : View(cargo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cargo = await context.Cargos.FindAsync(id);
        if (cargo is null) return RedirectToAction(nameof(Index));

        context.Cargos.Remove(cargo);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
