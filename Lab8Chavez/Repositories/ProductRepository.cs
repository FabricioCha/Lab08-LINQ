// Repositories/ProductRepository.cs

using Microsoft.EntityFrameworkCore;
using Lab8Chavez.Models; // Namespace de tus modelos

namespace Lab8Chavez.Repositories;

public class ProductRepository : GenericRepository<product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<product>> GetByPriceAsync(decimal price)
    {
        return await _context.products
            .Where(p => p.price > price)
            .ToListAsync();
    }
    
    public async Task<product?> GetMostExpensiveAsync()
    {
        return await _context.products
            .OrderByDescending(p => p.price) // Ordena de mayor a menor por precio
            .FirstOrDefaultAsync(); // Toma el primero o null si no hay ninguno
    }
    
    public async Task<decimal?> GetAveragePriceAsync()
    {
        // Primero, verificamos si hay algún producto para evitar un error si la tabla está vacía.
        if (!await _context.products.AnyAsync())
        {
            return null;
        }

        return await _context.products
            .AverageAsync(p => p.price); // <-- Recuerda usar el nombre correcto para la propiedad Price
    }
    
    public async Task<IEnumerable<product>> GetProductsWithoutDescriptionAsync()
    {
        return await _context.products
            .Where(p => string.IsNullOrEmpty(p.description)) // <-- Recuerda usar el nombre correcto para la propiedad Description
            .ToListAsync();
    }
    
    public async Task<IEnumerable<client>> GetClientsByProductAsync(int productId)
    {
        return await _context.orderdetails // Empezamos en los detalles de la orden
            .Where(od => od.productid == productId) // Filtramos por el producto
            .Include(od => od.order) // Incluimos la orden...
            .ThenInclude(o => o.client) // ...para poder incluir al cliente
            .Select(od => od.order.client) // Seleccionamos el cliente de esa orden
            .Distinct() // Obtenemos solo clientes únicos
            .ToListAsync();
    }
}