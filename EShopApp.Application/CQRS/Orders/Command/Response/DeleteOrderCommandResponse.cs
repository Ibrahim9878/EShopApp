namespace EShopApp.Application.CQRS.Orders.Command.Response;

public class DeleteOrderCommandResponse
{
    public int Id { get; set; }
    public string OrderNumber { get; set; }
    public List<string> ProductNames { get; set; }
}
