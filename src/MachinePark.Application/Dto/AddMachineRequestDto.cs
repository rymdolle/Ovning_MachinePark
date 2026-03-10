using System.ComponentModel.DataAnnotations;

namespace MachinePark.Application.Dto;

public record AddMachineRequestDto
{
    [Required]
    [StringLength(25, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 25 characters.")]
    public required string Name { get; init; }
}
