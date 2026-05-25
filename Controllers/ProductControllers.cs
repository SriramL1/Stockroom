using InventoryApp.Data;
using InventoryApp.DTOs;
using InventoryApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context) => _context = context;

    // ── Helpers ───────────────────────────────────────────────────────────

    private static ProductDto ToDto(Product p) => new()
    {
        Id          = p.Id,
        Name        = p.Name,
        Description = p.Description,
        Category    = p.Category,
        SKU         = p.SKU,
        Price       = p.Price,
        Quantity    = p.Quantity,
        Supplier    = p.Supplier,
        StockStatus = p.StockStatus,
        CreatedAt   = p.CreatedAt,
        UpdatedAt   = p.UpdatedAt,
    };

    // ── GET /api/products ─────────────────────────────────────────────────
    /// <summary>List all products with optional search, filter, sort, and pagination.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string?  search    = null,
        [FromQuery] string?  category  = null,
        [FromQuery] string?  stock     = null,   // "in" | "low" | "out"
        [FromQuery] string   sortBy    = "name",  // name | price | quantity | createdAt
        [FromQuery] string   sortDir   = "asc",   // asc | desc
        [FromQuery] int      page      = 1,
        [FromQuery] int      pageSize  = 10)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        page     = Math.Max(1, page);

        var query = _context.Products.AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p =>
                p.Name.Contains(search) ||
                p.SKU.Contains(search)  ||
                (p.Supplier != null && p.Supplier.Contains(search)));

        // Category filter
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);

        // Stock filter (evaluated after materialising because StockStatus is computed)
        if (!string.IsNullOrWhiteSpace(stock))
        {
            query = stock switch
            {
                "out" => query.Where(p => p.Quantity == 0),
                "low" => query.Where(p => p.Quantity > 0 && p.Quantity <= 10),
                "in"  => query.Where(p => p.Quantity > 10),
                _     => query
            };
        }

        // Sort
        query = (sortBy.ToLower(), sortDir.ToLower()) switch
        {
            ("price",     "desc") => query.OrderByDescending(p => p.Price),
            ("price",     _     ) => query.OrderBy(p => p.Price),
            ("quantity",  "desc") => query.OrderByDescending(p => p.Quantity),
            ("quantity",  _     ) => query.OrderBy(p => p.Quantity),
            ("createdat", "desc") => query.OrderByDescending(p => p.CreatedAt),
            ("createdat", _     ) => query.OrderBy(p => p.CreatedAt),
            (_,           "desc") => query.OrderByDescending(p => p.Name),
            _                     => query.OrderBy(p => p.Name),
        };

        var totalCount = await query.CountAsync();

        var products = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new PagedResult<ProductDto>
        {
            Data       = products.Select(ToDto),
            Page       = page,
            PageSize   = pageSize,
            TotalCount = totalCount,
        };

        return Ok(result);
    }

    // ── GET /api/products/{id} ─────────────────────────────────────────────
    /// <summary>Get a single product by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _context.Products.FindAsync(id);
        return product is null ? NotFound(new { message = $"Product {id} not found." }) : Ok(ToDto(product));
    }

    // ── GET /api/products/sku/{sku} ────────────────────────────────────────
    /// <summary>Look up a product by its SKU.</summary>
    [HttpGet("sku/{sku}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySku(string sku)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.SKU == sku);
        return product is null ? NotFound(new { message = $"SKU '{sku}' not found." }) : Ok(ToDto(product));
    }

    // ── GET /api/products/categories ──────────────────────────────────────
    /// <summary>Get a distinct list of all categories.</summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories()
    {
        var cats = await _context.Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
        return Ok(cats);
    }

    // ── GET /api/products/stats ────────────────────────────────────────────
    /// <summary>Get aggregated inventory statistics.</summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(InventoryStatsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats()
    {
        var products = await _context.Products.ToListAsync();

        var stats = new InventoryStatsDto
        {
            TotalProducts       = products.Count,
            InStockCount        = products.Count(p => p.Quantity > 10),
            LowStockCount       = products.Count(p => p.Quantity > 0 && p.Quantity <= 10),
            OutOfStockCount     = products.Count(p => p.Quantity == 0),
            TotalInventoryValue = products.Sum(p => p.Price * p.Quantity),
            ByCategory          = products
                .GroupBy(p => p.Category)
                .Select(g => new CategorySummaryDto
                {
                    Category     = g.Key,
                    ProductCount = g.Count(),
                    TotalQuantity = g.Sum(p => p.Quantity),
                    TotalValue   = g.Sum(p => p.Price * p.Quantity),
                })
                .OrderBy(c => c.Category),
        };

        return Ok(stats);
    }

    // ── POST /api/products ─────────────────────────────────────────────────
    /// <summary>Create a new product.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (await _context.Products.AnyAsync(p => p.SKU == dto.SKU))
            return Conflict(new { message = $"SKU '{dto.SKU}' already exists." });

        var product = new Product
        {
            Name        = dto.Name,
            Description = dto.Description,
            Category    = dto.Category,
            SKU         = dto.SKU,
            Price       = dto.Price,
            Quantity    = dto.Quantity,
            Supplier    = dto.Supplier,
            CreatedAt   = DateTime.UtcNow,
            UpdatedAt   = DateTime.UtcNow,
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToDto(product));
    }

    // ── PUT /api/products/{id} ─────────────────────────────────────────────
    /// <summary>Fully replace a product.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var product = await _context.Products.FindAsync(id);
        if (product is null) return NotFound(new { message = $"Product {id} not found." });

        // Check SKU uniqueness if it changed
        if (product.SKU != dto.SKU && await _context.Products.AnyAsync(p => p.SKU == dto.SKU && p.Id != id))
            return Conflict(new { message = $"SKU '{dto.SKU}' already in use." });

        product.Name        = dto.Name;
        product.Description = dto.Description;
        product.Category    = dto.Category;
        product.SKU         = dto.SKU;
        product.Price       = dto.Price;
        product.Quantity    = dto.Quantity;
        product.Supplier    = dto.Supplier;
        product.UpdatedAt   = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(ToDto(product));
    }

    // ── PATCH /api/products/{id} ───────────────────────────────────────────
    /// <summary>Partially update a product — only send fields you want to change.</summary>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return NotFound(new { message = $"Product {id} not found." });

        if (dto.SKU is not null && dto.SKU != product.SKU &&
            await _context.Products.AnyAsync(p => p.SKU == dto.SKU && p.Id != id))
            return Conflict(new { message = $"SKU '{dto.SKU}' already in use." });

        if (dto.Name        is not null) product.Name        = dto.Name;
        if (dto.Description is not null) product.Description = dto.Description;
        if (dto.Category    is not null) product.Category    = dto.Category;
        if (dto.SKU         is not null) product.SKU         = dto.SKU;
        if (dto.Price       is not null) product.Price       = dto.Price.Value;
        if (dto.Quantity    is not null) product.Quantity    = dto.Quantity.Value;
        if (dto.Supplier    is not null) product.Supplier    = dto.Supplier;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(ToDto(product));
    }

    // ── DELETE /api/products/{id} ──────────────────────────────────────────
    /// <summary>Delete a product.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return NotFound(new { message = $"Product {id} not found." });

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
