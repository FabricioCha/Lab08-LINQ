// Repositories/IProductRepository.cs
using Lab8Chavez.Models; // Namespace de tus modelos

namespace Lab8Chavez.Repositories;

public interface IProductRepository : IGenericRepository<product>
{
    Task<IEnumerable<product>> GetByPriceAsync(decimal price);
    Task<product?> GetMostExpensiveAsync();
    Task<decimal?> GetAveragePriceAsync();
    Task<IEnumerable<product>> GetProductsWithoutDescriptionAsync();
    Task<IEnumerable<client>> GetClientsByProductAsync(int productId);
}