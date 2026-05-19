using ComputerApi.DTOs;
using ComputerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComputerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PCsController : ControllerBase
    {
        private readonly IPCService _pcService;

        public PCsController(IPCService pcService)
        {
            _pcService = pcService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPCs()
        {
            var pcs = await _pcService.GetAllPCsAsync();
            return Ok(pcs);
        }

        [HttpGet("{id}/components")]
        public async Task<IActionResult> GetPCComponents(int id)
        {
            var components = await _pcService.GetPCComponentsAsync(id);
            
            if (components == null)
            {
                return NotFound($"Komputer o podanym ID ({id}) nie istnieje.");
            }

            return Ok(components);
        }

        [HttpPost]
        public async Task<IActionResult> AddPC([FromBody] PCPostDTO newPcDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdPc = await _pcService.AddPCAsync(newPcDto);
            return Created($"api/pcs/{createdPc.Id}", createdPc); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePC(int id, [FromBody] PCPutDTO updatedPcDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isUpdated = await _pcService.UpdatePCAsync(id, updatedPcDto);
            
            if (!isUpdated)
            {
                return NotFound($"Nie znaleziono komputera o ID: {id}");
            }

            return Ok("Dane komputera zostały zaktualizowane.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePC(int id)
        {
            var isDeleted = await _pcService.DeletePCAsync(id);
            
            if (!isDeleted)
            {
                return NotFound($"Nie znaleziono komputera o ID: {id}");
            }

            return NoContent();
        }
    }
}