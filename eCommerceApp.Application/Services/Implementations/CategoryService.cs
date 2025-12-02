
using AutoMapper;
using eCommerceApp.Application.DTOs;
using eCommerceApp.Application.DTOs.Category;
using eCommerceApp.Application.DTOs.Product;
using eCommerceApp.Application.Services.Interfaces;
using eCommerceApp.Domain.Entities;
using eCommerceApp.Domain.Interfaces;
using eCommerceApp.Domain.Interfaces.CategorySpecifics;

namespace eCommerceApp.Application.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IGeneric<Category> _categoryRepository;
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categorySpecifics;

        public CategoryService(IGeneric<Category> categoryRepository, IMapper mapper, ICategoryRepository categorySpecifics)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _categorySpecifics = categorySpecifics;
        }

        public async Task<ServiceResponse> AddAsync(CreateCategory category)
        {
            var mappedData = _mapper.Map<Category>(category);
            int result = await _categoryRepository.AddAsync(mappedData);
            return new ServiceResponse(
            Success: result > 0,
            Message: result > 0 ? "Category created successfully" : "Failed to create category"
            );
        }

        public async Task<ServiceResponse> DeleteAsync(Guid id)
        {
            int result = await _categoryRepository.DeleteAsync(id);
           
            return result > 0 ? new ServiceResponse(true, "Category deletd!") :
                new ServiceResponse(false, "Category failed to be deleted");
        }

        public async Task<IEnumerable<GetCategory>> GetAllAsync()
        {
            var rawData = await _categoryRepository.GetAllAsync();
            if (!rawData.Any()) return [];

            return _mapper.Map<IEnumerable<GetCategory>>(rawData);
        }

        public async Task<GetCategory> GetByIdAsync(Guid id)
        {
            var rawData = await _categoryRepository.GetByIdAsync(id);
            if (rawData == null) return new GetCategory();

            return _mapper.Map<GetCategory>(rawData);
        }

       
        public async Task<ServiceResponse> UpdateAsync(UpdateCategory category)
        {
            var mappedData = _mapper.Map<Category>(category);
            int result = await _categoryRepository.UpdateAsync(mappedData);
            return new ServiceResponse(
            Success: result > 0,
            Message: result > 0 ? "Category updated successfully" : "Failed to updated category"
            );
        }
        public async Task<IEnumerable<GetProduct>> GetProductsByCategoryAsync(Guid categoryId)
        {
           var products = await _categorySpecifics.GetProductsByCategoryAsync(categoryId);
            if (products == null || !products.Any())
                return Enumerable.Empty<GetProduct>();

            return _mapper.Map<IEnumerable<GetProduct>>(products);
        }

    }
}
