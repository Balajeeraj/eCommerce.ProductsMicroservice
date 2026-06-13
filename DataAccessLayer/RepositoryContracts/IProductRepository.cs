using DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.RepositoryContracts
{
    public interface IProductRepository
    {
            Task<IEnumerable<Entities.Product>> GetAllProductsAsync();
        Task<Entities.Product?> GetproductByCondition(Expression<Func<Entities.Product, bool>> predicate);
        Task<IEnumerable<Entities.Product>> GetproductsByCondition(Expression<Func<Entities.Product, bool>> predicate);

        // Task<Entities.Product> GetProductByIdAsync(Guid productId);
        Task<Entities.Product> AddProductAsync(Entities.Product product);
            Task UpdateProductAsync(Entities.Product product);
            Task<bool> DeleteProductAsync(Guid productId);
    }
}
