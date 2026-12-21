namespace SVNRValidierungsTool.Models;

public class SvnrResultViewModel {
    public int Id { get; set; }
    public string SocialSecurityNumber { get; set; } = "";
    public DateOnly? Birthday { get; set;}
    public DateTime ValidatedAt { get; set; }
    public bool IsValid { get; set; }
    public string QrCodeBase64 { get; set; } = "";
}