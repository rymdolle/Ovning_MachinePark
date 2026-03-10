using System.ComponentModel.DataAnnotations;

namespace MachinePark.Application.Dto;

public record UpdateMachineDataRequestDto
{
    [Required]
    public required string Data { get; set; }
}
