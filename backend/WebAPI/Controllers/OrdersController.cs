using System.Threading.Tasks;
using Business.Handlers.Orders.Commands;
using Business.Handlers.Orders.Queries;
using Entities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    /// <summary>
    /// Orders
    /// </summary>
    [Route("api/v{version:apiVersion}/orders")]
    [ApiController]
    public class OrdersController : BaseApiController
    {
        /// <summary>
        /// List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            return GetResponseOnlyResultData(await Mediator.Send(new GetOrdersQuery()));
        }

        /// <summary>
        /// Get by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return GetResponseOnlyResultData(await Mediator.Send(new GetOrderQuery { Id = id }));
        }

        /// <summary>
        /// Add
        /// </summary>
        /// <param name="createOrder"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateOrderCommand createOrder)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(createOrder));
        }

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateOrderDto"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateOrderDto updateOrderDto)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(new UpdateOrderCommand
            {
                Id = id,
                ModelName = updateOrderDto.ModelName,
                FabricType = updateOrderDto.FabricType
            }));
        }

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(new DeleteOrderCommand { Id = id }));
        }
    }
}