using System.Threading.Tasks;
using Business.Handlers.Machines.Commands;
using Business.Handlers.Machines.Queries;
using Entities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    /// <summary>
    /// Machines
    /// </summary>
    [Route("api/v{version:apiVersion}/machines")]
    [ApiController]
    public class MachinesController : BaseApiController
    {
        /// <summary>
        /// List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            return GetResponseOnlyResultData(await Mediator.Send(new GetMachinesQuery()));
        }

        /// <summary>
        /// Get by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return GetResponseOnlyResultData(await Mediator.Send(new GetMachineQuery { Id = id }));
        }

        /// <summary>
        /// Add
        /// </summary>
        /// <param name="createMachine"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateMachineCommand createMachine)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(createMachine));
        }

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateMachineDto"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateMachineDto updateMachineDto)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(new UpdateMachineCommand
            {
                Id = id,
                Name = updateMachineDto.Name,
                MachineType = updateMachineDto.MachineType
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
            return GetResponseOnlyResultMessage(await Mediator.Send(new DeleteMachineCommand { Id = id }));
        }
    }
}