using EShopApp.Application.CQRS.Categories.Query.Request;
using EShopApp.Application.CQRS.Categories.Query.Response;
using EShopApp.Application.CQRS.Orders.Query.Request;
using EShopApp.Application.CQRS.Orders.Query.Response;
using EShopApp.Common.GlobalResponse.Generics;
using EShopApp.Domain.Entities.Concretes;
using EShopApp.Repository.Common;
using MediatR;

namespace EShopApp.Application.CQRS.Orders.Handler.QueryHandler;

public class GetAllOrderQueryHandler : IRequestHandler<GetAllOrderQueryRequest, Pagination<GetAllOrderQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllOrderQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Pagination<GetAllOrderQueryResponse>> Handle(GetAllOrderQueryRequest request, CancellationToken cancellationToken)
    {
        var orders = await _unitOfWork.Orders.GetAllOrders();
        var totalItems = orders.Count;
        var pagedOrders = orders
    .Skip((request.Page - 1) * request.Size)
    .Take(request.Size)
    .ToList();

        var response = pagedOrders.Select(o => new GetAllOrderQueryResponse
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            ProductNames = o.Products.Where(p => p.IsDeleted == false).Select(p => p.Name).ToList()
        }).ToList();
        return new Pagination<GetAllOrderQueryResponse>(response, totalItems, request.Page, request.Size);


    }
}
