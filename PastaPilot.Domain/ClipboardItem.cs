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

    public ClipboardItem(ItemId id, ClipboardKind kind, DateTime utc, string? text, string? html, string? rtf, byte[]? image, string? hash, bool isFavorite, string[] tags)
    {
        Id = id;
        Kind = kind;        
        Utc = utc;
        Text = text;
        Html = html;
        Rtf = rtf;
        Image = image;
        Hash = hash;
        IsFavorite = isFavorite;
        Tags = tags;
    }
}
