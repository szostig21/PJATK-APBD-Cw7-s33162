using ComputerComponentsApi.DTOs;
using ComputerComponentsApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComputerComponentsApi.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PcListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PcListDto>>> GetAll()
    {
        var pcs = await _pcService.GetAllAsync();

        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    [ProducesResponseType(typeof(PcDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PcDetailsDto>> GetByIdWithComponents(int id)
    {
        var pc = await _pcService.GetWithComponentsAsync(id);

        if (pc is null)
        {
            return NotFound($"PC with id {id} was not found.");
        }

        return Ok(pc);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PcListDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PcListDto>> Create(PcCreateDto dto)
    {
        var createdPc = await _pcService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetByIdWithComponents),
            new { id = createdPc.Id },
            createdPc
        );
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, PcUpdateDto dto)
    {
        var updated = await _pcService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound($"PC with id {id} was not found.");
        }

        return Ok();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound($"PC with id {id} was not found.");
        }

        return NoContent();
    }
}