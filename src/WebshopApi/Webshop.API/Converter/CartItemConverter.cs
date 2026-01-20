using Webshop.API.Dtos;
using Webshop.EF.Models;

namespace Webshop.API.Converter;

public class CartItemConverter
{
    public static CartItemDto ToDto(CartItem cartItem)
    {
        return new CartItemDto
        {
            ProductId = cartItem.ProductId,

            ProductName = cartItem.Product.Name,

            Price = cartItem.Product.Price,

            Quantity = cartItem.Quantity
        };
    }
}

