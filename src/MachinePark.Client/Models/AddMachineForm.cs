using System.ComponentModel.DataAnnotations;

namespace MachinePark.Client.Models;

public class AddMachineForm
{
    [Required(ErrorMessage = "Machine name is required")]
    [StringLength(25, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 25 characters")]
    public string Name { get; set; } = string.Empty;
}

