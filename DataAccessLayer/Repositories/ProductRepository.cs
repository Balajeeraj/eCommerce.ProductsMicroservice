using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories
{
    public class ProductRepository : RepositoryContracts.IProductRepository
    {
        private readonly Context.ApplicationDbContext _context;
        public ProductRepository(Context.ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Entities.Product> AddProductAsync(Entities.Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProductAsync(Guid productId)
        {
            _context.Products.Remove(new Entities.Product { ProductId = productId });
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Entities.Product>> GetAllProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Entities.Product?> GetproductByCondition(Expression<Func<Entities.Product, bool>> predicate)
        {
           
            return await _context.Products.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<Entities.Product>> GetproductsByCondition(Expression<Func<Entities.Product, bool>> predicate)
        {
            return await _context.Products.Where(predicate).ToListAsync();
        }

        public Task UpdateProductAsync(Product product)
        {
            Product? exsisitingptoduct = _context.Products.Find(product.ProductId);
            if (exsisitingptoduct != null)
            {
                exsisitingptoduct.ProductName = product.ProductName;
                exsisitingptoduct.Category = product.Category;
                exsisitingptoduct.UnitPrice = product.UnitPrice;
                exsisitingptoduct.QuantityInStock = product.QuantityInStock;
                _context.Products.Update(exsisitingptoduct);
                return _context.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }
    }
}
