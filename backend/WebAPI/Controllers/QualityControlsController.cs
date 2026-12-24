using System.Threading.Tasks;
using Business.Handlers.QualityControls.Commands;
using Business.Handlers.UserGroups.Queries;
using Entities.Constants;
using Entities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    /// <summary>
    /// QualityControls
    /// </summary>
    [Route("api/v{version:apiVersion}/quality-controls")]
    [ApiController]
    public class QualityControlsController : BaseApiController
    {
        /// <summary>
        /// Users in the machinist group
        /// </summary>
        /// <returns></returns>
        [HttpGet("machinists")]
        public async Task<IActionResult> GetMachinists()
        {
            return GetResponseOnlyResultData(await Mediator.Send(new GetUsersByGroupNameQuery { GroupName = GroupNames.Machinist }));
        }

        /// <summary>
        /// Users in the section manager group
        /// </summary>
        /// <returns></returns>
        [HttpGet("section-managers")]
        public async Task<IActionResult> GetSectionManagers()
        {
            return GetResponseOnlyResultData(await Mediator.Send(new GetUsersByGroupNameQuery { GroupName = GroupNames.SectionManager }));
        }

        /// <summary>
        /// Start control
        /// </summary>
        /// <param name="createQualityControl"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateQualityControlCommand createQualityControl)
        {
            return GetResponseOnlyResultData(await Mediator.Send(createQualityControl));
        }

        /// <summary>
        /// Add defect to control
        /// </summary>
        /// <param name="id"></param>
        /// <param name="defectDefinitionId"></param>
        /// <returns></returns>
        [HttpPost("{id}/defects/{defectDefinitionId}")]
        public async Task<IActionResult> AddDefect([FromRoute] int id, [FromRoute] int defectDefinitionId)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(new CreateQualityControlDefectCommand
            {
                QualityControlId = id,
                DefectDefinitionId = defectDefinitionId
            }));
        }

        /// <summary>
        /// Delete defect from control
        /// </summary>
        /// <param name="id"></param>
        /// <param name="defectDefinitionId"></param>
        /// <returns></returns>
        [HttpDelete("{id}/defects/{defectDefinitionId}")]
        public async Task<IActionResult> DeleteDefect([FromRoute] int id, [FromRoute] int defectDefinitionId)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(new DeleteQualityControlDefectCommand
            {
                QualityControlId = id,
                DefectDefinitionId = defectDefinitionId
            }));
        }

        /// <summary>
        /// Finish control
        /// </summary>
        /// <param name="id"></param>
        /// <param name="finishQualityControlDto"></param>
        /// <returns></returns>
        [HttpPut("{id}/finish")]
        public async Task<IActionResult> Finish([FromRoute] int id, [FromBody] FinishQualityControlDto finishQualityControlDto)
        {
            return GetResponseOnlyResultMessage(await Mediator.Send(new FinishQualityControlCommand
            {
                Id = id,
                FinishType = finishQualityControlDto.FinishType,
                Evaluation = finishQualityControlDto.Evaluation,
                DurationSeconds = finishQualityControlDto.DurationSeconds
            }));
        }
    }
}