// Repositories/OrderRepository.cs
using Lab8Chavez.Models;
using Lab8Chavez.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Lab8Chavez.Repositories;

public class OrderRepository : GenericRepository<order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ProductDetailDto>> GetProductsInOrderAsync(int orderId)
    {
        // El error CS1061 se soluciona usando el nombre correcto del DbSet aquí.
        // Reemplaza "NOMBRE_CORRECTO_DBSET" con el nombre que encuentres en AppDbContext.cs
        return await _context.orderdetails 
            .Where(od => od.orderid == orderId)
            .Include(od => od.product)
            .Select(od => new ProductDetailDto(od.product.name, od.quantity))
            .ToListAsync();
    }

    public async Task<int> GetTotalProductQuantityInOrderAsync(int orderId)
    {
        // Haz el mismo reemplazo del nombre del DbSet aquí.
        return await _context.orderdetails
            .Where(od => od.orderid == orderId)
            .SumAsync(od => od.quantity);
    }
    
    public async Task<IEnumerable<order>> GetOrdersAfterDateAsync(DateTime date)
    {
        return await _context.orders // O el nombre correcto de tu DbSet de Órdenes
            .Where(o => o.orderdate > date) // Filtra donde la fecha sea mayor
            .ToListAsync();
    }
    
    public async Task<IEnumerable<OrderDetailDto>> GetAllOrdersWithDetailsAsync()
    {
        return await _context.orderdetails // <-- Usa el nombre correcto de tu DbSet
            .Include(od => od.product) // Carga los datos del producto relacionado
            .Select(od => new OrderDetailDto(
                od.orderid, // <-- Usa el nombre correcto de la propiedad
                od.product.name, 
                od.quantity)) // <-- Usa el nombre correcto de la propiedad
            .ToListAsync();
    }
}