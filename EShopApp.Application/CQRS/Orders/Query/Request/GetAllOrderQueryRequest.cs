using EShopApp.Application.CQRS.Orders.Query.Response;
using EShopApp.Common.GlobalResponse.Generics;
using MediatR;

namespace EShopApp.Application.CQRS.Orders.Query.Request;

public class GetAllOrderQueryRequest :IRequest<Pagination<GetAllOrderQueryResponse>>
{
    public int Page { get; set; }
    public int Size { get; set; }
}
