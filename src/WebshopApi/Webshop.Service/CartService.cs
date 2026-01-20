using Microsoft.EntityFrameworkCore;
using Webshop.EF;
using Webshop.EF.Models;

namespace Webshop.Service;

public class CartService
{
    private readonly AppDbContext _context;

    public CartService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetCartAsync(string username)
    {
        return await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(c => c.Product)
            .FirstOrDefaultAsync(c => c.Username == username);
    }

    public async Task AddToCartAsync(string username, int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            throw new System.Exception("product not found");
        }

        if (product.Stock <= 0)
        {
            throw new System.Exception("product not in stock");
        }

        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.Username == username);

        if (cart == null)
        {
            cart = new Cart { Username = username };

            _context.Carts.Add(cart);
        }

        // check whether a CartItem already exists for this product
        var cartItem = cart.Items.FirstOrDefault(ci => ci.ProductId == productId);
        if (cartItem != null)
        {
            // increase quantity
            cartItem.Quantity++;
        }
        else
        {
            // add new CartItem
            cart.Items.Add(new CartItem
            {
                ProductId = productId,

                Quantity = 1,
            });
        }

        product.Stock--;

        await _context.SaveChangesAsync();
    }

    public async Task RemoveFromCartAsync(string username, int productId)
    {
        var cart = await _context.Carts
           .Include(c => c.Items)
           .FirstOrDefaultAsync(c => c.Username == username) ?? throw new Exception("cart not found");

        var cartItem = cart.Items.FirstOrDefault(ci => ci.ProductId == productId) ?? throw new Exception("product not in cart");

        if (cartItem.Quantity > 1)
        {
            cartItem.Quantity--;
        }
        else
        {
            cart.Items.Remove(cartItem);
        }

        var product = await _context.Products.FindAsync(productId) ?? throw new System.Exception("product not found");

        product.Stock++;

        await _context.SaveChangesAsync();
    }

    public async Task<Order> CheckoutAsync(string username)
    {
        var cart = await _context.Carts
              .Include(c => c.Items)
              .ThenInclude(ci => ci.Product)
              .FirstOrDefaultAsync(c => c.Username == username);

        if (cart == null || cart.Items.Count == 0)
        {
            throw new Exception("cart is empty");
        }

        var order = new Order
        {
            Username = username,

            OrderDate = DateTime.Now,

            OrderItems = new System.Collections.Generic.List<OrderItem>(),
        };

        decimal total = 0m;

        foreach (var cartItem in cart.Items)
        {
            var product = cartItem.Product;

            int quantity = cartItem.Quantity;

            decimal price = product.Price;

            total += price * quantity;

            order.OrderItems.Add(new OrderItem
            {
                ProductName = product.Name,

                Amount = quantity,

                PriceAtOrderDate = price,
            });
        }

        order.TotalSum = total;

        _context.Orders.Add(order);

        cart.Items.Clear();

        await _context.SaveChangesAsync();

        return order;
    }
}
