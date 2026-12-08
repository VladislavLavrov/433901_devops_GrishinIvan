using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PropertyManager.Simple.Data;
using PropertyManager.Simple.Models;

namespace PropertyManager.Simple.Controllers;

public class PropertiesController : Controller
{
    private readonly AppDbContext _db;

    public PropertiesController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _db.PropertyItems
            .OrderBy(item => item.Id)
            .ToListAsync();

        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string category, decimal cost)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category))
        {
            TempData["Error"] = "Укажите название и категорию.";
            return RedirectToAction(nameof(Index));
        }

        if (cost < 0)
        {
            TempData["Error"] = "Стоимость не может быть отрицательной.";
            return RedirectToAction(nameof(Index));
        }

        _db.PropertyItems.Add(new PropertyItem
        {
            Name = name.Trim(),
            Category = category.Trim(),
            Cost = cost
        });
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.PropertyItems.FindAsync(id);
        if (item is not null)
        {
            _db.PropertyItems.Remove(item);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
