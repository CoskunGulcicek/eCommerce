using eCommerce.Catalog.Dtos.CategoryDtos;
using eCommerce.Catalog.Dtos.ProductDetailDtos;

namespace eCommerce.Catalog.Services.ProductDetailServices
{
    public interface IProductDetailService
    {
        Task<List<ResultProductDetailDto>> GetAllProductDetailsAsync();
        Task CreateProductDetailAsync(CreateProductDetailDto createProductDetailDto);
        Task UpdateProductDetailAsync(UpdateProductDetailDto updateProductDetailDto);
        Task DeleteProductDetailAsync(string id);
        Task<GetByIdProductDetailDto> getByIdProductDetailAsync(string id);

    }
}
