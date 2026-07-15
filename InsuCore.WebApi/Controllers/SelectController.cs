using InsuCore.Application.Services;
using InsuCore.Infrastructure.Repositories;
using InsuCore.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsuCore.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SelectController : ControllerBase
    {

        private LogRepository _logRepository; 
        private FormService _formService;
        public SelectController()
        {
            _logRepository = new LogRepository(); 
            _formService = new FormService();
        }

        [HttpGet("Selections")]
        public async Task<IActionResult> GetSelections(string selectionType)
        {
            try
            {
                var selections = _formService.GetSelections(selectionType);
                return Ok(ApiResponse<List<Selection>>.SuccessResponse(selections));
            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "SelectContoller");
                return Ok(ApiResponse<List<Selection>>.ErrorResponse());

            }
        }

        [HttpGet("QueriedSelections")]
        public async Task<IActionResult> GetQueriedSelections(string selectionType, int selectedId)
        {
            try
            {
                var professions = _formService.GetQueriedSelections(selectionType, selectedId);
                return Ok(ApiResponse<List<Selection>>.SuccessResponse(professions));
            }
            catch (Exception ex)
            {
                _logRepository.Save(ex, "SelectContoller");
                return Ok(ApiResponse<List<Selection>>.ErrorResponse());

            }
        }
    }
}
