using System.ComponentModel.DataAnnotations;

namespace MachinePark.Client.Models;

public class UpdateDataModel
{
    [Required(ErrorMessage = "Data is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Data must be between 2 and 100 characters.")]
    public string Data { get; set; } = string.Empty;
}
