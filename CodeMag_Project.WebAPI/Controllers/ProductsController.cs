using CodeMag_Project.Domain.Entities;
using CodeMag_Project.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Product>> AddProduct(Product product)
    {
        var customerExists = await _context.Customers.AnyAsync(c => c.Id == product.CustomerId);
        if (!customerExists) return BadRequest("Geçersiz Müşteri ID");

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return Ok(product);
    }
}