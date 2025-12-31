using Microsoft.EntityFrameworkCore;
using MyApp.Data.Context;
using MyApp.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public readonly MyAppDbContext _context;
        public ProductRepository(MyAppDbContext context) 
        {
            _context = context;
        }
        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var result = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (result == null)
            {
                return null;
            }
            return await _context.Products.FindAsync(id);
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}
