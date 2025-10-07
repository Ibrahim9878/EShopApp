using EShopApp.Application.CQRS.Orders.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Orders.Command.Request;

public class AddOrderCommandRequest: IRequest<ResponseModel<AddOrderCommandResponse>>
{
    public string OrderNumber { get; set; }
    public List<int> ProductIds { get; set; }
}
