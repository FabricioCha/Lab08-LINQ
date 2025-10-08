// Controllers/ProductsController.cs
using Lab8Chavez.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lab8Chavez.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;

    public ProductsController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [HttpGet("price-greater-than/{price}")]
    public async Task<IActionResult> GetProductsByPrice(decimal price)
    {
        var products = await _productRepository.GetByPriceAsync(price);
        return Ok(products);
    }
    
    [HttpGet("most-expensive")]
    public async Task<IActionResult> GetMostExpensive()
    {
        var product = await _productRepository.GetMostExpensiveAsync();

        if (product == null)
        {
            return NotFound(); // Devuelve un 404 si no se encuentran productos
        }

        return Ok(product);
    }
    
    [HttpGet("average-price")]
    public async Task<IActionResult> GetAveragePrice()
    {
        var averagePrice = await _productRepository.GetAveragePriceAsync();
        return Ok(averagePrice);
    }
    
    [HttpGet("without-description")]
    public async Task<IActionResult> GetProductsWithoutDescription()
    {
        var products = await _productRepository.GetProductsWithoutDescriptionAsync();
        return Ok(products);
    }
    
    [HttpGet("{productId}/clients")]
    public async Task<IActionResult> GetClientsByProduct(int productId)
    {
        var clients = await _productRepository.GetClientsByProductAsync(productId);
        return Ok(clients);
    }
    
    
}