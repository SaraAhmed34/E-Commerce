namespace Services
{
    internal class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
    {
        public async Task<PaginatedResponse<ProductResponse>> GetAllProductsAsync(ProductQueryParameters queryParameters)
        {
            var specifications = new ProductWithBrandAndTypeSpecifications(queryParameters);
            var products = await unitOfWork.GetRepository<Product,int>().GetAllAsync(specifications);
            var data = mapper.Map<IEnumerable<Product>, IEnumerable<ProductResponse>>(products);
            var pageCount = data.Count();
            var totalCount = await unitOfWork.GetRepository<Product, int>().CountAsync(new ProductCountSpecifications(queryParameters));
            return new(queryParameters.PageIndex,pageCount, totalCount, data);
        }

        public async Task<ProductResponse> GetProductsAsync(int id)
        {
            var specifications = new ProductWithBrandAndTypeSpecifications(id);
            var product = await unitOfWork.GetRepository<Product,int>().GetAsync(specifications) ??
                throw new ProductNotFoundException(id);
            return mapper.Map<Product, ProductResponse>(product);
        }

        public async Task<IEnumerable<BrandResponse>> GetBrandAsync()
        {
            var repo = unitOfWork.GetRepository<ProductBrand, int>;
            var types = await repo().GetAllAsync();
            var result = mapper.Map<IEnumerable<ProductBrand>, IEnumerable<BrandResponse>>(types);
            return result;
        }

        public async Task<IEnumerable<TypeResponse>> GetTypeAsync()
        {
            var repo = unitOfWork.GetRepository<ProductType, int>;
            var types = await repo().GetAllAsync();
            var result = mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeResponse>>(types);
            return result;
        }
    }
}