using DesignerStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesignerStore.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? category, string? searchString)
    {
        var products = from p in _context.Products
                       where p.IsAvailable
                       select p;

        if (!string.IsNullOrEmpty(category))
        {
            products = products.Where(p => p.Category == category);
            ViewData["CurrentCategory"] = category; 
        }
      
        if (!string.IsNullOrEmpty(searchString))
        {
            var searchLower = searchString.ToLower();
            products = products.Where(p => p.Name.ToLower().Contains(searchLower) || 
                                          (p.Description != null && p.Description.ToLower().Contains(searchLower)));
        }

        // сортування: найновіші
        return View(await products.OrderByDescending(p => p.Id).ToListAsync());
    }

    // сторінка детальніше
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // Змінюємо цей рядок:
        var product = await _context.Products
            .Include(p => p.Images) // <-- ОСЬ ЦЕЙ РЯДОК ТРЕБА ДОДАТИ
            .FirstOrDefaultAsync(m => m.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}