using BusinessLogicLayer.Dto;
using DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.ServiceContracts
{
    public interface IProductService
    {
        Task<List<ProductResponse?>> GetProductsAsync();

        Task<ProductResponse?> GetProductAsync(Expression<Func<Product, bool>> predicate);

        Task<List<ProductResponse?>> GetProductsAsync(Expression<Func<Product, bool>> predicate);
        Task<ProductResponse?> AddProductAsync(ProductAddRequest request);
        Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest request);
        Task<bool> DeleteProductAsync(Guid productId);  
    }
}
