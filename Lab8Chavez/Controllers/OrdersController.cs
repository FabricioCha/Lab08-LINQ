// Controllers/OrdersController.cs
using Lab8Chavez.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lab8Chavez.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;

    public OrdersController(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    [HttpGet("{orderId}/products")]
    public async Task<IActionResult> GetProductsInOrder(int orderId)
    {
        var products = await _orderRepository.GetProductsInOrderAsync(orderId);
        return Ok(products);
    }
    
    [HttpGet("{orderId}/total-quantity")]
    public async Task<IActionResult> GetTotalQuantity(int orderId)
    {
        var totalQuantity = await _orderRepository.GetTotalProductQuantityInOrderAsync(orderId);
        return Ok(totalQuantity);
    }
    
    [HttpGet("after-date/{date}")]
    public async Task<IActionResult> GetOrdersAfterDate(DateTime date)
    {
        var orders = await _orderRepository.GetOrdersAfterDateAsync(date);
        return Ok(orders);
    }
    
    [HttpGet("with-details")]
    public async Task<IActionResult> GetAllOrdersWithDetails()
    {
        var ordersWithDetails = await _orderRepository.GetAllOrdersWithDetailsAsync();
        return Ok(ordersWithDetails);
    }
}