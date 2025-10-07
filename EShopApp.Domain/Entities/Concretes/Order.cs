using EShopApp.Domain.Entities.BaseEntities;

namespace EShopApp.Domain.Entities.Concretes;

public class Order:BaseEntity
{
    public string  OrderNumber { get; set; }
    public List<Product> Products { get; set; }     
}
