using EShopApp.Domain.Entities.Concretes;

namespace EShopApp.Application.CQRS.Orders.Query.Response;

public class GetAllOrderQueryResponse
{
    public int Id { get; set; }
    public string OrderNumber { get; set; }
    public List<string> ProductNames { get; set; }
}
