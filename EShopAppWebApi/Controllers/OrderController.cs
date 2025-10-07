using EShopApp.Application.CQRS.Categories.Command.Request;
using EShopApp.Application.CQRS.Categories.Query.Request;
using EShopApp.Application.CQRS.Orders.Command.Request;
using EShopApp.Application.CQRS.Orders.Query.Request;
using EShopAppWebApi.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EShopAppWebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier}")]
    public class OrderController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> AddOrder(AddOrderCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllOrders([FromQuery] GetAllOrderQueryRequest request)
        {
            return Ok(await Sender.Send(request));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            return Ok(await Sender.Send(new DeleteOrderCommandRequest() { Id = id }));
        }
    }
}
