using MachinePark.Application.Common;
using MachinePark.Application.Interfaces;
using MachinePark.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachinePark.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MachinesController(IMachineService machineService) : ControllerBase
{
    [HttpGet(Name = nameof(GetMachines))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMachines(
        [FromQuery] int offset = 0,
        [FromQuery] int count = 100,
        [FromQuery] string? filter = null,
        [FromQuery] string? sort = null,
        [FromQuery] string? order = null)
    {
        var result = await machineService.GetPagedAsync(offset, count, filter, sort, order);
        return Ok(result);
    }

    [HttpGet("{id:Guid}", Name = nameof(GetMachineById))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMachineById(Guid id)
    {
        var result = await machineService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Value) : NotFound();
    }

    [HttpPost(Name = nameof(AddMachine))]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddMachine([FromBody] AddMachineRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var machine = await machineService.AddMachineAsync(request.Name);
        return CreatedAtAction(nameof(GetMachineById), new { machine.Id }, machine);
    }

    [HttpDelete("{id:Guid}", Name = nameof(RemoveMachine))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveMachine(Guid id)
    {
        var result = await machineService.RemoveMachineAsync(id);
        return result.IsSuccess ? NoContent() : NotFound();
    }

    [HttpPost("{id:Guid}/start", Name = nameof(StartMachine))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartMachine(Guid id)
    {
        var result = await machineService.StartMachineAsync(id);
        return result.IsSuccess ? NoContent() : NotFound();
    }

    [HttpPost("{id:Guid}/stop", Name = nameof(StopMachine))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StopMachine(Guid id)
    {
        var result = await machineService.StopMachineAsync(id);
        return result.IsSuccess ? NoContent() : NotFound();
    }

    [HttpPatch("{id:Guid}", Name = nameof(UpdateMachineData))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateMachineData(Guid id, [FromBody] UpdateMachineDataRequestDto request)
    {
        var result = await machineService.UpdateMachineDataAsync(id, request.Data);
        return result.Error switch
        {
            ServiceError.NotFound => NotFound(),
            ServiceError.Conflict => Conflict(),
            _ => NoContent(),
        };
    }
}
