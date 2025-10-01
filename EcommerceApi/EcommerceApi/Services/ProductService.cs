using EcommerceApi.Models;
using EcommerceApi.Models.DTOs;
using EcommerceApi.Repositories;

namespace EcommerceApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(MapToDto);
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            return product != null ? MapToDto(product) : null;
        }

        public async Task<ProductDto?> GetProductByCodeAsync(string productCode)
        {
            var product = await _productRepository.GetByProductCodeAsync(productCode);
            return product != null ? MapToDto(product) : null;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category)
        {
            var products = await _productRepository.GetByCategoryAsync(category);
            return products.Select(MapToDto);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            var product = new Product
            {
                Category = createProductDto.Category,
                ProductCode = createProductDto.ProductCode,
                Name = createProductDto.Name,
                Price = createProductDto.Price,
                MinimumQuantity = createProductDto.MinimumQuantity,
                DiscountRate = createProductDto.DiscountRate
            };

            var createdProduct = await _productRepository.CreateAsync(product);
            return MapToDto(createdProduct);
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(updateProductDto.Category))
                product.Category = updateProductDto.Category;

            if (!string.IsNullOrEmpty(updateProductDto.ProductCode))
                product.ProductCode = updateProductDto.ProductCode;

            if (!string.IsNullOrEmpty(updateProductDto.Name))
                product.Name = updateProductDto.Name;

            if (updateProductDto.Price.HasValue)
                product.Price = updateProductDto.Price.Value;

            if (updateProductDto.MinimumQuantity.HasValue)
                product.MinimumQuantity = updateProductDto.MinimumQuantity.Value;

            if (updateProductDto.DiscountRate.HasValue)
                product.DiscountRate = updateProductDto.DiscountRate.Value;

            var updatedProduct = await _productRepository.UpdateAsync(product);
            return MapToDto(updatedProduct);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return false;
            }

            await _productRepository.DeleteAsync(id);
            return true;
        }

        public async Task<bool> ProductCodeExistsAsync(string productCode)
        {
            return await _productRepository.ProductCodeExistsAsync(productCode);
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Category = product.Category,
                ProductCode = product.ProductCode,
                Name = product.Name,
                ImagePath = product.ImagePath,
                Price = product.Price,
                MinimumQuantity = product.MinimumQuantity,
                DiscountRate = product.DiscountRate,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }
    }
}
