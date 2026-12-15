using System.ComponentModel.DataAnnotations;
using SVNRValidierungsTool.Validation;

namespace SVNRValidierungsTool.Models;

public class SVNRFormModel
{
    [Required]
    [ValidSvnr]
    [SvnrMatchesBirthday(nameof(Birthday))]
    [Display(Name = "Social security number")]
    public string SSN { get; set; } = "";

    [Required]
    [DataType(DataType.Date)]
    [ValidBirthday]
    [Display(Name = "Birthdate")]
    public DateOnly? Birthday { get; set; }
}