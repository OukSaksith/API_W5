using API_W5;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] ProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Prevent duplicate ProId
        if (await _db.Products.AnyAsync(p => p.ProId == dto.ProId))
            return Conflict(new { message = "Product with this ProId already exists." });

        var product = new Product
        {
            ProId = dto.ProId,
            ProName = dto.ProName,
            Price = dto.Price
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpGet("by-proid/{proId}")]
    public async Task<IActionResult> GetByProId(string proId)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.ProId == proId);
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.Products
            .OrderBy(p => p.Id)
            .Select(p => new ProductDto
            {
                ProId = p.ProId,
                ProName = p.ProName,
                Price = p.Price
            })
            .ToListAsync();

        return Ok(items);
    }
}
