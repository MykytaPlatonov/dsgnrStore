using DesignerStore.Data;
using DesignerStore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DesignerStore.Controllers;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Показати кошик
    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }

    // Додати товар
    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, string size)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound();

        var cart = GetCart();
        var existingItem = cart.FirstOrDefault(c => c.ProductId == productId && c.Size == size);

        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Size = size ?? "Один розмір",
                Quantity = 1
            });
        }

        SaveCart(cart);
        return RedirectToAction("Index"); // Переходимо в кошик після додавання
    }

    // Очистити кошик
    public IActionResult ClearCart()
    {
        HttpContext.Session.Remove("Cart");
        return RedirectToAction("Index");
    }

    // Допоміжні методи для роботи з сесією
    private List<CartItem> GetCart()
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        return string.IsNullOrEmpty(cartJson) ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(cartJson)!;
    }

    private void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
    }
}