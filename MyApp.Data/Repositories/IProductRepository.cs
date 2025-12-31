using MyApp.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Data.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync(); 
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
    }
}
