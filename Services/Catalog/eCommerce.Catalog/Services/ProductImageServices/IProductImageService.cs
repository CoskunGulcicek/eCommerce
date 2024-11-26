using eCommerce.Catalog.Dtos.ProductDetailDtos;
using eCommerce.Catalog.Dtos.ProductImageDtos;

namespace eCommerce.Catalog.Services.ProductImageImageServices;

public interface IProductImageService
{
    Task<List<ResultProductImageDto>> GetAllProductImagesAsync();
    Task CreateProductImageAsync(CreateProductImageDto createProductImageDto);
    Task UpdateProductImageAsync(UpdateProductImageDto updateProductImageDto);
    Task DeleteProductImageAsync(string id);
    Task<GetByIdProductImageDto> getByIdProductImageAsync(string id);
}
