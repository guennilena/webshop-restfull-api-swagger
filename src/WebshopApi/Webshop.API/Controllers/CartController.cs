using Microsoft.AspNetCore.Mvc;
using Webshop.API.Converter;
using Webshop.API.Dtos;
using Webshop.Service;

namespace Webshop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string username)
    {
        var cart = await _cartService.GetCartAsync(username);

        if (cart == null)
        {
            return NotFound("cart not found");
        }

        var cartDtos = cart.Items?.Select(CartItemConverter.ToDto) ?? Enumerable.Empty<CartItemDto>();

        return Ok(cartDtos);
    }

    [HttpPost("{productId}")]
    public async Task<IActionResult> AddToCart([FromQuery] string username, int productId)
    {
        await _cartService.AddToCartAsync(username, productId);

        return Created();
    }

    [HttpDelete("{productId}")]
    public async Task<IActionResult> RemoveFromCart([FromQuery] string username, int productId)
    {
        await _cartService.RemoveFromCartAsync(username, productId);
        
        return Ok("product removed from cart");
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromQuery] string username)
    {
        var order = await _cartService.CheckoutAsync(username);

        return Ok(order);
    }
}
