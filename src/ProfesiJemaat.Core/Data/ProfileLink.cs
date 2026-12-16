namespace ProfesiJemaat.Core.Data;

public sealed class ProfileLink
{
    public int Id { get; set; }
    public int ProfileId { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
