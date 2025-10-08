// Repositories/IOrderRepository.cs
using Lab8Chavez.Models;
using Lab8Chavez.Dtos;

namespace Lab8Chavez.Repositories;

public interface IOrderRepository : IGenericRepository<order>
{
    Task<IEnumerable<ProductDetailDto>> GetProductsInOrderAsync(int orderId);
    Task<int> GetTotalProductQuantityInOrderAsync(int orderId);
    Task<IEnumerable<order>> GetOrdersAfterDateAsync(DateTime date);
    Task<IEnumerable<OrderDetailDto>> GetAllOrdersWithDetailsAsync();
}