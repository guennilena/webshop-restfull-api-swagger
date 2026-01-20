using Microsoft.EntityFrameworkCore;
using Webshop.EF;
using Webshop.EF.Models;

namespace Webshop.Service;

public class OrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Order> GetOrderAsync(int orderId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task<IEnumerable<Order>> GetOrdersAsync(string username)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .Where(o => o.Username == username)
            .ToListAsync();
    }
}
