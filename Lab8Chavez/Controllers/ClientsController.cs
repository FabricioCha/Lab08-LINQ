// Controllers/ClientsController.cs
using Lab8Chavez.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lab8Chavez.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientsController : ControllerBase
{
    private readonly IClientRepository _clientRepository;

    public ClientsController(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchByName([FromQuery] string name)
    {
        var clients = await _clientRepository.FindByNameAsync(name);
        return Ok(clients);
    }
    
    [HttpGet("with-most-orders")]
    public async Task<IActionResult> GetClientWithMostOrders()
    {
        var client = await _clientRepository.GetClientWithMostOrdersAsync();
        if (client == null)
        {
            return NotFound();
        }
        return Ok(client);
    }
    
    [HttpGet("{clientId}/products")]
    public async Task<IActionResult> GetProductsByClient(int clientId)
    {
        var products = await _clientRepository.GetProductsByClientAsync(clientId);
        return Ok(products);
    }
}