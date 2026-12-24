using System.Threading.Tasks;
using Business.Handlers.DefectDefinitions.Commands;
using Business.Handlers.DefectDefinitions.Queries;
using Entities.Dtos;
using Entities.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    /// <summary>
    /// DefectDefinitions
    /// </summary>
    [Route("api/v{version:apiVersion}/defect-definitions")]
    [ApiController]
    public class DefectDefinitionsController : BaseApiController
    {
        /// <summary>
        /// List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            return GetResponseOnlyResultData(await Mediator.Send(new GetDefectDefinitionsQuery()));
        }

        /// <summary>
        /// Defect definitions of the given section
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        [HttpGet("sections/{section}")]
        public async Task<IActionResult> GetListBySection([FromRoute] Section section)
        {
            return GetResponseOnlyResultData(await Mediator.Send(new GetDefectDefinitionsBySectionQuery { Section = section }));
        }

        /// <summary>
        /// Get by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return GetResponseOnlyResultData(await Mediator.Send(new GetDefectDefinitionQuery { Id = id }));
        }

        /// <summary>
        /// Add
        /// </summary>
        /// <param name="createDefectDefinition"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateDefectDefinitionCommand createDefectDefinition)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(createDefectDefinition));
        }

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateDefectDefinitionDto"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateDefectDefinitionDto updateDefectDefinitionDto)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(new UpdateDefectDefinitionCommand
            {
                Id = id,
                Name = updateDefectDefinitionDto.Name,
                IsDefect = updateDefectDefinitionDto.IsDefect,
                OrderIndex = updateDefectDefinitionDto.OrderIndex,
                Section = updateDefectDefinitionDto.Section,
                ColorCode = updateDefectDefinitionDto.ColorCode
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
            return GetResponseOnlyResultMessage(await Mediator.Send(new DeleteDefectDefinitionCommand { Id = id }));
        }
    }
}