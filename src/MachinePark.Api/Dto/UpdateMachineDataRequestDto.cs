using System.ComponentModel.DataAnnotations;

namespace MachinePark.Api.Dto;

public record UpdateMachineDataRequestDto
{
    [Required]
    public required string Data { get; set; }
}
