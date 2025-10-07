using EShopApp.Application.CQRS.Categories.Command.Request;
using EShopApp.Application.CQRS.Categories.Command.Response;
using EShopApp.Application.CQRS.Orders.Command.Request;
using EShopApp.Application.CQRS.Orders.Command.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EShopApp.Application.CQRS.Orders.Handler.CommandHandler;

public class AddOrderCommandHandler : IRequestHandler<AddOrderCommandRequest, ResponseModel<AddOrderCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddOrderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<ResponseModel<AddOrderCommandResponse>> Handle(AddOrderCommandRequest request, CancellationToken cancellationToken)
    {
        var products = _unitOfWork.Products.GetAllAsync().Result;
        var order = new Order
        {
            OrderNumber = request.OrderNumber,
            Products = products.Where(p => request.ProductIds.Contains(p.Id)).ToList()
        };
        await _unitOfWork.Orders.AddOrderAsync(order);
        await _unitOfWork.SaveChangeAsync();
        var response = new AddOrderCommandResponse
        { 
            OrderNumber = request.OrderNumber,
            ProductIds = request.ProductIds
        };
        return new ResponseModel<AddOrderCommandResponse>(response);
    }
}
