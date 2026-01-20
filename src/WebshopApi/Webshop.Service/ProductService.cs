using Microsoft.EntityFrameworkCore;
using Webshop.EF;
using Webshop.EF.Models;

namespace Webshop.Service;

public class ProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetProductsAsync(string orderField)
    {
        var query = _context.Products.AsQueryable();

        switch (orderField)
        {
            case "price":

                query = query.OrderBy(p => p.Price);

                break;

            case "name":

                query = query.OrderBy(p => p.Name);

                break;

            default:

                break;
        }

        return await query.ToListAsync();
    }

    public async Task<Product?> GetProductAsync(int id) => await _context.Products.FindAsync(id);

    public async Task<Product?> AddProductAsync(Product product)
    {
        await _context.Products.AddAsync(product);

        await _context.SaveChangesAsync();

        return product;
    }

    public async Task UpdateProductAsync(int id, Product product)
    {
        var dbProduct = await GetProductAsync(id);

        if (dbProduct != null)
        {
            dbProduct.Name = product.Name;

            dbProduct.Price = product.Price;

            dbProduct.Stock = product.Stock;

            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteProductAsync(int id)
    {
        var dbProduct = await GetProductAsync(id);

        if (dbProduct != null)
        {
            _context.Products.Remove(dbProduct);

            await _context.SaveChangesAsync();
        }
    }

}
