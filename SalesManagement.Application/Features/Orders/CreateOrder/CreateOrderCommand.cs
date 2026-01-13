using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesManagement.Application.Features.Orders.CreateOrder
{
    public record CreateOrderCommand(
        Guid CustomerId,
        List<CreateOrderItemDto> Items
    ) : IRequest<Guid>;

}
