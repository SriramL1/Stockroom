using InventoryApp.Data;
using InventoryApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp.Pages.Products;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;
    public EditModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Product Product { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();
        Product = product;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var existing = await _context.Products.FindAsync(Product.Id);
        if (existing == null) return NotFound();

        existing.Name = Product.Name;
        existing.SKU = Product.SKU;
        existing.Category = Product.Category;
        existing.Price = Product.Price;
        existing.Quantity = Product.Quantity;
        existing.Supplier = Product.Supplier;
        existing.Description = Product.Description;
        existing.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Products.Any(p => p.Id == Product.Id)) return NotFound();
            throw;
        }

        TempData["Success"] = $"Product \"{existing.Name}\" updated successfully!";
        return RedirectToPage("Index");
    }
}
