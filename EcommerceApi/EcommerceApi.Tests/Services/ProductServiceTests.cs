using Xunit;
using Moq;
using EcommerceApi.Services;
using EcommerceApi.Models;
using EcommerceApi.Models.DTOs;
using EcommerceApi.Repositories;

namespace EcommerceApi.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _productRepositoryMock = new Mock<IProductRepository>();
            _productService = new ProductService(_productRepositoryMock.Object);
        }

        [Fact]
        public async Task GetAllProductsAsync_ReturnsAllProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1", ProductCode = "P01", Price = 100 },
                new Product { Id = 2, Name = "Product 2", ProductCode = "P02", Price = 200 }
            };

            _productRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(products);

            // Act
            var result = await _productService.GetAllProductsAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Equal("Product 1", result.First().Name);
        }

        [Fact]
        public async Task GetProductByIdAsync_ValidId_ReturnsProduct()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test Product", ProductCode = "P01", Price = 100 };
            _productRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(product);

            // Act
            var result = await _productService.GetProductByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
        }

        [Fact]
        public async Task GetProductByIdAsync_InvalidId_ReturnsNull()
        {
            // Arrange
            _productRepositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Product?)null);

            // Act
            var result = await _productService.GetProductByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateProductAsync_ValidProduct_ReturnsCreatedProduct()
        {
            // Arrange
            var createProductDto = new CreateProductDto
            {
                Category = "Electronics",
                ProductCode = "P01",
                Name = "Test Product",
                Price = 100,
                MinimumQuantity = 1,
                DiscountRate = 0
            };

            var createdProduct = new Product
            {
                Id = 1,
                Category = "Electronics",
                ProductCode = "P01",
                Name = "Test Product",
                Price = 100,
                MinimumQuantity = 1,
                DiscountRate = 0
            };

            _productRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Product>())).ReturnsAsync(createdProduct);

            // Act
            var result = await _productService.CreateProductAsync(createProductDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            Assert.Equal("P01", result.ProductCode);
        }

        [Fact]
        public async Task UpdateProductAsync_ValidId_ReturnsUpdatedProduct()
        {
            // Arrange
            var existingProduct = new Product
            {
                Id = 1,
                Name = "Old Name",
                ProductCode = "P01",
                Price = 100
            };

            var updateProductDto = new UpdateProductDto
            {
                Name = "New Name",
                Price = 150
            };

            _productRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(existingProduct);
            _productRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Product>())).ReturnsAsync(existingProduct);

            // Act
            var result = await _productService.UpdateProductAsync(1, updateProductDto);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task DeleteProductAsync_ValidId_ReturnsTrue()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Test Product" };
            _productRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(product);
            _productRepositoryMock.Setup(x => x.DeleteAsync(1)).Returns(Task.CompletedTask);

            // Act
            var result = await _productService.DeleteProductAsync(1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteProductAsync_InvalidId_ReturnsFalse()
        {
            // Arrange
            _productRepositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Product?)null);

            // Act
            var result = await _productService.DeleteProductAsync(999);

            // Assert
            Assert.False(result);
        }
    }
}
