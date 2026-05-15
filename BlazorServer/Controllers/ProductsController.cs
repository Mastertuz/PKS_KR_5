using BlazorServer.Data;
using BlazorServer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(ShopDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts()
    {
        return await db.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        var products = await db.Products.ToListAsync();
        var existing = products.FirstOrDefault(item => IsSameName(item.Name, product.Name));

        if (existing is not null)
        {
            MergeProduct(existing, product);
            await db.SaveChangesAsync();
            return Ok(existing);
        }

        product.Id = 0;
        product.Name = product.Name.Trim();
        product.Category = product.Category.Trim();
        product.Description = product.Description.Trim();
        db.Products.Add(product);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduct(Product product)
    {
        var existing = await db.Products.FindAsync(product.Id);
        if (existing is null)
        {
            return NotFound();
        }

        var products = await db.Products.ToListAsync();
        var duplicate = products.FirstOrDefault(item => item.Id != product.Id && IsSameName(item.Name, product.Name));

        if (duplicate is not null)
        {
            MergeProduct(duplicate, product);
            db.Products.Remove(existing);
            await db.SaveChangesAsync();
            return NoContent();
        }

        existing.Name = product.Name;
        existing.Category = product.Category.Trim();
        existing.Price = product.Price;
        existing.Stock = product.Stock;
        existing.Description = product.Description.Trim();

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteProduct([FromQuery] int id)
    {
        return await DeleteById(id);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProductByRoute(int id)
    {
        return await DeleteById(id);
    }

    private async Task<IActionResult> DeleteById(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static void MergeProduct(Product target, Product source)
    {
        target.Name = target.Name.Trim();
        target.Stock += source.Stock;
    }

    private static bool IsSameName(string left, string right)
    {
        return string.Equals(left.Trim(), right.Trim(), StringComparison.CurrentCultureIgnoreCase);
    }
}
