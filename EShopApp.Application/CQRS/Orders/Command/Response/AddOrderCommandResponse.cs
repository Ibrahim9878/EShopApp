using EShopApp.Application.CQRS.Categories.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Orders.Command.Response;

public class AddOrderCommandResponse
{
    public string OrderNumber { get; set; }
    public List<int> ProductIds { get; set; }
}
