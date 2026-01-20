using Microsoft.AspNetCore.Mvc;
using Webshop.API.Converter;
using Webshop.API.Dtos;
using Webshop.Service;

namespace Webshop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string orderField = "")
    {
        var products = await _productService.GetProductsAsync(orderField);
        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> Add(ProductEditDto dto)
    {
        var product = ProductConverter.FromEditDto(dto);

        await _productService.AddProductAsync(product);

        return Created();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var product = await _productService.GetProductAsync(id);

        if (product == null)
        {
            return NotFound("product not found");
        }

        return Ok(product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, ProductEditDto dto)
    {
        var product = ProductConverter.FromEditDto(dto);

        await _productService.UpdateProductAsync(id, product);

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await _productService.DeleteProductAsync(id);

        return Ok();
    }

}
