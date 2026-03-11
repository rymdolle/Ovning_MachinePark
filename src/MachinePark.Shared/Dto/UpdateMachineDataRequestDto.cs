using System.ComponentModel.DataAnnotations;

namespace MachinePark.Shared.Dto;

public record UpdateMachineDataRequestDto
{
    [Required]
    public required string Data { get; set; }
}
