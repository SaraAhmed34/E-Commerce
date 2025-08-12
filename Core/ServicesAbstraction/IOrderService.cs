using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Orders;

namespace ServicesAbstraction
{
    public interface IOrderService
    {
        // Create ()
        Task<OrderResponse> CreateAsync(OrderRequest request, string email);
        Task<OrderResponse> GetAsync(Guid id);
        Task<IEnumerable<OrderResponse>> GetAllAsync(string email);
        Task<IEnumerable<DeliveryMethodResponse>> GetDeliveryMethodAsync();
    }
}
