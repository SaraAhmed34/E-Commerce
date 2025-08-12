using Domain.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace Services
{
    public class ServiceManager(IUnitOfWork unitOfWork, IMapper mapper,
        IBasketRepository basketRepository,
        UserManager<ApplicationUser> userManager,
        IOptions<JWTOptions> options) 
        : IServiceManager
    {
        private readonly Lazy<IProductService> _lazyProductService =
            new (()=>new ProductService(unitOfWork,mapper));

        private readonly Lazy<IBasketService> _lazyBasketService =
            new(() => new BasketService(basketRepository, mapper));

        private readonly Lazy<IAuthenticationService> _lazyAuthenticationService =
            new(() => new AuthenticationService(userManager, options, mapper));
        private readonly Lazy<IOrderService> _lazyOrderService =
            new(() => new OrderService(mapper, unitOfWork, basketRepository));

        public IProductService ProductService => _lazyProductService.Value;

        public IBasketService BasketService => _lazyBasketService.Value;

        public IAuthenticationService AuthenticationService => _lazyAuthenticationService.Value;

        public IOrderService OrderService => _lazyOrderService.Value;
    }
}
