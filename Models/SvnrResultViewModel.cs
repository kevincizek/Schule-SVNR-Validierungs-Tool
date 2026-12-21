namespace SVNRValidierungsTool.Models;

public class SvnrResultViewModel {
    public string SocialSecurityNumber { get; set; } = "";
    public DateOnly Birthday { get; set;}
    public DateTimeOffset ValidatedAt { get; set; }
    public string Status { get; set; } = "";
    public string QrCodeBase64 { get; set; } = "";
}