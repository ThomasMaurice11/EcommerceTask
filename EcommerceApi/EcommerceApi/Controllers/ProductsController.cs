using Microsoft.AspNetCore.Mvc;
using EcommerceApi.Models.DTOs;
using EcommerceApi.Services;
using Microsoft.AspNetCore.Authorization;

namespace EcommerceApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IImageService _imageService;

        public ProductsController(IProductService productService, IImageService imageService)
        {
            _productService = productService;
            _imageService = imageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet("code/{productCode}")]
        public async Task<IActionResult> GetProductByCode(string productCode)
        {
            var product = await _productService.GetProductByCodeAsync(productCode);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetProductsByCategory(string category)
        {
            var products = await _productService.GetProductsByCategoryAsync(category);
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if product code already exists
            if (await _productService.ProductCodeExistsAsync(createProductDto.ProductCode))
                return BadRequest("Product code already exists");

            var product = await _productService.CreateProductAsync(createProductDto);
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if new product code already exists (if being updated)
            if (!string.IsNullOrEmpty(updateProductDto.ProductCode))
            {
                var existingProduct = await _productService.GetProductByCodeAsync(updateProductDto.ProductCode);
                if (existingProduct != null && existingProduct.Id != id)
                    return BadRequest("Product code already exists");
            }

            var product = await _productService.UpdateProductAsync(id, updateProductDto);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{id}/image")]
        public async Task<IActionResult> UploadProductImage(int id, IFormFile image)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            var imagePath = await _imageService.SaveImageAsync(image, product.ProductCode);
            if (imagePath == null)
                return BadRequest("Invalid image file");

            // Update product with image path
            var updateDto = new UpdateProductDto();
            var updatedProduct = await _productService.UpdateProductAsync(id, updateDto);
            
            return Ok(new { imagePath, imageUrl = _imageService.GetImageUrl(imagePath) });
        }

        [HttpDelete("{id}/image")]
        public async Task<IActionResult> DeleteProductImage(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            if (string.IsNullOrEmpty(product.ImagePath))
                return BadRequest("Product has no image");

            var result = await _imageService.DeleteImageAsync(product.ImagePath);
            if (!result)
                return BadRequest("Failed to delete image");

            return Ok(new { message = "Image deleted successfully" });
        }
    }
}
