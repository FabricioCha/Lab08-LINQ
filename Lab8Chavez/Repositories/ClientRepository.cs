// Repositories/ClientRepository.cs
using Lab8Chavez.Models;
using Lab8Chavez.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Lab8Chavez.Repositories;

public class ClientRepository : GenericRepository<client>, IClientRepository
{
    public ClientRepository(AppDbContext context) : base(context)
    {
    }

    // Añade esta implementación
    public async Task<IEnumerable<client>> FindByNameAsync(string name)
    {
        // La consulta LINQ usa Where para filtrar y ToListAsync para ejecutar
        return await _context.clients.Where(c => c.name.Contains(name)).ToListAsync();
    }
    
    public async Task<ClientOrderCountDto?> GetClientWithMostOrdersAsync()
    {
        return await _context.orders // Empezamos con las órdenes
            .GroupBy(o => o.clientid) // Agrupamos todas las órdenes por el ID del cliente
            .Select(g => new // Proyectamos el resultado de la agrupación
            {
                ClientId = g.Key, // g.Key es el valor por el que agrupamos (ClientId)
                OrderCount = g.Count() // g.Count() es el número de elementos en el grupo
            })
            .OrderByDescending(x => x.OrderCount) // Ordenamos los resultados por el conteo de órdenes
            .Select(x => new ClientOrderCountDto(x.ClientId, x.OrderCount)) // Convertimos al DTO final
            .FirstOrDefaultAsync(); // Tomamos solo el primero (el que tiene más órdenes)
    }
    
    public async Task<IEnumerable<product>> GetProductsByClientAsync(int clientId)
    {
        return await _context.orders // Empezamos en las órdenes
            .Where(o => o.clientid == clientId) // Filtramos por el cliente
            .Include(o => o.orderdetails) // Incluimos los detalles de la orden
            .ThenInclude(od => od.product) // E incluimos el producto de cada detalle
            .SelectMany(o => o.orderdetails.Select(od => od.product)) // Aplanamos la lista de productos
            .Distinct() // Obtenemos solo productos únicos
            .ToListAsync();
    }
}