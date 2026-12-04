using GestaoEmpregados.Data;
using GestaoEmpregados.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoEmpregados.Controllers;

[Authorize(Roles = IdentitySeed.AdministratorRole)]
public class DepartmentsController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var departments = await context.Departments
            .AsNoTracking()
            .OrderBy(department => department.Name)
            .ToListAsync();

        return View(departments);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var department = await context.Departments
            .AsNoTracking()
            .Include(item => item.Employees)
            .SingleOrDefaultAsync(item => item.Id == id);

        return department is null ? NotFound() : View(department);
    }

    public IActionResult Create() => View(new Department());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description")] Department department)
    {
        department.Name = (department.Name ?? string.Empty).Trim();
        if (await context.Departments.AnyAsync(item => item.Name == department.Name))
        {
            ModelState.AddModelError(nameof(department.Name), "Já existe um departamento com este nome.");
        }

        if (!ModelState.IsValid)
        {
            return View(department);
        }

        context.Add(department);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var department = await context.Departments.FindAsync(id);
        return department is null ? NotFound() : View(department);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] Department department)
    {
        if (id != department.Id)
        {
            return NotFound();
        }

        department.Name = (department.Name ?? string.Empty).Trim();
        if (await context.Departments.AnyAsync(item => item.Id != id && item.Name == department.Name))
        {
            ModelState.AddModelError(nameof(department.Name), "Já existe um departamento com este nome.");
        }

        if (!ModelState.IsValid)
        {
            return View(department);
        }

        var existingDepartment = await context.Departments.FindAsync(id);
        if (existingDepartment is null)
        {
            return NotFound();
        }

        existingDepartment.Name = department.Name;
        existingDepartment.Description = department.Description;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var department = await context.Departments
            .AsNoTracking()
            .Include(item => item.Employees)
            .SingleOrDefaultAsync(item => item.Id == id);

        return department is null ? NotFound() : View(department);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var department = await context.Departments
            .Include(item => item.Employees)
            .SingleOrDefaultAsync(item => item.Id == id);

        if (department is null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (department.Employees.Count > 0)
        {
            ModelState.AddModelError(string.Empty, "Não é possível eliminar um departamento que ainda tem empregados.");
            return View("Delete", department);
        }

        context.Departments.Remove(department);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
