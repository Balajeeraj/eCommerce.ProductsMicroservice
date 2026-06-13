using AutoMapper;
using BusinessLogicLayer.Dto;
using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Validators;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    public class productService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<ProductAddRequest> _addRequestValidator;
        //private readonly IValidator<ProductUpdateRequest> _updateRequestValidator;

        public productService(IProductRepository productRepository, IMapper mapper, IValidator<ProductAddRequest> addRequestValidator)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _addRequestValidator = addRequestValidator;
        }
        public async Task<ProductResponse?> AddProductAsync(ProductAddRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var validationResult = await _addRequestValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);
            var productEntity = _mapper.Map<Product>(request);
            var addedProduct = await _productRepository.AddProductAsync(productEntity);
            return _mapper.Map<ProductResponse>(addedProduct);

        }
 
        public async Task<bool> DeleteProductAsync(Guid productId)
        {
            var result = await _productRepository.DeleteProductAsync(productId);
            return result;
        }

        public async Task<ProductResponse?> GetProductAsync(Expression<Func<Product, bool>> predicate)
        {
            var productEntity = await _productRepository.GetproductByCondition(predicate);
            return _mapper.Map<ProductResponse>(productEntity);
        }

        public async Task<List<ProductResponse?>> GetProductsAsync()
        {
            var productEntities = await _productRepository.GetAllProductsAsync();
            return _mapper.Map<List<ProductResponse?>>(productEntities);  
        }

        public async Task<List<ProductResponse?>> GetProductsAsync(Expression<Func<Product, bool>> predicate)
        {
              var productEntities = await _productRepository.GetproductsByCondition(predicate); 
                return _mapper.Map<List<ProductResponse?>>(productEntities);       
        }

        public Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
