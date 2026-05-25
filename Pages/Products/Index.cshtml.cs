using InventoryApp.Data;
using InventoryApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp.Pages.Products;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context) => _context = context;

    public IList<Product> Products { get; set; } = new List<Product>();

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? CategoryFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? StockFilter { get; set; }

    public IList<string> Categories { get; set; } = new List<string>();

    public int TotalProducts { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public decimal TotalInventoryValue { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
            query = query.Where(p => p.Name.Contains(SearchTerm) || p.SKU.Contains(SearchTerm) || (p.Supplier != null && p.Supplier.Contains(SearchTerm)));

        if (!string.IsNullOrWhiteSpace(CategoryFilter))
            query = query.Where(p => p.Category == CategoryFilter);

        if (StockFilter == "low")
            query = query.Where(p => p.Quantity > 0 && p.Quantity <= 10);
        else if (StockFilter == "out")
            query = query.Where(p => p.Quantity == 0);
        else if (StockFilter == "in")
            query = query.Where(p => p.Quantity > 10);

        Products = await query.OrderBy(p => p.Name).ToListAsync();

        var allProducts = await _context.Products.ToListAsync();
        Categories = allProducts.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        TotalProducts = allProducts.Count;
        LowStockCount = allProducts.Count(p => p.Quantity > 0 && p.Quantity <= 10);
        OutOfStockCount = allProducts.Count(p => p.Quantity == 0);
        TotalInventoryValue = allProducts.Sum(p => p.Price * p.Quantity);
    }
}
