// Repositories/IClientRepository.cs
using Lab8Chavez.Models;
using Lab8Chavez.Dtos;
namespace Lab8Chavez.Repositories;

public interface IClientRepository : IGenericRepository<client>
{
    Task<IEnumerable<client>> FindByNameAsync(string name);
    Task<ClientOrderCountDto?> GetClientWithMostOrdersAsync();
    Task<IEnumerable<product>> GetProductsByClientAsync(int clientId);
}