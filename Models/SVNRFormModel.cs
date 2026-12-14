using System.ComponentModel.DataAnnotations;

namespace SVNRValidierungsTool.Models;

public class SVNRFormModel
{
    [Required]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "The SVNR must have exactly 10 digits")]
    [RegularExpression(@"^[1-9]\d*$", ErrorMessage = "Only digits allowed, and the first digit can't be 0")]
    [Display(Name = "Social security number")]
    public string SSN { get; set; } = "";

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Birthdate")]
    public DateOnly? Birthday { get; set; }
}