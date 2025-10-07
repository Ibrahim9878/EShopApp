using EShopApp.Application.CQRS.Categories.Command.Response;
using EShopApp.Application.CQRS.Orders.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Orders.Command.Request;

public class DeleteOrderCommandRequest : IRequest<ResponseModel<DeleteOrderCommandResponse>>
{
    public int Id { get; set; }
}
