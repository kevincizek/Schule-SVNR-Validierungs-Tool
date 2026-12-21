namespace SVNRValidierungsTool.Models;

public class SvnrValidation
{
    public int Id { get; set; }
    public string SSN { get; set; } = "";
    public DateOnly? Birthday { get; set; }
    public bool IsValid { get; set; }
    public string QrCodeData { get; set; } = "";
    public DateTime ValidatedAt { get; set; }
}