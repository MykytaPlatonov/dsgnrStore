using DesignerStore.Data;
using DesignerStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting; 
using Microsoft.AspNetCore.Authorization;

namespace DesignerStore.Controllers;


[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public ProductsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Products.ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Product product, List<IFormFile> uploadImages) // Додали uploadImages
{
    if (ModelState.IsValid)
    {
        // 1. СПОЧАТКУ ЗБЕРІГАЄМО ТОВАР, ЩОБ ВІН ОТРИМАВ ID
        _context.Add(product);
        await _context.SaveChangesAsync();

        // 2. ТЕПЕР ЗБЕРІГАЄМО ДОДАТКОВІ ФОТОГРАФІЇ
        if (uploadImages != null && uploadImages.Count > 0)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            foreach (var file in uploadImages)
            {
                if (file.Length > 0)
                {
                    // Генеруємо унікальне ім'я
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    // Зберігаємо файл у папку
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                    }

                    // Створюємо запис у базі даних (прив'язуємо до нового product.Id)
                    var productImage = new ProductImage
                    {
                        ProductId = product.Id, // Цей Id щойно згенерувала база
                        Url = "/images/products/" + uniqueFileName
                    };
                    _context.ProductImages.Add(productImage);
                }
            }
            // Зберігаємо записи про фото в базу
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
    return View(product);
}

public async Task<IActionResult> Edit(int? id)
{
    if (id == null) return NotFound();

    // Додали .Include(p => p.Images)
    var product = await _context.Products
        .Include(p => p.Images) 
        .FirstOrDefaultAsync(p => p.Id == id);

    if (product == null) return NotFound();
    return View(product);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Product product, List<IFormFile> uploadImages) // Додали uploadImages
{
    if (id != product.Id) return NotFound();

    if (ModelState.IsValid)
    {
        try
        {
            _context.Update(product);
            await _context.SaveChangesAsync();

            // Логіка збереження додаткових фото
            if (uploadImages != null && uploadImages.Count > 0)
            {
                // Шлях до папки wwwroot/images/products
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                foreach (var file in uploadImages)
                {
                    if (file.Length > 0)
                    {
                        // Генеруємо унікальне ім'я, щоб фото не перезаписали одне одного
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        // Записуємо в базу
                        var productImage = new ProductImage
                        {
                            ProductId = product.Id,
                            Url = "/images/products/" + uniqueFileName
                        };
                        _context.ProductImages.Add(productImage);
                    }
                }
                await _context.SaveChangesAsync();
            }
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ProductExists(product.Id)) return NotFound();
            else throw;
        }
        return RedirectToAction(nameof(Index));
    }
    return View(product);
}

public async Task<IActionResult> Delete(int? id)
{
    if (id == null) return NotFound();
    var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
    if (product == null) return NotFound();
    return View(product);
}

[HttpPost, ActionName("Delete")]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var product = await _context.Products.FindAsync(id);
    if (product != null)
    {
        _context.Products.Remove(product);
    }
    await _context.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}

[HttpPost]
public async Task<IActionResult> DeleteImage(int imageId, int productId)
{
    var image = await _context.ProductImages.FindAsync(imageId);
    if (image != null)
    {
        // Видаляємо файл з сервера
        var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, image.Url.TrimStart('/'));
        if (System.IO.File.Exists(imagePath)) System.IO.File.Delete(imagePath);

        // Видаляємо з бази
        _context.ProductImages.Remove(image);
        await _context.SaveChangesAsync();
    }
    return RedirectToAction(nameof(Edit), new { id = productId });
}
private bool ProductExists(int id) => _context.Products.Any(e => e.Id == id);
}