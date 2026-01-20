using Webshop.API.Dtos;
using Webshop.EF.Models;

namespace Webshop.API.Converter;

public class ProductConverter
{

    public static Product FromEditDto(ProductEditDto dto)
    {
        return new Product
        {
            Name = dto.Name,

            Price = dto.Price,

            Stock = dto.Stock
        };
    }

}
