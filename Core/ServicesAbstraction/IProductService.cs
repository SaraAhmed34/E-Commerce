using Shared.DataTransferObject;
using Shared.DataTransferObject.Products;

namespace ServicesAbstraction
{
    public interface IProductService
    {
        Task<PaginatedResponse<ProductResponse>> GetAllProductsAsync(ProductQueryParameters queryParameters);
        Task<ProductResponse> GetProductsAsync(int id);
        Task<IEnumerable<BrandResponse>> GetBrandAsync();
        Task<IEnumerable<TypeResponse>> GetTypeAsync();
    }
}
