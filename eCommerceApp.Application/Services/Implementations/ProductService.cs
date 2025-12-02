    
using AutoMapper;
using eCommerceApp.Application.DTOs;
using eCommerceApp.Application.DTOs.Product;
using eCommerceApp.Application.Services.Interfaces;
using eCommerceApp.Domain.Entities;
using eCommerceApp.Domain.Interfaces;
using eCommerceApp.Domain.Interfaces.ProductSearch;

namespace eCommerceApp.Application.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IGeneric<Product> _productRepository;
        private readonly IGeneric<Category> _categoryRepository;
        private readonly IMapper _mapper;
        private readonly IProductRepository _searchProduct;

        public ProductService(IGeneric<Product> productRepository, IMapper mapper, IProductRepository searchProduct, IGeneric<Category> categoryRepository)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _searchProduct = searchProduct;
            _categoryRepository = categoryRepository;
        }
        public async Task<ServiceResponse> AddAsync(CreateProduct product)
        {
            //tambahkan category
         
            var category = await _categoryRepository.GetByIdAsync(product.CategoryId);
            if (category == null)
            {
                return new ServiceResponse(
                    Success: false,
                    Message: "Category not found"
                );
            }
            // 🔹 Mapping dari DTO ke Entity
            var mappedData = _mapper.Map<Product>(product);
            // 🔹 Set navigasi Category agar relasi ikut terisi
            mappedData.Category = category;

            int result = await _productRepository.AddAsync(mappedData);

            return new ServiceResponse(
            Success: result > 0,
            Message: result > 0 ? "Product created successfully" : "Failed to create product"
            );
        }

        public async Task<ServiceResponse> DeleteAsync(Guid id)
        {
            int result = await _productRepository.DeleteAsync(id);
           
            return result > 0 ? new ServiceResponse(true, "Product deletd!") :
                new ServiceResponse(false, "Product failed to be deleted");
        }

        public async Task<IEnumerable<GetProduct>> GetAllAsync()
        {
            var rawData =  await _productRepository.GetAllAsync();
            if (!rawData.Any()) return [];
            
            return _mapper.Map<IEnumerable<GetProduct>>(rawData);

        }

        public async Task<GetProduct> GetByIdAsync(Guid id)
        {
            var rawData = await _productRepository.GetByIdAsync(id);
            if (rawData == null) return new GetProduct();

            return _mapper.Map<GetProduct>(rawData);
        }

       

        public async Task<ServiceResponse> UpdateAsync(UpdateProduct product)
        {
            var mappedData = _mapper.Map<Product>(product);
            int result = await _productRepository.UpdateAsync(mappedData);
            return new ServiceResponse(
            Success: result > 0,
            Message: result > 0 ? "Product updated successfully" : "Failed to updated product"
            );
        }

        public async Task<IEnumerable<GetProduct>> SearchByNameAsync(string name)
        {
            var rawData = await _searchProduct.SearchByNameAsync(name);
            if (!rawData.Any()) return [];

            return _mapper.Map<IEnumerable<GetProduct>>(rawData);
        }
    }
}
