using MachinePark.Application.Dto;
using Microsoft.AspNetCore.Mvc;

namespace MachinePark.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MachinesController : ControllerBase
{
    [HttpGet(Name = nameof(GetMachines))]
    public IActionResult GetMachines()
    {
        throw new NotImplementedException();
    }

    [HttpPost(Name = nameof(AddMachine))]
    public IActionResult AddMachine()
    {
        throw new NotImplementedException();
    }

    [HttpPost(Name = nameof(RemoveMachine))]
    public IActionResult RemoveMachine()
    {
        throw new NotImplementedException();
    }

    [HttpPost(Name = nameof(StartMachine))]
    public IActionResult StartMachine(Guid id)
    {
        throw new NotImplementedException();
    }

    [HttpPost(Name = nameof(StopMachine))]
    public IActionResult StopMachine(Guid id)
    {
        throw new NotImplementedException();
    }

    [HttpPost(Name = nameof(UpdateMachineData))]
    public IActionResult UpdateMachineData(Guid id, MachineDto machine)
    {
        throw new NotImplementedException();
    }
}
