using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Shared.Orders;

namespace Presentation.Controllers
{
    [Authorize]
    public class OrdersController(IServiceManager serviceManager)
        : APIController
    {
        // Create (Address, basketId , deliveryMethodId) => OrdersResponse
        [HttpPost]
        public async Task<ActionResult<OrderResponse>> Create(OrderRequest request)
            => Ok(await serviceManager.OrderService.CreateAsync(request, GetEmailFromToken()));

        //GetAll
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResponse>>> GetAll()
            => Ok(await serviceManager.OrderService.GetAllAsync(GetEmailFromToken()));

        //Get
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderResponse>> Get(Guid id)
            => Ok(await serviceManager.OrderService.GetAsync(id));

        // GetDeliveryMethods
        [HttpGet("deliveryMethods"), AllowAnonymous]
        public async Task<ActionResult<IEnumerable<DeliveryMethodResponse>>> GetDeliveryMethods()
            => Ok(await serviceManager.OrderService.GetDeliveryMethodAsync());

    }
}
