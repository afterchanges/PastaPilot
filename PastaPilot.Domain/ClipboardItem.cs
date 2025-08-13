namespace PastaPilot.Domain;

public class ClipboardItem
{
    public ItemId Id { get; set; }
    public ClipboardKind Kind { get; set; }
    public DateTime Utc { get; set; }
    public string? Text { get; set; }
    public string? Html { get; set; }
    public string? Rtf { get; set; }
    public byte[]? Image { get; set; }
    public string? Hash { get; set; }
    public bool IsFavorite { get; set; }
    public string[] Tags { get; set; } = Array.Empty<string>();

}
