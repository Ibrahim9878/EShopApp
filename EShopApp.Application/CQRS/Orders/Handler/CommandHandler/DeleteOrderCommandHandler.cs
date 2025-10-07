using EShopApp.Application.CQRS.Categories.Command.Request;
using EShopApp.Application.CQRS.Categories.Command.Response;
using EShopApp.Application.CQRS.Orders.Command.Request;
using EShopApp.Application.CQRS.Orders.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Orders.Handler.CommandHandler;

public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommandRequest, ResponseModel<DeleteOrderCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteOrderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<DeleteOrderCommandResponse>> Handle(DeleteOrderCommandRequest request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.Id);
        _unitOfWork.Orders.Delete(request.Id);
        await _unitOfWork.SaveChangeAsync();
        var response = new DeleteOrderCommandResponse()
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            ProductNames = order.Products.Select(p => p.Name).ToList()  
        };
        return new ResponseModel<DeleteOrderCommandResponse>(response);
    }
}
